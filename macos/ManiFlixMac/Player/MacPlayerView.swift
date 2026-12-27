import SwiftUI
import AVKit
import AppKit
import UniformTypeIdentifiers

struct MacPlayerSurface: NSViewRepresentable {
    let player: AVPlayer
    let gravity: AVLayerVideoGravity

    func makeNSView(context: Context) -> AVPlayerView {
        let v = AVPlayerView()
        v.player = player
        v.controlsStyle = .none
        v.videoGravity = gravity
        return v
    }

    func updateNSView(_ nsView: AVPlayerView, context: Context) {
        if nsView.player !== player { nsView.player = player }
        nsView.videoGravity = gravity
    }
}

struct MacPlayerView: View {
    @ObservedObject var engine: MacPlayerEngine
    @ObservedObject private var appState = AppState.shared
    @ObservedObject private var prefs = AppPreferences.shared
    @ObservedObject private var fontManager = CustomFontManager.shared

    @State private var controlsVisible = true
    @State private var hideTask: Task<Void, Never>?
    @State private var showEpisodeDrawer = false
    @State private var showAspectPopover = false
    @State private var showSubtitleStylePopover = false
    @State private var showFontURLInput = false
    @State private var fontURLInput = ""
    @State private var showFontFileImporter = false
    @State private var fontActionMessage: String?
    @State private var drawerServerIndex = 0
    @State private var drawerSearchQuery = ""
    @State private var isScrubbing = false
    @State private var scrubTargetSec: Double = 0
    @State private var hoverRatio: Double? = nil
    @State private var lastLiveScrubDate: Date = .distantPast
    @State private var previousCaption = ""
    @State private var keyMonitor: Any?

    private var displayedTime: Double {
        isScrubbing ? scrubTargetSec : engine.currentTime
    }

    private var showOverlay: Bool {
        controlsVisible || !engine.isPlaying || showEpisodeDrawer || showAspectPopover || showSubtitleStylePopover || isScrubbing || engine.isFailed
    }

    var body: some View {
        ZStack {
            Color.black.ignoresSafeArea()

            Group {
                if let ratio = engine.effectiveExplicitRatio, ratio > 0 {
                    MacPlayerSurface(player: engine.player, gravity: engine.effectiveLayerGravity)
                        .aspectRatio(ratio, contentMode: .fit)
                } else {
                    MacPlayerSurface(player: engine.player, gravity: engine.effectiveLayerGravity)
                }
            }
            .scaleEffect(
                x: CGFloat(engine.customZoom * engine.customScaleX),
                y: CGFloat(engine.customZoom * engine.customScaleY)
            )
            .frame(maxWidth: .infinity, maxHeight: .infinity)
            .clipped()
            .overlay {
                ShiftedCaption(clock: engine.subtitleClock, color: Color(hex: prefs.subtitleColorHex), size: 23, bottom: 48)
            }
            .contentShape(Rectangle())
                .onTapGesture(count: 2) {
                    NSApp.keyWindow?.toggleFullScreen(nil)
                    revealControls()
                }
                .onTapGesture {
                    if showEpisodeDrawer {
                        withAnimation(.easeInOut(duration: 0.2)) { showEpisodeDrawer = false }
                    } else if controlsVisible && engine.isPlaying {
                        withAnimation(.easeInOut(duration: 0.2)) { controlsVisible = false }
                    } else {
                        revealControls()
                    }
                }

            if engine.isBuffering && !engine.isFailed {
                ProgressView()
                    .tint(prefs.currentAccentColor)
                    .scaleEffect(1.3)
                    .allowsHitTesting(false)
            }

            if engine.isFailed {
                VStack(spacing: 12) {
                    Image(systemName: "exclamationmark.triangle.fill")
                        .font(.title)
                        .foregroundColor(prefs.currentAccentColor)
                    Text(engine.errorMessage)
                        .foregroundColor(.white)
                    Button("Thử lại") { engine.loadCurrentEpisode() }
                        .buttonStyle(.borderedProminent)
                        .tint(prefs.currentAccentColor)
                }
                .padding(24)
                .adaptiveGlassCard(cornerRadius: 16)
            }

            if let toast = engine.statusToast {
                VStack {
                    Text(toast)
                        .font(.caption.weight(.semibold))
                        .foregroundColor(.white)
                        .padding(.horizontal, 14).padding(.vertical, 8)
                        .adaptiveGlassCapsule(interactive: false)
                        .padding(.top, showOverlay ? 72 : 20)
                    Spacer()
                }
                .allowsHitTesting(false)
                .animation(.easeInOut(duration: 0.2), value: showOverlay)
            }

            if let skip = engine.activeSkipPrompt ?? engine.activeOutroPrompt {
                VStack {
                    Spacer()
                    HStack {
                        Spacer()
                        Button {
                            engine.skipMarker(skip)
                            revealControls()
                        } label: {
                            HStack(spacing: 6) {
                                Text(skip.type == "outro" ? "Bỏ qua kết thúc" : (skip.label ?? "Bỏ qua mở đầu"))
                                Image(systemName: "arrow.right")
                            }
                            .font(.subheadline.weight(.bold))
                            .foregroundColor(.white)
                            .padding(.horizontal, 16).padding(.vertical, 10)
                        }
                        .buttonStyle(.plain)
                        .adaptiveGlassCapsule(interactive: true, tint: prefs.currentAccentColor)
                        .padding(.trailing, showEpisodeDrawer ? 330 : 24)
                        .padding(.bottom, showOverlay ? 114 : 24)
                    }
                }
                .animation(.easeInOut(duration: 0.22), value: showOverlay)
            }

            VStack {
                topBar
                Spacer()
                bottomControlsBar
            }
            .opacity(showOverlay ? 1 : 0)
            .allowsHitTesting(showOverlay)
            .animation(.easeInOut(duration: 0.25), value: showOverlay)

            if showEpisodeDrawer {
                HStack(spacing: 0) {
                    Spacer()
                    episodeDrawerSidebar
                        .transition(.move(edge: .trailing).combined(with: .opacity))
                }
            }
        }
        .frame(minWidth: 740, minHeight: 460)
        .fileImporter(
            isPresented: $showFontFileImporter,
            allowedContentTypes: [UTType.font, UTType.item],
            allowsMultipleSelection: false
        ) { result in
            switch result {
            case .success(let urls):
                guard let fileURL = urls.first else { return }
                Task {
                    do {
                        let imported = try await fontManager.importFromLocalFile(fileURL)
                        fontActionMessage = "Đã nạp font: \(imported.displayName)"
                        engine.applySubtitleStyle()
                    } catch {
                        fontActionMessage = error.localizedDescription
                    }
                }
            case .failure(let err):
                fontActionMessage = err.localizedDescription
            }
        }
        .onContinuousHover { phase in
            switch phase {
            case .active:
                revealControls()
            case .ended:
                scheduleAutoHide()
            }
        }
        .onAppear {
            drawerServerIndex = engine.serverIndex
            revealControls()
            installKeyMonitor()
        }
        .onDisappear {
            hideTask?.cancel()
            removeKeyMonitor()
        }
        .onChange(of: engine.isPlaying) { _, playing in
            if playing { scheduleAutoHide() }
            else {
                hideTask?.cancel()
                controlsVisible = true
            }
        }
        .onChange(of: engine.serverIndex) { _, newIdx in
            drawerServerIndex = newIdx
        }
    }

