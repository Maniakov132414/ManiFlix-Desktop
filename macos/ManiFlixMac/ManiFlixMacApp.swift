import SwiftUI
import AppKit

enum MacTab: String, CaseIterable, Identifiable {
    case discover = "Trang chủ"
    case search = "Tìm kiếm"
    case music = "Nhạc"
    case library = "Tủ phim"
    case upcoming = "Sắp chiếu"
    case secret = "Bí mật"
    case admin = "Admin"
    case settings = "Cài đặt"

    var id: String { rawValue }
    var icon: String {
        switch self {
        case .discover: return "play.square.stack"
        case .search: return "magnifyingglass"
        case .music: return "music.note.list"
        case .library: return "bookmark"
        case .upcoming: return "calendar"
        case .secret: return "lock"
        case .admin: return "shield.lefthalf.filled"
        case .settings: return "gearshape"
        }
    }
}

@main
struct ManiFlixMacApp: App {
    @StateObject private var appState = AppState.shared
    @StateObject private var prefs = AppPreferences.shared
    @StateObject private var updateManager = UpdateManager.shared
    @StateObject private var seasonalManager = SeasonalThemeManager.shared
    @StateObject private var upcomingManager = UpcomingManager.shared

    init() {
        CustomFontManager.shared.registerSavedFonts()
    }

    var body: some Scene {
        WindowGroup {
            MacRootShell()
                .preferredColorScheme(prefs.resolvedColorScheme)
                .tint(prefs.currentAccentColor)
                .task {
                    upcomingManager.startPeriodicChecks()
                    async let sessionTask: Void = appState.bootstrapSession()
                    async let updateTask: Void = updateManager.checkForUpdates(manual: false)
                    async let annTask: Void = appState.checkActiveAnnouncement()
                    async let iconTask: Void = appState.refreshSeasonalAppIcon()
                    async let seasonalTask: Void = seasonalManager.refresh()
                    async let upcomingTask: Void = upcomingManager.refresh()
                    _ = await (sessionTask, updateTask, annTask, iconTask, seasonalTask, upcomingTask)
                }
                .sheet(isPresented: $appState.showAuthSheet) { AuthSheetView() }
                .sheet(isPresented: $updateManager.showUpdateSheet) { UpdatePromptView() }
                .sheet(isPresented: Binding(
                    get: { !prefs.hasCompletedLanguageSetup },
                    set: { if !$0 { prefs.hasCompletedLanguageSetup = true } }
                )) {
                    MacLanguageSetupSheet()
                }
                .sheet(isPresented: $appState.isPlayerPresented, onDismiss: { appState.stopPlayback() }) {
                    if let engine = appState.activeEngine {
                        MacPlayerView(engine: engine)
                            .frame(minWidth: 820, minHeight: 500)
                    }
                }
        }
        .defaultSize(width: 1200, height: 780)
        .windowStyle(.titleBar)
    }
}

struct MacRootShell: View {
    @State private var musicSearchRequest = 0

    private func selectTab(_ next: MacTab) {
        if next == .search && appState.selectedTab == .music {
            musicSearchRequest += 1
        } else {
            appState.selectedTab = next
        }
    }

    @ObservedObject private var appState = AppState.shared
    @ObservedObject private var prefs = AppPreferences.shared
    @Environment(\.colorScheme) private var colorScheme
    @State private var windowWidth: CGFloat = 1200
    @State private var showRandomSheet = false
    @State private var randomSelectedMovie: MovieItem?

    private var isCompactPhone: Bool { appState.isPhoneMode || windowWidth < 700 }

