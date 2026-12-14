import Foundation

struct FlexibleString: Codable, Hashable {
    let value: String

    init(_ value: String) { self.value = value }

    init(from decoder: Decoder) throws {
        let container = try decoder.singleValueContainer()
        if let str = try? container.decode(String.self) {
            self.value = str
        } else if let intVal = try? container.decode(Int.self) {
            self.value = String(intVal)
        } else if let dblVal = try? container.decode(Double.self) {
            self.value = String(Int(dblVal))
        } else {
            self.value = ""
        }
    }

    func encode(to encoder: Encoder) throws {
        var container = encoder.singleValueContainer()
        try container.encode(value)
    }
}

struct FlexibleInt: Codable, Hashable {
    let value: Int

    init(_ value: Int) { self.value = value }

    init(from decoder: Decoder) throws {
        let container = try decoder.singleValueContainer()
        if let intVal = try? container.decode(Int.self) {
            self.value = intVal
        } else if let strVal = try? container.decode(String.self),
                  let parsed = Int(strVal.trimmingCharacters(in: .whitespacesAndNewlines)) {
            self.value = parsed
        } else if let dblVal = try? container.decode(Double.self) {
            self.value = Int(dblVal)
        } else {
            self.value = 0
        }
    }

    func encode(to encoder: Encoder) throws {
        var container = encoder.singleValueContainer()
        try container.encode(value)
    }
}

struct MoviesPageResponse: Codable {
    let status: Bool?
    let msg: String?
    let items: [MovieItem]?
}

struct FlexibleMovieList: Codable {
    let items: [MovieItem]

    init(from decoder: Decoder) throws {
        if let arr = try? decoder.singleValueContainer().decode([MovieItem].self) {
            self.items = arr
            return
        }
        struct Wrapper: Codable { let items: [MovieItem]? }
        if let wrapped = try? Wrapper(from: decoder) {
            self.items = wrapped.items ?? []
            return
        }
        self.items = []
    }
}

struct BootstrapDiscoverResponse: Codable {
    let ok: Bool?
    let status: Bool?
    let latest: FlexibleMovieList?
    let movies: FlexibleMovieList?
    let heroMovies: FlexibleMovieList?
    let phimMoi: FlexibleMovieList?
    let series: FlexibleMovieList?
    let seriesMovies: FlexibleMovieList?
    let phimBo: FlexibleMovieList?
    let single: FlexibleMovieList?
    let singleMovies: FlexibleMovieList?
    let phimLe: FlexibleMovieList?
    let anime: FlexibleMovieList?
    let animeMovies: FlexibleMovieList?
    let hoatHinh: FlexibleMovieList?

    var resolvedLatest: [MovieItem] {
        for cand in [latest?.items, movies?.items, heroMovies?.items, phimMoi?.items] {
            if let list = cand, !list.isEmpty { return list }
        }
        return []
    }

    var resolvedSeries: [MovieItem] {
        for cand in [series?.items, seriesMovies?.items, phimBo?.items] {
            if let list = cand, !list.isEmpty { return list }
        }
        return []
    }

    var resolvedSingle: [MovieItem] {
        for cand in [single?.items, singleMovies?.items, phimLe?.items] {
            if let list = cand, !list.isEmpty { return list }
        }
        return []
    }

    var resolvedAnime: [MovieItem] {
        for cand in [anime?.items, animeMovies?.items, hoatHinh?.items] {
            if let list = cand, !list.isEmpty { return list }
        }
        return []
    }
}

struct CategoryPageResponse: Codable {
    let status: Bool?
    let titlePage: String?
    let items: [MovieItem]?
}

struct SearchResponse: Codable {
    let items: [MovieItem]?
    let totalItems: Int?
    let hasMore: Bool?
}

struct MovieTag: Codable, Hashable, Identifiable {
    var id: String { slug ?? name ?? UUID().uuidString }
    let idRaw: FlexibleString?
    let name: String?
    let slug: String?

    enum CodingKeys: String, CodingKey {
        case idRaw = "id"
        case name, slug
    }
}

struct MovieItem: Codable, Identifiable, Hashable {
    var id: String { slug }
    let _id: FlexibleString?
    let name: String
    let slug: String
    let origin_name: String?
    let poster_url: String?
    let thumb_url: String?
    let year: FlexibleInt?
    let type: String?
    let quality: String?
    let lang: String?
    var sub_langs: [String]? = nil
    var vi_name: String? = nil
    var en_name: String? = nil
    var romaji_name: String? = nil
    let episode_current: String?
    let time: String?
    let category: [MovieTag]?
    let country: [MovieTag]?

    var displayPosterURL: URL? { ImageURLResolver.resolve(poster_url ?? thumb_url) }
    var displayThumbURL: URL? { ImageURLResolver.resolve(thumb_url ?? poster_url) }

    func localizedPrimaryTitle(_ uiLang: String) -> String {
        TitleLocalizer.resolve(
            uiLang: uiLang,
            name: name,
            originName: origin_name,
            viName: vi_name,
            enName: en_name,
            romajiName: romaji_name,
            slug: slug
        ).primary
    }

