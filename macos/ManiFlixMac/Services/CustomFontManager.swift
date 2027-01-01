import Foundation
import SwiftUI
import CoreText
import Compression
import Combine

struct CustomSubtitleFont: Codable, Identifiable, Hashable {
    let id: String
    let displayName: String
    let familyName: String
    let fileName: String
    let sourceKind: String
    let sourceURL: String?
}

enum CustomFontError: LocalizedError {
    case invalidURL
    case downloadFailed(String)
    case unsupportedFormat(String)
    case invalidFontFile

    var errorDescription: String? {
        switch self {
        case .invalidURL:
            return "Link font không hợp lệ (cần http:// hoặc https://)."
        case .downloadFailed(let detail):
            return "Không thể tải font: \(detail)"
        case .unsupportedFormat(let detail):
            return detail
        case .invalidFontFile:
            return "Tệp không phải font chữ hợp lệ hoặc bị hỏng."
        }
    }
}

@MainActor
final class CustomFontManager: ObservableObject {
    static let shared = CustomFontManager()

    static let builtInPresets: [(id: String, title: String)] = [
        ("", "Mặc định"),
        ("Helvetica Neue", "Helvetica Neue"),
        ("Avenir Next", "Avenir Next"),
        ("Baskerville", "Baskerville"),
        ("Georgia", "Georgia"),
        ("Palatino", "Palatino"),
        ("Menlo", "Menlo"),
        ("Marker Felt", "Marker Felt")
    ]

    @Published private(set) var customFonts: [CustomSubtitleFont] = []
    @Published var isImporting: Bool = false
    @Published var lastError: String?

    private let metadataKey = "pref.customSubtitleFonts.v1"
    private let fontProxyBase = "https://phim.maniakov.bond/api/font-proxy"
    private var didRegisterSaved = false

    private var fontsDirectory: URL {
        let appSupport = FileManager.default.urls(for: .applicationSupportDirectory, in: .userDomainMask).first
            ?? FileManager.default.temporaryDirectory
        let dir = appSupport.appendingPathComponent("ManiFlix/CustomFonts", isDirectory: true)
        if !FileManager.default.fileExists(atPath: dir.path) {
            try? FileManager.default.createDirectory(at: dir, withIntermediateDirectories: true)
        }
        return dir
    }

    private init() {
        loadMetadata()
    }

    private func loadMetadata() {
        guard let data = UserDefaults.standard.data(forKey: metadataKey),
              let decoded = try? JSONDecoder().decode([CustomSubtitleFont].self, from: data) else {
            customFonts = []
            return
        }
        customFonts = decoded
    }

    private func saveMetadata() {
        if let data = try? JSONEncoder().encode(customFonts) {
            UserDefaults.standard.set(data, forKey: metadataKey)
        }
    }

    func registerSavedFonts() {
        guard !didRegisterSaved else { return }
        didRegisterSaved = true
        loadMetadata()
        var validList: [CustomSubtitleFont] = []
        for entry in customFonts {
            let fileURL = fontsDirectory.appendingPathComponent(entry.fileName)
            guard FileManager.default.fileExists(atPath: fileURL.path) else { continue }
            var cfError: Unmanaged<CFError>?
            let ok = CTFontManagerRegisterFontsForURL(fileURL as CFURL, .process, &cfError)
            let alreadyRegistered: Bool = {
                guard let err = cfError?.takeRetainedValue() else { return false }
                return CFErrorGetCode(err) == CTFontManagerError.alreadyRegistered.rawValue
            }()
            if ok || alreadyRegistered {
                validList.append(entry)
            }
        }
        if validList.count != customFonts.count {
            customFonts = validList
            saveMetadata()
        }
    }

    func resolvedCMFontFamilyName(for selection: String) -> String? {
        let trimmed = selection.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !trimmed.isEmpty else { return nil }
        if let custom = customFonts.first(where: { $0.id == trimmed || $0.familyName == trimmed }) {
            return custom.familyName
        }
        return trimmed
    }

    func resolvedPreviewFont(for selection: String, size: CGFloat = 15) -> Font {
        if let family = resolvedCMFontFamilyName(for: selection) {
            return Font.custom(family, size: size)
        }
        return Font.system(size: size, weight: .semibold)
    }