    var body: some View {
        ZStack(alignment: .bottom) {
            Group {
                if isCompactPhone {
                    NavigationStack {
                        tabContent(for: appState.selectedTab)
                            .navigationDestination(isPresented: Binding(
                                get: { randomSelectedMovie != nil },
                                set: { if !$0 { randomSelectedMovie = nil } }
                            )) {
                                if let mv = randomSelectedMovie {
                                    MovieDetailView(slug: mv.slug, seedMovie: mv)
                                }
                            }
                    }
                } else {
                    NavigationSplitView {
                        List(MacTab.allCases.filter { ($0 != .secret || appState.secretMode) && ($0 != .admin || appState.isAdmin) }, selection: Binding<MacTab>(get: { appState.selectedTab }, set: { selectTab($0) })) { tab in
                            Label(tab.rawValue, systemImage: tab.icon)
                                .tag(tab)
                        }
                        .listStyle(.sidebar)
                        .navigationSplitViewColumnWidth(min: 190, ideal: 230, max: 300)
                        .navigationTitle("ManiFlix")
                        .safeAreaInset(edge: .bottom) {
                            VStack(alignment: .leading, spacing: 6) {
                                Button {
                                    appState.showAuthSheet = true
                                } label: {
                                    HStack(spacing: 8) {
                                        Image(systemName: appState.isLoggedIn ? "person.crop.circle.fill" : "person.crop.circle")
                                            .foregroundColor(prefs.currentAccentColor)
                                        VStack(alignment: .leading, spacing: 1) {
                                            Text(appState.currentUser?.displayName ?? appState.currentUser?.username ?? "Đăng nhập")
                                                .font(.caption.weight(.semibold))
                                            Text(appState.isLoggedIn ? "@\(appState.currentUser?.username ?? "")" : "Đồng bộ tủ phim")
                                                .font(.caption2).foregroundColor(.secondary)
                                        }
                                        Spacer()
                                    }
                                    .padding(10)
                                }
                                .buttonStyle(.plain)
                                .adaptiveGlassCard(cornerRadius: 12, interactive: true)
                            }
                            .padding(10)
                        }
                    } detail: {
                        NavigationStack {
                            tabContent(for: appState.selectedTab)
                                .navigationDestination(isPresented: Binding(
                                    get: { randomSelectedMovie != nil },
                                    set: { if !$0 { randomSelectedMovie = nil } }
                                )) {
                                    if let mv = randomSelectedMovie {
                                        MovieDetailView(slug: mv.slug, seedMovie: mv)
                                    }
                                }
                        }
                    }
                }
            }

            if isCompactPhone {
                phoneFloatingCapsuleBar
                    .padding(.horizontal, 14)
                    .padding(.bottom, 12)
            }

            if let banner = appState.globalBannerMessage {
                VStack {
                    Text(banner)
                        .font(.caption.weight(.semibold))
                        .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                        .padding(.horizontal, 14).padding(.vertical, 8)
                        .adaptiveGlassCapsule(interactive: false)
                        .padding(.top, 10)
                    Spacer()
                }
                .allowsHitTesting(false)
            }

            if let ann = appState.activeAnnouncement {
                VStack {
                    HStack {
                        Spacer()
                        announcementToastView(ann)
                    }
                    Spacer()
                }
                .padding(.top, 12)
                .padding(.trailing, 16)
            }
        }
        .readContainerWidth($windowWidth)
        .onChange(of: appState.isAdmin) { _, isAdm in
            if !isAdm && appState.selectedTab == .admin {
                appState.selectedTab = .discover
            }
        }
        .toolbar {
            ToolbarItemGroup(placement: .automatic) {
                Button {
                    showRandomSheet = true
                } label: {
                    Label("Ngẫu nhiên", systemImage: "die.face.5")
                }
                .help("Chọn phim ngẫu nhiên kèm bộ lọc")

                Button {
                    appState.showAuthSheet = true
                } label: {
                    Image(systemName: appState.isLoggedIn ? "person.crop.circle.fill" : "person.crop.circle")
                }
            }
        }
        .sheet(isPresented: $showRandomSheet) {
            RandomMovieSheetView { movie in
                showRandomSheet = false
                randomSelectedMovie = movie
            }
        }
    }

    @ViewBuilder
    private func tabContent(for tab: MacTab) -> some View {
        switch tab {
        case .discover: DiscoverView()
        case .search: CatalogSearchView()
        case .music: MusicSurface(searchRequest: musicSearchRequest).onAppear { if let engine = appState.activeEngine, engine.isPlaying { engine.togglePlayPause() } }
        case .library: LibraryView()
        case .upcoming: UpcomingScheduleView()
        case .secret: SecretCatalogView()
        case .admin: AdminPanelView()
        case .settings: SettingsView()
        }
    }

