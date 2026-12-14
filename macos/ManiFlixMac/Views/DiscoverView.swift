import SwiftUI

private enum DiscoverCategoryFilter: String, CaseIterable, Identifiable {
    case all = "Tất cả"
    case series = "Phim bộ"
    case single = "Phim lẻ"
    case anime = "Hoạt hình"
    case tvShows = "TV Shows"
    case action = "Hành động"
    case costume = "Cổ trang"
    case romance = "Tình cảm"
    case horror = "Kinh dị"
    case sciFi = "Viễn tưởng"

    var id: String { rawValue }
    enum Endpoint { case latest, category(String), genre(String) }

    var endpoint: Endpoint {
        switch self {
        case .all: return .latest
        case .series: return .category("phim-bo")
        case .single: return .category("phim-le")
        case .anime: return .category("hoat-hinh")
        case .tvShows: return .category("tv-shows")
        case .action: return .genre("hanh-dong")
        case .costume: return .genre("co-trang")
        case .romance: return .genre("tinh-cam")
        case .horror: return .genre("kinh-di")
        case .sciFi: return .genre("vien-tuong")
        }
    }
}

struct MoviePosterCard: View {
    let movie: MovieItem
    @ObservedObject private var prefs = AppPreferences.shared
    @Environment(\.colorScheme) private var colorScheme

    var body: some View {
        VStack(alignment: .leading, spacing: 6) {
            ZStack(alignment: .bottomLeading) {
                CachedPosterImage(url: movie.displayPosterURL, maxPixelSize: 380)
                    .frame(maxWidth: .infinity)
                    .aspectRatio(2.0 / 3.0, contentMode: .fill)
                    .clipShape(RoundedRectangle(cornerRadius: 13, style: .continuous))
                    .overlay(
                        RoundedRectangle(cornerRadius: 13, style: .continuous)
                            .strokeBorder(
                                LinearGradient(
                                    colors: [Color.white.opacity(0.32), ManiFlixTheme.cardStroke(colorScheme), Color.white.opacity(0.08)],
                                    startPoint: .topLeading,
                                    endPoint: .bottomTrailing
                                ),
                                lineWidth: 0.85
                            )
                    )

                if let badge = movie.quality ?? movie.episode_current, !badge.isEmpty {
                    Text(badge)
                        .font(.system(size: 9.5, weight: .semibold))
                        .foregroundColor(.white)
                        .padding(.horizontal, 6)
                        .padding(.vertical, 2.5)
                        .background(Color.black.opacity(0.72))
                        .clipShape(RoundedRectangle(cornerRadius: 5, style: .continuous))
                        .padding(6)
                }
            }

            Text(movie.localizedPrimaryTitle(prefs.uiLanguage))
                .font(.system(size: 13, weight: .medium))
                .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                .lineLimit(1)

            if let year = movie.year?.value, year > 0 {
                Text("\(String(year)) • \(movie.lang ?? "Vietsub")")
                    .font(.system(size: 11))
                    .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                    .lineLimit(1)
            }
        }
        .contextMenu {
            Button {
                Task { await AppState.shared.toggleFavoriteItem(movie) }
            } label: {
                Label(AppState.shared.isFavorite(slug: movie.slug) ? "Bỏ khỏi Tủ phim" : "Lưu vào Tủ phim", systemImage: "bookmark")
            }
            Button(role: .destructive) {
                AppState.shared.blockMovie(movie)
            } label: {
                Label("Ẩn phim này", systemImage: "eye.slash")
            }
        }
    }
}

struct DiscoverView: View {
    @ObservedObject private var prefs = AppPreferences.shared
    @ObservedObject private var appState = AppState.shared
    @ObservedObject private var seasonalManager = SeasonalThemeManager.shared
    @ObservedObject private var upcomingManager = UpcomingManager.shared
    @Environment(\.colorScheme) private var colorScheme

