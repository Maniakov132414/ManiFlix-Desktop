import SwiftUI

struct SettingsView: View {
    @ObservedObject private var prefs = AppPreferences.shared
    @ObservedObject private var appState = AppState.shared
    @ObservedObject private var updateManager = UpdateManager.shared
    @ObservedObject private var seasonalManager = SeasonalThemeManager.shared
    @Environment(\.colorScheme) private var colorScheme

    @AppStorage("mf.secretSettingsOpens") private var secretSettingsOpens = 0
    @State private var secretStep = 0
    @State private var showSecretPrompt = false
    private let secretSteps = [
        ("Một góc riêng của ManiFlix", "Danh mục này có nội dung dành cho người trưởng thành.", "Tiếp tục"),
        ("Hiện trên thiết bị này?", "Phim từ danh mục này có thể xuất hiện trong Tiếp tục xem khi Bí mật đang bật.", "Mình hiểu"),
        ("Mở cửa nhé?", "Bạn có thể đóng lại bất cứ lúc nào trong Cài đặt.", "Mở Bí mật")
    ]

    var body: some View {
        Group { Form {
            if secretSettingsOpens >= 5 { Toggle(prefs.tr("Bí mật", "Secret"), isOn: Binding(
                get: { appState.secretMode },
                set: { enabled in
                    if enabled { secretStep = 0; showSecretPrompt = true }
                    else { appState.secretMode = false }
                }
            ))
            .sheet(isPresented: $showSecretPrompt) {
                let step = secretSteps[secretStep]
                VStack(alignment: .leading, spacing: 18) {
                    Text(step.0).font(.title2.bold())
                    Text(step.1).foregroundStyle(.secondary)
                    HStack {
                        Button("Để sau") { showSecretPrompt = false }
                            .keyboardShortcut(.cancelAction)
                        Spacer()
                        Button(step.2) {
                            if secretStep == secretSteps.count - 1 {
                                appState.secretMode = true
                                showSecretPrompt = false
                            } else {
                                secretStep += 1
                            }
                        }
                        .buttonStyle(.borderedProminent)
                    }
                }
                .padding(28)
                .frame(maxWidth: 460)
            }
            }
            Section(prefs.tr("Ngôn ngữ & Phụ đề", "Language & Subtitles")) {
                Picker(prefs.tr("Ngôn ngữ ứng dụng", "App Language"), selection: $prefs.uiLanguage) {
                    Text("Tiếng Việt").tag("vi")
                    Text("English").tag("en")
                }
                Picker(prefs.tr("Phụ đề mặc định", "Default Subtitle"), selection: $prefs.defaultSubtitleLang) {
                    Text("Tiếng Việt").tag("vi")
                    Text("English").tag("en")
                    Text(prefs.tr("Tắt phụ đề", "Off")).tag("off")
                }
            }

            Section(prefs.tr("Tài khoản", "Account")) {
                if appState.isLoggedIn, let user = appState.currentUser {
                    HStack {
                        VStack(alignment: .leading, spacing: 2) {
                            Text(user.displayName ?? user.username).font(.subheadline.weight(.semibold))
                            Text("@\(user.username)").font(.caption).foregroundColor(.secondary)
                        }
                        Spacer()
                        Button("Đăng xuất", role: .destructive) { appState.logout() }
                    }
                } else {
                    Button("Đăng nhập hoặc tạo tài khoản") { appState.showAuthSheet = true }
                }
            }

            Section("Tuỳ biến & Chẩn đoán") {
                Toggle("Tự động bật Theme Lễ Hội", isOn: $seasonalManager.seasonalThemeEnabled)
                NavigationLink(destination: ThemeSettingsView()) {
                    HStack {
                        Label("Giao diện & Chủ đề", systemImage: "paintpalette")
                        Spacer()
                        let pal = prefs.resolvedPalette(for: colorScheme)
                        Text("\(pal.presetName) • \(pal.isLight ? "Sáng" : "Tối")").font(.caption).foregroundColor(.secondary)
                    }
                }
                NavigationLink(destination: DeviceMonitorView()) {
                    HStack {
                        Label("Kiểm tra mạng & Thiết bị", systemImage: "waveform.path.ecg")
                        Spacer()
                        Text("Apple Silicon / Speedtest").font(.caption).foregroundColor(.secondary)
                    }
                }
                if appState.isAdmin {
                    NavigationLink(destination: AdminPanelView()) {
                        HStack {
                            Label("Quản trị hệ thống (Admin)", systemImage: "shield.lefthalf.filled")
                            Spacer()
                            Text("Thông báo, Người dùng, QC").font(.caption).foregroundColor(.secondary)
                        }
                    }
                }
            }

            Section("Âm thanh (Spatial Audio)") {
                HStack {
                    Text("Đầu ra mặc định")
                    Spacer()
                    Text(MacPlayerEngine.queryDefaultAudioOutputName())
                        .font(.caption).foregroundColor(.secondary)
                }
                Picker("Âm thanh không gian", selection: $prefs.spatialAudioMode) {
                    ForEach(SpatialAudioMode.allCases) { mode in Text(mode.title).tag(mode) }
                }
                Picker("Xử lý cao độ khi tua", selection: $prefs.pitchAlgorithm) {
                    ForEach(AudioPitchAlgorithmMode.allCases) { alg in Text(alg.title).tag(alg) }
                }
                HStack {
                    Text("Âm lượng nội bộ (\(Int(prefs.comfortGain * 100))%)")
                    Slider(value: $prefs.comfortGain, in: 0.35...1.0, step: 0.05)
                }
            }

            Section("Trình phát") {
                Toggle("Tự cắt đoạn quảng cáo", isOn: $prefs.autoCutAds)
                Toggle("Tự chuyển tập tiếp theo", isOn: $prefs.autoNextEpisode)
                Picker("Mở đầu & kết thúc (TheIntroDB)", selection: $prefs.introSkipBehavior) {
                    ForEach(IntroSkipBehavior.allCases) { b in Text(b.title).tag(b) }
                }
                Picker("Bộ đệm tải trước", selection: $prefs.forwardBufferSeconds) {
                    Text("15 giây").tag(15.0)
                    Text("45 giây").tag(45.0)
                    Text("90 giây").tag(90.0)
                }
            }

            Section("Ứng dụng") {
                HStack {
                    Text("Phiên bản")
                    Spacer()
                    Text("\(UpdateManager.currentVersionString) (\(UpdateManager.currentBuildString))")
                        .font(.caption).foregroundColor(.secondary)
                }
                Button {
                    Task { await updateManager.checkForUpdates(manual: true) }
                } label: {
                    HStack {
                        VStack(alignment: .leading, spacing: 2) {
                            Text("Kiểm tra cập nhật")
                            if !updateManager.statusMessage.isEmpty {
                                Text(updateManager.statusMessage)
                                    .font(.caption2)
                                    .foregroundColor(.secondary)
                            }
                        }
                        Spacer()
                        if updateManager.isChecking {
                            ProgressView().scaleEffect(0.7)
                        } else {
                            Image(systemName: "arrow.triangle.2.circlepath")
                                .foregroundColor(prefs.currentAccentColor)
                        }
                    }
                }
                .disabled(updateManager.isChecking)
                Button("Đặt lại mặc định", role: .destructive) { prefs.resetToDefaults() }
            }
        }
        .formStyle(.grouped)
        .scrollContentBackground(.hidden)
        .background(ManiFlixTheme.background(scheme: colorScheme).ignoresSafeArea())
        .navigationTitle("Cài đặt")
        }.onAppear { secretSettingsOpens = min(5, secretSettingsOpens + 1) }
    }
}
