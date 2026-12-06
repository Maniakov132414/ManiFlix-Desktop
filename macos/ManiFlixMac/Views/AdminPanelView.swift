import SwiftUI

enum AdminSectionTab: String, CaseIterable, Identifiable {
    case notify = "Thông báo"
    case users = "Người dùng"
    case comments = "Bình luận"
    case ads = "QC & Mốc cắt"
    case system = "Hệ thống"

    var id: String { rawValue }
}

struct AdminPanelView: View {
    @ObservedObject private var appState = AppState.shared
    @ObservedObject private var prefs = AppPreferences.shared
    @Environment(\.colorScheme) private var colorScheme

    @State private var activeTab: AdminSectionTab = .notify
    @State private var isLoading = false
    @State private var errorMsg: String?

    @State private var announcements: [AnnouncementItem] = []
    @State private var notifLevel: String = "info"
    @State private var notifTitle: String = ""
    @State private var notifMessage: String = ""
    @State private var notifLink: String = ""

    @State private var users: [AdminUserItem] = []
    @State private var comments: [MovieCommentItem] = []
    @State private var reports: [AdminReportItem] = []
    @State private var markers: [AdminMarkerItem] = []
    @State private var systemInfo: AdminSystemResponse?

    @State private var mkSlug: String = ""
    @State private var mkEp: String = ""
    @State private var mkType: String = "ad"
    @State private var mkLabel: String = ""
    @State private var mkStart: String = ""
    @State private var mkEnd: String = ""

    var body: some View {
        ZStack(alignment: .top) {
            ManiFlixTheme.background(scheme: colorScheme).ignoresSafeArea()

            if !appState.isAdmin {
                VStack(spacing: 12) {
                    Image(systemName: "lock.shield")
                        .font(.largeTitle)
                        .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                    Text("Bạn không có quyền truy cập khu vực này.")
                        .font(.subheadline)
                        .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                }
                .frame(maxWidth: .infinity, maxHeight: .infinity)
            } else {
                ScrollView {
                    VStack(alignment: .leading, spacing: 14) {
                        headerBar
                        tabBar

                        if isLoading {
                            ProgressView()
                                .tint(prefs.currentAccentColor)
                                .frame(maxWidth: .infinity)
                                .padding(.vertical, 36)
                        } else if let err = errorMsg {
                            VStack(alignment: .leading, spacing: 8) {
                                Text(err).font(.caption).foregroundColor(.red)
                                Button("Thử lại") { Task { await loadCurrentTab() } }
                                    .buttonStyle(.borderedProminent)
                                    .tint(prefs.currentAccentColor)
                            }
                            .padding(14)
                            .frame(maxWidth: .infinity, alignment: .leading)
                            .adaptiveGlassCard(cornerRadius: 14)
                        } else {
                            tabBody
                        }
                    }
                    .padding(18)
                }
            }
        }
        .navigationTitle("Quản trị hệ thống")
        .task(id: activeTab) {
            if appState.isAdmin {
                await loadCurrentTab()
            }
        }
    }

    private var headerBar: some View {
        HStack {
            Label("Quản trị hệ thống", systemImage: "shield.lefthalf.filled")
                .font(.title3.weight(.bold))
                .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
            Spacer()
            Button {
                Task { await loadCurrentTab() }
            } label: {
                Label("Làm mới", systemImage: "arrow.clockwise")
                    .font(.caption.weight(.semibold))
                    .padding(.horizontal, 12)
                    .padding(.vertical, 7)
            }
            .buttonStyle(.plain)
            .adaptiveGlassCard(cornerRadius: 10, interactive: true)
        }
    }

