import SwiftUI

private struct RandomFilterStorage: Codable {
    var type: String = ""
    var minYear: Int = 0
    var include: [String] = []
    var exclude: [String] = []
}

private struct RandomFilterOption: Identifiable {
    let id: String
    let label: String
}

private let randomFormatOptions: [RandomFilterOption] = [
    .init(id: "", label: "Tất cả"),
    .init(id: "single", label: "Phim lẻ"),
    .init(id: "series", label: "Phim bộ"),
    .init(id: "hoathinh", label: "Hoạt hình")
]

private let randomYearOptions: [(value: Int, label: String)] = [
    (0, "Mọi năm"),
    (2025, "Từ 2025"),
    (2024, "Từ 2024"),
    (2022, "Từ 2022"),
    (2020, "Từ 2020"),
    (2015, "Từ 2015"),
    (2010, "Từ 2010")
]

private let randomIncludeGenres: [RandomFilterOption] = [
    .init(id: "hanh-dong", label: "Hành động"),
    .init(id: "vien-tuong", label: "Viễn tưởng"),
    .init(id: "kinh-di", label: "Kinh dị"),
    .init(id: "hai-huoc", label: "Hài hước"),
    .init(id: "phieu-luu", label: "Phiêu lưu"),
    .init(id: "hinh-su", label: "Hình sự"),
    .init(id: "bi-an", label: "Bí ẩn"),
    .init(id: "vo-thuat", label: "Võ thuật"),
    .init(id: "hoat-hinh", label: "Hoạt hình"),
    .init(id: "co-trang", label: "Cổ trang")
]

private let randomExcludeGenres: [RandomFilterOption] = [
    .init(id: "tinh-cam", label: "Tình cảm"),
    .init(id: "ai", label: "Phim AI"),
    .init(id: "tam-ly", label: "Tâm lý"),
    .init(id: "chinh-kich", label: "Chính kịch"),
    .init(id: "tai-lieu", label: "Tài liệu"),
    .init(id: "phim-18", label: "18+"),
    .init(id: "gia-dinh", label: "Gia đình"),
    .init(id: "hoc-duong", label: "Học đường"),
    .init(id: "am-nhac", label: "Âm nhạc"),
    .init(id: "kinh-di", label: "Kinh dị"),
    .init(id: "co-trang", label: "Cổ trang")
]

struct RandomMovieSheetView: View {
    let onOpenMovie: (MovieItem) -> Void

    @ObservedObject private var prefs = AppPreferences.shared
    @ObservedObject private var appState = AppState.shared
    @Environment(\.colorScheme) private var colorScheme
    @Environment(\.dismiss) private var dismiss

    @State private var selectedType: String = ""
    @State private var minYear: Int = 0
    @State private var includeSlugs: [String] = []
    @State private var excludeSlugsFilter: [String] = []
    @State private var seenSlugs: [String] = []
    @State private var currentMovie: MovieItem?
    @State private var totalMatched: Int = 0
    @State private var isLoading: Bool = false
    @State private var errorMessage: String?

    private let filterDefaultsKey = "prefs.randomFilter.v1"

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            headerBar

            ScrollView {
                VStack(alignment: .leading, spacing: 14) {
                    formatAndYearRow
                    includeSection
                    excludeSection
                    previewBox
                }
                .padding(.vertical, 2)
            }