    @State private var containerWidth: CGFloat = 1000
    @State private var heroMovies: [MovieItem] = []
    @State private var recommendedMovies: [MovieItem] = []
    @State private var seriesMovies: [MovieItem] = []
    @State private var singleMovies: [MovieItem] = []
    @State private var animeMovies: [MovieItem] = []
    @State private var filteredMovies: [MovieItem] = []
    @State private var selectedCategory: DiscoverCategoryFilter = .all
    @State private var heroSelection: Int = 0
    @State private var isLoading = true
    @State private var isLoadingFilter = false
    @State private var latestPage = 1
    @State private var isLoadingMoreLatest = false
    @State private var hasMoreLatest = true
    @State private var filterPage = 1
    @State private var isLoadingMoreFilter = false
    @State private var hasMoreFilter = true
    @State private var startingHeroPlaySlug: String?
    @State private var errorMsg: String?
    @State private var isSeasonalExpanded = false
    @State private var randomSeasonalPicked: MovieItem?
    @State private var upcomingTypeFilter: UpcomingTypeFilter = .all
    @State private var selectedUpcomingItem: UpcomingItem?
    @State private var upcomingPlaySlug: String?

    private var visibleHero: [MovieItem] { heroMovies.filter { !appState.isBlocked(slug: $0.slug) } }
    private var visibleSeasonal: [MovieItem] { seasonalManager.seasonalMovies.filter { !appState.isBlocked(slug: $0.slug) } }
    private var visibleRecommended: [MovieItem] { recommendedMovies.filter { !appState.isBlocked(slug: $0.slug) } }
    private var visibleFiltered: [MovieItem] { filteredMovies.filter { !appState.isBlocked(slug: $0.slug) } }
    private var visibleSeries: [MovieItem] { (seriesMovies.isEmpty ? Array(heroMovies.prefix(12)) : seriesMovies).filter { !appState.isBlocked(slug: $0.slug) } }
    private var visibleSingle: [MovieItem] { (singleMovies.isEmpty ? Array(heroMovies.dropFirst(4).prefix(12)) : singleMovies).filter { !appState.isBlocked(slug: $0.slug) } }
    private var visibleAnime: [MovieItem] { animeMovies.filter { !appState.isBlocked(slug: $0.slug) } }
    private var isCompactPhone: Bool { containerWidth < 700 }

    private var currentAmbientURL: URL? {
        let featured = Array(visibleHero.prefix(5))
        return featured[safe: heroSelection]?.displayPosterURL ?? featured.first?.displayPosterURL
    }