    private var topBar: some View {
        HStack(spacing: 12) {
            Button {
                appState.stopPlayback()
            } label: {
                Label("Đóng", systemImage: "xmark.circle.fill")
                    .font(.subheadline.weight(.semibold))
                    .foregroundColor(.white)
            }
            .buttonStyle(.plain)

            VStack(alignment: .leading, spacing: 2) {
                Text("\(engine.movie.localizedPrimaryTitle(prefs.uiLanguage)) — \(engine.currentEpisode?.name ?? "")")
                    .font(.headline)
                    .foregroundColor(.white)
                    .lineLimit(1)
                Text("Nguồn: \(engine.currentSourceLabel) • \(prefs.spatialAudioMode.badge) • \(engine.outputDeviceName)")
                    .font(.caption2)
                    .foregroundColor(Color.white.opacity(0.72))
                    .lineLimit(1)
            }

            Spacer()

            Button {
                withAnimation(.easeInOut(duration: 0.22)) {
                    showEpisodeDrawer.toggle()
                }
                revealControls()
            } label: {
                Label("Tập & Nguồn", systemImage: "list.bullet.rectangle")
                    .font(.caption.weight(.semibold))
                    .foregroundColor(.white)
                    .padding(.horizontal, 11).padding(.vertical, 6)
            }
            .buttonStyle(.plain)
            .adaptiveGlassCapsule(interactive: true, tint: showEpisodeDrawer ? prefs.currentAccentColor : nil)
        }
        .padding(.horizontal, 18)
        .padding(.vertical, 12)
        .background(
            LinearGradient(
                colors: [Color.black.opacity(0.84), Color.black.opacity(0.0)],
                startPoint: .top,
                endPoint: .bottom
            )
        )
    }

