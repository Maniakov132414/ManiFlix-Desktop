import Foundation
import SwiftUI
import Combine

enum SeasonalKey: String, CaseIterable {
    case newyear
    case christmas
    case tet
    case valentine
    case hungkings
    case reunification
    case nationalday
    case midautumn
    case halloween
}

struct SeasonMeta {
    let key: SeasonalKey
    let label: String
    let badge: String
    let title: String
    let desc: String
    let randomLabel: String
    let accentHex: String
    let accent2Hex: String
    let goldHex: String
}

@MainActor
final class SeasonalThemeManager: ObservableObject {
    static let shared = SeasonalThemeManager()

    private let enabledDefaultsKey = "pref.seasonalThemeEnabled"

    @Published var seasonalThemeEnabled: Bool {
        didSet {
            UserDefaults.standard.set(seasonalThemeEnabled, forKey: enabledDefaultsKey)
            AppPreferences.shared.objectWillChange.send()
        }
    }

    @Published private(set) var rawActiveSeason: SeasonalKey?
    @Published private(set) var christmasPalette: String = "pine"
    @Published private(set) var annualEdition: Int = 0
    @Published private(set) var seasonalMovies: [MovieItem] = []
    @Published private(set) var isLoaded = false

    private var lastRandomSlug: String = ""

    private init() {
        let ud = UserDefaults.standard
        if ud.object(forKey: enabledDefaultsKey) != nil {
            self.seasonalThemeEnabled = ud.bool(forKey: enabledDefaultsKey)
        } else {
            self.seasonalThemeEnabled = true
        }
    }

    var activeSeason: SeasonalKey? {
        seasonalThemeEnabled ? rawActiveSeason : nil
    }

    var activeMeta: SeasonMeta? {
        guard let season = activeSeason else { return nil }
        return Self.meta(for: season, christmasPalette: christmasPalette, annualEdition: annualEdition)
    }

    func refresh() async {
        do {
            let res = try await ManiFlixAPI.shared.fetchSeasonalTheme(limit: 36)
            guard res.ok != false else { return }
            if let raw = res.activeSeason, let key = SeasonalKey(rawValue: raw) {
                self.rawActiveSeason = key
            } else {
                self.rawActiveSeason = nil
            }
            let xmasPal = (res.effectiveChristmasPalette ?? res.christmasPalette ?? "pine")
                .trimmingCharacters(in: .whitespacesAndNewlines)
                .lowercased()
            self.christmasPalette = ["pine", "crimson", "frost"].contains(xmasPal) ? xmasPal : "pine"
            if let ed = res.annualEdition, (0...2).contains(ed) {
                self.annualEdition = ed
            } else {
                self.annualEdition = 0
            }

            var seen = Set<String>()
            var unique: [MovieItem] = []
            for item in (res.movies ?? []) {
                guard !item.slug.isEmpty, seen.insert(item.slug).inserted else { continue }
                unique.append(item)
                if unique.count >= 36 { break }
            }
            self.seasonalMovies = unique
            self.isLoaded = true
            AppPreferences.shared.objectWillChange.send()
        } catch {
            // Keep existing state on transient network failure
        }
    }

    func pickRandomMovie(excludingBlocked blockedFn: (String) -> Bool) -> MovieItem? {
        let visible = seasonalMovies.filter { !blockedFn($0.slug) }
        guard !visible.isEmpty else { return nil }
        let pool = visible.count > 1 ? visible.filter { $0.slug != lastRandomSlug } : visible
        guard let picked = pool.randomElement() else { return nil }
        lastRandomSlug = picked.slug
        return picked
    }