    var body: some View {
        ZStack(alignment: .top) {
            ManiFlixTheme.background(scheme: colorScheme).ignoresSafeArea()
            AmbientArtworkBackground(url: currentAmbientURL, height: 420)

            ScrollView {
                LazyVStack(alignment: .leading, spacing: 24) {
                    if let err = errorMsg, heroMovies.isEmpty {
                        VStack(spacing: 12) {
                            Image(systemName: "wifi.slash").font(.title2).foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            Text(err).font(.subheadline).foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            Button("Thử lại") { Task { await loadAll() } }
                                .buttonStyle(.borderedProminent).tint(prefs.currentAccentColor)
                        }
                        .frame(maxWidth: .infinity).padding(.vertical, 80)
                    } else {
                        categoryChipsBar

                        if selectedCategory == .all {
                            if !visibleHero.isEmpty {
                                let featured = Array(visibleHero.prefix(5))
                                if let activeHero = featured[safe: heroSelection] ?? featured.first {
                                    VStack(spacing: 10) {
                                        heroCard(for: activeHero, totalCount: featured.count)
                                        if featured.count > 1 {
                                            HStack(spacing: 7) {
                                                ForEach(0..<featured.count, id: \.self) { idx in
                                                    Button {
                                                        withAnimation(.easeInOut(duration: 0.22)) { heroSelection = idx }
                                                    } label: {
                                                        Capsule()
                                                            .fill(idx == heroSelection ? prefs.currentAccentColor : ManiFlixTheme.secondaryText(colorScheme).opacity(0.36))
                                                            .frame(width: idx == heroSelection ? 18 : 6, height: 6)
                                                    }
                                                    .buttonStyle(.plain)
                                                }
                                            }
                                        }
                                    }
                                }
                            } else if isLoading {
                                RoundedRectangle(cornerRadius: 16).fill(ManiFlixTheme.cardFill(colorScheme))
                                    .frame(height: isCompactPhone ? 280 : 340).padding(.horizontal, 18)
                            }

                            if !visibleSeasonal.isEmpty, let meta = seasonalManager.activeMeta {
                                seasonalSection(meta: meta, items: visibleSeasonal)
                            }

                            if !upcomingManager.upcoming.isEmpty {
                                upcomingRailSection
                            }

                            if !appState.visibleHistory.isEmpty { continueWatchingRail }

                            if !visibleRecommended.isEmpty {
                                VStack(alignment: .leading, spacing: 10) {
                                    Text("Đề xuất cho bạn")
                                        .font(.system(size: 18, weight: .bold))
                                        .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                                        .padding(.horizontal, 18)

                                    InfiniteLoopMovieRow(
                                        items: visibleRecommended,
                                        cardWidth: isCompactPhone ? 118 : 144,
                                        isCompact: isCompactPhone
                                    )
                                }
                            }

                            horizontalRail(title: "Phim bộ mới", items: visibleSeries)
                            horizontalRail(title: "Phim lẻ tuyển chọn", items: visibleSingle)
                            horizontalRail(title: "Hoạt hình & Anime", items: visibleAnime)
                            gridSection(
                                title: "Mới cập nhật",
                                items: visibleHero,
                                hasMore: hasMoreLatest,
                                isLoadingMore: isLoadingMoreLatest,
                                onLoadMore: { Task { await loadMoreLatest() } }
                            )
                        } else {
                            if isLoadingFilter && visibleFiltered.isEmpty {
                                ProgressView().tint(prefs.currentAccentColor).frame(maxWidth: .infinity).padding(.vertical, 60)
                            } else {
                                gridSection(
                                    title: selectedCategory.rawValue,
                                    items: visibleFiltered,
                                    hasMore: hasMoreFilter,
                                    isLoadingMore: isLoadingMoreFilter,
                                    onLoadMore: { Task { await loadMoreCategoryFeed(for: selectedCategory) } }
                                )
                            }
                        }
                    }
                }
                .padding(.top, 10)
                .padding(.bottom, isCompactPhone ? 94 : 32)
            }

            if let season = seasonalManager.activeSeason, !appState.isPlayerPresented {
                SeasonalParticlesOverlay(season: season, paused: appState.isPlayerPresented)
                    .ignoresSafeArea()
            }
        }
        .readContainerWidth($containerWidth)
        .navigationTitle("Trang chủ")
        .navigationDestination(isPresented: Binding(
            get: { randomSeasonalPicked != nil },
            set: { if !$0 { randomSeasonalPicked = nil } }
        )) {
            if let mv = randomSeasonalPicked {
                MovieDetailView(slug: mv.slug, seedMovie: mv)
            }
        }
        .navigationDestination(isPresented: Binding(
            get: { upcomingPlaySlug != nil },
            set: { if !$0 { upcomingPlaySlug = nil } }
        )) {
            if let targetSlug = upcomingPlaySlug {
                MovieDetailView(slug: targetSlug, seedMovie: nil)
            }
        }
        .sheet(item: $selectedUpcomingItem) { item in
            UpcomingDetailSheet(initialItem: item) { availSlug in
                upcomingPlaySlug = availSlug
            }
        }
        .task {
            if heroMovies.isEmpty { await loadAll() }
            if !seasonalManager.isLoaded { await seasonalManager.refresh() }
            if upcomingManager.upcoming.isEmpty { await upcomingManager.refresh() }
        }
    }

    private var categoryChipsBar: some View {
        ScrollView(.horizontal, showsIndicators: false) {
            HStack(spacing: 8) {
                ForEach(DiscoverCategoryFilter.allCases) { cat in
                    let isSelected = selectedCategory == cat
                    Button {
                        guard selectedCategory != cat else { return }
                        selectedCategory = cat
                        Task {
                            if cat != .all { await loadCategoryFeed(for: cat) }
                        }
                    } label: {
                        Text(cat.rawValue)
                            .font(.caption.weight(.semibold))
                            .foregroundColor(isSelected ? .white : ManiFlixTheme.primaryText(colorScheme))
                            .padding(.horizontal, 13)
                            .padding(.vertical, 7)
                    }
                    .buttonStyle(.plain)
                    .adaptiveGlassCapsule(interactive: true, tint: isSelected ? prefs.currentAccentColor : nil)
                }
            }
            .padding(.horizontal, 18)
        }
    }

