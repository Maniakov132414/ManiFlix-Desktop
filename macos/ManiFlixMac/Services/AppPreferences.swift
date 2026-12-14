import Foundation
import SwiftUI
import Combine

enum ThemeMode: String, CaseIterable, Identifiable {
    case system
    case light
    case dark
    case oled
    case custom

    var id: String { rawValue }

    var title: String {
        switch self {
        case .system: return "Tự động"
        case .light: return "Sáng"
        case .dark: return "Tối"
        case .oled: return "Đen OLED"
        case .custom: return "Tuỳ chỉnh"
        }
    }

    var colorSchemeOverride: ColorScheme? {
        switch self {
        case .system: return nil
        case .light: return .light
        case .dark, .oled, .custom: return .dark
        }
    }
}

struct ThemePreset: Identifiable, Hashable {
    let id: String
    let name: String
    let darkAccentHex: String
    let darkAccent2Hex: String
    let darkBgHex: String
    let darkSurfaceHex: String
    let lightAccentHex: String
    let lightAccent2Hex: String
    let lightBgHex: String
    let lightSurfaceHex: String

    func palette(isLight: Bool) -> (accent: String, accent2: String, bg: String, surface: String) {
        isLight
            ? (lightAccentHex, lightAccent2Hex, lightBgHex, lightSurfaceHex)
            : (darkAccentHex, darkAccent2Hex, darkBgHex, darkSurfaceHex)
    }

    static let presets: [ThemePreset] = [
        ThemePreset(
            id: "noir_obsidian", name: "Editorial Noir",
            darkAccentHex: "#e5482e", darkAccent2Hex: "#f25a40", darkBgHex: "#0a0a0c", darkSurfaceHex: "#121216",
            lightAccentHex: "#d9381e", lightAccent2Hex: "#b91c1c", lightBgHex: "#f5f2eb", lightSurfaceHex: "#ffffff"
        ),
        ThemePreset(
            id: "noir_crimson", name: "Noir Crimson",
            darkAccentHex: "#f43f5e", darkAccent2Hex: "#fb7185", darkBgHex: "#0b080b", darkSurfaceHex: "#151015",
            lightAccentHex: "#e11d48", lightAccent2Hex: "#be123c", lightBgHex: "#fdf2f4", lightSurfaceHex: "#ffffff"
        ),
        ThemePreset(
            id: "noir_oled", name: "Cinema OLED",
            darkAccentHex: "#f97316", darkAccent2Hex: "#fb923c", darkBgHex: "#000000", darkSurfaceHex: "#0a0a0c",
            lightAccentHex: "#ea580c", lightAccent2Hex: "#c2410c", lightBgHex: "#fafaf9", lightSurfaceHex: "#ffffff"
        ),
        ThemePreset(
            id: "noir_matcha", name: "Matcha Noir",
            darkAccentHex: "#34d399", darkAccent2Hex: "#10b981", darkBgHex: "#090e0b", darkSurfaceHex: "#111a14",
            lightAccentHex: "#059669", lightAccent2Hex: "#047857", lightBgHex: "#f0f7f2", lightSurfaceHex: "#ffffff"
        ),
        ThemePreset(
            id: "noir_indigo", name: "Midnight Noir",
            darkAccentHex: "#6366f1", darkAccent2Hex: "#818cf8", darkBgHex: "#090b12", darkSurfaceHex: "#111522",
            lightAccentHex: "#4f46e5", lightAccent2Hex: "#4338ca", lightBgHex: "#f3f5fc", lightSurfaceHex: "#ffffff"
        ),
        ThemePreset(
            id: "noir_backrooms", name: "Backrooms (Level 0)",
            darkAccentHex: "#d4b84a", darkAccent2Hex: "#a1862a", darkBgHex: "#15130b", darkSurfaceHex: "#1f1c11",
            lightAccentHex: "#9e7614", lightAccent2Hex: "#7a5a0d", lightBgHex: "#e6dcad", lightSurfaceHex: "#efe7c2"
        )
    ]

    static func mapLegacyId(_ rawId: String?) -> (presetId: String, forcedLight: Bool?) {
        guard let id = rawId?.trimmingCharacters(in: .whitespacesAndNewlines), !id.isEmpty else {
            return ("noir_obsidian", nil)
        }
        switch id {
        case "crimson_violet": return ("noir_obsidian", nil)
        case "apple-dark", "system": return ("noir_obsidian", false)
        case "netflix_oled", "oled": return ("noir_oled", false)
        case "midnight_indigo": return ("noir_indigo", false)
        case "emerald_aurora": return ("noir_matcha", false)
        case "cyber_rose": return ("noir_crimson", false)
        case "pure_light", "pure-light": return ("noir_obsidian", true)
        default: return (id, nil)
        }
    }
}

