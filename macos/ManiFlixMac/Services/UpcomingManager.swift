import Foundation
import Combine
import UserNotifications

@MainActor
final class UpcomingManager: ObservableObject {
    static let shared = UpcomingManager()

    @Published private(set) var upcoming: [UpcomingItem] = []
    @Published private(set) var updating: [UpcomingItem] = []
    @Published private(set) var available: [UpcomingItem] = []
    @Published private(set) var counts: UpcomingCounts?
    @Published private(set) var reminders: [UpcomingReminderRecord] = []
    @Published private(set) var liveStatuses: [String: UpcomingReminderStatus] = [:]
    @Published private(set) var isLoading = false
    @Published private(set) var errorMessage: String?

    private let remindersKey = "mf_upcoming_reminders_v1"
    private let notifiedKeysStorageKey = "mf_upcoming_notified_keys_v1"
    private var notifiedKeys: Set<String> = []
    private var periodicTask: Task<Void, Never>?

    private init() {
        let ud = UserDefaults.standard
        if let data = ud.data(forKey: remindersKey),
           let decoded = try? JSONDecoder().decode([UpcomingReminderRecord].self, from: data) {
            self.reminders = decoded
        }
        if let keys = ud.array(forKey: notifiedKeysStorageKey) as? [String] {
            self.notifiedKeys = Set(keys)
        }
    }

    func startPeriodicChecks() {
        guard periodicTask == nil else { return }
        periodicTask = Task { [weak self] in
            while !Task.isCancelled {
                try? await Task.sleep(nanoseconds: 5 * 60 * 1_000_000_000)
                guard !Task.isCancelled, let self else { break }
                await self.checkReminders()
            }
        }
    }

    func refresh() async {
        guard !isLoading else { return }
        isLoading = true
        errorMessage = nil
        defer { isLoading = false }

        do {
            let res = try await ManiFlixAPI.shared.fetchUpcoming()
            self.upcoming = res.upcoming ?? []
            self.updating = res.updating ?? []
            self.available = res.available ?? []
            self.counts = res.counts
            await checkReminders()
        } catch {
            self.errorMessage = error.localizedDescription
        }
    }

    func isReminded(id: String) -> Bool {
        reminders.contains(where: { $0.id == id })
    }

    func toggleReminder(for item: UpcomingItem) async {
        if isReminded(id: item.id) {
            reminders.removeAll(where: { $0.id == item.id })
            persistReminders()
            removeScheduledNotification(for: item.id)
            let msg = AppPreferences.shared.tr("Đã hủy nhắc lịch: \(item.resolvedTitle)", "Reminder removed: \(item.resolvedTitle)")
            AppState.shared.showBanner(msg)
            return
        }

        let rec = UpcomingReminderRecord(
            id: item.id,
            title: item.resolvedTitle,
            poster: item.poster ?? "",
            releaseDate: item.releaseDate ?? "",
            category: item.category ?? "movie",
            addedAt: Date().timeIntervalSince1970 * 1000
        )
        reminders.insert(rec, at: 0)
        if reminders.count > 100 {
            reminders = Array(reminders.prefix(100))
        }
        persistReminders()

        let granted = await requestNotificationAuthorization()
        scheduleReleaseDateNotificationIfNeeded(for: item)

        let msg = granted
            ? AppPreferences.shared.tr("Đã đặt nhắc \"\(item.resolvedTitle)\" — sẽ báo ngay khi có phim", "Reminder set for \"\(item.resolvedTitle)\"")
            : AppPreferences.shared.tr("Đã lưu nhắc lịch \"\(item.resolvedTitle)\"", "Saved reminder for \"\(item.resolvedTitle)\"")
        AppState.shared.showBanner(msg)
        await checkReminders()
    }

    func mergedReminderItems() -> [UpcomingItem] {
        var byId: [String: UpcomingItem] = [:]
        for it in upcoming + updating + available {
            byId[it.id] = it
        }
        return reminders.map { rec in
            byId[rec.id] ?? rec.toFallbackUpcomingItem(liveStatus: liveStatuses[rec.id])
        }
    }

