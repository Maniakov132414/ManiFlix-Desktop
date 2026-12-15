import SwiftUI
import AppKit

enum UpcomingSubTab: String, CaseIterable, Identifiable {
    case upcoming
    case updating
    case available
    case reminders

    var id: String { rawValue }

    func label(uiLang: String) -> String {
        let isEn = uiLang == "en"
        switch self {
        case .upcoming: return isEn ? "Coming Soon" : "Sắp chiếu"
        case .updating: return isEn ? "Pending Source" : "Chờ cập nhật"
        case .available: return isEn ? "Now Streaming" : "Vừa có bản xem"
        case .reminders: return isEn ? "Reminders" : "Đã đặt nhắc"
        }
    }
}

enum UpcomingTypeFilter: String, CaseIterable, Identifiable {
    case all
    case movie
    case anime
    case series

    var id: String { rawValue }

    func label(uiLang: String) -> String {
        let isEn = uiLang == "en"
        switch self {
        case .all: return isEn ? "All" : "Tất cả"
        case .movie: return isEn ? "Theaters" : "Chiếu rạp"
        case .anime: return "Anime"
        case .series: return isEn ? "Series" : "Phim bộ"
        }
    }
}

enum UpcomingSortMode: String, CaseIterable, Identifiable {
    case hype
    case date

    var id: String { rawValue }

    func label(uiLang: String) -> String {
        let isEn = uiLang == "en"
        switch self {
        case .hype: return isEn ? "Popular" : "Đáng chú ý"
        case .date: return isEn ? "Soonest" : "Ra mắt sớm nhất"
        }
    }
}

struct UpcomingPosterCard: View {
    let item: UpcomingItem
    let onTapCard: () -> Void

    @ObservedObject private var prefs = AppPreferences.shared
    @ObservedObject private var upcomingManager = UpcomingManager.shared
    @Environment(\.colorScheme) private var colorScheme

    private func badgeColor(for tone: UpcomingStatusTone) -> Color {
        switch tone {
        case .available: return Color(red: 0.06, green: 0.73, blue: 0.51)
        case .updating: return Color(red: 0.85, green: 0.47, blue: 0.02)
        case .soon: return prefs.currentAccentColor
        case .upcoming: return Color(red: 0.09, green: 0.13, blue: 0.22).opacity(0.88)
        }
    }