    func isCustomFontSelected(_ selection: String) -> Bool {
        let trimmed = selection.trimmingCharacters(in: .whitespacesAndNewlines)
        return !trimmed.isEmpty && customFonts.contains(where: { $0.id == trimmed })
    }

    func importFromURL(_ rawURL: String) async throws -> CustomSubtitleFont {
        let trimmed = rawURL.trimmingCharacters(in: .whitespacesAndNewlines)
        guard let parsed = URL(string: trimmed),
              let scheme = parsed.scheme?.lowercased(),
              scheme == "http" || scheme == "https" else {
            throw CustomFontError.invalidURL
        }

        guard var comps = URLComponents(string: fontProxyBase) else {
            throw CustomFontError.invalidURL
        }
        comps.queryItems = [
            URLQueryItem(name: "mode", value: "binary"),
            URLQueryItem(name: "url", value: trimmed)
        ]
        guard let proxyURL = comps.url else { throw CustomFontError.invalidURL }

        isImporting = true
        lastError = nil
        defer { isImporting = false }

        var req = URLRequest(url: proxyURL)
        req.cachePolicy = .reloadIgnoringLocalAndRemoteCacheData
        req.timeoutInterval = 25
        req.setValue("ManiFlix-Desktop/3.6.13", forHTTPHeaderField: "User-Agent")

        let (data, response) = try await URLSession.shared.data(for: req)
        guard let http = response as? HTTPURLResponse else {
            throw CustomFontError.downloadFailed("Không có phản hồi HTTP")
        }
        let ct = (http.value(forHTTPHeaderField: "Content-Type") ?? "").lowercased()
        if ct.contains("application/json") {
            if let obj = try? JSONSerialization.jsonObject(with: data) as? [String: Any],
               let errMsg = obj["error"] as? String {
                throw CustomFontError.downloadFailed(errMsg)
            }
            throw CustomFontError.downloadFailed("Máy chủ trả về dữ liệu không phải font")
        }
        guard (200..<300).contains(http.statusCode) else {
            throw CustomFontError.downloadFailed("HTTP \(http.statusCode)")
        }

        let suggested = parsed.deletingPathExtension().lastPathComponent
        return try processAndRegisterFontData(
            data,
            suggestedName: suggested.isEmpty ? "Custom Font" : suggested,
            sourceKind: "url",
            sourceURL: trimmed
        )
    }

    func importFromLocalFile(_ fileURL: URL) async throws -> CustomSubtitleFont {
        isImporting = true
        lastError = nil
        defer { isImporting = false }

        let data: Data = try await Task.detached(priority: .userInitiated) {
            let scoped = fileURL.startAccessingSecurityScopedResource()
            defer { if scoped { fileURL.stopAccessingSecurityScopedResource() } }
            return try Data(contentsOf: fileURL)
        }.value

        let suggested = fileURL.deletingPathExtension().lastPathComponent
        return try processAndRegisterFontData(
            data,
            suggestedName: suggested.isEmpty ? "Custom Font" : suggested,
            sourceKind: "file",
            sourceURL: nil
        )
    }

    func removeCustomFont(id: String) {
        if let idx = customFonts.firstIndex(where: { $0.id == id }) {
            let entry = customFonts.remove(at: idx)
            let fileURL = fontsDirectory.appendingPathComponent(entry.fileName)
            try? FileManager.default.removeItem(at: fileURL)
            saveMetadata()
        }
        if AppPreferences.shared.subtitleFontName == id {
            AppPreferences.shared.subtitleFontName = ""
        }
    }