    private func heroCard(for movie: MovieItem, totalCount: Int) -> some View {
        let h: CGFloat = isCompactPhone ? 280 : 340
        return ZStack(alignment: .bottomLeading) {
            CachedPosterImage(url: movie.displayThumbURL ?? movie.displayPosterURL, maxPixelSize: 1080)
                .frame(maxWidth: .infinity).frame(height: h)
                .overlay(
                    LinearGradient(
                        stops: [
                            .init(color: .clear, location: 0.15),
                            .init(color: Color.black.opacity(0.65), location: 0.62),
                            .init(color: Color.black.opacity(0.92), location: 1.0)
                        ],
                        startPoint: .top, endPoint: .bottom
                    )
                )
                .clipShape(RoundedRectangle(cornerRadius: 16, style: .continuous))
                .overlay(
                    RoundedRectangle(cornerRadius: 16, style: .continuous)
                        .strokeBorder(
                            LinearGradient(
                                colors: [Color.white.opacity(0.36), prefs.currentAccentColor.opacity(0.28), Color.white.opacity(0.10)],
                                startPoint: .topLeading,
                                endPoint: .bottomTrailing
                            ),
                            lineWidth: 1.0
                        )
                )

            VStack(alignment: .leading, spacing: 7) {
                HStack(spacing: 6) {
                    Text(movie.quality ?? "FHD")
                        .font(.system(size: 10.5, weight: .bold))
                        .foregroundColor(prefs.currentAccentInk)
                        .padding(.horizontal, 10).padding(.vertical, 4)
                        .background(prefs.currentAccentColor.opacity(0.92))
                        .clipShape(Capsule())
                    if let lang = movie.lang, !lang.isEmpty {
                        Text(lang)
                            .font(.system(size: 10.5, weight: .semibold))
                            .foregroundColor(Color(red: 0.43, green: 0.91, blue: 0.72))
                            .padding(.horizontal, 10).padding(.vertical, 4)
                            .background(Color(red: 0.06, green: 0.73, blue: 0.51).opacity(0.22))
                            .clipShape(Capsule())
                    }
                    if let yr = movie.year?.value, yr > 0 {
                        Text(String(yr))
                            .font(.system(size: 10.5, weight: .semibold))
                            .foregroundColor(.white)
                            .padding(.horizontal, 9).padding(.vertical, 4)
                            .adaptiveGlassCapsule(interactive: false)
                    }
                }

                Text(movie.localizedPrimaryTitle(prefs.uiLanguage))
                    .font(.system(size: isCompactPhone ? 20 : 26, weight: .bold))
                    .foregroundColor(.white)
                    .lineLimit(2)

                if let sec = movie.localizedSecondaryTitle(prefs.uiLanguage), !sec.isEmpty {
                    Text(sec).font(.subheadline).foregroundColor(Color.white.opacity(0.78)).lineLimit(1)
                }

                HStack(spacing: 10) {
                    Button {
                        Task { await playHeroDirectly(movie) }
                    } label: {
                        HStack(spacing: 6) {
                            if startingHeroPlaySlug == movie.slug {
                                ProgressView().scaleEffect(0.75).tint(prefs.currentAccentInk)
                            } else {
                                Image(systemName: "play.fill")
                            }
                            Text("Xem ngay")
                        }
                        .font(.subheadline.weight(.semibold))
                        .foregroundColor(prefs.currentAccentInk)
                        .padding(.horizontal, 16).padding(.vertical, 9)
                        .background(prefs.currentAccentColor)
                        .clipShape(Capsule())
                    }
                    .buttonStyle(.plain)
                    .disabled(startingHeroPlaySlug != nil)
                    .overlay(alignment: .top) {
                        if seasonalManager.activeSeason == .christmas {
                            SeasonalSnowCapView(
                                slotSeed: "btn-watch-now",
                                height: 14,
                                baseY: 7.5,
                                moundAmp: 3.2,
                                showIcicles: false,
                                isHeroStyle: false
                            )
                            .padding(.horizontal, 8)
                            .offset(y: -5)
                        }
                    }

                    NavigationLink(destination: MovieDetailView(slug: movie.slug, seedMovie: movie)) {
                        HStack(spacing: 5) {
                            Image(systemName: "info.circle")
                            Text("Chi tiết")
                        }
                        .font(.subheadline.weight(.medium))
                        .foregroundColor(.white)
                        .padding(.horizontal, 14).padding(.vertical, 9)
                    }
                    .buttonStyle(.plain)
                    .adaptiveGlassCapsule(interactive: true)

                    Button {
                        Task { await appState.toggleFavoriteItem(movie) }
                    } label: {
                        HStack(spacing: 5) {
                            Image(systemName: appState.isFavorite(slug: movie.slug) ? "bookmark.fill" : "bookmark")
                            Text(appState.isFavorite(slug: movie.slug) ? "Đã lưu" : "Tủ phim")
                        }
                        .font(.subheadline.weight(.medium))
                        .foregroundColor(.white)
                        .padding(.horizontal, 14).padding(.vertical, 9)
                    }
                    .buttonStyle(.plain)
                    .adaptiveGlassCapsule(interactive: true)
                }
                .padding(.top, 4)
            }
            .padding(.vertical, 20)
            .padding(.horizontal, totalCount > 1 ? 56 : 20)

            if totalCount > 1 {
                HStack {
                    Button {
                        withAnimation(.easeInOut(duration: 0.22)) {
                            heroSelection = (heroSelection - 1 + totalCount) % totalCount
                        }
                    } label: {
                        Image(systemName: "chevron.left")
                            .font(.system(size: 13, weight: .bold))
                            .foregroundColor(.white)
                            .frame(width: 34, height: 34)
                            .background(Color.black.opacity(0.62))
                            .clipShape(Circle())
                            .overlay(Circle().strokeBorder(Color.white.opacity(0.26), lineWidth: 0.9))
                    }
                    .buttonStyle(.plain)
                    .help("Phim trước")

                    Spacer()

                    Button {
                        withAnimation(.easeInOut(duration: 0.22)) {
                            heroSelection = (heroSelection + 1) % totalCount
                        }
                    } label: {
                        Image(systemName: "chevron.right")
                            .font(.system(size: 13, weight: .bold))
                            .foregroundColor(.white)
                            .frame(width: 34, height: 34)
                            .background(Color.black.opacity(0.62))
                            .clipShape(Circle())
                            .overlay(Circle().strokeBorder(Color.white.opacity(0.26), lineWidth: 0.9))
                    }
                    .buttonStyle(.plain)
                    .help("Phim tiếp")
                }
                .padding(.horizontal, 12)
                .frame(maxHeight: .infinity, alignment: .center)
            }
        }
        .overlay(alignment: .top) {
            if seasonalManager.activeSeason == .christmas {
                SeasonalSnowCapView(
                    slotSeed: "hero-banner",
                    height: 30,
                    baseY: 7.5,
                    moundAmp: 4.5,
                    showIcicles: true,
                    isHeroStyle: true
                )
                .padding(.horizontal, 14)
                .clipShape(RoundedRectangle(cornerRadius: 16, style: .continuous))
            }
        }
        .padding(.horizontal, 18)
        .shadow(color: Color.black.opacity(0.35), radius: 18, x: 0, y: 10)
    }