enum SpatialAudioMode: String, CaseIterable, Identifiable {
    case automatic
    case fixed
    case headTracked
    case off

    var id: String { rawValue }

    var title: String {
        switch self {
        case .automatic: return "Tự động"
        case .fixed: return "Không gian cố định"
        case .headTracked: return "Theo chuyển động đầu"
        case .off: return "Tắt (Stereo)"
        }
    }

    var badge: String {
        switch self {
        case .automatic: return "Spatial"
        case .fixed: return "Fixed"
        case .headTracked: return "Head Tracked"
        case .off: return "Stereo"
        }
    }
}

enum AudioPitchAlgorithmMode: String, CaseIterable, Identifiable {
    case spectral
    case timeDomain

    var id: String { rawValue }

    var title: String {
        switch self {
        case .spectral: return "Giữ chi tiết âm (Spectral)"
        case .timeDomain: return "Nhẹ CPU (Time Domain)"
        }
    }
}

enum IntroSkipBehavior: String, CaseIterable, Identifiable {
    case button
    case auto
    case off

    var id: String { rawValue }

    var title: String {
        switch self {
        case .button: return "Hiện nút bỏ qua"
        case .auto: return "Tự động bỏ qua"
        case .off: return "Tắt"
        }
    }
}

@MainActor
final class AppPreferences: ObservableObject {
    static let shared = AppPreferences()
    private let defaults = UserDefaults.standard
    private var isSyncingTheme = false
    let baseURL = "https://phim.maniakov.bond"

    static let subtitleColorPresets: [String] = [
        "#ffffff", "#f8fafc", "#fef08a", "#ffe066", "#fbbf24", "#fb923c",
        "#f87171", "#fda4af", "#f472b6", "#e879f9", "#c084fc", "#a78bfa",
        "#7dd3fc", "#60a5fa", "#34d399", "#a3e635", "#cbd5e1", "#94a3b8"
    ]

    static func normalizedHexColor(_ raw: String?, fallback: String = "#ffffff") -> String {
        guard let raw = raw else { return fallback }
        let trimmed = raw.trimmingCharacters(in: .whitespacesAndNewlines)
        let body = trimmed.hasPrefix("#") ? String(trimmed.dropFirst()) : trimmed
        guard body.count == 6, body.allSatisfy({ $0.isHexDigit }) else {
            return fallback
        }
        return "#\(body.lowercased())"
    }