    private func processAndRegisterFontData(
        _ rawData: Data,
        suggestedName: String,
        sourceKind: String,
        sourceURL: String?
    ) throws -> CustomSubtitleFont {
        guard rawData.count >= 12 else {
            throw CustomFontError.invalidFontFile
        }

        let magic = Self.readUInt32(rawData, at: 0)
        let sfntData: Data
        let fileExt: String

        switch magic {
        case 0x774F4646: // "wOFF"
            let decoded = try Self.decodeWOFF1ToSFNT(rawData)
            sfntData = decoded.data
            fileExt = decoded.isOTF ? "otf" : "ttf"
        case 0x774F4632: // "wOF2"
            throw CustomFontError.unsupportedFormat("macOS không hỗ trợ tệp .woff2 trực tiếp; vui lòng chọn .ttf, .otf, .woff hoặc dán link URL.")
        case 0x4F54544F: // "OTTO"
            sfntData = rawData
            fileExt = "otf"
        case 0x74746366: // "ttcf"
            sfntData = rawData
            fileExt = "ttc"
        case 0x00010000, 0x74727565: // TTF / 'true'
            sfntData = rawData
            fileExt = "ttf"
        default:
            sfntData = rawData
            fileExt = "ttf"
        }

        let id = "cf_" + UUID().uuidString.replacingOccurrences(of: "-", with: "").prefix(10)
        let fileName = "\(id).\(fileExt)"
        let destURL = fontsDirectory.appendingPathComponent(fileName)
        try sfntData.write(to: destURL, options: .atomic)

        guard let descriptors = CTFontManagerCreateFontDescriptorsFromURL(destURL as CFURL) as? [CTFontDescriptor],
              let firstDesc = descriptors.first else {
            try? FileManager.default.removeItem(at: destURL)
            throw CustomFontError.invalidFontFile
        }

        let familyAttr = CTFontDescriptorCopyAttribute(firstDesc, kCTFontFamilyNameAttribute) as? String
        let psAttr = CTFontDescriptorCopyAttribute(firstDesc, kCTFontNameAttribute) as? String
        let resolvedFamily = (familyAttr?.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty == false)
            ? familyAttr!.trimmingCharacters(in: .whitespacesAndNewlines)
            : (psAttr?.trimmingCharacters(in: .whitespacesAndNewlines) ?? suggestedName)

        var cfError: Unmanaged<CFError>?
        let registered = CTFontManagerRegisterFontsForURL(destURL as CFURL, .process, &cfError)
        let alreadyRegistered: Bool = {
            guard let err = cfError?.takeRetainedValue() else { return false }
            return CFErrorGetCode(err) == CTFontManagerError.alreadyRegistered.rawValue
        }()
        guard registered || alreadyRegistered else {
            try? FileManager.default.removeItem(at: destURL)
            throw CustomFontError.invalidFontFile
        }

        let displayName = resolvedFamily.isEmpty ? suggestedName : resolvedFamily
        let entry = CustomSubtitleFont(
            id: String(id),
            displayName: displayName,
            familyName: resolvedFamily,
            fileName: fileName,
            sourceKind: sourceKind,
            sourceURL: sourceURL
        )

        if let src = sourceURL, let dupIdx = customFonts.firstIndex(where: { $0.sourceURL == src }) {
            let old = customFonts.remove(at: dupIdx)
            try? FileManager.default.removeItem(at: fontsDirectory.appendingPathComponent(old.fileName))
        }
        customFonts.append(entry)
        saveMetadata()
        AppPreferences.shared.subtitleFontName = entry.id
        return entry
    }

    // MARK: - WOFF1 -> SFNT Decoder

    private struct WOFFTableRecord {
        let tag: UInt32
        let offset: UInt32
        let compLength: UInt32
        let origLength: UInt32
        let origChecksum: UInt32
    }

    nonisolated private static func readUInt16(_ data: Data, at index: Int) -> UInt16 {
        guard index >= 0, index + 2 <= data.count else { return 0 }
        let b0 = UInt16(data[data.startIndex + index])
        let b1 = UInt16(data[data.startIndex + index + 1])
        return (b0 << 8) | b1
    }

    nonisolated private static func readUInt32(_ data: Data, at index: Int) -> UInt32 {
        guard index >= 0, index + 4 <= data.count else { return 0 }
        let b0 = UInt32(data[data.startIndex + index])
        let b1 = UInt32(data[data.startIndex + index + 1])
        let b2 = UInt32(data[data.startIndex + index + 2])
        let b3 = UInt32(data[data.startIndex + index + 3])
        return (b0 << 24) | (b1 << 16) | (b2 << 8) | b3
    }

    nonisolated private static func appendUInt16(_ out: inout Data, _ val: UInt16) {
        out.append(UInt8((val >> 8) & 0xFF))
        out.append(UInt8(val & 0xFF))
    }

    nonisolated private static func appendUInt32(_ out: inout Data, _ val: UInt32) {
        out.append(UInt8((val >> 24) & 0xFF))
        out.append(UInt8((val >> 16) & 0xFF))
        out.append(UInt8((val >> 8) & 0xFF))
        out.append(UInt8(val & 0xFF))
    }