    @ViewBuilder
    private func seasonalSection(meta: SeasonMeta, items: [MovieItem]) -> some View {
        let cols = Array(
            repeating: GridItem(.flexible(), spacing: 12),
            count: ManiFlixTheme.adaptiveGridColumnCount(width: containerWidth)
        )
        VStack(alignment: .leading, spacing: 14) {
            SeasonalGreetingBannerView(
                meta: meta,
                totalCount: items.count,
                isExpanded: $isSeasonalExpanded
            ) {
                if let picked = seasonalManager.pickRandomMovie(excludingBlocked: { appState.isBlocked(slug: $0) }) {
                    randomSeasonalPicked = picked
                }
            }

            if isSeasonalExpanded {
                LazyVGrid(columns: cols, spacing: 16) {
                    ForEach(items) { movie in
                        NavigationLink(destination: MovieDetailView(slug: movie.slug, seedMovie: movie)) {
                            MoviePosterCard(movie: movie)
                        }
                        .buttonStyle(.plain)
                    }
                }
                .padding(.horizontal, 18)
            } else {
                InfiniteLoopMovieRow(
                    items: items,
                    cardWidth: isCompactPhone ? 118 : 144,
                    isCompact: isCompactPhone
                )
            }
        }
    }

    private var upcomingRailSection: some View {
        let filteredUpcoming: [UpcomingItem] = {
            let list = upcomingManager.upcoming
            if upcomingTypeFilter == .all { return list }
            return list.filter { ($0.category ?? "movie").lowercased() == upcomingTypeFilter.rawValue }
        }()
        let totalCount = upcomingManager.counts?.upcoming ?? upcomingManager.upcoming.count

        return VStack(alignment: .leading, spacing: 12) {
            HStack(alignment: .bottom, spacing: 10) {
                VStack(alignment: .leading, spacing: 2) {
                    Text(prefs.tr("LỊCH CHIẾU", "COMING SOON"))
                        .font(.system(size: 10, weight: .heavy))
                        .tracking(0.8)
                        .foregroundColor(prefs.currentAccentColor)
                    HStack(spacing: 8) {
                        RoundedRectangle(cornerRadius: 2)
                            .fill(prefs.currentAccentColor)
                            .frame(width: 4, height: 18)
                        Text(prefs.tr("Phim Sắp Tới", "Upcoming Releases"))
                            .font(.system(size: 18, weight: .bold))
                            .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                    }
                }

                Spacer(minLength: 8)

                Button {
                    appState.selectedTab = .upcoming
                } label: {
                    HStack(spacing: 5) {
                        Text(prefs.tr("Xem tất cả (\(totalCount))", "View all (\(totalCount))"))
                        Image(systemName: "arrow.right")
                    }
                    .font(.caption.weight(.semibold))
                    .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                    .padding(.horizontal, 12)
                    .padding(.vertical, 6.5)
                }
                .buttonStyle(.plain)
                .adaptiveGlassCapsule(interactive: true)
            }
            .padding(.horizontal, 18)

            ScrollView(.horizontal, showsIndicators: false) {
                HStack(spacing: 8) {
                    ForEach(UpcomingTypeFilter.allCases) { tp in
                        let active = upcomingTypeFilter == tp
                        Button {
                            upcomingTypeFilter = tp
                        } label: {
                            Text(tp.label(uiLang: prefs.uiLanguage))
                                .font(.caption.weight(.semibold))
                                .foregroundColor(active ? prefs.currentAccentInk : ManiFlixTheme.primaryText(colorScheme))
                                .padding(.horizontal, 12)
                                .padding(.vertical, 6)
                        }
                        .buttonStyle(.plain)
                        .adaptiveGlassCapsule(interactive: true, tint: active ? prefs.currentAccentColor : nil)
                    }
                }
                .padding(.horizontal, 18)
            }

            if filteredUpcoming.isEmpty {
                Text(prefs.tr("Chưa có phim sắp chiếu thuộc mục này.", "No upcoming titles in this category yet."))
                    .font(.caption)
                    .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                    .padding(20)
                    .frame(maxWidth: .infinity)
                    .adaptiveGlassCard(cornerRadius: 12)
                    .padding(.horizontal, 18)
            } else {
                ScrollView(.horizontal, showsIndicators: false) {
                    HStack(alignment: .top, spacing: 12) {
                        ForEach(filteredUpcoming.prefix(18)) { item in
                            UpcomingPosterCard(item: item) {
                                selectedUpcomingItem = item
                            }
                            .frame(width: isCompactPhone ? 124 : 146)
                        }
                    }
                    .padding(.horizontal, 18)
                }
            }
        }
    }