    @Published var glassStyle: GlassUIStyle {
        didSet { defaults.set(glassStyle.rawValue, forKey: "pref.glassStyle") }
    }
    @Published var themeMode: ThemeMode {
        didSet {
            defaults.set(themeMode.rawValue, forKey: "pref.themeMode")
            guard !isSyncingTheme else { return }
            isSyncingTheme = true
            defer { isSyncingTheme = false }
            if themeMode == .light || themeMode == .dark {
                let isLight = (themeMode == .light)
                let preset = ThemePreset.presets.first(where: { $0.id == activeThemePresetId }) ?? ThemePreset.presets[0]
                activeThemePresetId = preset.id
                let pal = preset.palette(isLight: isLight)
                customAccentHex = pal.accent
                customAccent2Hex = pal.accent2
                customBgHex = pal.bg
                customSurfaceHex = pal.surface
            }
        }
    }
    @Published var customAccentHex: String {
        didSet {
            defaults.set(customAccentHex, forKey: "pref.customAccentHex")
            guard !isSyncingTheme else { return }
            if let matched = AccentPreset.allCases.first(where: { $0.hexString.caseInsensitiveCompare(customAccentHex) == .orderedSame }) {
                isSyncingTheme = true
                accentPreset = matched
                isSyncingTheme = false
            }
        }
    }
    @Published var customAccent2Hex: String {
        didSet { defaults.set(customAccent2Hex, forKey: "pref.customAccent2Hex") }
    }
    @Published var customBgHex: String {
        didSet { defaults.set(customBgHex, forKey: "pref.customBgHex") }
    }
    @Published var customSurfaceHex: String {
        didSet { defaults.set(customSurfaceHex, forKey: "pref.customSurfaceHex") }
    }
    @Published var activeThemePresetId: String {
        didSet { defaults.set(activeThemePresetId, forKey: "pref.activeThemePresetId") }
    }
    @Published var ambientArtworkEnabled: Bool {
        didSet { defaults.set(ambientArtworkEnabled, forKey: "pref.ambientArtwork") }
    }
    @Published var accentPreset: AccentPreset {
        didSet {
            defaults.set(accentPreset.rawValue, forKey: "pref.accentPreset")
            guard !isSyncingTheme else { return }
            isSyncingTheme = true
            customAccentHex = accentPreset.hexString
            isSyncingTheme = false
        }
    }
    @Published var gridColumnsPhone: Int {
        didSet { defaults.set(gridColumnsPhone, forKey: "pref.gridColumnsPhone") }
    }
    @Published var spatialAudioMode: SpatialAudioMode {
        didSet { defaults.set(spatialAudioMode.rawValue, forKey: "pref.spatialAudioMode") }
    }
    @Published var pitchAlgorithm: AudioPitchAlgorithmMode {
        didSet { defaults.set(pitchAlgorithm.rawValue, forKey: "pref.pitchAlgorithm") }
    }
    @Published var comfortGain: Double {
        didSet { defaults.set(comfortGain, forKey: "pref.comfortGain") }
    }
    @Published var autoCutAds: Bool {
        didSet { defaults.set(autoCutAds, forKey: "pref.autoCutAds") }
    }
    @Published var introSkipBehavior: IntroSkipBehavior {
        didSet { defaults.set(introSkipBehavior.rawValue, forKey: "pref.introSkipBehavior") }
    }
    @Published var autoNextEpisode: Bool {
        didSet { defaults.set(autoNextEpisode, forKey: "pref.autoNextEpisode") }
    }
    @Published var forwardBufferSeconds: Double {
        didSet { defaults.set(forwardBufferSeconds, forKey: "pref.forwardBufferSeconds") }
    }
    @Published var uiLanguage: String {
        didSet { defaults.set(uiLanguage, forKey: "pref.uiLanguage") }
    }
    @Published var defaultSubtitleLang: String {
        didSet { defaults.set(defaultSubtitleLang, forKey: "pref.defaultSubtitleLang") }
    }
    @Published var hasCompletedLanguageSetup: Bool {
        didSet { defaults.set(hasCompletedLanguageSetup, forKey: "pref.hasCompletedLanguageSetup") }
    }
    @Published var subtitleColorHex: String {
        didSet {
            let norm = Self.normalizedHexColor(subtitleColorHex, fallback: "#ffffff")
            if subtitleColorHex != norm {
                subtitleColorHex = norm
                return
            }
            defaults.set(norm, forKey: "pref.subtitleColorHex")
        }
    }
    @Published var subtitleFontName: String {
        didSet { defaults.set(subtitleFontName, forKey: "pref.subtitleFontName") }
    }

    func tr(_ vi: String, _ en: String) -> String {
        uiLanguage == "en" ? en : vi
    }

