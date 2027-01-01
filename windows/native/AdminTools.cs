using System.Windows;
using System.Windows.Controls;
using System.Text.Json;
using System.Net.Http;
using System.Globalization;

namespace ManiFlix;

public partial class Shell
{
    void SummaryPanel(JsonElement value)
    {
        var stats = Section(Body, "admin", T("Tổng quan", "Dashboard"));
        foreach (var (field, vi, en) in new[] { ("moviesCount", "Phim", "Films"), ("usersCount", "Tài khoản", "Users"), ("commentsCount", "Bình luận", "Comments"), ("reportsCount", "Báo cáo", "Reports"), ("markersCount", "Phân đoạn", "Markers"), ("announcementsCount", "Thông báo", "Announcements"), ("rssMb", "RAM (MB)", "RAM (MB)") })
            Setting(stats, T(vi, en), Text(value.S(field), 16, Ink, true));
        var fund = value.Field("fundBannerEnabled").ValueKind != JsonValueKind.False;
        void Change(string label, string route, object body)
        {
            if (MessageBox.Show(this, label + "?", "ManiFlix", MessageBoxButton.YesNo) == MessageBoxResult.Yes) _ = ApplyAdmin(route, body, HttpMethod.Post);
        }
        var clear = T("Xóa bộ nhớ đệm máy chủ", "Clear server cache");
        var toggle = fund ? T("Ẩn banner ủng hộ", "Hide support banner") : T("Hiện banner ủng hộ", "Show support banner");
        stats.Children.Add(ActionButton(clear, () => Change(clear, "cache/clear", new { }), Active));
        stats.Children.Add(ActionButton(toggle, () => Change(toggle, "fund-banner", new { enabled = !fund }), Active));
    }
    void EditNoticeOrMarker(JsonElement row)
    {
        bool notice = adminSection == "announcements";
        string id = row.S("id");
        var body = Sheet(notice ? T("Thông báo", "Announcement") : T("Phân đoạn", "Marker"));
        var fields = new Dictionary<string, Func<string>>();
        void Field(string key, string label, string fallback = "", string[]? choices = null)
        {
            var existing = row.S(key); if (existing == "") existing = fallback;
            body.Children.Add(Text(label, 14, Muted));
            if (choices != null)
            {
                var pick = new ComboBox { ItemsSource = choices, SelectedItem = existing, Margin = new(0, 6, 0, 12) };
                body.Children.Add(pick); fields[key] = () => pick.SelectedItem as string ?? fallback;
            }
            else
            {
                var field = new TextBox { Text = existing, Background = ClearBg, IsReadOnly = id != "" && (key == "slug" || key == "ep"), TextWrapping = TextWrapping.Wrap, AcceptsReturn = key == "message" };
                body.Children.Add(Input(field)); fields[key] = () => field.Text.Trim();
            }
        }
        var active = new CheckBox { Content = T("Hiển thị", "Visible"), Foreground = Ink, Margin = new(0, 4, 0, 12), IsChecked = row.Field("active").ValueKind == JsonValueKind.True };
        if (notice)
        {
            Field("title", T("Tiêu đề", "Title")); Field("message", T("Nội dung", "Message"));
            Field("level", T("Mức độ", "Level"), "info", ["info", "important", "warn", "maintenance"]);
            Field("linkLabel", T("Tên liên kết", "Link text")); Field("linkUrl", T("Liên kết", "URL"));
            body.Children.Add(active);
        }
        else
        {
            Field("slug", "Slug"); Field("ep", T("Tập", "Episode"), "1"); Field("label", T("Tên", "Label"));
            Field("type", T("Loại", "Type"), "intro", ["intro", "outro", "ad", "credit", "recap"]);
            Field("mode", T("Chế độ", "Mode"), "skip", ["cut", "skip", "mark"]);
            Field("start", T("Bắt đầu (giây)", "Start (s)"), "0"); Field("end", T("Kết thúc (giây)", "End (s)"), "15");
        }
        var save = ActionButton(T("Lưu", "Save"), () => { }, Accent);
        body.Children.Add(save);
        save.Click += async (_, _) =>
        {
            var values = fields.ToDictionary(kv => kv.Key, kv => (object)kv.Value());
            string route = adminSection;
            var verb = HttpMethod.Post;
            if (notice)
            {
                var url = fields["linkUrl"]();
                if (fields["message"]() == "" || url != "" && (!Uri.TryCreate(url, UriKind.Absolute, out var link) || link.Scheme != "https"))
                {
                    Notify(T("Kiểm tra nội dung và liên kết HTTPS.", "Check message and HTTPS link.")); return;
                }
                values["active"] = active.IsChecked == true;
                if (id != "") { route += "/" + Uri.EscapeDataString(id); verb = HttpMethod.Put; }
            }
            else
            {
                bool Read(string k, out double v) => double.TryParse(fields[k]().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v) && double.IsFinite(v);
                if (fields["slug"]() == "" || !Read("start", out double start) || !Read("end", out double end) || start < 0 || end <= start)
                {
                    Notify(T("Kiểm tra tên phim và thời gian.", "Check slug and timing.")); return;
                }
                values["start"] = start; values["end"] = end; if (id != "") values["id"] = id;
            }
            if (MessageBox.Show(this, T("Lưu thay đổi lên máy chủ?", "Save changes to server?"), "ManiFlix", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            save.IsEnabled = false; await ApplyAdmin(route, values, verb); save.IsEnabled = true;
        };
    }
    async Task ActiveNotice()
    {
        if (App.Test || privateMode) return;
        var owner = prefs;
        try
        {
            var data = (await Catalog.Request("announcements/active", default)).Field("announcement");
            if (owner != prefs || privateMode || data.S("id") == "" || owner.Dismissed == data.S("id") || data.S("message") == "") return;
            var button = ActionButton(data.S("title") + "   " + data.S("message"), () =>
            {
                var box = Sheet(data.S("title"));
                var content = Text(data.S("message"), 16); content.TextWrapping = TextWrapping.Wrap; box.Children.Add(content);
                box.Children.Add(ActionButton(T("Đã đọc", "Mark as read"), () => { prefs.Dismissed = data.S("id"); prefs.Save(); DismissOverlay(); Navigate(tab, keyword); }, Active));
            }, PanelBg);
            button.MaxHeight = 44; button.ToolTip = data.S("message");
            if (tab == Tab.Home) Categories.Children.Add(button);
        }
        catch { }
    }
}