    private var bottomControlsBar: some View {
        VStack(spacing: 10) {
            scrubberRow

            HStack(spacing: 12) {
                Button {
                    engine.togglePlayPause()
                    revealControls()
                } label: {
                    Image(systemName: engine.isPlaying ? "pause.fill" : "play.fill")
                        .font(.system(size: 17, weight: .bold))
                        .foregroundColor(.white)
                        .frame(width: 34, height: 34)
                }
                .buttonStyle(.plain)
                .help("Phát / Tạm dừng (Space)")

                Button {
                    engine.seekRelative(-10)
                    revealControls()
                } label: {
                    Image(systemName: "gobackward.10")
                        .font(.system(size: 15, weight: .semibold))
                        .foregroundColor(.white)
                        .frame(width: 30, height: 30)
                }
                .buttonStyle(.plain)
                .help("Lùi 10 giây (Mũi tên trái)")

                Button {
                    engine.seekRelative(10)
                    revealControls()
                } label: {
                    Image(systemName: "goforward.10")
                        .font(.system(size: 15, weight: .semibold))
                        .foregroundColor(.white)
                        .frame(width: 30, height: 30)
                }
                .buttonStyle(.plain)
                .help("Tua 10 giây (Mũi tên phải)")

                Button {
                    engine.previousEpisode()
                    revealControls()
                } label: {
                    Image(systemName: "backward.end.fill")
                        .font(.system(size: 14, weight: .semibold))
                        .foregroundColor(engine.hasPreviousEpisode ? .white : .gray)
                        .frame(width: 28, height: 28)
                }
                .buttonStyle(.plain)
                .disabled(!engine.hasPreviousEpisode)

                Button {
                    engine.nextEpisode()
                    revealControls()
                } label: {
                    Image(systemName: "forward.end.fill")
                        .font(.system(size: 14, weight: .semibold))
                        .foregroundColor(engine.hasNextEpisode ? .white : .gray)
                        .frame(width: 28, height: 28)
                }
                .buttonStyle(.plain)
                .disabled(!engine.hasNextEpisode)

                HStack(spacing: 6) {
                    Button {
                        engine.toggleMute()
                        revealControls()
                    } label: {
                        Image(systemName: engine.isMuted || engine.volume <= 0.01 ? "speaker.slash.fill" : "speaker.wave.2.fill")
                            .font(.system(size: 14, weight: .semibold))
                            .foregroundColor(.white)
                            .frame(width: 26, height: 26)
                    }
                    .buttonStyle(.plain)
                    .help("Tắt / Bật tiếng (M)")

                    Slider(
                        value: Binding(
                            get: { engine.isMuted ? 0 : engine.volume },
                            set: { engine.setVolume($0); revealControls() }
                        ),
                        in: 0...1
                    )
                    .frame(width: 78)
                    .tint(prefs.currentAccentColor)
                }

                Spacer()

                Text("\(MacPlayerEngine.formatTime(displayedTime)) / \(MacPlayerEngine.formatTime(engine.duration))")
                    .font(.caption.monospacedDigit())
                    .foregroundColor(Color.white.opacity(0.86))

                if !engine.availableSubtitles.isEmpty {
                    Menu {
                        ForEach(engine.availableSubtitles) { sub in
                            Button {
                                engine.selectSubtitle(id: sub.id)
                                revealControls()
                            } label: {
                                HStack {
                                    Text(sub.name)
                                    if engine.selectedSubtitleId == sub.id { Image(systemName: "checkmark") }
                                }
                            }
                        }
                        Divider()
                        Button {
                            engine.selectSubtitle(id: "off")
                            revealControls()
                        } label: {
                            HStack {
                                Text("Tắt phụ đề")
                                if engine.selectedSubtitleId == "off" { Image(systemName: "checkmark") }
                            }
                        }
                    } label: {
                        HStack(spacing: 4) {
                            Image(systemName: engine.selectedSubtitleId == "off" ? "captions.bubble" : "captions.bubble.fill")
                            Text(engine.currentSubtitleShortLabel)
                        }
                        .font(.caption.weight(.medium))
                        .foregroundColor(.white)
                        .padding(.horizontal, 9).padding(.vertical, 5)
                    }
                    .menuStyle(.borderlessButton)
                    .adaptiveGlassCapsule(interactive: true)
                }

                Button {
                    showSubtitleStylePopover.toggle()
                    if showSubtitleStylePopover {
                        showAspectPopover = false
                    }
                    revealControls()
                } label: {
                    HStack(spacing: 4) {
                        Image(systemName: "textformat")
                        Text("Aa")
                    }
                    .font(.caption.weight(.medium))
                    .foregroundColor(showSubtitleStylePopover ? prefs.currentAccentInk : .white)
                    .padding(.horizontal, 9).padding(.vertical, 5)
                }
                .buttonStyle(.plain)
                .adaptiveGlassCapsule(interactive: true, tint: showSubtitleStylePopover ? prefs.currentAccentColor : nil)
                .popover(isPresented: $showSubtitleStylePopover, arrowEdge: .top) {
                    subtitleStylePopoverView
                }

                Button {
                    showAspectPopover.toggle()
                    if showAspectPopover {
                        showSubtitleStylePopover = false
                    }
                    revealControls()
                } label: {
                    Text(engine.aspectButtonLabel)
                        .font(.caption.weight(.medium))
                        .foregroundColor((showAspectPopover || engine.isAspectModified) ? prefs.currentAccentInk : .white)
                        .padding(.horizontal, 9).padding(.vertical, 5)
                }
                .buttonStyle(.plain)
                .adaptiveGlassCapsule(interactive: true, tint: (showAspectPopover || engine.isAspectModified) ? prefs.currentAccentColor : nil)
                .popover(isPresented: $showAspectPopover, arrowEdge: .top) {
                    aspectPopoverView
                }

                Menu {
                    ForEach([0.75, 1.0, 1.25, 1.5, 2.0], id: \.self) { r in
                        Button("\(String(format: "%.2gx", r))") {
                            engine.setRate(Float(r))
                            revealControls()
                        }
                    }
                } label: {
                    Text("\(String(format: "%.2gx", engine.playbackRate))")
                        .font(.caption.weight(.medium))
                        .foregroundColor(.white)
                        .padding(.horizontal, 9).padding(.vertical, 5)
                }
                .menuStyle(.borderlessButton)
                .adaptiveGlassCapsule(interactive: true)

                Button {
                    engine.switchSource()
                    revealControls()
                } label: {
                    Text("Đổi nguồn")
                        .font(.caption.weight(.medium))
                        .foregroundColor(.white)
                        .padding(.horizontal, 10).padding(.vertical, 5)
                }
                .buttonStyle(.plain)
                .adaptiveGlassCapsule(interactive: true)
            }
        }
        .padding(.horizontal, 18)
        .padding(.top, 22)
        .padding(.bottom, 14)
        .background(
            LinearGradient(
                colors: [Color.black.opacity(0.0), Color.black.opacity(0.86)],
                startPoint: .top,
                endPoint: .bottom
            )
        )
    }