    private init() {
        let ud = UserDefaults.standard
        let rawMode = ThemeMode(rawValue: ud.string(forKey: "pref.themeMode") ?? "") ?? .dark
        let rawPresetId = ud.string(forKey: "pref.activeThemePresetId") ?? "noir_obsidian"
        let mapped = ThemePreset.mapLegacyId(rawPresetId)

        var resolvedPresetId = mapped.presetId
        var resolvedMode: ThemeMode = (rawMode == .system) ? .dark : rawMode
        if let forcedLight = mapped.forcedLight {
            resolvedMode = forcedLight ? .light : .dark
        }

        let defaultPreset = ThemePreset.presets[0]
        let isLightInit = (resolvedMode == .light) || (resolvedMode == .custom && Color(hex: ud.string(forKey: "pref.customBgHex") ?? "#0a0a0c").luminance > 0.55)
        var resolvedAccentHex = ud.string(forKey: "pref.customAccentHex") ?? defaultPreset.darkAccentHex
        var resolvedAccent2Hex = ud.string(forKey: "pref.customAccent2Hex") ?? defaultPreset.darkAccent2Hex
        var resolvedBgHex = ud.string(forKey: "pref.customBgHex") ?? defaultPreset.darkBgHex
        var resolvedSurfaceHex = ud.string(forKey: "pref.customSurfaceHex") ?? defaultPreset.darkSurfaceHex

        if resolvedPresetId != "custom" {
            let preset = ThemePreset.presets.first(where: { $0.id == resolvedPresetId }) ?? defaultPreset
            resolvedPresetId = preset.id
            let pal = preset.palette(isLight: isLightInit)
            resolvedAccentHex = pal.accent
            resolvedAccent2Hex = pal.accent2
            resolvedBgHex = pal.bg
            resolvedSurfaceHex = pal.surface
            if resolvedMode != .light && resolvedMode != .dark {
                resolvedMode = isLightInit ? .light : .dark
            }
        }

        let savedAccentPreset = AccentPreset.allCases.first(where: { $0.hexString.caseInsensitiveCompare(resolvedAccentHex) == .orderedSame }) ?? .crimson

        self.glassStyle = GlassUIStyle(rawValue: ud.string(forKey: "pref.glassStyle") ?? "") ?? .adaptive
        self.themeMode = resolvedMode
        self.customAccentHex = resolvedAccentHex
        self.customAccent2Hex = resolvedAccent2Hex
        self.customBgHex = resolvedBgHex
        self.customSurfaceHex = resolvedSurfaceHex
        self.activeThemePresetId = resolvedPresetId
        self.ambientArtworkEnabled = ud.object(forKey: "pref.ambientArtwork") as? Bool ?? true
        self.accentPreset = savedAccentPreset
        let cols = ud.integer(forKey: "pref.gridColumnsPhone")
        self.gridColumnsPhone = (cols == 2 || cols == 3) ? cols : 3
        self.spatialAudioMode = SpatialAudioMode(rawValue: ud.string(forKey: "pref.spatialAudioMode") ?? "") ?? .automatic
        self.pitchAlgorithm = AudioPitchAlgorithmMode(rawValue: ud.string(forKey: "pref.pitchAlgorithm") ?? "") ?? .spectral
        let gain = ud.double(forKey: "pref.comfortGain")
        self.comfortGain = gain > 0.1 ? gain : 1.0
        self.autoCutAds = ud.object(forKey: "pref.autoCutAds") as? Bool ?? true
        self.introSkipBehavior = IntroSkipBehavior(rawValue: ud.string(forKey: "pref.introSkipBehavior") ?? "") ?? .button
        self.autoNextEpisode = ud.object(forKey: "pref.autoNextEpisode") as? Bool ?? true
        let buf = ud.double(forKey: "pref.forwardBufferSeconds")
        self.forwardBufferSeconds = buf >= 5 ? buf : 45
        let savedUiLang = ud.string(forKey: "pref.uiLanguage") ?? "vi"
        self.uiLanguage = savedUiLang == "en" ? "en" : "vi"
        let savedSub = ud.string(forKey: "pref.defaultSubtitleLang") ?? "vi"
        self.defaultSubtitleLang = (savedSub == "en" || savedSub == "off") ? savedSub : "vi"
        self.hasCompletedLanguageSetup = ud.bool(forKey: "pref.hasCompletedLanguageSetup")
        self.subtitleColorHex = Self.normalizedHexColor(ud.string(forKey: "pref.subtitleColorHex"), fallback: "#ffffff")
        self.subtitleFontName = ud.string(forKey: "pref.subtitleFontName") ?? ""
    }

    var normalizedBaseURL: String { baseURL }

    func resolvedPalette(for scheme: ColorScheme? = nil) -> (presetId: String, presetName: String, accentHex: String, accent2Hex: String, bgHex: String, surfaceHex: String, isLight: Bool) {
        let isLight: Bool = {
            switch themeMode {
            case .light: return true
            case .dark, .oled: return false
            case .system: return (scheme ?? .dark) == .light
            case .custom: return Color(hex: customBgHex).luminance > 0.55
            }
        }()

        if activeThemePresetId != "custom" {
            let mapped = ThemePreset.mapLegacyId(activeThemePresetId)
            let preset = ThemePreset.presets.first(where: { $0.id == mapped.presetId }) ?? ThemePreset.presets[0]
            let pal = preset.palette(isLight: isLight)
            return (preset.id, preset.name, pal.accent, pal.accent2, pal.bg, pal.surface, isLight)
        }

        let a2 = customAccent2Hex.isEmpty ? customAccentHex : customAccent2Hex
        return ("custom", "Tuỳ chỉnh", customAccentHex, a2, customBgHex, customSurfaceHex, Color(hex: customBgHex).luminance > 0.55)
    }

    var currentAccentColor: Color {
        if let meta = SeasonalThemeManager.shared.activeMeta {
            return Color(hex: meta.accentHex)
        }
        return Color(hex: resolvedPalette().accentHex)
    }
    var currentAccent2Color: Color {
        if let meta = SeasonalThemeManager.shared.activeMeta {
            return Color(hex: meta.accent2Hex)
        }
        return Color(hex: resolvedPalette().accent2Hex)
    }
    var currentAccentInk: Color {
        let hex = SeasonalThemeManager.shared.activeMeta?.accentHex ?? resolvedPalette().accentHex
        return Color(hex: hex).luminance > 0.55 ? Color(hex: "#0a0a0c") : .white
    }

