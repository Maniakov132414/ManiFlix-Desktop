import SwiftUI

private struct SeededSnowRNG {
    private var state: UInt32

    init(seed: String) {
        var s: UInt32 = 2166136261
        for b in seed.utf8 {
            s ^= UInt32(b)
            s = s &* 16777619
        }
        self.state = s
    }

    mutating func nextDouble() -> Double {
        state = state &+ 0x6D2B79F5
        var t = (state ^ (state >> 15)) &* (1 | state)
        t = (t &+ ((t ^ (t >> 7)) &* (61 | t))) ^ t
        return Double(t ^ (t >> 14)) / 4294967296.0
    }
}

struct SeasonalSnowCapView: View {
    let slotSeed: String
    var height: CGFloat = 30
    var baseY: CGFloat = 7.5
    var moundAmp: CGFloat = 4.5
    var showIcicles: Bool = true
    var isHeroStyle: Bool = true

    var body: some View {
        Canvas { context, size in
            let w = size.width
            let h = size.height
            guard w >= 18, h >= 8 else { return }

            var rng = SeededSnowRNG(seed: "\(slotSeed)-\(Int((w / 12.0).rounded()))")
            let f1 = 2.0 + rng.nextDouble() * 2.2, p1 = rng.nextDouble() * .pi * 2
            let f2 = 4.5 + rng.nextDouble() * 3.5, p2 = rng.nextDouble() * .pi * 2
            let f3 = 8.0 + rng.nextDouble() * 5.0, p3 = rng.nextDouble() * .pi * 2
            let fb1 = 2.6 + rng.nextDouble() * 2.4, pb1 = rng.nextDouble() * .pi * 2
            let fb2 = 6.0 + rng.nextDouble() * 4.0, pb2 = rng.nextDouble() * .pi * 2

            let step: CGFloat = 2
            var ptsTop: [CGPoint] = []
            var ptsBot: [CGPoint] = []
            var x: CGFloat = 0
            while x <= w {
                let cx = min(w, x)
                let t = Double(cx / w)
                let env = pow(sin(t * .pi), 0.55)
                let u = t * .pi
                let hillTop = 0.52 * (0.5 + 0.5 * sin(u * f1 + p1))
                    + 0.32 * (0.5 + 0.5 * sin(u * f2 + p2))
                    + 0.16 * (0.5 + 0.5 * sin(u * f3 + p3))
                let undulBot = 0.62 * (0.5 + 0.5 * sin(u * fb1 + pb1))
                    + 0.38 * (0.5 + 0.5 * cos(u * fb2 + pb2))

                let ty: Double
                let by: Double
                if isHeroStyle {
                    ty = 0
                    by = 3.2 + (3.8 + Double(moundAmp) * 1.15 * (0.35 + 0.65 * hillTop) + 2.2 * undulBot) * env
                } else {
                    let rim = Double(baseY)
                    ty = rim - (1.2 + Double(moundAmp) * (0.55 + 0.8 * hillTop)) * env
                    by = rim + (0.7 + 2.3 * undulBot) * env
                }
                ptsTop.append(CGPoint(x: cx, y: CGFloat(ty)))
                ptsBot.append(CGPoint(x: cx, y: CGFloat(by)))
                x += step
            }
            if let lastTop = ptsTop.last, lastTop.x < w {
                ptsTop.append(CGPoint(x: w, y: isHeroStyle ? 0 : baseY))
                ptsBot.append(CGPoint(x: w, y: isHeroStyle ? 3.2 : baseY))
            }
            guard !ptsTop.isEmpty else { return }

            var silhouette = Path()
            silhouette.move(to: ptsTop[0])
            for pt in ptsTop.dropFirst() { silhouette.addLine(to: pt) }
            for pt in ptsBot.reversed() { silhouette.addLine(to: pt) }
            silhouette.closeSubpath()

            // 1. Sculpted snow drift fill + cool underside shadow
            let snowGradient = Gradient(stops: [
                .init(color: .white, location: 0.0),
                .init(color: Color(red: 0.933, green: 0.961, blue: 0.996), location: 0.58),
                .init(color: Color(red: 0.749, green: 0.843, blue: 0.941), location: 1.0)
            ])
            context.drawLayer { layerCtx in
                layerCtx.addFilter(.shadow(color: Color(red: 0.027, green: 0.063, blue: 0.133, opacity: 0.46), radius: 3, x: 0, y: 1.5))
                layerCtx.fill(
                    silhouette,
                    with: .linearGradient(snowGradient, startPoint: .zero, endPoint: CGPoint(x: 0, y: baseY + moundAmp + 4))
                )
            }

            // 2. Clipped internal radial pillow highlights + frost speckles
            context.drawLayer { layerCtx in
                layerCtx.clip(to: silhouette)
                let puffCount = max(10, min(200, Int((w / 11.0).rounded())))
                for i in 0..<puffCount {
                    let frac = (Double(i) + 0.5) / Double(puffCount)
                    let idx = min(ptsTop.count - 1, Int(frac * Double(ptsTop.count - 1)))
                    let px = ptsTop[idx].x + CGFloat((rng.nextDouble() - 0.5) * 4.0)
                    let py = ptsTop[idx].y + (ptsBot[idx].y - ptsTop[idx].y) * CGFloat(0.28 + rng.nextDouble() * 0.28)
                    let pr = CGFloat(4.0 + rng.nextDouble() * (isHeroStyle ? 7.5 : 4.5))
                    let puffGrad = Gradient(stops: [
                        .init(color: .white.opacity(0.85), location: 0.0),
                        .init(color: Color(red: 0.945, green: 0.973, blue: 1.0).opacity(0.35), location: 0.6),
                        .init(color: Color(red: 0.863, green: 0.925, blue: 0.988).opacity(0.0), location: 1.0)
                    ])
                    let rect = CGRect(x: px - pr, y: py - pr, width: pr * 2, height: pr * 2)
                    layerCtx.fill(
                        Path(ellipseIn: rect),
                        with: .radialGradient(puffGrad, center: CGPoint(x: px, y: py - pr * 0.2), startRadius: 0.4, endRadius: pr)
                    )
                }

                let grainCount = max(24, min(360, Int((w * 0.30).rounded())))
                for _ in 0..<grainCount {
                    let idx = Int(rng.nextDouble() * Double(ptsTop.count)) % ptsTop.count
                    let gx = ptsTop[idx].x + CGFloat((rng.nextDouble() - 0.5) * 2.0)
                    let gy = ptsTop[idx].y + CGFloat(rng.nextDouble()) * max(1, ptsBot[idx].y - ptsTop[idx].y)
                    let gr = CGFloat(0.55 + rng.nextDouble() * 1.1)
                    let isWhite = rng.nextDouble() > 0.35
                    let col = isWhite
                        ? Color.white.opacity(0.38 + rng.nextDouble() * 0.52)
                        : Color(red: 0.729, green: 0.863, blue: 0.973).opacity(0.28 + rng.nextDouble() * 0.36)
                    layerCtx.fill(Path(ellipseIn: CGRect(x: gx - gr, y: gy - gr, width: gr * 2, height: gr * 2)), with: .color(col))
                }
            }

            // 3. Delicate upper rim frost highlight
            var rimPath = Path()
            rimPath.move(to: CGPoint(x: ptsTop[0].x, y: ptsTop[0].y + 0.4))
            for pt in ptsTop.dropFirst() {
                rimPath.addLine(to: CGPoint(x: pt.x, y: pt.y + 0.4))
            }
            context.stroke(rimPath, with: .color(.white.opacity(0.88)), lineWidth: 0.9)

            // 4. Slender translucent glass icicles (Hero & Banner)
            if showIcicles && w >= 400 {
                let icCount = min(7, max(5, Int((w / 210.0).rounded())))
                for k in 0..<icCount {
                    let frac = (Double(k) + 0.5 + (rng.nextDouble() - 0.5) * 0.32) / Double(icCount)
                    let ix = w * CGFloat(0.07 + frac * 0.86)
                    let idx = min(ptsBot.count - 1, max(0, Int(((ix / w) * CGFloat(ptsBot.count - 1)).rounded())))
                    let topY = max(3, ptsBot[idx].y - 1.5)
                    let len = CGFloat(7.0 + rng.nextDouble() * 9.0)
                    let tipY = min(h - 1.5, topY + len)
                    let bw = CGFloat(1.4 + rng.nextDouble() * 0.9)

                    var icicle = Path()
                    icicle.move(to: CGPoint(x: ix - bw, y: topY))
                    icicle.addQuadCurve(
                        to: CGPoint(x: ix - 0.55, y: tipY - 0.8),
                        control: CGPoint(x: ix - bw * 0.52, y: topY + len * 0.55)
                    )
                    icicle.addArc(
                        center: CGPoint(x: ix, y: tipY - 0.8),
                        radius: 0.55,
                        startAngle: .degrees(180),
                        endAngle: .degrees(0),
                        clockwise: false
                    )
                    icicle.addQuadCurve(
                        to: CGPoint(x: ix + bw, y: topY),
                        control: CGPoint(x: ix + bw * 0.52, y: topY + len * 0.55)
                    )
                    icicle.closeSubpath()

                    let icGrad = Gradient(stops: [
                        .init(color: Color(red: 0.925, green: 0.973, blue: 1.0, opacity: 0.82), location: 0.0),
                        .init(color: Color(red: 0.804, green: 0.925, blue: 1.0, opacity: 0.48), location: 0.55),
                        .init(color: Color(red: 0.729, green: 0.902, blue: 0.992, opacity: 0.16), location: 1.0)
                    ])
                    context.drawLayer { layerCtx in
                        layerCtx.addFilter(.shadow(color: Color(red: 0.027, green: 0.063, blue: 0.133, opacity: 0.32), radius: 1.5, x: 0, y: 0.8))
                        layerCtx.fill(icicle, with: .linearGradient(icGrad, startPoint: CGPoint(x: ix, y: topY), endPoint: CGPoint(x: ix, y: tipY)))
                    }

                    var hi = Path()
                    hi.move(to: CGPoint(x: ix - bw * 0.42, y: topY + 0.8))
                    hi.addQuadCurve(
                        to: CGPoint(x: ix - 0.12, y: tipY - 1.8),
                        control: CGPoint(x: ix - bw * 0.18, y: topY + len * 0.5)
                    )
                    context.stroke(hi, with: .color(.white.opacity(0.68)), style: StrokeStyle(lineWidth: 0.65, lineCap: .round))
                }
            }
        }
        .allowsHitTesting(false)
    }
}