            footerActions
        }
        .padding(20)
        .frame(minWidth: 540, minHeight: 540)
        .background(ManiFlixTheme.background(scheme: colorScheme))
        .onAppear {
            loadFilterState()
            Task { await rollMovie(allowRepeat: false) }
        }
    }

    private var headerBar: some View {
        HStack(spacing: 10) {
            Image(systemName: "die.face.5.fill")
                .font(.title3)
                .foregroundColor(prefs.currentAccentColor)
            Text("Random Phim")
                .font(.title3.weight(.bold))
                .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
            Spacer()
            Button("Đặt lại") {
                selectedType = ""
                minYear = 0
                includeSlugs = []
                excludeSlugsFilter = []
                seenSlugs = []
                saveFilterState()
                Task { await rollMovie(allowRepeat: false) }
            }
            .buttonStyle(.bordered)
            .controlSize(.small)

            Button {
                dismiss()
            } label: {
                Image(systemName: "xmark")
                    .font(.system(size: 11, weight: .bold))
                    .frame(width: 24, height: 24)
            }
            .buttonStyle(.plain)
            .adaptiveGlassCard(cornerRadius: 12, interactive: true)
        }
    }

    private var formatAndYearRow: some View {
        HStack(spacing: 12) {
            VStack(alignment: .leading, spacing: 4) {
                Text("ĐỊNH DẠNG")
                    .font(.caption2.weight(.bold))
                    .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                Picker("Định dạng", selection: $selectedType) {
                    ForEach(randomFormatOptions) { opt in
                        Text(opt.label).tag(opt.id)
                    }
                }
                .labelsHidden()
                .pickerStyle(.menu)
                .frame(maxWidth: .infinity, alignment: .leading)
                .onChange(of: selectedType) { _, _ in
                    onFilterChanged()
                }
            }

            VStack(alignment: .leading, spacing: 4) {
                Text("NĂM PHÁT HÀNH")
                    .font(.caption2.weight(.bold))
                    .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                Picker("Năm phát hành", selection: $minYear) {
                    ForEach(randomYearOptions, id: \.value) { opt in
                        Text(opt.label).tag(opt.value)
                    }
                }
                .labelsHidden()
                .pickerStyle(.menu)
                .frame(maxWidth: .infinity, alignment: .leading)
                .onChange(of: minYear) { _, _ in
                    onFilterChanged()
                }
            }
        }
    }

    private var includeSection: some View {
        VStack(alignment: .leading, spacing: 6) {
            Text("MUỐN XEM")
                .font(.caption2.weight(.bold))
                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))

            WrappingFlowLayout(horizontalSpacing: 7, verticalSpacing: 7) {
                ForEach(randomIncludeGenres) { item in
                    let active = includeSlugs.contains(item.id)
                    Button {
                        toggleInclude(item.id)
                    } label: {
                        Text(item.label)
                            .font(.caption.weight(.semibold))
                            .foregroundColor(active ? prefs.currentAccentInk : ManiFlixTheme.primaryText(colorScheme))
                            .padding(.horizontal, 11)
                            .padding(.vertical, 6)
                            .background(
                                Capsule().fill(active ? prefs.currentAccentColor : ManiFlixTheme.cardFill(colorScheme))
                            )
                            .overlay(
                                Capsule().strokeBorder(
                                    active ? prefs.currentAccentColor : ManiFlixTheme.cardStroke(colorScheme),
                                    lineWidth: 0.8
                                )
                            )
                    }
                    .buttonStyle(.plain)
                }
            }
        }
    }

    private var excludeSection: some View {
        VStack(alignment: .leading, spacing: 6) {
            Text("LOẠI TRỪ (NÉ PHIM KHÔNG HỢP GU)")
                .font(.caption2.weight(.bold))
                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))

            WrappingFlowLayout(horizontalSpacing: 7, verticalSpacing: 7) {
                ForEach(randomExcludeGenres) { item in
                    let active = excludeSlugsFilter.contains(item.id)
                    Button {
                        toggleExclude(item.id)
                    } label: {
                        Text(item.label)
                            .font(.caption.weight(.semibold))
                            .foregroundColor(active ? Color(hex: "#FDA4AF") : ManiFlixTheme.primaryText(colorScheme))
                            .padding(.horizontal, 11)
                            .padding(.vertical, 6)
                            .background(
                                Capsule().fill(active ? Color.red.opacity(0.22) : ManiFlixTheme.cardFill(colorScheme))
                            )
                            .overlay(
                                Capsule().strokeBorder(
                                    active ? Color.red.opacity(0.65) : ManiFlixTheme.cardStroke(colorScheme),
                                    lineWidth: 0.8
                                )
                            )
                    }
                    .buttonStyle(.plain)
                }
            }
        }
    }

    private var previewBox: some View {
        Group {
            if isLoading {
                HStack(spacing: 10) {
                    ProgressView().tint(prefs.currentAccentColor)
                    Text("Đang chọn phim hợp gu...")
                        .font(.subheadline)
                        .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                }
                .frame(maxWidth: .infinity, minHeight: 112)
                .adaptiveGlassCard(cornerRadius: 12)
            } else if let movie = currentMovie {
                HStack(spacing: 14) {
                    CachedPosterImage(url: movie.displayPosterURL, maxPixelSize: 320)
                        .frame(width: 82, height: 122)
                        .clipShape(RoundedRectangle(cornerRadius: 9, style: .continuous))
                        .overlay(
                            RoundedRectangle(cornerRadius: 9, style: .continuous)
                                .strokeBorder(ManiFlixTheme.cardStroke(colorScheme), lineWidth: 0.8)
                        )

                    VStack(alignment: .leading, spacing: 5) {
                        Text(movie.localizedPrimaryTitle(prefs.uiLanguage))
                            .font(.headline)
                            .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                            .lineLimit(2)

                        if let sec = movie.localizedSecondaryTitle(prefs.uiLanguage) {
                            Text(sec)
                                .font(.caption)
                                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                                .lineLimit(1)
                        }

                        let metaParts: [String] = [
                            movie.year.flatMap { $0.value > 0 ? String($0.value) : nil },
                            movie.quality ?? "FHD",
                            movie.lang
                        ].compactMap { $0 }
                        if !metaParts.isEmpty {
                            Text(metaParts.joined(separator: " • "))
                                .font(.caption.weight(.semibold))
                                .foregroundColor(prefs.currentAccentColor)
                        }

                        let cats = (movie.category ?? []).compactMap(\.name).prefix(4).joined(separator: " • ")
                        if !cats.isEmpty {
                            Text(cats)
                                .font(.caption2)
                                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                                .lineLimit(1)
                        }
                    }
                    Spacer(minLength: 0)
                }
                .padding(12)
                .frame(maxWidth: .infinity, minHeight: 112, alignment: .leading)
                .adaptiveGlassCard(cornerRadius: 12)
            } else {
                Text(errorMessage ?? "Không có phim nào khớp bộ lọc.")
                    .font(.subheadline)
                    .foregroundColor(Color(hex: "#FDA4AF"))
                    .frame(maxWidth: .infinity, minHeight: 112)
                    .padding(.horizontal, 12)
                    .adaptiveGlassCard(cornerRadius: 12)
            }
        }
    }

    private var footerActions: some View {
        HStack {
            Text(totalMatched > 0 ? "Khớp \(totalMatched) phim theo bộ lọc" : "")
                .font(.caption)
                .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))

            Spacer()

            Button {
                Task { await rollMovie(allowRepeat: false) }
            } label: {
                Label("Random khác", systemImage: "die.face.5")
            }
            .buttonStyle(.bordered)
            .disabled(isLoading)

            Button {
                if let movie = currentMovie {
                    onOpenMovie(movie)
                }
            } label: {
                Label("Xem ngay", systemImage: "play.fill")
            }
            .buttonStyle(.borderedProminent)
            .tint(prefs.currentAccentColor)
            .disabled(currentMovie == nil || isLoading)
        }
    }

    private func toggleInclude(_ slug: String) {
        if let idx = includeSlugs.firstIndex(of: slug) {
            includeSlugs.remove(at: idx)
        } else {
            includeSlugs.append(slug)
            excludeSlugsFilter.removeAll { $0 == slug }
        }
        onFilterChanged()
    }

    private func toggleExclude(_ slug: String) {
        if let idx = excludeSlugsFilter.firstIndex(of: slug) {
            excludeSlugsFilter.remove(at: idx)
        } else {
            excludeSlugsFilter.append(slug)
            includeSlugs.removeAll { $0 == slug }
        }
        onFilterChanged()
    }

    private func onFilterChanged() {
        seenSlugs = []
        saveFilterState()
        Task { await rollMovie(allowRepeat: false) }
    }

    private func loadFilterState() {
        guard let data = UserDefaults.standard.data(forKey: filterDefaultsKey),
              let saved = try? JSONDecoder().decode(RandomFilterStorage.self, from: data) else {
            return
        }
        selectedType = saved.type
        minYear = saved.minYear
        includeSlugs = saved.include
        excludeSlugsFilter = saved.exclude
    }

    private func saveFilterState() {
        let payload = RandomFilterStorage(
            type: selectedType,
            minYear: minYear,
            include: includeSlugs,
            exclude: excludeSlugsFilter
        )
        if let encoded = try? JSONEncoder().encode(payload) {
            UserDefaults.standard.set(encoded, forKey: filterDefaultsKey)
        }
    }

    private func rollMovie(allowRepeat: Bool) async {
        isLoading = true
        errorMessage = nil

        let blocked = appState.blockedMovies.map(\.slug)
        var skipList = blocked
        if !allowRepeat {
            for slug in seenSlugs where !skipList.contains(slug) {
                skipList.append(slug)
            }
        }

        do {
            let res = try await ManiFlixAPI.shared.fetchRandomMovie(
                type: selectedType.isEmpty ? nil : selectedType,
                minYear: minYear > 0 ? minYear : nil,
                include: includeSlugs,
                exclude: excludeSlugsFilter,
                excludeSlugs: skipList
            )

            if res.movie == nil && !seenSlugs.isEmpty && !allowRepeat {
                seenSlugs = []
                await rollMovie(allowRepeat: true)
                return
            }

            isLoading = false
            totalMatched = res.totalMatched ?? 0
            if let mv = res.movie {
                currentMovie = mv
                seenSlugs.append(mv.slug)
                if seenSlugs.count > 20 { seenSlugs.removeFirst() }
            } else {
                currentMovie = nil
                errorMessage = res.error ?? "Không có phim nào khớp bộ lọc."
            }
        } catch {
            isLoading = false
            currentMovie = nil
            errorMessage = "Lỗi kết nối máy chủ: \(error.localizedDescription)"
        }
    }
}