    private var scrubberRow: some View {
        GeometryReader { geo in
            let w = max(1, geo.size.width)
            let dur = max(1, engine.duration)
            let playedRatio = min(max(displayedTime / dur, 0), 1)
            let bufferedRatio = min(max(engine.bufferedDuration / dur, 0), 1)
            let previewRatio = isScrubbing ? playedRatio : hoverRatio

            ZStack(alignment: .leading) {
                Capsule()
                    .fill(Color.white.opacity(0.22))
                    .frame(height: (isScrubbing || hoverRatio != nil) ? 7 : 5)

                Capsule()
                    .fill(Color.white.opacity(0.42))
                    .frame(width: w * bufferedRatio, height: (isScrubbing || hoverRatio != nil) ? 7 : 5)

                Capsule()
                    .fill(prefs.currentAccentColor)
                    .frame(width: w * playedRatio, height: (isScrubbing || hoverRatio != nil) ? 7 : 5)

                ForEach(engine.adMarkers) { marker in
                    let startRatio = min(max(marker.start / dur, 0), 1)
                    RoundedRectangle(cornerRadius: 1)
                        .fill(marker.type == "ad" ? Color.yellow : Color.cyan)
                        .frame(width: 3, height: 9)
                        .offset(x: w * startRatio)
                }

                Circle()
                    .fill(Color.white)
                    .frame(
                        width: isScrubbing ? 14 : (hoverRatio != nil ? 13 : 11),
                        height: isScrubbing ? 14 : (hoverRatio != nil ? 13 : 11)
                    )
                    .shadow(color: Color.black.opacity(0.4), radius: 3)
                    .offset(x: max(0, min(w - 14, w * playedRatio - 6)))

                if let activeRatio = previewRatio, engine.duration > 0 {
                    Text(MacPlayerEngine.formatTime(activeRatio * dur))
                        .font(.caption2.monospacedDigit().weight(.bold))
                        .foregroundColor(.white)
                        .padding(.horizontal, 8)
                        .padding(.vertical, 4)
                        .background(Color.black.opacity(0.88))
                        .clipShape(Capsule())
                        .overlay(Capsule().stroke(Color.white.opacity(0.22), lineWidth: 1))
                        .fixedSize()
                        .position(x: max(26, min(w - 26, w * activeRatio)), y: -14)
                        .allowsHitTesting(false)
                }
            }
            .frame(height: 22)
            .contentShape(Rectangle())
            .onContinuousHover { phase in
                switch phase {
                case .active(let loc):
                    hoverRatio = min(max(loc.x / w, 0), 1)
                    revealControls()
                case .ended:
                    hoverRatio = nil
                }
            }
            .highPriorityGesture(
                DragGesture(minimumDistance: 0)
                    .onChanged { value in
                        isScrubbing = true
                        let ratio = min(max(value.location.x / w, 0), 1)
                        let target = ratio * dur
                        scrubTargetSec = target
                        hoverRatio = ratio
                        let now = Date()
                        if now.timeIntervalSince(lastLiveScrubDate) >= 0.08 {
                            lastLiveScrubDate = now
                            engine.seek(to: target)
                        }
                        revealControls()
                    }
                    .onEnded { value in
                        let ratio = min(max(value.location.x / w, 0), 1)
                        let target = ratio * dur
                        isScrubbing = false
                        engine.seek(to: target)
                        revealControls()
                    }
            )
        }
        .frame(height: 22)
    }