private struct SeasonalParticleSeed {
    let xFrac: Double
    let yFrac: Double
    let speedY: Double
    let driftX: Double
    let swayAmp: Double
    let swayFreq: Double
    let phase: Double
    let size: Double
    let alpha: Double
    let layer: Int
    let variant: Int
}

struct SeasonalParticlesOverlay: View {
    let season: SeasonalKey
    let paused: Bool

    private let seeds: [SeasonalParticleSeed] = (0..<24).map { idx in
        var rng = SeededSnowRNG(seed: "particle-\(idx)")
        let layer = idx < 10 ? 0 : (idx >= 20 ? 2 : 1)
        return SeasonalParticleSeed(
            xFrac: rng.nextDouble(),
            yFrac: rng.nextDouble(),
            speedY: 16 + rng.nextDouble() * 18,
            driftX: (rng.nextDouble() - 0.45) * 12,
            swayAmp: 8 + rng.nextDouble() * 14,
            swayFreq: 0.45 + rng.nextDouble() * 0.7,
            phase: rng.nextDouble() * .pi * 2,
            size: layer == 0 ? (3.5 + rng.nextDouble() * 2.2) : (layer == 2 ? (12 + rng.nextDouble() * 8) : (6.5 + rng.nextDouble() * 4.5)),
            alpha: layer == 0 ? 0.28 : (layer == 2 ? 0.16 : 0.62),
            layer: layer,
            variant: idx % 2
        )
    }