    var body: some View {
        let badge = item.statusBadge(uiLang: prefs.uiLanguage)
        let reminded = upcomingManager.isReminded(id: item.id)

        VStack(alignment: .leading, spacing: 6) {
            ZStack(alignment: .topLeading) {
                CachedPosterImage(url: item.displayPosterURL, maxPixelSize: 380)
                    .frame(maxWidth: .infinity)
                    .aspectRatio(2.0 / 3.0, contentMode: .fill)
                    .overlay(
                        LinearGradient(
                            stops: [
                                .init(color: Color.black.opacity(0.45), location: 0.0),
                                .init(color: .clear, location: 0.36),
                                .init(color: Color.black.opacity(0.18), location: 0.65),
                                .init(color: Color.black.opacity(0.90), location: 1.0)
                            ],
                            startPoint: .top,
                            endPoint: .bottom
                        )
                    )
                    .clipShape(RoundedRectangle(cornerRadius: 13, style: .continuous))
                    .overlay(
                        RoundedRectangle(cornerRadius: 13, style: .continuous)
                            .strokeBorder(
                                LinearGradient(
                                    colors: [Color.white.opacity(0.30), ManiFlixTheme.cardStroke(colorScheme), Color.white.opacity(0.08)],
                                    startPoint: .topLeading,
                                    endPoint: .bottomTrailing
                                ),
                                lineWidth: 0.85
                            )
                    )

                VStack(alignment: .leading, spacing: 4) {
                    Text(badge.text)
                        .font(.system(size: 10, weight: .bold))
                        .foregroundColor(.white)
                        .lineLimit(1)
                        .padding(.horizontal, 7)
                        .padding(.vertical, 3)
                        .background(badgeColor(for: badge.tone))
                        .clipShape(RoundedRectangle(cornerRadius: 6, style: .continuous))

                    Text(item.categoryLabel(uiLang: prefs.uiLanguage))
                        .font(.system(size: 9.5, weight: .semibold))
                        .foregroundColor(Color(white: 0.86))
                        .padding(.horizontal, 6)
                        .padding(.vertical, 2)
                        .background(Color.black.opacity(0.65))
                        .clipShape(RoundedRectangle(cornerRadius: 5, style: .continuous))
                }
                .padding(.top, 7)
                .padding(.leading, 7)
                .padding(.trailing, 42)

                VStack {
                    HStack {
                        Spacer()
                        Button {
                            Task { await upcomingManager.toggleReminder(for: item) }
                        } label: {
                            Image(systemName: reminded ? "bell.fill" : "bell")
                                .font(.system(size: 12, weight: .semibold))
                                .foregroundColor(reminded ? prefs.currentAccentInk : .white)
                                .frame(width: 28, height: 28)
                                .background(reminded ? prefs.currentAccentColor : Color.black.opacity(0.72))
                                .clipShape(Circle())
                                .overlay(
                                    Circle().strokeBorder(Color.white.opacity(reminded ? 0.0 : 0.22), lineWidth: 0.8)
                                )
                        }
                        .buttonStyle(.plain)
                        .help(reminded ? prefs.tr("Đã đặt nhắc — bấm để hủy", "Reminded — click to cancel") : prefs.tr("Nhắc tôi khi có phim", "Notify me when available"))
                    }
                    Spacer()
                    HStack(spacing: 4) {
                        Image(systemName: "calendar")
                            .font(.system(size: 10, weight: .semibold))
                        Text(item.formattedReleaseDate)
                            .font(.system(size: 10.5, weight: .bold))
                            .lineLimit(1)
                        Spacer()
                    }
                    .foregroundColor(Color(red: 0.99, green: 0.90, blue: 0.54))
                }
                .padding(7)
            }

            Text(item.localizedPrimaryTitle(prefs.uiLanguage))
                .font(.system(size: 13, weight: .semibold))
                .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                .lineLimit(1)

            Text(item.localizedSecondaryTitle(prefs.uiLanguage) ?? item.formattedReleaseDate)
                .font(.system(size: 11))
                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                .lineLimit(1)
        }
        .contentShape(Rectangle())
        .onTapGesture(perform: onTapCard)
    }
}

struct UpcomingDetailSheet: View {
    let initialItem: UpcomingItem
    let onOpenMovieSlug: (String) -> Void

    @ObservedObject private var prefs = AppPreferences.shared
    @ObservedObject private var upcomingManager = UpcomingManager.shared
    @Environment(\.colorScheme) private var colorScheme
    @Environment(\.dismiss) private var dismiss

    @State private var item: UpcomingItem
    @State private var loadingTrailer = true
    @State private var trailerURL: URL?

    init(initialItem: UpcomingItem, onOpenMovieSlug: @escaping (String) -> Void) {
        self.initialItem = initialItem
        self.onOpenMovieSlug = onOpenMovieSlug
        _item = State(initialValue: initialItem)
    }