    func checkReminders() async {
        guard !reminders.isEmpty else { return }
        do {
            let res = try await ManiFlixAPI.shared.checkUpcomingReminders(items: reminders)
            guard let statuses = res.statuses else { return }
            self.liveStatuses = statuses
            let todayStr = res.today ?? ""
            var notifiedChanged = false

            for rec in reminders {
                guard let st = statuses[rec.id] else { continue }
                let title = (st.title?.isEmpty == false ? st.title! : rec.title)

                if st.lifecycle == "available", let slug = st.availableSlug, !slug.isEmpty {
                    let key = "avail:\(rec.id):\(slug)"
                    if !notifiedKeys.contains(key) {
                        notifiedKeys.insert(key)
                        notifiedChanged = true
                        await deliverLocalNotification(
                            identifier: "mf-up-\(key)",
                            title: AppPreferences.shared.tr("\(title) đã có trên ManiFlix!", "\(title) is now streaming!"),
                            body: AppPreferences.shared.tr("Bấm mở ManiFlix để xem ngay.", "Open ManiFlix to watch now.")
                        )
                    }
                } else if st.daysUntil?.value == 0 {
                    let key = "today:\(rec.id):\(todayStr)"
                    if !notifiedKeys.contains(key) {
                        notifiedKeys.insert(key)
                        notifiedChanged = true
                        await deliverLocalNotification(
                            identifier: "mf-up-\(key)",
                            title: AppPreferences.shared.tr("Hôm nay ra mắt: \(title)", "Releasing today: \(title)"),
                            body: AppPreferences.shared.tr("ManiFlix sẽ báo ngay khi có nguồn xem.", "ManiFlix will alert you once a stream is ready.")
                        )
                    }
                }
            }

            if notifiedChanged {
                persistNotifiedKeys()
            }
        } catch {
            // Keep silent on background reminder check failure
        }
    }

    private func requestNotificationAuthorization() async -> Bool {
        guard Bundle.main.bundleIdentifier != nil else { return false }
        let center = UNUserNotificationCenter.current()
        let settings = await center.notificationSettings()
        switch settings.authorizationStatus {
        case .authorized, .provisional:
            return true
        case .notDetermined:
            return (try? await center.requestAuthorization(options: [.alert, .sound, .badge])) ?? false
        default:
            return false
        }
    }

    private func scheduleReleaseDateNotificationIfNeeded(for item: UpcomingItem) {
        guard Bundle.main.bundleIdentifier != nil,
              let rawDate = item.releaseDate?.trimmingCharacters(in: .whitespacesAndNewlines),
              rawDate.count == 10 else { return }
        let parts = rawDate.split(separator: "-")
        guard parts.count == 3,
              let year = Int(parts[0]),
              let month = Int(parts[1]),
              let day = Int(parts[2]) else { return }

        var comps = DateComponents()
        comps.year = year
        comps.month = month
        comps.day = day
        comps.hour = 9
        comps.minute = 0
        guard let fireDate = Calendar.current.date(from: comps), fireDate > Date() else { return }

        let content = UNMutableNotificationContent()
        content.title = AppPreferences.shared.tr("Hôm nay ra mắt: \(item.resolvedTitle)", "Releasing today: \(item.resolvedTitle)")
        content.body = AppPreferences.shared.tr("Phim bạn đặt nhắc khởi chiếu hôm nay.", "A movie on your reminder list releases today.")
        content.sound = .default

        let trigger = UNCalendarNotificationTrigger(dateMatching: comps, repeats: false)
        let req = UNNotificationRequest(identifier: "mf-upcoming-cal-\(item.id)", content: content, trigger: trigger)
        UNUserNotificationCenter.current().add(req, withCompletionHandler: nil)
    }

    private func removeScheduledNotification(for id: String) {
        guard Bundle.main.bundleIdentifier != nil else { return }
        UNUserNotificationCenter.current().removePendingNotificationRequests(withIdentifiers: ["mf-upcoming-cal-\(id)"])
    }

    private func deliverLocalNotification(identifier: String, title: String, body: String) async {
        guard Bundle.main.bundleIdentifier != nil else { return }
        let center = UNUserNotificationCenter.current()
        let settings = await center.notificationSettings()
        guard settings.authorizationStatus == .authorized || settings.authorizationStatus == .provisional else {
            return
        }
        let content = UNMutableNotificationContent()
        content.title = title
        content.body = body
        content.sound = .default
        let trigger = UNTimeIntervalNotificationTrigger(timeInterval: 1, repeats: false)
        let req = UNNotificationRequest(identifier: identifier, content: content, trigger: trigger)
        try? await center.add(req)
    }

    private func persistReminders() {
        if let data = try? JSONEncoder().encode(reminders) {
            UserDefaults.standard.set(data, forKey: remindersKey)
        }
    }

    private func persistNotifiedKeys() {
        let trimmed = Array(notifiedKeys.prefix(120))
        UserDefaults.standard.set(trimmed, forKey: notifiedKeysStorageKey)
    }
}