    nonisolated static func decodeWOFF1ToSFNT(_ woff: Data) throws -> (data: Data, isOTF: Bool) {
        guard woff.count >= 44, readUInt32(woff, at: 0) == 0x774F4646 else {
            throw CustomFontError.invalidFontFile
        }
        let flavor = readUInt32(woff, at: 4)
        let numTables = Int(readUInt16(woff, at: 12))
        guard numTables > 0, woff.count >= 44 + numTables * 20 else {
            throw CustomFontError.invalidFontFile
        }

        var records: [WOFFTableRecord] = []
        records.reserveCapacity(numTables)
        for i in 0..<numTables {
            let base = 44 + i * 20
            let rec = WOFFTableRecord(
                tag: readUInt32(woff, at: base),
                offset: readUInt32(woff, at: base + 4),
                compLength: readUInt32(woff, at: base + 8),
                origLength: readUInt32(woff, at: base + 12),
                origChecksum: readUInt32(woff, at: base + 16)
            )
            let start = Int(rec.offset)
            let compLen = Int(rec.compLength)
            guard start >= 44, compLen >= 0, start + compLen <= woff.count, rec.compLength <= rec.origLength else {
                throw CustomFontError.invalidFontFile
            }
            records.append(rec)
        }

        var maxPow2 = 1
        var entrySelector: UInt16 = 0
        while (maxPow2 << 1) <= numTables {
            maxPow2 <<= 1
            entrySelector += 1
        }
        let searchRange = UInt16(maxPow2 * 16)
        let rangeShift = UInt16(numTables * 16) - searchRange

        var sfnt = Data()
        appendUInt32(&sfnt, flavor)
        appendUInt16(&sfnt, UInt16(numTables))
        appendUInt16(&sfnt, searchRange)
        appendUInt16(&sfnt, entrySelector)
        appendUInt16(&sfnt, rangeShift)

        var decompressedTables: [Data] = []
        decompressedTables.reserveCapacity(numTables)
        var currentOffset = UInt32(12 + numTables * 16)

        for rec in records {
            let start = woff.startIndex + Int(rec.offset)
            let end = start + Int(rec.compLength)
            let compSlice = woff[start..<end]
            let tableData: Data
            if rec.compLength < rec.origLength {
                guard compSlice.count >= 2 else { throw CustomFontError.invalidFontFile }
                let flg = compSlice[compSlice.startIndex + 1]
                let headerBytes = (flg & 0x20) != 0 ? 6 : 2
                let trailerBytes = compSlice.count > headerBytes + 4 ? 4 : 0
                guard compSlice.count > headerBytes else { throw CustomFontError.invalidFontFile }
                let deflateSlice = compSlice.dropFirst(headerBytes).dropLast(trailerBytes)
                let targetLen = Int(rec.origLength)
                var outBuf = Data(count: targetLen)
                let decodedLen = outBuf.withUnsafeMutableBytes { dstPtr -> Int in
                    deflateSlice.withUnsafeBytes { srcPtr -> Int in
                        guard let dst = dstPtr.bindMemory(to: UInt8.self).baseAddress,
                              let src = srcPtr.bindMemory(to: UInt8.self).baseAddress else {
                            return 0
                        }
                        return compression_decode_buffer(dst, targetLen, src, deflateSlice.count, nil, COMPRESSION_ZLIB)
                    }
                }
                guard decodedLen == targetLen else {
                    throw CustomFontError.invalidFontFile
                }
                tableData = outBuf
            } else {
                tableData = Data(compSlice)
            }

            appendUInt32(&sfnt, rec.tag)
            appendUInt32(&sfnt, rec.origChecksum)
            appendUInt32(&sfnt, currentOffset)
            appendUInt32(&sfnt, rec.origLength)

            decompressedTables.append(tableData)
            let paddedLen = (rec.origLength + 3) & ~UInt32(3)
            currentOffset += paddedLen
        }

        for tbl in decompressedTables {
            sfnt.append(tbl)
            let rem = tbl.count % 4
            if rem != 0 {
                sfnt.append(contentsOf: repeatElement(UInt8(0), count: 4 - rem))
            }
        }

        return (sfnt, flavor == 0x4F54544F)
    }
}