    var body: some View {
        let badge = item.statusBadge(uiLang: prefs.uiLanguage)
        let reminded = upcomingManager.isReminded(id: item.id)

        VStack(spacing: 0) {
            ScrollView {
                VStack(alignment: .leading, spacing: 16) {
                    ZStack(alignment: .bottomLeading) {
                        CachedPosterImage(url: item.displayBackdropURL, maxPixelSize: 960)
                            .frame(maxWidth: .infinity)
                            .frame(height: 220)
                            .overlay(
                                LinearGradient(
                                    stops: [
                                        .init(color: Color.black.opacity(0.25), location: 0.0),
                                        .init(color: ManiFlixTheme.surface(scheme: colorScheme).opacity(0.95), location: 0.96),
                                        .init(color: ManiFlixTheme.surface(scheme: colorScheme), location: 1.0)
                                    ],
                                    startPoint: .top,
                                    endPoint: .bottom
                                )
                            )
                            .clipped()

                        HStack(alignment: .bottom, spacing: 16) {
                            CachedPosterImage(url: item.displayPosterURL, maxPixelSize: 420)
                                .frame(width: 112, height: 168)
                                .clipShape(RoundedRectangle(cornerRadius: 12, style: .continuous))
                                .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Color.white.opacity(0.22), lineWidth: 0.9))
                                .shadow(color: Color.black.opacity(0.45), radius: 14, x: 0, y: 8)

                            VStack(alignment: .leading, spacing: 6) {
                                WrappingFlowLayout(horizontalSpacing: 6, verticalSpacing: 6) {
                                    Text(badge.text)
                                        .font(.caption2.weight(.bold))
                                        .foregroundColor(.white)
                                        .padding(.horizontal, 8)
                                        .padding(.vertical, 4)
                                        .background(badge.tone == .available ? Color(red: 0.06, green: 0.73, blue: 0.51) : (badge.tone == .updating ? Color.orange : prefs.currentAccentColor))
                                        .clipShape(Capsule())

                                    Text(item.categoryLabel(uiLang: prefs.uiLanguage))
                                        .font(.caption2.weight(.semibold))
                                        .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                                        .padding(.horizontal, 8)
                                        .padding(.vertical, 4)
                                        .adaptiveGlassCapsule(interactive: false)

                                    Label(item.formattedReleaseDate, systemImage: "calendar")
                                        .font(.caption2.weight(.semibold))
                                        .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                                        .padding(.horizontal, 8)
                                        .padding(.vertical, 4)
                                        .adaptiveGlassCapsule(interactive: false)
                                }

                                Text(item.localizedPrimaryTitle(prefs.uiLanguage))
                                    .font(.title3.weight(.bold))
                                    .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                                    .fixedSize(horizontal: false, vertical: true)

                                if let sec = item.localizedSecondaryTitle(prefs.uiLanguage), !sec.isEmpty {
                                    Text(sec)
                                        .font(.subheadline)
                                        .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                                }

                                if let genres = item.genres, !genres.isEmpty {
                                    Text(genres.joined(separator: " · "))
                                        .font(.caption)
                                        .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                                }
                            }
                        }
                        .padding(18)

                        VStack {
                            HStack {
                                Spacer()
                                Button {
                                    dismiss()
                                } label: {
                                    Image(systemName: "xmark")
                                        .font(.system(size: 11, weight: .bold))
                                        .foregroundColor(.white)
                                        .frame(width: 28, height: 28)
                                        .background(Color.black.opacity(0.68))
                                        .clipShape(Circle())
                                }
                                .buttonStyle(.plain)
                                .keyboardShortcut(.cancelAction)
                            }
                            Spacer()
                        }
                        .padding(14)
                    }

                    VStack(alignment: .leading, spacing: 14) {
                        if item.isPlayableNow {
                            Text(prefs.tr("Phim đã có mặt trên ManiFlix — bạn có thể mở xem ngay.", "Now available on ManiFlix — jump right in."))
                                .font(.caption.weight(.semibold))
                                .foregroundColor(Color(red: 0.43, green: 0.91, blue: 0.72))
                                .padding(10)
                                .frame(maxWidth: .infinity, alignment: .leading)
                                .background(RoundedRectangle(cornerRadius: 10).fill(Color(red: 0.06, green: 0.73, blue: 0.51).opacity(0.14)))
                                .overlay(RoundedRectangle(cornerRadius: 10).strokeBorder(Color(red: 0.06, green: 0.73, blue: 0.51).opacity(0.38), lineWidth: 0.8))
                        } else if item.lifecycle == "updating" {
                            Text(prefs.tr("Phim đã qua ngày công chiếu (\(item.formattedReleaseDate)). Nguồn xem đang được cập nhật và bạn sẽ nhận thông báo ngay khi sẵn sàng.", "This release passed its premiere date (\(item.formattedReleaseDate)). We'll notify you as soon as a stream is ready."))
                                .font(.caption)
                                .foregroundColor(Color(red: 0.99, green: 0.86, blue: 0.48))
                                .padding(10)
                                .frame(maxWidth: .infinity, alignment: .leading)
                                .background(RoundedRectangle(cornerRadius: 10).fill(Color.orange.opacity(0.14)))
                                .overlay(RoundedRectangle(cornerRadius: 10).strokeBorder(Color.orange.opacity(0.38), lineWidth: 0.8))
                        }

                        Text((item.overview ?? "").isEmpty ? prefs.tr("Nội dung chi tiết đang được cập nhật.", "Synopsis is being updated.") : (item.overview ?? ""))
                            .font(.subheadline)
                            .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            .lineSpacing(3)

                        HStack(spacing: 10) {
                            if item.isPlayableNow, let availSlug = item.availableSlug {
                                Button {
                                    dismiss()
                                    onOpenMovieSlug(availSlug)
                                } label: {
                                    Label(prefs.tr("Xem phim ngay", "Watch now"), systemImage: "play.fill")
                                        .font(.subheadline.weight(.semibold))
                                        .foregroundColor(prefs.currentAccentInk)
                                        .padding(.horizontal, 16)
                                        .padding(.vertical, 9)
                                        .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(prefs.currentAccentColor))
                                }
                                .buttonStyle(.plain)
                            } else {
                                Button {
                                    Task { await upcomingManager.toggleReminder(for: item) }
                                } label: {
                                    Label(
                                        reminded ? prefs.tr("Đang nhắc lịch (Bấm để hủy)", "Reminded (Tap to cancel)") : prefs.tr("Nhắc tôi", "Remind me"),
                                        systemImage: reminded ? "bell.fill" : "bell"
                                    )
                                    .font(.subheadline.weight(.semibold))
                                    .foregroundColor(reminded ? prefs.currentAccentInk : ManiFlixTheme.primaryText(colorScheme))
                                    .padding(.horizontal, 16)
                                    .padding(.vertical, 9)
                                    .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(reminded ? prefs.currentAccentColor : ManiFlixTheme.cardFill(colorScheme)))
                                    .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(reminded ? Color.clear : ManiFlixTheme.cardStroke(colorScheme), lineWidth: 0.8))
                                }
                                .buttonStyle(.plain)
                            }

                            if loadingTrailer {
                                ProgressView().controlSize(.small)
                            } else if let ytUrl = trailerURL ?? item.youtubeSearchURL {
                                Button {
                                    NSWorkspace.shared.open(ytUrl)
                                } label: {
                                    Label(trailerURL == nil ? prefs.tr("Tìm trailer trên YouTube", "Search YouTube for a trailer") : prefs.tr("Mở trailer trên YouTube", "Watch trailer on YouTube"), systemImage: "play.rectangle.fill")
                                        .font(.subheadline.weight(.semibold))
                                        .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                                        .padding(.horizontal, 14)
                                        .padding(.vertical, 9)
                                }
                                .buttonStyle(.plain)
                                .adaptiveGlassCard(cornerRadius: 10, interactive: true)
                            }
                        }
                    }
                    .padding(.horizontal, 18)
                    .padding(.bottom, 20)
                }
            }
        }
        .frame(width: 620, height: 520)
        .background(ManiFlixTheme.surface(scheme: colorScheme))
        .task(id: initialItem.id) {
            loadingTrailer = true
            let res = try? await ManiFlixAPI.shared.fetchUpcomingDetail(id: initialItem.id)
            guard !Task.isCancelled else { return }
            if let detailed = res?.item, detailed.id == initialItem.id {
                self.item = detailed
                trailerURL = detailed.youtubeTrailerURL
            } else {
                trailerURL = nil
            }
            loadingTrailer = false
        }
    }
}