    private var continueWatchingRail: some View {
        VStack(alignment: .leading, spacing: 10) {
            Text("Tiếp tục xem")
                .font(.system(size: 18, weight: .bold))
                .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                .padding(.horizontal, 18)

            ScrollView(.horizontal, showsIndicators: false) {
                HStack(spacing: 12) {
                    ForEach(appState.visibleHistory.prefix(12)) { entry in
                        NavigationLink(destination: MovieDetailView(slug: entry.slug, seedMovie: nil)) {
                            VStack(alignment: .leading, spacing: 6) {
                                ZStack(alignment: .bottomLeading) {
                                    CachedPosterImage(url: entry.displayPosterURL)
                                        .frame(width: 176, height: 104)
                                        .clipShape(RoundedRectangle(cornerRadius: 10, style: .continuous))
                                    ProgressView(value: entry.progressRatio)
                                        .tint(prefs.currentAccentColor)
                                        .padding(6)
                                }
                                Text(entry.name ?? entry.slug)
                                    .font(.caption.weight(.semibold))
                                    .foregroundColor(ManiFlixTheme.primaryText(colorScheme)).lineLimit(1)
                                Text(entry.episodeName ?? "Tập 1")
                                    .font(.caption2).foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            }
                            .frame(width: 176)
                        }
                        .buttonStyle(.plain)
                    }
                }
                .padding(.horizontal, 18)
            }
        }
    }