    private var tabBar: some View {
        ScrollView(.horizontal, showsIndicators: false) {
            HStack(spacing: 8) {
                ForEach(AdminSectionTab.allCases) { tab in
                    let isSel = activeTab == tab
                    Button {
                        activeTab = tab
                    } label: {
                        Text(tab.rawValue)
                            .font(.caption.weight(.bold))
                            .foregroundColor(isSel ? prefs.currentAccentInk : ManiFlixTheme.primaryText(colorScheme))
                            .padding(.horizontal, 13)
                            .padding(.vertical, 8)
                            .background(
                                RoundedRectangle(cornerRadius: 10, style: .continuous)
                                    .fill(isSel ? prefs.currentAccentColor : ManiFlixTheme.cardFill(colorScheme))
                            )
                            .overlay(
                                RoundedRectangle(cornerRadius: 10, style: .continuous)
                                    .strokeBorder(isSel ? prefs.currentAccentColor : ManiFlixTheme.cardStroke(colorScheme), lineWidth: 0.7)
                            )
                    }
                    .buttonStyle(.plain)
                }
            }
        }
    }

    @ViewBuilder
    private var tabBody: some View {
        switch activeTab {
        case .notify: notifySection
        case .users: usersSection
        case .comments: commentsSection
        case .ads: adsSection
        case .system: systemSection
        }
    }

    // MARK: - 1. Thông báo