    private var episodeDrawerSidebar: some View {
        let activeSrv = engine.servers[safe: drawerServerIndex] ?? engine.servers.first
        let trimmed = drawerSearchQuery.trimmingCharacters(in: .whitespacesAndNewlines)
        let enumeratedEps = Array((activeSrv?.server_data ?? []).enumerated()).filter { _, ep in
            trimmed.isEmpty || ep.name.localizedCaseInsensitiveContains(trimmed)
        }

        return VStack(alignment: .leading, spacing: 12) {
            HStack {
                Text("Danh sách tập")
                    .font(.headline)
                    .foregroundColor(.white)
                Spacer()
                Button {
                    withAnimation(.easeInOut(duration: 0.2)) { showEpisodeDrawer = false }
                } label: {
                    Image(systemName: "xmark.circle.fill")
                        .font(.title3)
                        .foregroundColor(Color.white.opacity(0.75))
                }
                .buttonStyle(.plain)
            }

            if !engine.servers.isEmpty {
                ScrollView(.horizontal, showsIndicators: false) {
                    HStack(spacing: 6) {
                        ForEach(Array(engine.servers.enumerated()), id: \.offset) { idx, srv in
                            let selected = drawerServerIndex == idx
                            Button {
                                drawerServerIndex = idx
                                revealControls()
                            } label: {
                                Text(srv.server_name)
                                    .font(.caption.weight(.semibold))
                                    .foregroundColor(.white)
                                    .padding(.horizontal, 10).padding(.vertical, 6)
                            }
                            .buttonStyle(.plain)
                            .adaptiveGlassCapsule(interactive: true, tint: selected ? prefs.currentAccentColor : nil)
                        }
                    }
                }
            }

            if (activeSrv?.server_data.count ?? 0) > 6 {
                HStack(spacing: 6) {
                    Image(systemName: "magnifyingglass")
                        .font(.caption)
                        .foregroundColor(Color.white.opacity(0.65))
                    TextField("Tìm tập...", text: $drawerSearchQuery)
                        .textFieldStyle(.plain)
                        .font(.caption)
                        .foregroundColor(.white)
                    if !drawerSearchQuery.isEmpty {
                        Button { drawerSearchQuery = "" } label: {
                            Image(systemName: "xmark.circle.fill")
                                .font(.caption)
                                .foregroundColor(Color.white.opacity(0.65))
                        }
                        .buttonStyle(.plain)
                    }
                }
                .padding(.horizontal, 10).padding(.vertical, 7)
                .background(Color.white.opacity(0.10))
                .clipShape(RoundedRectangle(cornerRadius: 8, style: .continuous))
            }

            ScrollView {
                LazyVGrid(columns: [GridItem(.adaptive(minimum: 68), spacing: 8)], spacing: 8) {
                    ForEach(enumeratedEps, id: \.offset) { epIdx, ep in
                        let isCurrent = drawerServerIndex == engine.serverIndex && epIdx == engine.episodeIndex
                        Button {
                            engine.selectEpisode(serverIndex: drawerServerIndex, episodeIndex: epIdx)
                            revealControls()
                        } label: {
                            Text(ep.name)
                                .font(.caption.weight(isCurrent ? .bold : .medium))
                                .foregroundColor(.white)
                                .lineLimit(1)
                                .frame(maxWidth: .infinity)
                                .padding(.vertical, 8)
                        }
                        .buttonStyle(.plain)
                        .adaptiveGlassCard(cornerRadius: 8, interactive: true, tint: isCurrent ? prefs.currentAccentColor : nil)
                    }
                }
            }
        }
        .padding(16)
        .frame(width: 310)
        .frame(maxHeight: .infinity)
        .background(Color.black.opacity(0.84))
        .overlay(
            Rectangle()
                .fill(Color.white.opacity(0.12))
                .frame(width: 1),
            alignment: .leading
        )
    }