    @ViewBuilder
    private func announcementToastView(_ ann: AnnouncementItem) -> some View {
        let levelColor: Color = {
            switch (ann.level ?? "info").lowercased() {
            case "warn": return .orange
            case "important": return Color(hex: "#e5482e")
            case "maintenance": return .purple
            default: return Color(hex: "#3b82f6")
            }
        }()

        HStack(alignment: .top, spacing: 10) {
            Text("!")
                .font(.caption.weight(.black))
                .foregroundColor(.white)
                .frame(width: 24, height: 24)
                .background(levelColor)
                .clipShape(Circle())

            VStack(alignment: .leading, spacing: 3) {
                Text((ann.title?.isEmpty == false ? ann.title! : "THÔNG BÁO"))
                    .font(.caption.weight(.bold))
                    .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                Text(ann.message)
                    .font(.caption)
                    .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                    .fixedSize(horizontal: false, vertical: true)
                if let rawLink = ann.linkUrl?.trimmingCharacters(in: .whitespacesAndNewlines),
                   !rawLink.isEmpty,
                   let url = URL(string: rawLink),
                   (url.scheme == "https" || url.scheme == "http") {
                    Button {
                        NSWorkspace.shared.open(url)
                    } label: {
                        Label("Xem chi tiết", systemImage: "arrow.up.right.square")
                            .font(.caption2.weight(.semibold))
                            .foregroundColor(prefs.currentAccentColor)
                            .padding(.horizontal, 8)
                            .padding(.vertical, 4)
                            .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(ManiFlixTheme.cardFill(colorScheme)))
                    }
                    .buttonStyle(.plain)
                    .padding(.top, 3)
                }
            }

            Button {
                appState.dismissActiveAnnouncement()
            } label: {
                Image(systemName: "xmark")
                    .font(.system(size: 10, weight: .bold))
                    .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                    .frame(width: 24, height: 24)
                    .background(ManiFlixTheme.cardFill(colorScheme))
                    .clipShape(Circle())
            }
            .buttonStyle(.plain)
            .help("Đóng thông báo")
        }
        .padding(12)
        .frame(maxWidth: 350, alignment: .leading)
        .background(
            RoundedRectangle(cornerRadius: 16, style: .continuous)
                .fill(ManiFlixTheme.surface(scheme: colorScheme).opacity(0.95))
                .background(RoundedRectangle(cornerRadius: 16, style: .continuous).fill(.ultraThinMaterial))
        )
        .overlay(
            RoundedRectangle(cornerRadius: 16, style: .continuous)
                .strokeBorder(levelColor.opacity(0.85), lineWidth: 1.1)
        )
        .shadow(color: Color.black.opacity(0.38), radius: 16, x: 0, y: 8)
    }

    private var phoneCapsuleTabs: [MacTab] {
        var list: [MacTab] = [.discover, .music, .upcoming, .library]
        if appState.secretMode { list.append(.secret) }
        if appState.isAdmin { list.append(.admin) }
        list.append(.settings)
        return list
    }

    private var phoneFloatingCapsuleBar: some View {
        HStack(spacing: 8) {
            HStack(spacing: 4) {
                ForEach(phoneCapsuleTabs) { tab in
                    let active = appState.selectedTab == tab
                    Button { appState.selectedTab = tab } label: {
                        VStack(spacing: 2) {
                            Image(systemName: tab.icon).font(.system(size: 14, weight: .semibold))
                            Text(tab.rawValue).font(.system(size: 9.5, weight: .semibold))
                        }
                        .foregroundColor(active ? prefs.currentAccentColor : ManiFlixTheme.primaryText(colorScheme))
                        .frame(maxWidth: .infinity).padding(.vertical, 7)
                        .background(active ? prefs.currentAccentColor.opacity(0.16) : Color.clear)
                        .clipShape(Capsule())
                    }
                    .buttonStyle(.plain)
                }
            }
            .padding(5)
            .adaptiveGlassCapsule(interactive: true)

            Button { selectTab(.search) } label: {
                Image(systemName: "magnifyingglass")
                    .font(.system(size: 15, weight: .semibold))
                    .foregroundColor(appState.selectedTab == .search ? prefs.currentAccentInk : ManiFlixTheme.primaryText(colorScheme))
                    .frame(width: 44, height: 44)
            }
            .buttonStyle(.plain)
            .adaptiveGlassCapsule(interactive: true, tint: appState.selectedTab == .search ? prefs.currentAccentColor : nil)
        }
    }
}

struct MacLanguageSetupSheet: View {
    @ObservedObject private var prefs = AppPreferences.shared
    @Environment(\.dismiss) private var dismiss

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            Text("Chọn ngôn ngữ / Choose Language")
                .font(.title3.weight(.bold))
            Text("Lựa chọn sẽ tự động thiết lập ngôn ngữ giao diện và phụ đề mặc định.")
                .font(.caption)
                .foregroundColor(.secondary)

            Button {
                prefs.uiLanguage = "vi"
                prefs.defaultSubtitleLang = "vi"
                prefs.hasCompletedLanguageSetup = true
                dismiss()
            } label: {
                HStack {
                    VStack(alignment: .leading, spacing: 2) {
                        Text("Tiếng Việt").font(.headline)
                        Text("Giao diện Tiếng Việt • Phụ đề mặc định: Tiếng Việt").font(.caption).foregroundColor(.secondary)
                    }
                    Spacer()
                    Image(systemName: "checkmark.circle.fill").foregroundColor(prefs.currentAccentColor)
                }
                .padding(12)
                .background(Color.primary.opacity(0.06))
                .cornerRadius(12)
            }
            .buttonStyle(.plain)

            Button {
                prefs.uiLanguage = "en"
                prefs.defaultSubtitleLang = "en"
                prefs.hasCompletedLanguageSetup = true
                dismiss()
            } label: {
                HStack {
                    VStack(alignment: .leading, spacing: 2) {
                        Text("English").font(.headline)
                        Text("English Interface • Default Subtitle: English").font(.caption).foregroundColor(.secondary)
                    }
                    Spacer()
                    Image(systemName: "globe").foregroundColor(prefs.currentAccentColor)
                }
                .padding(12)
                .background(Color.primary.opacity(0.06))
                .cornerRadius(12)
            }
            .buttonStyle(.plain)
        }
        .padding(24)
        .frame(width: 420)
    }
}