    private var notifySection: some View {
        VStack(alignment: .leading, spacing: 12) {
            VStack(alignment: .leading, spacing: 10) {
                Text("Đăng thông báo toàn hệ thống")
                    .font(.subheadline.weight(.bold))
                    .foregroundColor(ManiFlixTheme.primaryText(colorScheme))

                HStack(spacing: 10) {
                    Picker("Mức độ", selection: $notifLevel) {
                        Text("Thông tin").tag("info")
                        Text("Quan trọng").tag("important")
                        Text("Cảnh báo").tag("warn")
                        Text("Bảo trì").tag("maintenance")
                    }
                    .frame(width: 170)

                    TextField("Tiêu đề ngắn (tùy chọn)", text: $notifTitle)
                        .textFieldStyle(.plain)
                        .padding(.horizontal, 10)
                        .padding(.vertical, 7)
                        .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(ManiFlixTheme.cardFill(colorScheme)))
                        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(ManiFlixTheme.cardStroke(colorScheme), lineWidth: 0.7))
                }

                TextField("Nhập nội dung thông báo gửi tới Web & App...", text: $notifMessage, axis: .vertical)
                    .textFieldStyle(.plain)
                    .lineLimit(2...4)
                    .padding(.horizontal, 10)
                    .padding(.vertical, 8)
                    .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(ManiFlixTheme.cardFill(colorScheme)))
                    .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(ManiFlixTheme.cardStroke(colorScheme), lineWidth: 0.7))

                HStack(spacing: 10) {
                    TextField("Link đính kèm (tùy chọn)", text: $notifLink)
                        .textFieldStyle(.plain)
                        .padding(.horizontal, 10)
                        .padding(.vertical, 8)
                        .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(ManiFlixTheme.cardFill(colorScheme)))
                        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(ManiFlixTheme.cardStroke(colorScheme), lineWidth: 0.7))

                    Button {
                        Task { await sendAnnouncement() }
                    } label: {
                        Text("Phát thông báo")
                            .font(.caption.weight(.bold))
                            .foregroundColor(prefs.currentAccentInk)
                            .padding(.horizontal, 14)
                            .padding(.vertical, 9)
                            .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(prefs.currentAccentColor))
                    }
                    .buttonStyle(.plain)
                    .disabled(notifMessage.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty)
                }
            }
            .padding(14)
            .adaptiveGlassCard(cornerRadius: 14)

            if announcements.isEmpty {
                emptyRow("Chưa có thông báo nào.")
            } else {
                ForEach(announcements) { item in
                    HStack(spacing: 12) {
                        VStack(alignment: .leading, spacing: 4) {
                            HStack(spacing: 6) {
                                Text(item.active == true ? "ĐANG BẬT" : "ĐÃ TẮT")
                                    .font(.system(size: 10, weight: .bold))
                                    .foregroundColor(item.active == true ? .green : .secondary)
                                    .padding(.horizontal, 7)
                                    .padding(.vertical, 2)
                                    .background(RoundedRectangle(cornerRadius: 8, style: .continuous).fill((item.active == true ? Color.green : Color.secondary).opacity(0.16)))
                                Text((item.level ?? "info").uppercased())
                                    .font(.caption2.weight(.semibold))
                                    .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            }
                            if let title = item.title, !title.isEmpty {
                                Text(title).font(.subheadline.weight(.semibold))
                            }
                            Text(item.message)
                                .font(.caption)
                                .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                        }
                        Spacer()
                        HStack(spacing: 6) {
                            smallActionBtn(item.active == true ? "Tắt" : "Bật") {
                                Task {
                                    _ = try? await ManiFlixAPI.shared.toggleAdminAnnouncement(token: appState.authToken, id: item.id)
                                    await loadCurrentTab()
                                }
                            }
                            smallActionBtn("Xóa", isDanger: true) {
                                Task {
                                    _ = try? await ManiFlixAPI.shared.deleteAdminAnnouncement(token: appState.authToken, id: item.id)
                                    await loadCurrentTab()
                                }
                            }
                        }
                    }
                    .padding(12)
                    .adaptiveGlassCard(cornerRadius: 14)
                }
            }
        }
    }

    // MARK: - 2. Người dùng

    private var usersSection: some View {
        VStack(alignment: .leading, spacing: 8) {
            if users.isEmpty {
                emptyRow("Chưa có tài khoản nào.")
            } else {
                ForEach(users) { u in
                    HStack(spacing: 10) {
                        VStack(alignment: .leading, spacing: 3) {
                            HStack(spacing: 6) {
                                Text(u.displayName ?? u.username).font(.subheadline.weight(.bold))
                                Text("@\(u.username)").font(.caption).foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                                if u.isSuperAdmin == true {
                                    badgeTag("SUPER ADMIN", color: prefs.currentAccentColor)
                                } else if u.isAdmin == true {
                                    badgeTag("ADMIN", color: .orange)
                                }
                                if u.commentBanned == true { badgeTag("Khóa BL", color: .red) }
                                if u.banned == true { badgeTag("Khóa TK", color: .red) }
                            }
                        }
                        Spacer()
                        if u.isSuperAdmin == true {
                            Text("Cố định").font(.caption).foregroundColor(.secondary)
                        } else {
                            HStack(spacing: 6) {
                                smallActionBtn(u.isAdmin == true ? "Hạ quyền" : "Cấp Admin") {
                                    Task {
                                        _ = try? await ManiFlixAPI.shared.setAdminUserRole(token: appState.authToken, username: u.username, isAdmin: !(u.isAdmin == true))
                                        await loadCurrentTab()
                                    }
                                }
                                smallActionBtn(u.commentBanned == true ? "Mở BL" : "Khóa BL") {
                                    Task {
                                        _ = try? await ManiFlixAPI.shared.setAdminUserStatus(token: appState.authToken, username: u.username, commentBanned: !(u.commentBanned == true))
                                        await loadCurrentTab()
                                    }
                                }
                                smallActionBtn(u.banned == true ? "Mở TK" : "Khóa TK", isDanger: true) {
                                    Task {
                                        _ = try? await ManiFlixAPI.shared.setAdminUserStatus(token: appState.authToken, username: u.username, banned: !(u.banned == true))
                                        await loadCurrentTab()
                                    }
                                }
                            }
                        }
                    }
                    .padding(12)
                    .adaptiveGlassCard(cornerRadius: 14)
                }
            }
        }
    }

    // MARK: - 3. Bình luận

    private var commentsSection: some View {
        VStack(alignment: .leading, spacing: 8) {
            if comments.isEmpty {
                emptyRow("Chưa có bình luận nào.")
            } else {
                ForEach(comments) { c in
                    HStack(alignment: .top, spacing: 10) {
                        VStack(alignment: .leading, spacing: 3) {
                            HStack(spacing: 6) {
                                Text(c.author ?? "Khán giả").font(.caption.weight(.bold))
                                Text("• \(c.slug ?? "")").font(.caption2).foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            }
                            Text(c.text)
                                .font(.subheadline)
                                .foregroundColor(ManiFlixTheme.primaryText(colorScheme))
                        }
                        Spacer()
                        smallActionBtn("Xóa", isDanger: true) {
                            Task {
                                _ = try? await ManiFlixAPI.shared.deleteAdminComment(token: appState.authToken, slug: c.slug ?? "", id: c.id)
                                await loadCurrentTab()
                            }
                        }
                    }
                    .padding(12)
                    .adaptiveGlassCard(cornerRadius: 14)
                }
            }
        }
    }

    // MARK: - 4. QC & Mốc cắt

    private var adsSection: some View {
        VStack(alignment: .leading, spacing: 14) {
            VStack(alignment: .leading, spacing: 8) {
                Text("Báo cáo QC chờ duyệt (\(reports.count))")
                    .font(.subheadline.weight(.bold))
                if reports.isEmpty {
                    Text("Không có báo cáo QC nào đang chờ duyệt.")
                        .font(.caption)
                        .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                } else {
                    ForEach(reports) { r in
                        HStack(spacing: 10) {
                            VStack(alignment: .leading, spacing: 2) {
                                Text("\(r.slug) • Tập \(r.ep?.value ?? "1")").font(.subheadline.weight(.semibold))
                                Text("\(Int(r.start ?? 0))s – \(Int(r.end ?? 0))s (\(r.label ?? "QC"))")
                                    .font(.caption)
                                    .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            }
                            Spacer()
                            smallActionBtn("Duyệt", isPrimary: true) {
                                Task {
                                    _ = try? await ManiFlixAPI.shared.actOnAdminReport(token: appState.authToken, id: r.id, action: "approve")
                                    appState.showBanner("Đã duyệt mốc cắt QC!")
                                    await loadCurrentTab()
                                }
                            }
                            smallActionBtn("Từ chối", isDanger: true) {
                                Task {
                                    _ = try? await ManiFlixAPI.shared.actOnAdminReport(token: appState.authToken, id: r.id, action: "reject")
                                    await loadCurrentTab()
                                }
                            }
                        }
                        .padding(10)
                        .background(RoundedRectangle(cornerRadius: 12, style: .continuous).fill(ManiFlixTheme.cardFill(colorScheme)))
                    }
                }
            }
            .padding(14)
            .adaptiveGlassCard(cornerRadius: 14)

            VStack(alignment: .leading, spacing: 10) {
                Text("Thêm Mốc Cắt QC / Intro")
                    .font(.subheadline.weight(.bold))
                HStack(spacing: 8) {
                    adminInput("Slug phim", text: $mkSlug)
                    adminInput("Tập", text: $mkEp)
                    Picker("Loại", selection: $mkType) {
                        Text("QC (Ad)").tag("ad")
                        Text("Intro").tag("intro")
                        Text("Outro").tag("outro")
                    }
                    .frame(width: 120)
                }
                HStack(spacing: 8) {
                    adminInput("Nhãn", text: $mkLabel)
                    adminInput("Bắt đầu (s)", text: $mkStart)
                    adminInput("Kết thúc (s)", text: $mkEnd)
                    Button {
                        Task { await submitMarker() }
                    } label: {
                        Text("Thêm")
                            .font(.caption.weight(.bold))
                            .foregroundColor(prefs.currentAccentInk)
                            .padding(.horizontal, 14)
                            .padding(.vertical, 8)
                            .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(prefs.currentAccentColor))
                    }
                    .buttonStyle(.plain)
                }
            }
            .padding(14)
            .adaptiveGlassCard(cornerRadius: 14)

            VStack(alignment: .leading, spacing: 8) {
                Text("Mốc Ad & Intro đã lưu (\(markers.count))")
                    .font(.subheadline.weight(.bold))
                if markers.isEmpty {
                    Text("Chưa có marker nào.")
                        .font(.caption)
                        .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                } else {
                    ForEach(markers.prefix(60)) { m in
                        HStack(spacing: 8) {
                            VStack(alignment: .leading, spacing: 2) {
                                Text("\(m.slug ?? "") • Tập \(m.ep?.value ?? "1")")
                                    .font(.caption.weight(.bold))
                                Text("\((m.type ?? "ad").uppercased()) • \(Int(m.start ?? 0))s – \(Int(m.end ?? 0))s \(m.label.map { "(\($0))" } ?? "")")
                                    .font(.caption2)
                                    .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
                            }
                            Spacer()
                            smallActionBtn("Xóa", isDanger: true) {
                                Task {
                                    _ = try? await ManiFlixAPI.shared.deleteAdminMarker(
                                        token: appState.authToken,
                                        slug: m.slug ?? "",
                                        ep: m.ep?.value ?? "",
                                        start: m.start ?? 0
                                    )
                                    await loadCurrentTab()
                                }
                            }
                        }
                        .padding(10)
                        .background(RoundedRectangle(cornerRadius: 12, style: .continuous).fill(ManiFlixTheme.cardFill(colorScheme)))
                    }
                }
            }
            .padding(14)
            .adaptiveGlassCard(cornerRadius: 14)
        }
    }

    // MARK: - 5. Hệ thống

    private var systemSection: some View {
        let sys = systemInfo
        let fundOn = sys?.fundBannerEnabled ?? true
        return VStack(alignment: .leading, spacing: 12) {
            LazyVGrid(columns: [GridItem(.flexible()), GridItem(.flexible())], spacing: 10) {
                statCard("Uptime Server", "\(Int((sys?.uptimeSec ?? 0) / 60)) phút")
                statCard("RAM Server", "\(Int(sys?.rssMb ?? 0)) MB")
                statCard("Thành viên", "\(sys?.usersCount ?? 0)")
                statCard("Bình luận", "\(sys?.commentsCount ?? 0)")
            }

            HStack(spacing: 10) {
                Button {
                    Task {
                        _ = try? await ManiFlixAPI.shared.setFundBanner(token: appState.authToken, enabled: !fundOn)
                        await loadCurrentTab()
                    }
                } label: {
                    Text("Banner Góp quỹ: \(fundOn ? "BẬT" : "TẮT")")
                        .font(.subheadline.weight(.semibold))
                        .frame(maxWidth: .infinity)
                        .padding(.vertical, 10)
                }
                .buttonStyle(.plain)
                .adaptiveGlassCard(cornerRadius: 11, interactive: true)

                Button {
                    Task {
                        _ = try? await ManiFlixAPI.shared.clearAdminCache(token: appState.authToken)
                        appState.showBanner("Đã xóa cache phim trên máy chủ!")
                    }
                } label: {
                    Text("Xóa Cache Phim Ngay")
                        .font(.subheadline.weight(.bold))
                        .foregroundColor(prefs.currentAccentInk)
                        .frame(maxWidth: .infinity)
                        .padding(.vertical, 10)
                        .background(RoundedRectangle(cornerRadius: 11, style: .continuous).fill(prefs.currentAccentColor))
                }
                .buttonStyle(.plain)
            }
        }
    }

    // MARK: - Helpers & Actions

    private func statCard(_ label: String, _ value: String) -> some View {
        VStack(alignment: .leading, spacing: 4) {
            Text(label).font(.caption).foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
            Text(value).font(.title3.weight(.bold)).foregroundColor(ManiFlixTheme.primaryText(colorScheme))
        }
        .padding(12)
        .frame(maxWidth: .infinity, alignment: .leading)
        .adaptiveGlassCard(cornerRadius: 14)
    }

    private func emptyRow(_ text: String) -> some View {
        Text(text)
            .font(.caption)
            .foregroundColor(ManiFlixTheme.secondaryText(colorScheme))
            .frame(maxWidth: .infinity)
            .padding(18)
            .adaptiveGlassCard(cornerRadius: 14)
    }

    private func badgeTag(_ title: String, color: Color) -> some View {
        Text(title)
            .font(.system(size: 10, weight: .bold))
            .foregroundColor(color)
            .padding(.horizontal, 6)
            .padding(.vertical, 2)
            .background(RoundedRectangle(cornerRadius: 8, style: .continuous).fill(color.opacity(0.18)))
    }

    private func adminInput(_ placeholder: String, text: Binding<String>) -> some View {
        TextField(placeholder, text: text)
            .textFieldStyle(.plain)
            .font(.caption)
            .padding(.horizontal, 10)
            .padding(.vertical, 7)
            .background(RoundedRectangle(cornerRadius: 10, style: .continuous).fill(ManiFlixTheme.cardFill(colorScheme)))
            .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(ManiFlixTheme.cardStroke(colorScheme), lineWidth: 0.7))
    }

    private func smallActionBtn(_ title: String, isPrimary: Bool = false, isDanger: Bool = false, action: @escaping () -> Void) -> some View {
        Button(action: action) {
            Text(title)
                .font(.caption.weight(.bold))
                .foregroundColor(isPrimary ? prefs.currentAccentInk : (isDanger ? Color.red : ManiFlixTheme.primaryText(colorScheme)))
                .padding(.horizontal, 10)
                .padding(.vertical, 6)
                .background(
                    RoundedRectangle(cornerRadius: 10, style: .continuous)
                        .fill(isPrimary ? prefs.currentAccentColor : (isDanger ? Color.red.opacity(0.15) : ManiFlixTheme.cardFill(colorScheme)))
                )
                .overlay(
                    RoundedRectangle(cornerRadius: 10, style: .continuous)
                        .strokeBorder(isPrimary ? prefs.currentAccentColor : (isDanger ? Color.red.opacity(0.38) : ManiFlixTheme.cardStroke(colorScheme)), lineWidth: 0.7)
                )
        }
        .buttonStyle(.plain)
    }

    private func loadCurrentTab() async {
        guard appState.isAdmin, !appState.authToken.isEmpty else { return }
        isLoading = true
        errorMsg = nil
        do {
            let tok = appState.authToken
            switch activeTab {
            case .notify:
                announcements = try await ManiFlixAPI.shared.fetchAdminAnnouncements(token: tok).announcements ?? []
            case .users:
                users = try await ManiFlixAPI.shared.fetchAdminUsers(token: tok).users ?? []
            case .comments:
                comments = try await ManiFlixAPI.shared.fetchAdminComments(token: tok).comments ?? []
            case .ads:
                async let repTask = ManiFlixAPI.shared.fetchAdminReports(token: tok)
                async let mkTask = ManiFlixAPI.shared.fetchAdminMarkers(token: tok)
                reports = (try? await repTask)?.reports ?? []
                markers = (try? await mkTask)?.markers ?? []
            case .system:
                systemInfo = try await ManiFlixAPI.shared.fetchAdminSystem(token: tok)
            }
        } catch {
            errorMsg = error.localizedDescription
        }
        isLoading = false
    }

    private func sendAnnouncement() async {
        let msg = notifMessage.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !msg.isEmpty else { return }
        do {
            _ = try await ManiFlixAPI.shared.createAdminAnnouncement(
                token: appState.authToken,
                level: notifLevel,
                title: notifTitle.trimmingCharacters(in: .whitespacesAndNewlines),
                message: msg,
                linkUrl: notifLink.trimmingCharacters(in: .whitespacesAndNewlines)
            )
            notifTitle = ""
            notifMessage = ""
            notifLink = ""
            UserDefaults.standard.removeObject(forKey: "mf_dismissed_notice_id")
            await appState.checkActiveAnnouncement(forceShow: true)
            appState.showBanner("Đã phát thông báo!")
            await loadCurrentTab()
        } catch {
            appState.showBanner("Lỗi: \(error.localizedDescription)")
        }
    }

    private func submitMarker() async {
        let slug = mkSlug.trimmingCharacters(in: .whitespacesAndNewlines)
        let ep = mkEp.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !slug.isEmpty, !ep.isEmpty, let s = Double(mkStart), let e = Double(mkEnd) else {
            appState.showBanner("Vui lòng nhập đầy đủ Slug, Tập, Bắt đầu và Kết thúc")
            return
        }
        do {
            _ = try await ManiFlixAPI.shared.createAdminMarker(
                token: appState.authToken,
                slug: slug,
                ep: ep,
                type: mkType,
                start: s,
                end: e,
                label: mkLabel.trimmingCharacters(in: .whitespacesAndNewlines)
            )
            mkSlug = ""; mkEp = ""; mkLabel = ""; mkStart = ""; mkEnd = ""
            appState.showBanner("Đã thêm mốc thời gian!")
            await loadCurrentTab()
        } catch {
            appState.showBanner("Lỗi: \(error.localizedDescription)")
        }
    }
}