    var resolvedColorScheme: ColorScheme? {
        switch themeMode {
        case .system: return nil
        case .light: return .light
        case .dark, .oled: return .dark
        case .custom: return Color(hex: customBgHex).luminance > 0.55 ? .light : .dark
        }
    }

    var effectiveAccentHexForSync: String { resolvedPalette().accentHex }
    var effectiveAccent2HexForSync: String { resolvedPalette().accent2Hex }
    var effectiveBgHexForSync: String { resolvedPalette().bgHex }
    var effectiveSurfaceHexForSync: String { resolvedPalette().surfaceHex }

    func setThemePolarity(isLight: Bool) {
        isSyncingTheme = true
        defer { isSyncingTheme = false }
        let preset = ThemePreset.presets.first(where: { $0.id == activeThemePresetId }) ?? ThemePreset.presets[0]
        activeThemePresetId = preset.id
        themeMode = isLight ? .light : .dark
        let pal = preset.palette(isLight: isLight)
        customAccentHex = pal.accent
        customAccent2Hex = pal.accent2
        customBgHex = pal.bg
        customSurfaceHex = pal.surface
    }

    func applyPreset(_ preset: ThemePreset) {
        isSyncingTheme = true
        defer { isSyncingTheme = false }
        let isLight = resolvedPalette().isLight
        let pal = preset.palette(isLight: isLight)
        themeMode = isLight ? .light : .dark
        customAccentHex = pal.accent
        customAccent2Hex = pal.accent2
        customBgHex = pal.bg
        customSurfaceHex = pal.surface
        activeThemePresetId = preset.id
        if let matched = AccentPreset.allCases.first(where: { $0.hexString.caseInsensitiveCompare(pal.accent) == .orderedSame }) {
            accentPreset = matched
        }
    }

    func applyServerTheme(_ config: UserThemeConfig) {
        isSyncingTheme = true
        defer { isSyncingTheme = false }
        let mapped = ThemePreset.mapLegacyId(config.presetId)
        let isLegacy = (config.presetId != nil && mapped.presetId != config.presetId)
        let inferredLight: Bool = {
            if let forced = mapped.forcedLight { return forced }
            if let bg = config.bg, !bg.isEmpty { return Color(hex: bg).luminance > 0.55 }
            return false
        }()

        if let preset = ThemePreset.presets.first(where: { $0.id == mapped.presetId }) {
            let pal = preset.palette(isLight: inferredLight)
            activeThemePresetId = preset.id
            themeMode = inferredLight ? .light : .dark
            customAccentHex = (!isLegacy && config.accent?.isEmpty == false) ? config.accent! : pal.accent
            customAccent2Hex = (!isLegacy && config.accent2?.isEmpty == false) ? config.accent2! : pal.accent2
            customBgHex = (!isLegacy && config.bg?.isEmpty == false) ? config.bg! : pal.bg
            customSurfaceHex = (!isLegacy && config.surface?.isEmpty == false) ? config.surface! : pal.surface
        } else {
            activeThemePresetId = "custom"
            themeMode = .custom
            if let accent = config.accent, !accent.isEmpty { customAccentHex = accent }
            if let accent2 = config.accent2, !accent2.isEmpty {
                customAccent2Hex = accent2
            } else if let accent = config.accent, !accent.isEmpty {
                customAccent2Hex = accent
            }
            if let bg = config.bg, !bg.isEmpty { customBgHex = bg }
            if let surface = config.surface, !surface.isEmpty { customSurfaceHex = surface }
        }
        if let matched = AccentPreset.allCases.first(where: { $0.hexString.caseInsensitiveCompare(customAccentHex) == .orderedSame }) {
            accentPreset = matched
        }
    }

    func resetToDefaults() {
        isSyncingTheme = true
        let def = ThemePreset.presets[0]
        glassStyle = .adaptive
        themeMode = .dark
        activeThemePresetId = def.id
        customAccentHex = def.darkAccentHex
        customAccent2Hex = def.darkAccent2Hex
        customBgHex = def.darkBgHex
        customSurfaceHex = def.darkSurfaceHex
        ambientArtworkEnabled = true
        accentPreset = .crimson
        isSyncingTheme = false
        gridColumnsPhone = 3
        spatialAudioMode = .automatic
        pitchAlgorithm = .spectral
        comfortGain = 1.0
        autoCutAds = true
        introSkipBehavior = .button
        autoNextEpisode = true
        forwardBufferSeconds = 45
        subtitleColorHex = "#ffffff"
        subtitleFontName = ""
        SeasonalThemeManager.shared.seasonalThemeEnabled = true
    }
}