struct UpcomingScheduleView: View {
    @ObservedObject private var prefs = AppPreferences.shared
    @ObservedObject private var upcomingManager = UpcomingManager.shared
    @Environment(\.colorScheme) private var colorScheme

    @State private var containerWidth: CGFloat = 1000
    @State private var selectedSubTab: UpcomingSubTab = .upcoming
    @State private var selectedType: UpcomingTypeFilter = .all
    @State private var sortMode: UpcomingSortMode = .hype
    @State private var selectedDetailItem: UpcomingItem?
    @State private var navigateSlug: String?

    private func count(for tab: UpcomingSubTab) -> Int {
        switch tab {
        case .upcoming: return upcomingManager.upcoming.count
        case .updating: return upcomingManager.updating.count
        case .available: return upcomingManager.available.count
        case .reminders: return upcomingManager.reminders.count
        }
    }

    private var filteredItems: [UpcomingItem] {
        let base: [UpcomingItem] = {
            switch selectedSubTab {
            case .upcoming: return upcomingManager.upcoming
            case .updating: return upcomingManager.updating
            case .available: return upcomingManager.available
            case .reminders: return upcomingManager.mergedReminderItems()
            }
        }()

        let typed = selectedType == .all
            ? base
            : base.filter { ($0.category ?? "movie").lowercased() == selectedType.rawValue }

        if sortMode == .date && selectedSubTab == .upcoming {
            return typed.sorted { lhs, rhs in
                let da = lhs.daysUntil?.value ?? 999_999
                let db = rhs.daysUntil?.value ?? 999_999
                if da != db { return da < db }
                return (lhs.hypeScore?.value ?? 0) > (rhs.hypeScore?.value ?? 0)
            }
        }
        return typed
    }