    private func horizontalRail(title: String, items: [MovieItem]) -> some View {
        Group {
            if !items.isEmpty {
                VStack(alignment: .leading, spacing: 10) {
                    Text(title)
                        .font(.system(size: 18, weight: .bold))
                        .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                        .padding(.horizontal, 18)

                    ScrollView(.horizontal, showsIndicators: false) {
                        HStack(alignment: .top, spacing: 12) {
                            ForEach(items.prefix(14)) { movie in
                                NavigationLink(destination: MovieDetailView(slug: movie.slug, seedMovie: movie)) {
                                    MoviePosterCard(movie: movie).frame(width: isCompactPhone ? 118 : 144)
                                }
                                .buttonStyle(.plain)
                            }
                        }
                        .padding(.horizontal, 18)
                    }
                }
            }
        }
    }

    private func gridSection(
        title: String,
        items: [MovieItem],
        hasMore: Bool = false,
        isLoadingMore: Bool = false,
        onLoadMore: (() -> Void)? = nil
    ) -> some View {
        let cols = Array(repeating: GridItem(.flexible(), spacing: 12), count: ManiFlixTheme.adaptiveGridColumnCount(width: containerWidth))
        return VStack(alignment: .leading, spacing: 12) {
            Text(title)
                .font(.system(size: 18, weight: .bold))
                .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                .padding(.horizontal, 18)

            LazyVGrid(columns: cols, spacing: 16) {
                ForEach(items) { movie in
                    NavigationLink(destination: MovieDetailView(slug: movie.slug, seedMovie: movie)) {
                        MoviePosterCard(movie: movie)
                    }
                    .buttonStyle(.plain)
                }
            }
            .padding(.horizontal, 18)

            if hasMore, let onLoadMore = onLoadMore {
                HStack {
                    Spacer()
                    Button(action: onLoadMore) {
                        HStack(spacing: 8) {
                            if isLoadingMore {
                                ProgressView().scaleEffect(0.75)
                            } else {
                                Image(systemName: "plus.circle")
                            }
                            Text(isLoadingMore ? "Đang tải..." : "Xem thêm")
                        }
                        .font(.subheadline.weight(.semibold))
                        .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                        .padding(.horizontal, 20).padding(.vertical, 10)
                    }
                    .buttonStyle(.plain)
                    .adaptiveGlassCapsule(interactive: true)
                    .disabled(isLoadingMore)
                    Spacer()
                }
                .padding(.top, 6)
            }
        }
    }

    private func loadAll() async {
        isLoading = true
        defer { isLoading = false }
        errorMsg = nil
        let source = prefs.normalizedBaseURL
        if heroMovies.isEmpty, let cached = await DiscoverCatalogCache.shared.load(source: source), !Task.isCancelled {
            applyCatalog(cached)
        }
        async let seasonalTask: Void = seasonalManager.refresh()
        async let upcomingTask: Void = upcomingManager.refresh()
        async let recsTask = ManiFlixAPI.shared.fetchRecommendations()
        do {
            let catalog: DiscoverCatalogCache.Catalog
            if let boot = try? await ManiFlixAPI.shared.fetchBootstrapDiscover(),
               !boot.resolvedLatest.isEmpty {
                catalog = .init(latest: boot.resolvedLatest, series: boot.resolvedSeries,
                                single: boot.resolvedSingle, anime: boot.resolvedAnime)
            } else {
                guard !Task.isCancelled else { return }
                async let latestTask = ManiFlixAPI.shared.fetchMovies(page: 1)
                async let seriesTask = ManiFlixAPI.shared.fetchCategory(type: "phim-bo", page: 1)
                async let singleTask = ManiFlixAPI.shared.fetchCategory(type: "phim-le", page: 1)
                async let animeTask = ManiFlixAPI.shared.fetchCategory(type: "hoat-hinh", page: 1)
                let latest = try await latestTask
                let series = try? await seriesTask
                let single = try? await singleTask
                let anime = try? await animeTask
                catalog = .init(latest: latest.items ?? [], series: series?.items ?? [],
                                single: single?.items ?? [], anime: anime?.items ?? [])
            }
            guard !Task.isCancelled else { return }
            if heroMovies.isEmpty || !catalog.latest.isEmpty {
                applyCatalog(catalog)
                await DiscoverCatalogCache.shared.save(catalog, source: source)
            }
        } catch {
            if !Task.isCancelled { errorMsg = error.localizedDescription }
        }
        if let recRes = try? await recsTask, !Task.isCancelled {
            var seen = Set<String>()
            recommendedMovies = (recRes.items ?? []).filter { item in
                !item.slug.isEmpty && seen.insert(item.slug).inserted
            }
        }
        _ = await seasonalTask
        _ = await upcomingTask
    }