    private var aspectPopoverView: some View {
        VStack(alignment: .leading, spacing: 12) {
            HStack {
                Text("Tỉ lệ & Khung hình")
                    .font(.headline)
                Spacer()
                Button {
                    showAspectPopover = false
                } label: {
                    Image(systemName: "xmark.circle.fill")
                        .foregroundColor(.secondary)
                }
                .buttonStyle(.plain)
            }

            LazyVGrid(columns: Array(repeating: GridItem(.flexible(), spacing: 6), count: 4), spacing: 6) {
                ForEach(PlayerAspectMode.allCases) { mode in
                    let selected = engine.aspectMode == mode
                    Button {
                        engine.aspectMode = mode
                        if mode != .freeCustom {
                            engine.customAspectRatio = 0
                        }
                        revealControls()
                    } label: {
                        Text(mode.title)
                            .font(.caption.weight(.semibold))
                            .foregroundColor(selected ? prefs.currentAccentInk : .primary)
                            .frame(maxWidth: .infinity)
                            .padding(.vertical, 6)
                            .background(
                                RoundedRectangle(cornerRadius: 8, style: .continuous)
                                    .fill(selected ? prefs.currentAccentColor : Color.primary.opacity(0.08))
                            )
                    }
                    .buttonStyle(.plain)
                }
            }

            Divider()

            aspectSliderRow(title: "Phóng to", value: $engine.customZoom)
            aspectSliderRow(title: "Kéo ngang X", value: $engine.customScaleX)
            aspectSliderRow(title: "Kéo dọc Y", value: $engine.customScaleY)

            VStack(alignment: .leading, spacing: 4) {
                HStack {
                    Text("Tỉ lệ khung")
                        .font(.caption)
                        .foregroundColor(.secondary)
                    Spacer()
                    Text(engine.customAspectRatio > 0 ? String(format: "%.2f : 1", engine.customAspectRatio) : "Mặc định")
                        .font(.caption.monospacedDigit().weight(.semibold))
                }
                Slider(
                    value: Binding(
                        get: {
                            if engine.customAspectRatio > 0 { return engine.customAspectRatio }
                            return Double(engine.effectiveExplicitRatio ?? (16.0 / 9.0))
                        },
                        set: { newVal in
                            engine.aspectMode = .freeCustom
                            engine.customAspectRatio = newVal
                            revealControls()
                        }
                    ),
                    in: 1.20...2.60,
                    step: 0.01
                )
                .tint(prefs.currentAccentColor)
            }

            Button {
                engine.resetCustomAspect()
                revealControls()
            } label: {
                Text("Đặt lại 100%")
                    .font(.caption.weight(.semibold))
                    .frame(maxWidth: .infinity)
                    .padding(.vertical, 6)
            }
            .buttonStyle(.bordered)
        }
        .padding(14)
        .frame(width: 310)
    }