    static func meta(for key: SeasonalKey, christmasPalette: String, annualEdition: Int) -> SeasonMeta {
        let ed = (0...2).contains(annualEdition) ? annualEdition : 0
        switch key {
        case .newyear:
            let pal = [
                ("#eab308", "#38bdf8", "#fde047"),
                ("#6366f1", "#fbbf24", "#fde68a"),
                ("#10b981", "#facc15", "#fef08a")
            ][ed]
            return SeasonMeta(
                key: .newyear,
                label: "Tết Dương Lịch",
                badge: "CHÚC MỪNG NĂM MỚI · HAPPY NEW YEAR",
                title: "Tuyển Tập Phim Chào Năm Mới",
                desc: "Khởi đầu năm mới rực rỡ cùng những bộ phim đặc sắc nhất trên ManiFlix.",
                randomLabel: "Random Phim Năm Mới",
                accentHex: pal.0, accent2Hex: pal.1, goldHex: pal.2
            )
        case .christmas:
            let pal: (String, String, String) = {
                switch christmasPalette {
                case "crimson": return ("#e11d48", "#fb7185", "#fcd34d")
                case "frost":   return ("#38bdf8", "#7dd3fc", "#e2e8f0")
                default:        return ("#dc2626", "#ef4444", "#fbbf24")
                }
            }()
            return SeasonMeta(
                key: .christmas,
                label: "Giáng Sinh",
                badge: "GIÁNG SINH AN LÀNH",
                title: "Tuyển Tập Phim Mùa Giáng Sinh",
                desc: "Chúc bạn một mùa Giáng Sinh ấm áp bên những thước phim yêu thích.",
                randomLabel: "Random Phim Noel",
                accentHex: pal.0, accent2Hex: pal.1, goldHex: pal.2
            )
        case .tet:
            let pal = [
                ("#ef4444", "#f59e0b", "#fde047"),
                ("#fb7185", "#10b981", "#f9a8d4"),
                ("#eab308", "#dc2626", "#fef08a")
            ][ed]
            return SeasonMeta(
                key: .tet,
                label: "Tết Nguyên Đán",
                badge: "CHÚC MỪNG NĂM MỚI · AN KHANG THỊNH VƯỢNG",
                title: "Tuyển Tập Phim Xuân Sum Vầy",
                desc: "Vạn sự như ý, khai xuân rộn ràng cùng những bộ phim chiếu rạp đặc sắc.",
                randomLabel: "Random Phim Tết",
                accentHex: pal.0, accent2Hex: pal.1, goldHex: pal.2
            )
        case .valentine:
            let pal = [
                ("#f43f5e", "#fb7185", "#fda4af"),
                ("#f472b6", "#fda4af", "#fbcfe8"),
                ("#be123c", "#fb7185", "#fecdd3")
            ][ed]
            return SeasonMeta(
                key: .valentine,
                label: "Valentine",
                badge: "VALENTINE NGỌT NGÀO · HAPPY VALENTINE'S DAY",
                title: "Tuyển Tập Phim Lãng Mạn 14/02",
                desc: "Gửi trọn yêu thương cùng những câu chuyện tình cảm đáng nhớ nhất.",
                randomLabel: "Random Phim Tình Cảm",
                accentHex: pal.0, accent2Hex: pal.1, goldHex: pal.2
            )
        case .hungkings:
            let pal = [
                ("#d97706", "#b45309", "#fde68a"),
                ("#f59e0b", "#dc2626", "#fef08a"),
                ("#ca8a04", "#059669", "#fde047")
            ][ed]
            return SeasonMeta(
                key: .hungkings,
                label: "Giỗ Tổ Hùng Vương",
                badge: "GIỖ TỔ HÙNG VƯƠNG · UỐNG NƯỚC NHỚ NGUỒN",
                title: "Tuyển Tập Phim Lịch Sử & Văn Hóa Việt",
                desc: "Hướng về cội nguồn dân tộc cùng những thước phim lịch sử, cổ trang đặc sắc.",
                randomLabel: "Random Phim Lịch Sử",
                accentHex: pal.0, accent2Hex: pal.1, goldHex: pal.2
            )
        case .reunification:
            let pal = [
                ("#dc2626", "#facc15", "#fde047"),
                ("#b91c1c", "#fbbf24", "#fef08a"),
                ("#ef4444", "#fde047", "#fef9c3")
            ][ed]
            return SeasonMeta(
                key: .reunification,
                label: "Đại lễ 30/04 – 01/05",
                badge: "CHÀO MỪNG ĐẠI LỄ 30/04 – 01/05 · TỰ HÀO VIỆT NAM",
                title: "Tuyển Tập Phim Lịch Sử & Điện Ảnh Việt",
                desc: "Kỷ niệm ngày Giải phóng miền Nam, Thống nhất đất nước và Quốc tế Lao động.",
                randomLabel: "Random Phim Việt Nam",
                accentHex: pal.0, accent2Hex: pal.1, goldHex: pal.2
            )
        case .nationalday:
            let pal = [
                ("#e11d48", "#fbbf24", "#fef08a"),
                ("#dc2626", "#facc15", "#fde047"),
                ("#b91c1c", "#f59e0b", "#fde68a")
            ][ed]
            return SeasonMeta(
                key: .nationalday,
                label: "Quốc Khánh 02/09",
                badge: "CHÀO MỪNG QUỐC KHÁNH 02/09 · ĐỘC LẬP – TỰ DO – HẠNH PHÚC",
                title: "Tuyển Tập Phim Mừng Lễ Quốc Khánh",
                desc: "Hòa chung không khí Quốc Khánh 02/09 cùng kho phim chọn lọc trên ManiFlix.",
                randomLabel: "Random Phim Quốc Khánh",
                accentHex: pal.0, accent2Hex: pal.1, goldHex: pal.2
            )
        case .midautumn:
            let pal = [
                ("#f59e0b", "#fbbf24", "#fef08a"),
                ("#ea580c", "#facc15", "#fde047"),
                ("#8b5cf6", "#fde047", "#fef08a")
            ][ed]
            return SeasonMeta(
                key: .midautumn,
                label: "Tết Trung Thu",
                badge: "TRUNG THU ĐOÀN VIÊN · VUI TẾT TRÔNG TRĂNG",
                title: "Tuyển Tập Phim Đêm Trăng Rằm",
                desc: "Chúc bạn và gia đình một mùa Trung Thu sum họp, trọn vẹn niềm vui.",
                randomLabel: "Random Phim Trung Thu",
                accentHex: pal.0, accent2Hex: pal.1, goldHex: pal.2
            )
        case .halloween:
            let pal = [
                ("#f97316", "#a855f7", "#fb923c"),
                ("#10b981", "#f97316", "#6ee7b7"),
                ("#dc2626", "#fb923c", "#fca5a5")
            ][ed]
            return SeasonMeta(
                key: .halloween,
                label: "Halloween",
                badge: "HAPPY HALLOWEEN · ĐÊM HỘI HÓA TRANG",
                title: "Tuyển Tập Phim Kinh Dị & Bí Ẩn",
                desc: "Sẵn sàng cho những giây phút hồi hộp và rùng rợn trong đêm Halloween.",
                randomLabel: "Random Phim Halloween",
                accentHex: pal.0, accent2Hex: pal.1, goldHex: pal.2
            )
        }
    }
}