    private func applyCatalog(_ catalog: DiscoverCatalogCache.Catalog) {
        latestPage = 1
        heroMovies = catalog.latest
        seriesMovies = catalog.series
        singleMovies = catalog.single
        animeMovies = catalog.anime
        hasMoreLatest = !catalog.latest.isEmpty
    }

    private func loadMoreLatest() async {
        guard !isLoading, !isLoadingMoreLatest, hasMoreLatest else { return }
        isLoadingMoreLatest = true
        let nextPage = latestPage + 1
        if let res = try? await ManiFlixAPI.shared.fetchMovies(page: nextPage) {
            let incoming = res.items ?? []
            let existing = Set(heroMovies.map(\.slug))
            let fresh = incoming.filter { !existing.contains($0.slug) }
            if fresh.isEmpty {
                hasMoreLatest = false
            } else {
                heroMovies.append(contentsOf: fresh)
                latestPage = nextPage
            }
        } else {
            hasMoreLatest = false
        }
        isLoadingMoreLatest = false
    }

    private func fetchFeedItems(for cat: DiscoverCategoryFilter, page: Int) async throws -> [MovieItem] {
        switch cat.endpoint {
        case .latest:
            return (try await ManiFlixAPI.shared.fetchMovies(page: page)).items ?? []
        case .category(let t):
            return (try await ManiFlixAPI.shared.fetchCategory(type: t, page: page)).items ?? []
        case .genre(let s):
            return (try await ManiFlixAPI.shared.fetchGenre(slug: s, page: page)).items ?? []
        }
    }

    private func loadCategoryFeed(for cat: DiscoverCategoryFilter) async {
        isLoadingFilter = true
        filterPage = 1
        hasMoreFilter = true
        do {
            let items = try await fetchFeedItems(for: cat, page: 1)
            filteredMovies = items
            hasMoreFilter = !items.isEmpty
        } catch {
            hasMoreFilter = false
        }
        isLoadingFilter = false
    }

    private func loadMoreCategoryFeed(for cat: DiscoverCategoryFilter) async {
        guard !isLoadingMoreFilter && hasMoreFilter else { return }
        isLoadingMoreFilter = true
        let nextPage = filterPage + 1
        if let incoming = try? await fetchFeedItems(for: cat, page: nextPage) {
            let existing = Set(filteredMovies.map(\.slug))
            let fresh = incoming.filter { !existing.contains($0.slug) }
            if fresh.isEmpty {
                hasMoreFilter = false
            } else {
                filteredMovies.append(contentsOf: fresh)
                filterPage = nextPage
            }
        } else {
            hasMoreFilter = false
        }
        isLoadingMoreFilter = false
    }

    private func playHeroDirectly(_ movie: MovieItem) async {
        guard startingHeroPlaySlug == nil else { return }
        startingHeroPlaySlug = movie.slug
        defer { startingHeroPlaySlug = nil }
        do {
            let res = try await ManiFlixAPI.shared.fetchMovieDetail(slug: movie.slug)
            if let detail = res.movie, let servers = res.episodes, !servers.isEmpty {
                let epCount = servers[0].server_data.count
                let savedEp = appState.visibleHistory.first(where: { $0.slug == detail.slug })?.episodeIndex ?? 0
                let targetIdx = (savedEp >= 0 && savedEp < epCount) ? savedEp : 0
                if epCount > 0 {
                    appState.startPlayback(movie: detail, servers: servers, serverIndex: 0, episodeIndex: targetIdx)
                    return
                }
            }
            appState.showBanner("Phim này chưa có tập để phát trực tiếp")
        } catch {
            appState.showBanner("Không thể tải luồng phát cho \"\(movie.name)\"")
        }
    }
}