    var body: some View {
        let cols = Array(
            repeating: GridItem(.flexible(), spacing: 14),
            count: ManiFlixTheme.adaptiveGridColumnCount(width: containerWidth)
        )

        ZStack(alignment: .top) {
            ManiFlixTheme.background(scheme: colorScheme).ignoresSafeArea()

            ScrollView {
                VStack(alignment: .leading, spacing: 16) {
                    headerSection
                    subTabsBar
                    typeFilterBar

                    if upcomingManager.isLoading && upcomingManager.upcoming.isEmpty {
                        ProgressView()
                            .tint(prefs.currentAccentColor)
                            .frame(maxWidth: .infinity)
                            .padding(.vertical, 60)
                    } else if let err = upcomingManager.errorMessage, upcomingManager.upcoming.isEmpty {
                        VStack(spacing: 12) {
                            Image(systemName: "wifi.slash")
                                .font(.title2)
                                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            Text(err)
                                .font(.subheadline)
                                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            Button(prefs.tr("Thử lại", "Retry")) {
                                Task { await upcomingManager.refresh() }
                            }
                            .buttonStyle(.borderedProminent)
                            .tint(prefs.currentAccentColor)
                        }
                        .frame(maxWidth: .infinity)
                        .padding(.vertical, 50)
                    } else if filteredItems.isEmpty {
                        VStack(spacing: 8) {
                            Image(systemName: selectedSubTab == .reminders ? "bell.slash" : "calendar")
                                .font(.title2)
                                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            Text(selectedSubTab == .reminders
                                 ? prefs.tr("Bạn chưa đặt nhắc phim nào. Bấm biểu tượng chuông trên phim sắp tới để nhận thông báo.", "No reminders yet. Tap the bell on any upcoming release to get notified.")
                                 : prefs.tr("Chưa có phim phù hợp trong mục này.", "No titles match this filter yet."))
                                .font(.subheadline)
                                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                                .multilineTextAlignment(.center)
                        }
                        .frame(maxWidth: .infinity)
                        .padding(32)
                        .adaptiveGlassCard(cornerRadius: 14)
                    } else {
                        LazyVGrid(columns: cols, spacing: 18) {
                            ForEach(filteredItems) { item in
                                UpcomingPosterCard(item: item) {
                                    if selectedSubTab == .available, item.isPlayableNow, let slug = item.availableSlug {
                                        navigateSlug = slug
                                    } else {
                                        selectedDetailItem = item
                                    }
                                }
                            }
                        }
                    }
                }
                .padding(.horizontal, 18)
                .padding(.top, 14)
                .padding(.bottom, containerWidth < 700 ? 94 : 32)
            }
        }
        .readContainerWidth($containerWidth)
        .navigationTitle(prefs.tr("Sắp chiếu", "Upcoming"))
        .sheet(item: $selectedDetailItem) { item in
            UpcomingDetailSheet(initialItem: item) { availSlug in
                navigateSlug = availSlug
            }
        }
        .navigationDestination(isPresented: Binding(
            get: { navigateSlug != nil },
            set: { if !$0 { navigateSlug = nil } }
        )) {
            if let targetSlug = navigateSlug {
                MovieDetailView(slug: targetSlug, seedMovie: nil)
            }
        }
        .task {
            if upcomingManager.upcoming.isEmpty {
                await upcomingManager.refresh()
            }
        }
    }