    private var subtitleStylePopoverView: some View {
        VStack(alignment: .leading, spacing: 12) {
            HStack {
                Text("Kiểu chữ phụ đề")
                    .font(.headline)
                Spacer()
                Button {
                    showSubtitleStylePopover = false
                } label: {
                    Image(systemName: "xmark.circle.fill")
                        .foregroundColor(.secondary)
                }
                .buttonStyle(.plain)
            }

            if !engine.availableSubtitles.isEmpty {
                SubtitleTimingControls(clock: engine.subtitleClock)
            }
            ZStack {
                RoundedRectangle(cornerRadius: 10, style: .continuous)
                    .fill(Color.black.opacity(0.88))
                    .overlay(
                        RoundedRectangle(cornerRadius: 10, style: .continuous)
                            .strokeBorder(Color.white.opacity(0.14), lineWidth: 1)
                    )
                Text("Phụ đề xem thử • Subtitle Preview 123")
                    .font(fontManager.resolvedPreviewFont(for: prefs.subtitleFontName, size: 16))
                    .foregroundColor(Color(hex: prefs.subtitleColorHex))
                    .shadow(color: .black.opacity(0.95), radius: 2, x: 0, y: 1)
                    .padding(.horizontal, 12)
                    .padding(.vertical, 10)
                    .lineLimit(2)
                    .multilineTextAlignment(.center)
            }
            .frame(maxWidth: .infinity)

            VStack(alignment: .leading, spacing: 8) {
                HStack {
                    Text("Màu chữ phụ đề")
                        .font(.caption.weight(.semibold))
                        .foregroundColor(.secondary)
                    Spacer()
                    Text(prefs.subtitleColorHex.uppercased())
                        .font(.caption2.monospacedDigit())
                        .foregroundColor(.secondary)
                }

                LazyVGrid(columns: Array(repeating: GridItem(.flexible(), spacing: 6), count: 6), spacing: 6) {
                    ForEach(AppPreferences.subtitleColorPresets, id: \.self) { hex in
                        let selected = prefs.subtitleColorHex.caseInsensitiveCompare(hex) == .orderedSame
                        Button {
                            prefs.subtitleColorHex = hex
                            engine.applySubtitleStyle()
                            revealControls()
                        } label: {
                            Circle()
                                .fill(Color(hex: hex))
                                .frame(width: 22, height: 22)
                                .overlay(
                                    Circle()
                                        .strokeBorder(selected ? prefs.currentAccentColor : Color.white.opacity(0.28), lineWidth: selected ? 2.5 : 1)
                                )
                                .scaleEffect(selected ? 1.1 : 1.0)
                        }
                        .buttonStyle(.plain)
                        .help(hex.uppercased())
                    }
                }

                ColorPicker(
                    "Chọn màu tự do",
                    selection: Binding(
                        get: { Color(hex: prefs.subtitleColorHex) },
                        set: { newColor in
                            prefs.subtitleColorHex = newColor.toHexString()
                            engine.applySubtitleStyle()
                            revealControls()
                        }
                    ),
                    supportsOpacity: false
                )
                .font(.caption)
            }

            Divider()

            VStack(alignment: .leading, spacing: 8) {
                Text("Font chữ phụ đề")
                    .font(.caption.weight(.semibold))
                    .foregroundColor(.secondary)

                HStack(spacing: 6) {
                    Picker("Font", selection: $prefs.subtitleFontName) {
                        ForEach(CustomFontManager.builtInPresets, id: \.id) { preset in
                            Text(preset.title).tag(preset.id)
                        }
                        if !fontManager.customFonts.isEmpty {
                            Divider()
                            ForEach(fontManager.customFonts) { cf in
                                Text("\(cf.displayName) (\(cf.sourceKind == "file" ? "File" : "URL"))").tag(cf.id)
                            }
                        }
                    }
                    .labelsHidden()
                    .onChange(of: prefs.subtitleFontName) { _, _ in
                        engine.applySubtitleStyle()
                        revealControls()
                    }

                    Menu {
                        Button {
                            showFontURLInput.toggle()
                            fontActionMessage = nil
                            revealControls()
                        } label: {
                            Label("Dán link URL", systemImage: "link")
                        }
                        Button {
                            fontActionMessage = nil
                            showFontFileImporter = true
                        } label: {
                            Label("Tải file font", systemImage: "doc.badge.plus")
                        }
                    } label: {
                        Image(systemName: "link")
                            .font(.caption.weight(.semibold))
                            .frame(width: 28, height: 26)
                    }
                    .menuStyle(.borderlessButton)
                    .fixedSize()
                    .help("Thêm font từ URL hoặc tệp")

                    if fontManager.isCustomFontSelected(prefs.subtitleFontName) {
                        Button {
                            fontManager.removeCustomFont(id: prefs.subtitleFontName)
                            engine.applySubtitleStyle()
                            fontActionMessage = "Đã xoá font tuỳ chỉnh"
                        } label: {
                            Image(systemName: "trash")
                                .font(.caption)
                                .foregroundColor(.red)
                                .frame(width: 26, height: 26)
                        }
                        .buttonStyle(.bordered)
                        .controlSize(.small)
                        .help("Xoá font tuỳ chỉnh")
                    }
                }

                if showFontURLInput {
                    HStack(spacing: 6) {
                        TextField("https://fonts.googleapis.com/... hoặc .ttf/.woff", text: $fontURLInput)
                            .textFieldStyle(.roundedBorder)
                            .font(.caption)
                        Button {
                            let target = fontURLInput.trimmingCharacters(in: .whitespacesAndNewlines)
                            guard !target.isEmpty else {
                                fontActionMessage = "Vui lòng nhập URL font"
                                return
                            }
                            Task {
                                do {
                                    let imported = try await fontManager.importFromURL(target)
                                    fontURLInput = ""
                                    showFontURLInput = false
                                    fontActionMessage = "Đã nạp font: \(imported.displayName)"
                                    engine.applySubtitleStyle()
                                } catch {
                                    fontActionMessage = error.localizedDescription
                                }
                            }
                        } label: {
                            if fontManager.isImporting {
                                ProgressView().scaleEffect(0.6)
                            } else {
                                Text("Tải")
                            }
                        }
                        .buttonStyle(.borderedProminent)
                        .controlSize(.small)
                        .disabled(fontManager.isImporting)
                    }
                }

                if let msg = fontActionMessage, !msg.isEmpty {
                    Text(msg)
                        .font(.caption2)
                        .foregroundColor(.secondary)
                }
            }
        }
        .padding(14)
        .frame(width: 320)
    }

