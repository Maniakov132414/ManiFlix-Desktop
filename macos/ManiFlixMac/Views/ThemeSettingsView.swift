import SwiftUI

struct ThemeSettingsView: View {
    @ObservedObject private var prefs = AppPreferences.shared
    @ObservedObject private var appState = AppState.shared
    @ObservedObject private var seasonalManager = SeasonalThemeManager.shared
    @Environment(\.colorScheme) private var colorScheme
    @State private var isSyncing = false

    private var previewScheme: ColorScheme {
        ManiFlixTheme.isLight(colorScheme) ? .light : .dark
    }

    var body: some View {
        let pal = prefs.resolvedPalette(for: colorScheme)
        ScrollView {
            VStack(alignment: .leading, spacing: 18) {
                taurusLivePreviewCard

                VStack(alignment: .leading, spacing: 14) {
                    Picker("Chế độ giao diện", selection: Binding(
                        get: { pal.isLight },
                        set: { prefs.setThemePolarity(isLight: $0) }
                    )) {
                        Text("Tối").tag(false)
                        Text("Sáng").tag(true)
                    }
                    .pickerStyle(.segmented)

                    VStack(alignment: .leading, spacing: 8) {
                        Text("6 Bộ chủ đề Editorial Noir").font(.caption.weight(.semibold)).foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                        LazyVGrid(columns: [GridItem(.adaptive(minimum: 155), spacing: 8)], spacing: 8) {
                            ForEach(ThemePreset.presets) { preset in
                                let selected = pal.presetId == preset.id
                                let pCol = preset.palette(isLight: pal.isLight)
                                Button { prefs.applyPreset(preset) } label: {
                                    HStack(spacing: 8) {
                                        ZStack {
                                            Circle()
                                                .fill(Color(hex: pCol.bg))
                                                .overlay(Circle().strokeBorder(Color.white.opacity(0.22), lineWidth: 1))
                                                .frame(width: 20, height: 20)
                                            Circle().fill(Color(hex: pCol.accent)).frame(width: 9, height: 9)
                                        }
                                        Text(preset.name)
                                            .font(.caption.weight(selected ? .semibold : .medium))
                                            .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                                            .lineLimit(1)
                                        Spacer(minLength: 0)
                                    }
                                    .padding(.horizontal, 11).padding(.vertical, 8)
                                    .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(selected ? Color(hex: pCol.accent).opacity(0.20) : ManiFlixTheme.cardFill(colorScheme)))
                                    .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(selected ? Color(hex: pCol.accent) : ManiFlixTheme.cardStroke(colorScheme), lineWidth: 1))
                                }
                                .buttonStyle(.plain)
                            }
                        }
                    }

                    ColorPicker("Màu nhấn chính (Accent)", selection: Binding(
                        get: { Color(hex: pal.accentHex) },
                        set: { prefs.activeThemePresetId = "custom"; prefs.themeMode = .custom; prefs.customAccentHex = $0.toHexString() }
                    ), supportsOpacity: false)

                    ColorPicker("Màu nhấn phụ (Accent 2)", selection: Binding(
                        get: { Color(hex: pal.accent2Hex) },
                        set: { prefs.activeThemePresetId = "custom"; prefs.themeMode = .custom; prefs.customAccent2Hex = $0.toHexString() }
                    ), supportsOpacity: false)

                    ColorPicker("Màu nền tuỳ chỉnh", selection: Binding(
                        get: { Color(hex: pal.bgHex) },
                        set: { prefs.activeThemePresetId = "custom"; prefs.themeMode = .custom; prefs.customBgHex = $0.toHexString() }
                    ), supportsOpacity: false)

                    ColorPicker("Màu thẻ / bề mặt", selection: Binding(
                        get: { Color(hex: pal.surfaceHex) },
                        set: { prefs.activeThemePresetId = "custom"; prefs.themeMode = .custom; prefs.customSurfaceHex = $0.toHexString() }
                    ), supportsOpacity: false)

                    Picker("Phong cách hiển thị", selection: $prefs.glassStyle) {
                        ForEach(GlassUIStyle.allCases) { st in Text(st.title).tag(st) }
                    }

                    Toggle("Ánh nền theo ảnh phim", isOn: $prefs.ambientArtworkEnabled)

                    Toggle("Tự động bật Theme Lễ Hội", isOn: $seasonalManager.seasonalThemeEnabled)

                    Picker("Số cột Chế độ Điện thoại", selection: $prefs.gridColumnsPhone) {
                        Text("2 cột").tag(2)
                        Text("3 cột").tag(3)
                    }

                    if appState.isLoggedIn {
                        Button {
                            Task { isSyncing = true; _ = await appState.syncThemeToServer(); isSyncing = false }
                        } label: {
                            HStack {
                                Label("Đồng bộ lên tài khoản", systemImage: "icloud.and.arrow.up")
                                Spacer()
                                if isSyncing { ProgressView().scaleEffect(0.75) }
                            }
                        }
                        .buttonStyle(.borderedProminent)
                        .tint(prefs.currentAccentColor)
                    }
                }
                .padding(16)
                .adaptiveGlassCard(cornerRadius: 16)
            }
            .padding(20)
            .frame(maxWidth: 740)
            .frame(maxWidth: .infinity)
        }
        .background(ManiFlixTheme.background(scheme: colorScheme).ignoresSafeArea())
        .navigationTitle("Giao diện & Chủ đề")
    }

    private var taurusLivePreviewCard: some View {
        let pal = prefs.resolvedPalette(for: previewScheme)
        let bg = Color(hex: pal.bgHex)
        let surf = Color(hex: pal.surfaceHex)
        let txt = ManiFlixTheme.primaryText(previewScheme)
        let sub = ManiFlixTheme.secondaryText(previewScheme)
        let accent = Color(hex: pal.accentHex)
        let accent2 = Color(hex: pal.accent2Hex)
        let accentInk = prefs.currentAccentInk

        return VStack(alignment: .leading, spacing: 12) {
            HStack {
                Text("XEM TRƯỚC TRỰC TIẾP • \(pal.presetName.uppercased())").font(.caption2.weight(.bold)).foregroundColor(sub)
                Spacer()
                Text(pal.isLight ? "SÁNG" : "TỐI").font(.caption2.weight(.bold)).foregroundColor(accentInk)
                    .padding(.horizontal, 8).padding(.vertical, 3).background(accent).clipShape(Capsule())
            }

            VStack(alignment: .leading, spacing: 8) {
                Text("PHIM MỚI • FHD").font(.system(size: 9.5, weight: .heavy)).foregroundColor(accent)
                Text("Thanh Gươm Diệt Quỷ").font(.headline.bold()).foregroundColor(txt)
                HStack(spacing: 8) {
                    Label("Xem ngay", systemImage: "play.fill")
                        .font(.caption.weight(.bold)).foregroundColor(accentInk)
                        .padding(.horizontal, 12).padding(.vertical, 6).background(accent).clipShape(Capsule())
                    Label("Tủ phim", systemImage: "plus")
                        .font(.caption.weight(.semibold)).foregroundColor(txt)
                        .padding(.horizontal, 12).padding(.vertical, 6).background(surf).clipShape(Capsule())
                }
            }
            .padding(14)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(RoundedRectangle(cornerRadius: 12, style: .continuous).fill(surf))

            HStack(spacing: 10) {
                ForEach(Array(["Interstellar", "Dune: Part Two"].enumerated()), id: \.offset) { idx, name in
                    let gradColor = idx == 0 ? accent : accent2
                    VStack(alignment: .leading, spacing: 5) {
                        RoundedRectangle(cornerRadius: 8, style: .continuous)
                            .fill(LinearGradient(colors: [gradColor.opacity(0.45), surf], startPoint: .topLeading, endPoint: .bottomTrailing))
                            .frame(height: 68)
                        Text(name).font(.caption.weight(.semibold)).foregroundColor(txt)
                        Text("FHD • Vietsub").font(.caption2).foregroundColor(sub)
                    }
                    .padding(8)
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(surf))
                }
            }

            HStack {
                Text("Trang chủ").foregroundColor(accent).fontWeight(.bold)
                Spacer()
                Text("Tìm kiếm").foregroundColor(sub)
                Spacer()
                Text("Tủ phim").foregroundColor(sub)
                Spacer()
                Text("Cài đặt").foregroundColor(sub)
            }
            .font(.caption2)
            .padding(.horizontal, 16).padding(.vertical, 8)
            .adaptiveGlassCapsule(interactive: false)
        }
        .padding(16)
        .background(RoundedRectangle(cornerRadius: 18, style: .continuous).fill(bg))
        .overlay(RoundedRectangle(cornerRadius: 18, style: .continuous).strokeBorder(ManiFlixTheme.cardStroke(colorScheme), lineWidth: 1))
    }
}