    var body: some View {
        TimelineView(.animation(minimumInterval: 1.0 / 60.0, paused: paused)) { timeline in
            Canvas { context, size in
                guard !paused, size.width > 10, size.height > 10 else { return }
                let t = timeline.date.timeIntervalSinceReferenceDate
                let w = Double(size.width)
                let h = Double(size.height)
                let rising = (season == .midautumn || season == .hungkings || season == .nationalday)

                for p in seeds {
                    let speed = rising ? -p.speedY * 0.75 : p.speedY
                    let rawY = p.yFrac * (h + 40) + t * speed
                    let wrappedY = ((rawY.truncatingRemainder(dividingBy: h + 40)) + (h + 40)).truncatingRemainder(dividingBy: h + 40) - 20
                    let rawX = p.xFrac * w + t * p.driftX + sin(t * p.swayFreq + p.phase) * p.swayAmp
                    let wrappedX = ((rawX.truncatingRemainder(dividingBy: w + 40)) + (w + 40)).truncatingRemainder(dividingBy: w + 40) - 20
                    let shimmer = 0.75 + 0.25 * sin(t * 2.2 + p.phase)
                    let alpha = p.alpha * shimmer
                    let s = p.size

                    switch season {
                    case .christmas:
                        let r = s * 0.55
                        let center = CGPoint(x: wrappedX, y: wrappedY)
                        let grad = Gradient(stops: [
                            .init(color: .white.opacity(alpha), location: 0.0),
                            .init(color: Color(red: 0.86, green: 0.93, blue: 1.0, opacity: alpha * 0.42), location: 0.45),
                            .init(color: Color(red: 0.86, green: 0.93, blue: 1.0, opacity: 0.0), location: 1.0)
                        ])
                        context.fill(
                            Path(ellipseIn: CGRect(x: wrappedX - r, y: wrappedY - r, width: r * 2, height: r * 2)),
                            with: .radialGradient(grad, center: center, startRadius: 0, endRadius: r)
                        )
                    case .newyear:
                        let twinkle = 0.35 + 0.65 * max(0, sin(t * 3.1 + p.phase))
                        let col = p.variant == 0 ? Color(hex: "#fde047") : Color(hex: "#38bdf8")
                        let r = s * 0.42
                        context.fill(
                            Path(ellipseIn: CGRect(x: wrappedX - r, y: wrappedY - r, width: r * 2, height: r * 2)),
                            with: .color(col.opacity(alpha * twinkle))
                        )
                    case .tet:
                        let col = p.variant == 0 ? Color(hex: "#fde047") : Color(hex: "#fda4af")
                        context.fill(
                            Path(ellipseIn: CGRect(x: wrappedX - s * 0.35, y: wrappedY - s * 0.55, width: s * 0.7, height: s * 1.1)),
                            with: .color(col.opacity(alpha))
                        )
                    case .valentine:
                        let col = p.variant == 0 ? Color(hex: "#fb7185") : Color(hex: "#f43f5e")
                        context.fill(
                            Path(ellipseIn: CGRect(x: wrappedX - s * 0.35, y: wrappedY - s * 0.55, width: s * 0.7, height: s * 1.1)),
                            with: .color(col.opacity(alpha))
                        )
                    case .hungkings:
                        let col = Color(hex: "#fde68a")
                        let r = s * 0.5
                        context.fill(
                            Path(ellipseIn: CGRect(x: wrappedX - r, y: wrappedY - r, width: r * 2, height: r * 2)),
                            with: .color(col.opacity(alpha * 0.75))
                        )
                    case .reunification:
                        let col = p.variant == 0 ? Color(hex: "#fde047") : Color(hex: "#ef4444")
                        context.fill(
                            Path(CGRect(x: wrappedX - s * 0.45, y: wrappedY - s * 0.22, width: s * 0.9, height: s * 0.44)),
                            with: .color(col.opacity(alpha))
                        )
                    case .nationalday:
                        let col = p.variant == 0 ? Color(hex: "#fef08a") : Color(hex: "#fda4af")
                        context.fill(
                            Path(ellipseIn: CGRect(x: wrappedX - s * 0.34, y: wrappedY - s * 0.55, width: s * 0.68, height: s * 1.1)),
                            with: .color(col.opacity(alpha))
                        )
                    case .midautumn:
                        let pulse = 0.45 + 0.55 * max(0, sin(t * 3.6 + p.phase))
                        let col = p.variant == 0 ? Color(hex: "#fef08a") : Color(hex: "#fb923c")
                        let r = s * 0.55
                        context.fill(
                            Path(ellipseIn: CGRect(x: wrappedX - r, y: wrappedY - r, width: r * 2, height: r * 2)),
                            with: .color(col.opacity(alpha * pulse))
                        )
                    case .halloween:
                        let col = p.variant == 0 ? Color(hex: "#fb923c") : Color(hex: "#a855f7")
                        let r = s * 0.45
                        context.fill(
                            Path(ellipseIn: CGRect(x: wrappedX - r, y: wrappedY - r, width: r * 2, height: r * 2)),
                            with: .color(col.opacity(alpha))
                        )
                    }
                }
            }
        }
        .allowsHitTesting(false)
    }
}