    func localizedSecondaryTitle(_ uiLang: String) -> String? {
        let sec = TitleLocalizer.resolve(
            uiLang: uiLang,
            name: name,
            originName: origin_name,
            viName: vi_name,
            enName: en_name,
            romajiName: romaji_name,
            slug: slug
        ).secondary
        return sec.isEmpty ? nil : sec
    }
}

struct MovieDetailResponse: Codable {
    let status: Bool?
    let msg: String?
    let movie: MovieDetail?
    let episodes: [EpisodeServer]?
}

struct MovieDetail: Codable, Hashable {
    let _id: FlexibleString?
    let name: String
    let slug: String
    let origin_name: String?
    let content: String?
    let type: String?
    let status: String?
    let poster_url: String?
    let thumb_url: String?
    let trailer_url: String?
    let time: String?
    let episode_current: String?
    let episode_total: FlexibleString?
    let quality: String?
    let lang: String?
    var sub_langs: [String]? = nil
    var vi_name: String? = nil
    var en_name: String? = nil
    var romaji_name: String? = nil
    let year: FlexibleInt?
    let actor: [String]?
    let director: [String]?
    let category: [MovieTag]?
    let country: [MovieTag]?

    var displayPosterURL: URL? { ImageURLResolver.resolve(poster_url ?? thumb_url) }
    var displayThumbURL: URL? { ImageURLResolver.resolve(thumb_url ?? poster_url) }

    func localizedPrimaryTitle(_ uiLang: String) -> String {
        TitleLocalizer.resolve(
            uiLang: uiLang,
            name: name,
            originName: origin_name,
            viName: vi_name,
            enName: en_name,
            romajiName: romaji_name,
            slug: slug
        ).primary
    }

    func localizedSecondaryTitle(_ uiLang: String) -> String? {
        let sec = TitleLocalizer.resolve(
            uiLang: uiLang,
            name: name,
            originName: origin_name,
            viName: vi_name,
            enName: en_name,
            romajiName: romaji_name,
            slug: slug
        ).secondary
        return sec.isEmpty ? nil : sec
    }

    var plainSynopsis: String {
        guard let raw = content else { return "" }
        return raw
            .replacingOccurrences(of: "<[^>]+>", with: "", options: .regularExpression)
            .replacingOccurrences(of: "&nbsp;", with: " ")
            .replacingOccurrences(of: "&amp;", with: "&")
            .replacingOccurrences(of: "&quot;", with: "\"")
            .trimmingCharacters(in: .whitespacesAndNewlines)
    }
}

struct EpisodeServer: Codable, Identifiable, Hashable {
    var id: String { server_name }
    let server_name: String
    let is_ai: Bool?
    let server_data: [EpisodeItem]
}

struct EpisodeItem: Codable, Identifiable, Hashable {
    var id: String { "\(slug)-\(name)" }
    let name: String
    let slug: String
    let filename: String?
    let link_embed: String?
    let link_m3u8: String?
}

struct FranchiseResponse: Codable {
    let status: Bool?
    let baseTitle: String?
    let baseTitleVi: String?
    let baseTitleEn: String?
    let baseTitleRomaji: String?
    let seasons: [FranchiseSeason]?

    func localizedHeader(uiLang: String, count: Int) -> String {
        let isEn = uiLang == "en"
        let rawBase = isEn
            ? ((baseTitleEn ?? "").isEmpty ? (baseTitle ?? "") : (baseTitleEn ?? ""))
            : ((baseTitleVi ?? "").isEmpty ? (baseTitle ?? "") : (baseTitleVi ?? ""))
        let cleanBase = TitleLocalizer.cleanFranchiseTitle(rawBase)
        if cleanBase.isEmpty {
            return isEn ? "Franchise (\(count) parts)" : "Các phần phim (\(count))"
        }
        return isEn ? "Franchise: \(cleanBase) • \(count) parts" : "Các phần phim: \(cleanBase) • \(count) phần"
    }
}

struct FranchiseSeason: Codable, Identifiable, Hashable {
    var id: String { slug }
    let sortIndex: FlexibleInt?
    let name: String?
    let nameVi: String?
    let nameEn: String?
    let vi_name: String?
    let en_name: String?
    let romaji_name: String?
    let isRecap: Bool?
    let isLiveAction: Bool?
    let fullTitle: String?
    let originName: String?
    let slug: String
    let year: FlexibleInt?
    let seasonNumber: FlexibleInt?
    let movieNumber: FlexibleInt?
    let poster: String?
    let quality: String?
    let lang: String?
    let episodeCurrent: String?