    private func aspectSliderRow(title: String, value: Binding<Double>) -> some View {
        VStack(alignment: .leading, spacing: 4) {
            HStack {
                Text(title)
                    .font(.caption)
                    .foregroundColor(.secondary)
                Spacer()
                Text("\(Int(round(value.wrappedValue * 100)))%")
                    .font(.caption.monospacedDigit().weight(.semibold))
            }
            HStack(spacing: 6) {
                Button("-5%") {
                    value.wrappedValue = max(0.5, min(2.0, round((value.wrappedValue - 0.05) * 100) / 100))
                    revealControls()
                }
                .buttonStyle(.bordered)
                .controlSize(.mini)

                Slider(
                    value: Binding(
                        get: { value.wrappedValue },
                        set: { value.wrappedValue = $0; revealControls() }
                    ),
                    in: 0.5...2.0,
                    step: 0.01
                )
                .tint(prefs.currentAccentColor)

                Button("+5%") {
                    value.wrappedValue = max(0.5, min(2.0, round((value.wrappedValue + 0.05) * 100) / 100))
                    revealControls()
                }
                .buttonStyle(.bordered)
                .controlSize(.mini)
            }
        }
    }

    private func revealControls() {
        controlsVisible = true
        scheduleAutoHide()
    }

    private func scheduleAutoHide() {
        hideTask?.cancel()
        guard engine.isPlaying && !showEpisodeDrawer && !showAspectPopover && !showSubtitleStylePopover && !isScrubbing else { return }
        hideTask = Task {
            try? await Task.sleep(nanoseconds: 3_000_000_000)
            guard !Task.isCancelled else { return }
            if engine.isPlaying && !showEpisodeDrawer && !showAspectPopover && !showSubtitleStylePopover && !isScrubbing {
                controlsVisible = false
            }
        }
    }

    private func installKeyMonitor() {
        removeKeyMonitor()
        keyMonitor = NSEvent.addLocalMonitorForEvents(matching: .keyDown) { event in
            if event.window?.firstResponder is NSTextView {
                return event
            }
            let key = event.charactersIgnoringModifiers?.lowercased() ?? ""
            if NSApp.modalWindow != nil || event.window?.attachedSheet != nil { return event }
            let modifiers = event.modifierFlags.intersection([.command, .control, .option, .shift])
            if (modifiers == [.control] || modifiers == [.command]) && event.keyCode == 44 {
                if !event.isARepeat {
                    Task { @MainActor in
                        let panel = NSAlert()
                        panel.messageText = "Phím tắt xem phim"
                        panel.informativeText = "K / Space     Phát hoặc tạm dừng\n← / J     Lùi 10 giây\n→ / L     Tiến 10 giây\nF     Toàn màn hình\nC     Bật hoặc tắt phụ đề\nM     Bật hoặc tắt tiếng\nCtrl + / hoặc ⌘ + /     Hướng dẫn\nEsc     Đóng"
                        panel.addButton(withTitle: "Đóng").keyEquivalent = "\u{1b}"
                        panel.runModal()
                    }
                }
                return nil
            }
            guard modifiers.isEmpty else { return event }
            if event.isARepeat && [49, 40, 3, 8, 46].contains(event.keyCode) { return nil }
            switch event.keyCode {
            case 3: // F
                Task { @MainActor in NSApp.keyWindow?.toggleFullScreen(nil) }
                return nil
            case 8: // C
                Task { @MainActor in
                    if engine.selectedSubtitleId != "off" {
                        previousCaption = engine.selectedSubtitleId
                        engine.selectSubtitle(id: "off")
                    } else if let track = engine.availableSubtitles.first(where: { $0.id == previousCaption }) ?? engine.availableSubtitles.first {
                        engine.selectSubtitle(id: track.id)
                    }
                    revealControls()
                }
                return nil
            case 49, 40: // Space, K
                Task { @MainActor in
                    engine.togglePlayPause()
                    revealControls()
                }
                return nil
            case 123, 38: // Left Arrow, J
                Task { @MainActor in
                    engine.seekRelative(-10)
                    revealControls()
                }
                return nil
            case 124, 37: // Right Arrow, L
                Task { @MainActor in
                    engine.seekRelative(10)
                    revealControls()
                }
                return nil
            case 53: // Escape
                Task { @MainActor in
                    if showEpisodeDrawer {
                        withAnimation(.easeInOut(duration: 0.2)) { showEpisodeDrawer = false }
                    } else {
                        appState.stopPlayback()
                    }
                }
                return nil
            default:
                if key == "m" {
                    Task { @MainActor in
                        engine.toggleMute()
                        revealControls()
                    }
                    return nil
                }
                return event
            }
        }
    }

    private func removeKeyMonitor() {
        if let monitor = keyMonitor {
            NSEvent.removeMonitor(monitor)
            keyMonitor = nil
        }
    }
}