struct SeasonalGreetingBannerView: View {
    let meta: SeasonMeta
    let totalCount: Int
    @Binding var isExpanded: Bool
    let onRandomPick: () -> Void
    @Environment(\.colorScheme) private var colorScheme

    var body: some View {
        let accent = Color(hex: meta.accentHex)
        let gold = Color(hex: meta.goldHex)
        let isLight = ManiFlixTheme.isLight(colorScheme)

        ZStack(alignment: .top) {
            RoundedRectangle(cornerRadius: 16, style: .continuous)
                .fill(
                    LinearGradient(
                        colors: [
                            accent.opacity(isLight ? 0.20 : 0.28),
                            isLight ? Color.white.opacity(0.86) : Color(red: 0.06, green: 0.065, blue: 0.095).opacity(0.92)
                        ],
                        startPoint: .topLeading,
                        endPoint: .bottomTrailing
                    )
                )
                .overlay(
                    RoundedRectangle(cornerRadius: 16, style: .continuous)
                        .strokeBorder(accent.opacity(0.42), lineWidth: 1)
                )

            HStack(alignment: .center, spacing: 14) {
                VStack(alignment: .leading, spacing: 6) {
                    Text(meta.badge)
                        .font(.system(size: 10.5, weight: .heavy))
                        .tracking(0.6)
                        .foregroundColor(isLight ? accent : gold)
                        .padding(.horizontal, 10)
                        .padding(.vertical, 3.5)
                        .background(accent.opacity(0.18))
                        .overlay(Capsule().strokeBorder(accent.opacity(0.42), lineWidth: 0.8))
                        .clipShape(Capsule())

                    HStack(spacing: 9) {
                        RoundedRectangle(cornerRadius: 2)
                            .fill(accent)
                            .frame(width: 4, height: 18)
                        Text(meta.title)
                            .font(.system(size: 18, weight: .bold))
                            .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                    }

                    Text(meta.desc)
                        .font(.caption)
                        .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                }

                Spacer(minLength: 8)

                HStack(spacing: 10) {
                    Button {
                        withAnimation(.easeInOut(duration: 0.22)) {
                            isExpanded.toggle()
                        }
                    } label: {
                        HStack(spacing: 6) {
                            Image(systemName: isExpanded ? "rectangle.compress.vertical" : "square.grid.2x2")
                            Text(isExpanded ? "Thu gọn 1 hàng" : "Xem tất cả (\(totalCount))")
                        }
                        .font(.caption.weight(.semibold))
                        .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                        .padding(.horizontal, 13)
                        .padding(.vertical, 8.5)
                    }
                    .buttonStyle(.plain)
                    .adaptiveGlassCapsule(interactive: true)

                    Button(action: onRandomPick) {
                        HStack(spacing: 6) {
                            Image(systemName: "shuffle")
                            Text(meta.randomLabel)
                        }
                        .font(.caption.weight(.bold))
                        .foregroundColor(Color(hex: meta.accentHex).luminance > 0.55 ? Color(hex: "#0a0a0c") : .white)
                        .padding(.horizontal, 15)
                        .padding(.vertical, 8.5)
                        .background(accent)
                        .clipShape(Capsule())
                    }
                    .buttonStyle(.plain)
                    .overlay(alignment: .top) {
                        if meta.key == .christmas {
                            SeasonalSnowCapView(
                                slotSeed: "btn-random-season",
                                height: 13,
                                baseY: 7,
                                moundAmp: 3.0,
                                showIcicles: false,
                                isHeroStyle: false
                            )
                            .padding(.horizontal, 8)
                            .offset(y: -5)
                        }
                    }
                }
            }
            .padding(.horizontal, 22)
            .padding(.vertical, 18)

            if meta.key == .christmas {
                SeasonalSnowCapView(
                    slotSeed: "seasonal-banner",
                    height: 28,
                    baseY: 7,
                    moundAmp: 4.2,
                    showIcicles: true,
                    isHeroStyle: true
                )
                .padding(.horizontal, 14)
            }
        }
        .clipShape(RoundedRectangle(cornerRadius: 16, style: .continuous))
        .shadow(color: Color.black.opacity(0.28), radius: 14, x: 0, y: 8)
        .padding(.horizontal, 18)
    }
}