    var displayFullTitle: String {
        let short = (name ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        if !short.isEmpty { return short }
        let full = (fullTitle ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        return full.isEmpty ? slug : full
    }

    func localizedLabel(uiLang: String, meta: FranchiseResponse? = nil, allSeasons: [FranchiseSeason] = []) -> String {
        let isEn = uiLang == "en"
        let explicit = (isEn ? (nameEn ?? name) : (nameVi ?? name))?.trimmingCharacters(in: .whitespacesAndNewlines) ?? ""
        let fallbackRaw = explicit.isEmpty ? ((fullTitle ?? slug).trimmingCharacters(in: .whitespacesAndNewlines)) : explicit
        let hasSeason2 = allSeasons.contains { ($0.seasonNumber?.value ?? 0) >= 2 }
        return TitleLocalizer.stripFranchisePrefix(
            label: fallbackRaw,
            uiLang: uiLang,
            prefixes: [meta?.baseTitleVi, meta?.baseTitleEn, meta?.baseTitleRomaji, meta?.baseTitle].compactMap { $0 },
            hasSeason2: hasSeason2,
            isLiveAction: isLiveAction == true
        )
    }

    func localizedTooltip(uiLang: String) -> String {
        let titles = TitleLocalizer.resolve(
            uiLang: uiLang,
            name: fullTitle ?? name ?? slug,
            originName: originName,
            viName: vi_name,
            enName: en_name,
            romajiName: romaji_name,
            slug: slug
        )
        if let yr = year?.value, yr > 0 {
            return "\(titles.primary) (\(yr))"
        }
        return titles.primary
    }
}

enum TitleLocalizer {
    private static let viDiacriticsPattern = "[àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ]"
    private static let cjkCharPattern = "[\\u3040-\\u30ff\\u3400-\\u9fff\\uac00-\\ud7af]"
    private static let pureCJKPattern = "^[\\u3040-\\u30ff\\u3400-\\u9fff\\uac00-\\ud7af\\s\\d:!\\-–·.,'()]+$"
    private static let romajiTokenPattern = "\\b(no|wa|ga|wo|ni|kara|made|tachi|monogatari|kyoukai|kanata|shoujo|shounen|sekai|kimi|boku|ore|mahou|tensei|isekai|kuromukuro|shinonome|gekijou|saiban|kako|mirai|yaiba|kimetsu|shingeki|kyojin|jujutsu|kaisen|shippuuden|sousou|frieren|kusuriya|hitorigoto|dandadan)\\b"

    static func hasViDiacritics(_ text: String) -> Bool {
        text.range(of: viDiacriticsPattern, options: [.regularExpression, .caseInsensitive]) != nil
    }

    static func isPureCJK(_ text: String) -> Bool {
        let s = text.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !s.isEmpty else { return false }
        return s.range(of: cjkCharPattern, options: .regularExpression) != nil &&
               s.range(of: pureCJKPattern, options: .regularExpression) != nil
    }

    static func looksRomaji(_ text: String) -> Bool {
        let s = text.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !s.isEmpty, !hasViDiacritics(s), !isPureCJK(s) else { return false }
        return s.range(of: romajiTokenPattern, options: [.regularExpression, .caseInsensitive]) != nil
    }

    static func splitCandidates(_ raw: String?) -> [String] {
        guard let raw = raw, !raw.isEmpty else { return [] }
        let normalized = raw
            .replacingOccurrences(of: " • ", with: "\n")
            .replacingOccurrences(of: " / ", with: "\n")
            .replacingOccurrences(of: " | ", with: "\n")
            .replacingOccurrences(of: "; ", with: "\n")
        return normalized
            .components(separatedBy: "\n")
            .map { $0.trimmingCharacters(in: .whitespacesAndNewlines) }
            .filter { !$0.isEmpty }
    }

    static func normKey(_ text: String) -> String {
        let folded = text.folding(options: [.diacriticInsensitive, .caseInsensitive], locale: .current)
            .replacingOccurrences(of: "đ", with: "d")
            .replacingOccurrences(of: "Đ", with: "d")
        return folded.replacingOccurrences(of: "[^a-zA-Z0-9]+", with: "", options: .regularExpression).lowercased()
    }

    static func resolve(
        uiLang: String,
        name: String?,
        originName: String?,
        viName: String? = nil,
        enName: String? = nil,
        romajiName: String? = nil,
        slug: String = ""
    ) -> (primary: String, secondary: String) {
        let rawName = (name ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        let origParts = splitCandidates(originName)
        let explicitVi = (viName ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        let explicitEn = (enName ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        let explicitRomaji = (romajiName ?? "").trimmingCharacters(in: .whitespacesAndNewlines)

        let viTitle: String = {
            if !explicitVi.isEmpty { return explicitVi }
            if hasViDiacritics(rawName) { return rawName }
            if let found = origParts.first(where: { hasViDiacritics($0) }) { return found }
            return ""
        }()

        let romajiTitle: String = {
            if !explicitRomaji.isEmpty { return explicitRomaji }
            if looksRomaji(rawName) { return rawName }
            if let found = origParts.first(where: { looksRomaji($0) }) { return found }
            return ""
        }()

        let enTitle: String = {
            if !explicitEn.isEmpty && !isPureCJK(explicitEn) { return explicitEn }
            let allCands = ([rawName] + origParts).filter { !$0.isEmpty }
            if let cleanEn = allCands.first(where: { !hasViDiacritics($0) && !isPureCJK($0) && !looksRomaji($0) }) {
                return cleanEn
            }
            if !romajiTitle.isEmpty { return romajiTitle }
            return ""
        }()

        let safeFallback: String = {
            for cand in [enTitle, romajiTitle, viTitle, isPureCJK(rawName) ? "" : rawName] + origParts.filter({ !isPureCJK($0) }) + [rawName, slug] {
                if !cand.isEmpty { return cand }
            }
            return slug
        }()

        let isEn = (uiLang == "en")
        let primary: String
        let secCandidates: [String]

        if isEn {
            primary = !enTitle.isEmpty ? enTitle : (!romajiTitle.isEmpty ? romajiTitle : safeFallback)
            secCandidates = [romajiTitle, viTitle] + origParts + [rawName]
        } else {
            if !viTitle.isEmpty {
                primary = viTitle
                secCandidates = [enTitle, romajiTitle] + origParts + [rawName]
            } else {
                primary = !enTitle.isEmpty ? enTitle : (!romajiTitle.isEmpty ? romajiTitle : safeFallback)
                secCandidates = [romajiTitle] + origParts + [rawName]
            }
        }

        let pKey = normKey(primary)
        var seen = Set<String>([pKey])
        var picked: [String] = []
        for cand in secCandidates {
            let trimmed = cand.trimmingCharacters(in: .whitespacesAndNewlines)
            guard !trimmed.isEmpty, !isPureCJK(trimmed) else { continue }
            let k = normKey(trimmed)
            guard !k.isEmpty, !seen.contains(k) else { continue }
            seen.insert(k)
            picked.append(trimmed)
            if picked.count >= 2 { break }
        }
        return (primary, picked.joined(separator: " • "))
    }

    static func cleanFranchiseTitle(_ raw: String) -> String {
        return raw
            .replacingOccurrences(of: "^[\\s:\\-–—•|·/.,]+|[\\s:\\-–—•|·/]+$", with: "", options: .regularExpression)
            .replacingOccurrences(of: "\\s{2,}", with: " ", options: .regularExpression)
            .trimmingCharacters(in: .whitespacesAndNewlines)
    }

    private static func buildOrthoPattern(_ prefix: String) -> String {
        let clean = cleanFranchiseTitle(prefix)
        guard clean.count >= 3 else { return "" }
        return NSRegularExpression.escapedPattern(for: clean)
            .replacingOccurrences(of: "['’‘`]", with: "['’‘`]?", options: .regularExpression)
            .replacingOccurrences(of: "[ìỳÌỲ]", with: "[ìỳÌỲ]", options: .regularExpression)
            .replacingOccurrences(of: "[íýÍÝ]", with: "[íýÍÝ]", options: .regularExpression)
            .replacingOccurrences(of: "[ỉỷỈỶ]", with: "[ỉỷỈỶ]", options: .regularExpression)
            .replacingOccurrences(of: "[ĩỹĨỸ]", with: "[ĩỹĨỸ]", options: .regularExpression)
            .replacingOccurrences(of: "[ịỵỊỴ]", with: "[ịỵỊỴ]", options: .regularExpression)
            .replacingOccurrences(of: "\\s+", with: "[\\s:\\-–—•|·]+", options: .regularExpression)
    }

    static func stripFranchisePrefix(label: String, uiLang: String, prefixes: [String], hasSeason2: Bool, isLiveAction: Bool = false) -> String {
        var cur = label.trimmingCharacters(in: .whitespacesAndNewlines)
        let rawPicked = cur
        if !cur.isEmpty {
            let sortedPats = prefixes
                .map { cleanFranchiseTitle($0) }
                .filter { $0.count >= 3 }
                .sorted { $0.count > $1.count }
                .map { buildOrthoPattern($0) }
                .filter { !$0.isEmpty }

            for pat in sortedPats {
                if cur.range(of: "^\(pat)[\\s:!\\-–—.]*$", options: [.regularExpression, .caseInsensitive]) != nil {
                    cur = ""
                    break
                }
                let leadPattern = "^\(pat)(?:\\s*[:\\-–—!|•/]+\\s*|\\s+(?=(?:Movie|Phần|Phan|Season|SS|Mùa|OVA|ONA|Special|SP|Mini|Idol|Shinonome|Chapter|Part|Arc|Episode|Tập|\\d+|II|III|IV|V|VI)\\b))"
                if let r = cur.range(of: leadPattern, options: [.regularExpression, .caseInsensitive]) {
                    cur.removeSubrange(r)
                    cur = cur.trimmingCharacters(in: .whitespacesAndNewlines)
                    break
                }
                let trailPattern = "(?:\\s*[:\\-–—|•]+\\s*)\(pat)(\\s*\\((?:Live-Action|Movie|OVA|ONA|Special|TV)\\))?[\\s.!]*$"
                if cur.range(of: trailPattern, options: [.regularExpression, .caseInsensitive]) != nil {
                    let cand = cur.replacingOccurrences(of: trailPattern, with: "$1", options: [.regularExpression, .caseInsensitive]).trimmingCharacters(in: .whitespacesAndNewlines)
                    if cand.count >= 2 {
                        cur = cand
                        break
                    }
                }
            }
        }
        cur = cur.replacingOccurrences(of: "^[:\\-–—•|\\s]+|[:\\-–—•|\\s]+$", with: "", options: .regularExpression)
        if cur.isEmpty || cur.range(of: "^tv\\s*series$", options: [.regularExpression, .caseInsensitive]) != nil {
            if rawPicked.range(of: "^tv\\s*series$", options: [.regularExpression, .caseInsensitive]) != nil {
                cur = "TV Series"
            } else {
                cur = hasSeason2 ? (uiLang == "en" ? "Season 1" : "Phần 1") : "TV Series"
            }
        } else if uiLang == "en" {
            cur = cur.replacingOccurrences(of: "^Phần\\s+(\\d+)\\b", with: "Season $1", options: [.regularExpression, .caseInsensitive])
        }
        if isLiveAction {
            cur = cur.replacingOccurrences(of: "\\s*\\((?:Movie|Phim\\s*Lẻ)\\)\\s*", with: " ", options: [.regularExpression, .caseInsensitive])
                .replacingOccurrences(of: "\\s{2,}", with: " ", options: .regularExpression)
                .trimmingCharacters(in: .whitespacesAndNewlines)
            if cur.range(of: "\\(\\s*live[\\s\\-]*action\\s*\\)", options: [.regularExpression, .caseInsensitive]) == nil {
                cur = "\(cur) (Live-Action)"
            }
        }
        return cur
    }

    static func sortFranchiseSeasons(_ seasons: [FranchiseSeason], baseTitle: String?) -> [FranchiseSeason] {
        guard seasons.count > 1 else { return seasons }
        if seasons.contains(where: { $0.sortIndex != nil }) {
            return seasons.enumerated().sorted { lhs, rhs in
                let la = lhs.element.isLiveAction == true
                let lb = rhs.element.isLiveAction == true
                if la != lb { return !la }
                let li = lhs.element.sortIndex?.value ?? (1000 + lhs.offset)
                let ri = rhs.element.sortIndex?.value ?? (1000 + rhs.offset)
                return li != ri ? li < ri : lhs.offset < rhs.offset
            }.map(\.element)
        }
        let baseNorm = normKey(baseTitle ?? "")
        return seasons.enumerated().sorted { lhs, rhs in
            let a = lhs.element
            let b = rhs.element
            let la = a.isLiveAction == true
            let lb = b.isLiveAction == true
            if la != lb { return !la }
            let aRoot = !baseNorm.isEmpty && (normKey(a.fullTitle ?? "") == baseNorm || (a.name ?? "") == "TV Series")
            let bRoot = !baseNorm.isEmpty && (normKey(b.fullTitle ?? "") == baseNorm || (b.name ?? "") == "TV Series")
            let ay = a.year?.value ?? 9999
            let by = b.year?.value ?? 9999
            if ay != by { return ay < by }
            if aRoot != bRoot { return aRoot }
            return lhs.offset < rhs.offset
        }.map(\.element)
    }
}

struct AdsResponse: Codable {
    let success: Bool?
    let slug: String?
    let ep: String?
    let markers: [AdMarker]?
}

struct AdMarker: Codable, Identifiable, Hashable {
    var id: String { idRaw ?? "\(type ?? "mark")-\(start)-\(end)" }
    let idRaw: String?
    let type: String?
    let mode: String?
    let start: Double
    let end: Double
    let openEnd: Bool?
    let label: String?
    let source: String?

    enum CodingKeys: String, CodingKey {
        case idRaw = "id"
        case type, mode, start, end, openEnd, label, source
    }
}

struct UserThemeConfig: Codable, Hashable {
    let presetId: String?
    let accent: String?
    let accent2: String?
    let bg: String?
    let surface: String?
}

struct UserInfo: Codable, Hashable {
    let username: String
    let displayName: String?
    let favoritesCount: Int?
    let historyCount: Int?
    let themeConfig: UserThemeConfig?
    let isAdmin: Bool?
    let isSuperAdmin: Bool?

    var hasAdminAccess: Bool {
        isAdmin == true
            || isSuperAdmin == true
            || username.trimmingCharacters(in: .whitespacesAndNewlines).lowercased() == "maniakov"
    }
}

struct AnnouncementItem: Codable, Identifiable, Hashable {
    var id: String { idRaw?.value ?? message }
    let idRaw: FlexibleString?
    let level: String?
    let title: String?
    let message: String
    let linkUrl: String?
    let active: Bool?
    let createdAt: Double?

    enum CodingKeys: String, CodingKey {
        case idRaw = "id"
        case level, title, message, linkUrl, active, createdAt
    }
}

struct ActiveAnnouncementResponse: Codable {
    let announcement: AnnouncementItem?
    let fundBannerEnabled: Bool?
}

struct MovieCommentItem: Codable, Identifiable, Hashable {
    var id: String { idRaw?.value ?? "\(author ?? "u")-\(createdAt ?? 0)-\(text.prefix(12))" }
    let idRaw: FlexibleString?
    let author: String?
    let text: String
    let createdAt: Double?
    let isAdmin: Bool?
    let isSuperAdmin: Bool?
    let isMember: Bool?
    let slug: String?

    enum CodingKeys: String, CodingKey {
        case idRaw = "id"
        case author, text, createdAt, isAdmin, isSuperAdmin, isMember, slug
    }
}

struct MovieCommunityResponse: Codable {
    let likes: Int?
    let userLiked: Bool?
    let comments: [MovieCommentItem]?
}

struct MovieLikeResponse: Codable {
    let likes: Int?
    let userLiked: Bool?
    let error: String?
}

struct MovieCommentSubmitResponse: Codable {
    let comments: [MovieCommentItem]?
    let error: String?
}

struct SimpleAckResponse: Codable {
    let ok: Bool?
    let success: Bool?
    let error: String?
}

struct AdminAnnouncementsResponse: Codable {
    let announcements: [AnnouncementItem]?
    let error: String?
}

struct AdminUserItem: Codable, Identifiable, Hashable {
    var id: String { username }
    let username: String
    let displayName: String?
    let isAdmin: Bool?
    let isSuperAdmin: Bool?
    let commentBanned: Bool?
    let banned: Bool?
    let createdAt: Double?
}

struct AdminUsersResponse: Codable {
    let users: [AdminUserItem]?
    let error: String?
}

struct AdminCommentsResponse: Codable {
    let comments: [MovieCommentItem]?
    let error: String?
}

struct AdminReportItem: Codable, Identifiable, Hashable {
    var id: String { idRaw?.value ?? "\(slug)-\(ep?.value ?? "")-\(start ?? 0)" }
    let idRaw: FlexibleString?
    let slug: String
    let ep: FlexibleString?
    let type: String?
    let mode: String?
    let start: Double?
    let end: Double?
    let label: String?
    let timestamp: Double?

    enum CodingKeys: String, CodingKey {
        case idRaw = "id"
        case slug, ep, type, mode, start, end, label, timestamp
    }
}

struct AdminReportsResponse: Codable {
    let reports: [AdminReportItem]?
    let error: String?
}

struct AdminMarkerItem: Codable, Identifiable, Hashable {
    var id: String { "\(slug ?? "")-\(ep?.value ?? "")-\(start ?? 0)-\(type ?? "ad")" }
    let slug: String?
    let ep: FlexibleString?
    let type: String?
    let mode: String?
    let start: Double?
    let end: Double?
    let label: String?
}

struct AdminMarkersResponse: Codable {
    let markers: [AdminMarkerItem]

    private enum CodingKeys: String, CodingKey {
        case markers
    }

    init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        if let arr = try? container.decode([AdminMarkerItem].self, forKey: .markers) {
            self.markers = arr
            return
        }
        if let nested = try? container.decode([String: [String: [AdminMarkerItem]]].self, forKey: .markers) {
            var flat: [AdminMarkerItem] = []
            for (sKey, eps) in nested {
                for (eKey, list) in eps {
                    for item in list {
                        flat.append(AdminMarkerItem(
                            slug: item.slug ?? sKey,
                            ep: item.ep ?? FlexibleString(eKey),
                            type: item.type,
                            mode: item.mode,
                            start: item.start,
                            end: item.end,
                            label: item.label
                        ))
                    }
                }
            }
            self.markers = flat
            return
        }
        self.markers = []
    }
}

struct AdminSystemResponse: Codable {
    let uptimeSec: Double?
    let rssMb: Double?
    let usersCount: Int?
    let commentsCount: Int?
    let fundBannerEnabled: Bool?
}

struct AuthResponse: Codable {
    let success: Bool?
    let error: String?
    let token: String?
    let user: UserInfo?
}

struct MeResponse: Codable {
    let user: UserInfo?
}

struct HistoryEntry: Codable, Identifiable, Hashable {
    var id: String { "\(slug)-\(episodeIndex ?? 0)" }
    let slug: String
    let name: String?
    let poster: String?
    let episodeIndex: Int?
    let episodeName: String?
    let currentTime: Double?
    let duration: Double?
    let updatedAt: Double?

    var displayPosterURL: URL? { ImageURLResolver.resolve(poster) }

    var progressRatio: Double {
        guard let cur = currentTime, let dur = duration, dur > 1 else { return 0 }
        return min(max(cur / dur, 0), 1)
    }
}

struct HistoryResponse: Codable { let history: [HistoryEntry]? }

struct FavoriteEntry: Codable, Identifiable, Hashable {
    var id: String { slug }
    let slug: String
    let name: String?
    let poster: String?
    let year: FlexibleInt?
    let quality: String?
    let lang: String?
    let addedAt: Double?

    var displayPosterURL: URL? { ImageURLResolver.resolve(poster) }
}

struct FavoritesResponse: Codable { let favorites: [FavoriteEntry]? }

struct NetStatsPoint: Codable, Hashable {
    let ts: Double?
    let rxMbps: Double?
    let txMbps: Double?
    let cpuPct: Double?
    let memPct: Double?
}

struct NetStatsResponse: Codable {
    let ok: Bool?
    let ts: Double?
    let rxMbps: Double?
    let txMbps: Double?
    let peakRxMbps: Double?
    let peakTxMbps: Double?
    let cpuPct: Double?
    let memPct: Double?
    let reqPerSec: Double?
    let activeRequests: Int?
    let uptimeSec: Double?
    let history: [NetStatsPoint]?
}

enum ImageURLResolver {
    static func resolve(_ raw: String?) -> URL? {
        guard var trimmed = raw?.trimmingCharacters(in: .whitespacesAndNewlines), !trimmed.isEmpty else {
            return nil
        }
        if trimmed.hasPrefix("http://") || trimmed.hasPrefix("https://") {
            return URL(string: trimmed)
        }
        if trimmed.hasPrefix("//") {
            return URL(string: "https:" + trimmed)
        }
        if trimmed.hasPrefix("/") {
            trimmed = String(trimmed.dropFirst())
        }
        if trimmed.hasPrefix("upload/") || trimmed.hasPrefix("uploads/") || trimmed.contains("/") {
            return URL(string: "https://phimimg.com/" + trimmed)
        }
        return URL(string: "https://phimimg.com/upload/vod/" + trimmed)
    }
}

extension Array {
    subscript(safe index: Int) -> Element? {
        indices.contains(index) ? self[index] : nil
    }
}

struct RandomMovieResponse: Codable {
    let ok: Bool?
    let totalMatched: Int?
    let movie: MovieItem?
    let error: String?
}

struct RecommendationsResponse: Codable {
    let items: [MovieItem]?
    let personalized: Bool?
    let success: Bool?
}

struct SeasonalThemeResponse: Codable {
    let ok: Bool?
    let activeSeason: String?
    let autoSeason: String?
    let mode: String?
    let christmasPalette: String?
    let effectiveChristmasPalette: String?
    let annualEdition: Int?
    let customIconUrl: String?
    let iconUrl: String?
    let movies: [MovieItem]?
}

struct UpcomingCounts: Codable, Hashable {
    let upcoming: Int?
    let updating: Int?
    let available: Int?
    let hidden: Int?
}

enum UpcomingStatusTone {
    case upcoming
    case soon
    case updating
    case available
}

struct UpcomingItem: Codable, Identifiable, Hashable {
    let id: String
    let source: String?
    let isCustom: Bool?
    let title: String?
    let originTitle: String?
    let enTitle: String?
    let category: String?
    let releaseDate: String?
    let poster: String?
    let backdrop: String?
    let overview: String?
    let genres: [String]?
    let inVnTheaters: Bool?
    let trailerKey: String?
    let trailerUrl: String?
    let pinned: Bool?
    let daysUntil: FlexibleInt?
    let hypeScore: FlexibleInt?
    let lifecycle: String?
    let availableSlug: String?
    let availableAt: Double?

    static func resolveMediaURL(_ raw: String?) -> URL? {
        guard let raw = raw?.trimmingCharacters(in: .whitespacesAndNewlines), !raw.isEmpty else {
            return nil
        }
        if raw.hasPrefix("http://") || raw.hasPrefix("https://") {
            return URL(string: raw)
        }
        if raw.hasPrefix("//") {
            return URL(string: "https:" + raw)
        }
        if raw.hasPrefix("/") {
            return URL(string: "https://phim.maniakov.bond" + raw)
        }
        return ImageURLResolver.resolve(raw)
    }

    var displayPosterURL: URL? {
        Self.resolveMediaURL(poster) ?? Self.resolveMediaURL(backdrop)
    }

    var displayBackdropURL: URL? {
        Self.resolveMediaURL(backdrop) ?? Self.resolveMediaURL(poster)
    }

    var resolvedTitle: String {
        let t = (title ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        if !t.isEmpty { return t }
        let orig = (originTitle ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        return orig.isEmpty ? "Chưa rõ tên" : orig
    }

    func localizedPrimaryTitle(_ uiLang: String) -> String {
        let en = (enTitle ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        let orig = (originTitle ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        if uiLang == "en" {
            if !en.isEmpty { return en }
            if !orig.isEmpty && !TitleLocalizer.isPureCJK(orig) { return orig }
        }
        return resolvedTitle
    }

    func localizedSecondaryTitle(_ uiLang: String) -> String? {
        let primary = localizedPrimaryTitle(uiLang)
        let candidates = [originTitle, enTitle, title]
            .compactMap { $0?.trimmingCharacters(in: .whitespacesAndNewlines) }
            .filter { !$0.isEmpty && $0.caseInsensitiveCompare(primary) != .orderedSame && !TitleLocalizer.isPureCJK($0) }
        return candidates.first
    }

    var formattedReleaseDate: String {
        let s = (releaseDate ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        let parts = s.split(separator: "-")
        if parts.count == 3, parts[0].count == 4, parts[1].count == 2, parts[2].count == 2 {
            return "\(parts[2])/\(parts[1])/\(parts[0])"
        }
        if parts.count == 2, parts[0].count == 4, parts[1].count == 2, let m = Int(parts[1]) {
            return "Tháng \(m)/\(parts[0])"
        }
        return s.isEmpty ? "Chưa ấn định" : s
    }

    func categoryLabel(uiLang: String) -> String {
        switch (category ?? "movie").lowercased() {
        case "anime": return "Anime"
        case "series": return uiLang == "en" ? "Series" : "Phim bộ"
        default: return uiLang == "en" ? "Theaters" : "Chiếu rạp"
        }
    }

    func statusBadge(uiLang: String) -> (text: String, tone: UpcomingStatusTone) {
        let isEn = uiLang == "en"
        if lifecycle == "available", let slug = availableSlug, !slug.isEmpty {
            return (isEn ? "Available • Watch now" : "Đã có • Xem ngay", .available)
        }
        if lifecycle == "updating" {
            return (isEn ? "In theaters • Updating" : "Đã ra rạp • Đang cập nhật", .updating)
        }
        if let days = daysUntil?.value {
            if days == 0 { return (isEn ? "Out today" : "Ra mắt hôm nay", .soon) }
            if days == 1 { return (isEn ? "Out tomorrow" : "Ra mắt ngày mai", .soon) }
            if days > 1 {
                let text = isEn ? "In \(days) days" : "Còn \(days) ngày"
                return (text, days <= 14 ? .soon : .upcoming)
            }
        }
        return (isEn ? "Coming soon" : "Sắp ra mắt", .upcoming)
    }

    var isPlayableNow: Bool {
        lifecycle == "available" && !(availableSlug ?? "").trimmingCharacters(in: .whitespacesAndNewlines).isEmpty
    }

    var youtubeTrailerURL: URL? {
        if let key = trailerKey?.trimmingCharacters(in: .whitespacesAndNewlines), !key.isEmpty {
            return URL(string: "https://www.youtube.com/watch?v=\(key)")
        }
        if let rawUrl = trailerUrl?.trimmingCharacters(in: .whitespacesAndNewlines),
           !rawUrl.isEmpty,
           let parsed = URL(string: rawUrl),
           (parsed.scheme == "https" || parsed.scheme == "http") {
            return parsed
        }
        let queryTitle = (originTitle?.isEmpty == false ? originTitle! : resolvedTitle) + " official trailer"
        let encoded = queryTitle.addingPercentEncoding(withAllowedCharacters: .urlQueryAllowed) ?? ""
        return URL(string: "https://www.youtube.com/results?search_query=\(encoded)")
    }
}

struct UpcomingFeedResponse: Codable {
    let ok: Bool?
    let today: String?
    let updatedAt: Double?
    let counts: UpcomingCounts?
    let upcoming: [UpcomingItem]?
    let updating: [UpcomingItem]?
    let available: [UpcomingItem]?
}

struct UpcomingDetailResponse: Codable {
    let ok: Bool?
    let item: UpcomingItem?
    let error: String?
}

struct UpcomingReminderRecord: Codable, Identifiable, Hashable {
    let id: String
    let title: String
    let poster: String
    let releaseDate: String
    let category: String
    let addedAt: Double

    func toFallbackUpcomingItem(liveStatus: UpcomingReminderStatus? = nil) -> UpcomingItem {
        UpcomingItem(
            id: id,
            source: nil,
            isCustom: nil,
            title: title,
            originTitle: nil,
            enTitle: nil,
            category: category,
            releaseDate: releaseDate,
            poster: poster,
            backdrop: poster,
            overview: nil,
            genres: nil,
            inVnTheaters: nil,
            trailerKey: nil,
            trailerUrl: nil,
            pinned: nil,
            daysUntil: liveStatus?.daysUntil,
            hypeScore: nil,
            lifecycle: liveStatus?.lifecycle ?? "upcoming",
            availableSlug: liveStatus?.availableSlug,
            availableAt: nil
        )
    }
}

struct UpcomingReminderStatus: Codable, Hashable {
    let lifecycle: String?
    let availableSlug: String?
    let releaseDate: String?
    let daysUntil: FlexibleInt?
    let title: String?
    let poster: String?
}

struct UpcomingCheckRemindersResponse: Codable {
    let ok: Bool?
    let today: String?
    let statuses: [String: UpcomingReminderStatus]?
}