    private var headerSection: some View {
        HStack(alignment: .bottom, spacing: 12) {
            VStack(alignment: .leading, spacing: 4) {
                Text(prefs.tr("LỊCH CHIẾU", "RELEASE SCHEDULE"))
                    .font(.system(size: 10.5, weight: .heavy))
                    .tracking(0.8)
                    .foregroundColor(prefs.currentAccentColor)

                HStack(spacing: 9) {
                    RoundedRectangle(cornerRadius: 2)
                        .fill(prefs.currentAccentColor)
                        .frame(width: 4, height: 22)
                    Text(prefs.tr("Lịch Phim Sắp Tới", "Upcoming Movies & Series"))
                        .font(.system(size: 22, weight: .bold))
                        .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                }

                Text(prefs.tr("Những bộ phim sắp ra rạp và chuẩn bị lên sóng.", "What's hitting theaters and coming soon."))
                    .font(.caption)
                    .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
            }

            Spacer()

            HStack(spacing: 8) {
                ForEach(UpcomingSortMode.allCases) { mode in
                    let active = sortMode == mode
                    Button {
                        sortMode = mode
                    } label: {
                        Text(mode.label(uiLang: prefs.uiLanguage))
                            .font(.caption.weight(.semibold))
                            .foregroundColor(active ? prefs.currentAccentInk : ManiFlixTheme.primaryText(colorScheme))
                            .padding(.horizontal, 12)
                            .padding(.vertical, 6.5)
                    }
                    .buttonStyle(.plain)
                    .adaptiveGlassCapsule(interactive: true, tint: active ? prefs.currentAccentColor : nil)
                }
            }
        }
    }

    private var subTabsBar: some View {
        ScrollView(.horizontal, showsIndicators: false) {
            HStack(spacing: 8) {
                ForEach(UpcomingSubTab.allCases) { tab in
                    let active = selectedSubTab == tab
                    Button {
                        selectedSubTab = tab
                    } label: {
                        HStack(spacing: 6) {
                            Text(tab.label(uiLang: prefs.uiLanguage))
                            Text("\(count(for: tab))")
                                .font(.caption2.weight(.bold))
                                .padding(.horizontal, 6)
                                .padding(.vertical, 2)
                                .background(active ? Color.black.opacity(0.26) : Color.primary.opacity(0.10))
                                .clipShape(Capsule())
                        }
                        .font(.caption.weight(.bold))
                        .foregroundColor(active ? prefs.currentAccentInk : ManiFlixTheme.primaryText(colorScheme))
                        .padding(.horizontal, 13)
                        .padding(.vertical, 8)
                    }
                    .buttonStyle(.plain)
                    .adaptiveGlassCard(cornerRadius: 10, interactive: true, tint: active ? prefs.currentAccentColor : nil)
                }
            }
        }
    }

    private var typeFilterBar: some View {
        ScrollView(.horizontal, showsIndicators: false) {
            HStack(spacing: 8) {
                ForEach(UpcomingTypeFilter.allCases) { tp in
                    let active = selectedType == tp
                    Button {
                        selectedType = tp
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
        }
    }
}