struct InfiniteLoopMovieRow: View {
    let items: [MovieItem]
    let cardWidth: CGFloat
    let isCompact: Bool
    @State private var startIndex: Int = 0
    @Environment(\.colorScheme) private var colorScheme

    private var uniqueItems: [MovieItem] {
        var seen = Set<String>()
        var out: [MovieItem] = []
        for m in items where !m.slug.isEmpty {
            if seen.insert(m.slug).inserted { out.append(m) }
        }
        return out
    }

    private func orderedItems(from source: [MovieItem]) -> [MovieItem] {
        let n = source.count
        guard n > 0 else { return [] }
        let safeStart = ((startIndex % n) + n) % n
        return (0..<n).map { source[(safeStart + $0) % n] }
    }

    private func step(_ delta: Int, count n: Int) {
        guard n > 1 else { return }
        let stepSize = isCompact ? 1 : min(2, max(1, n - 1))
        withAnimation(.spring(response: 0.34, dampingFraction: 0.86)) {
            startIndex = ((startIndex + delta * stepSize) % n + n) % n
        }
    }

    var body: some View {
        let source = uniqueItems
        let display = orderedItems(from: source)

        ZStack {
            ScrollView(.horizontal, showsIndicators: false) {
                HStack(alignment: .top, spacing: 12) {
                    ForEach(display) { movie in
                        NavigationLink(destination: MovieDetailView(slug: movie.slug, seedMovie: movie)) {
                            MoviePosterCard(movie: movie)
                                .frame(width: cardWidth)
                        }
                        .buttonStyle(.plain)
                    }
                }
                .padding(.horizontal, 18)
            }

            if source.count > 1 {
                HStack {
                    Button {
                        step(-1, count: source.count)
                    } label: {
                        Image(systemName: "chevron.left")
                            .font(.system(size: 13, weight: .bold))
                            .foregroundColor(.white)
                            .frame(width: 34, height: 34)
                            .background(Color.black.opacity(0.68))
                            .clipShape(Circle())
                            .overlay(Circle().strokeBorder(Color.white.opacity(0.28), lineWidth: 0.9))
                    }
                    .buttonStyle(.plain)
                    .help("Trước")

                    Spacer()

                    Button {
                        step(1, count: source.count)
                    } label: {
                        Image(systemName: "chevron.right")
                            .font(.system(size: 13, weight: .bold))
                            .foregroundColor(.white)
                            .frame(width: 34, height: 34)
                            .background(Color.black.opacity(0.68))
                            .clipShape(Circle())
                            .overlay(Circle().strokeBorder(Color.white.opacity(0.28), lineWidth: 0.9))
                    }
                    .buttonStyle(.plain)
                    .help("Tiếp")
                }
                .padding(.horizontal, 12)
                .padding(.bottom, 34)
            }
        }
    }
}
