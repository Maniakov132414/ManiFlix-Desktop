using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ManiFlix;

public partial class Shell
{
    static readonly HttpClient management = new(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
    {
        BaseAddress = new Uri(Catalog.Base + "admin/"),
        Timeout = TimeSpan.FromSeconds(18)
    };
    string? adminKey;
    string adminSection = "movies", adminQuery = "";
    int adminPage = 1;

    async Task<JsonElement> Manage(string route, CancellationToken ct, object? data = null, HttpMethod? method = null)
    {
        if (App.Test || !adminVisible || Catalog.Token == null) throw new UnauthorizedAccessException();
        using var req = new HttpRequestMessage(method ?? (data == null ? HttpMethod.Get : HttpMethod.Post), route);
        req.Headers.UserAgent.ParseAdd(Catalog.Agent);
        req.Headers.Authorization = new("Bearer", Catalog.Token);
        if (adminKey != null) req.Headers.Add("X-Admin-Token", adminKey);
        if (data != null) req.Content = JsonContent.Create(data);
        using var response = await management.SendAsync(req, ct);
        response.EnsureSuccessStatusCode();
        if (response.StatusCode == HttpStatusCode.NoContent) return default;
        var result = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        if (result.Field("success").ValueKind == JsonValueKind.False) throw new InvalidOperationException();
        return result;
    }
    void AdminUnlock(CancellationToken ct)
    {
        adminKey = null;
        var panel = new StackPanel { Width = 390, Margin = new(0, 50, 0, 0) };
        Body.Children.Add(panel);
        var box = Section(panel, "admin", T("Xác thực quản trị", "Admin authentication"));
        var pw = new PasswordBox { Padding = new(10), Foreground = Ink, Background = ClearBg, BorderThickness = new(0) };
        box.Children.Add(Text(T("Mật khẩu quản trị", "Admin password"))); box.Children.Add(Input(pw));
        var submit = ActionButton(T("Đăng nhập", "Sign in"), () => { }, Accent); box.Children.Add(submit);
        submit.Click += async (_, _) =>
        {
            submit.IsEnabled = false;
            try
            {
                var response = await Manage("login", ct, new { password = pw.Password });
                ct.ThrowIfCancellationRequested();
                if (response.S("token") == "") throw new InvalidOperationException();
                adminKey = response.S("token"); Navigate(Tab.Admin);
            }
            catch { if (!ct.IsCancellationRequested) Notify(T("Xác thực thất bại", "Authentication failed")); }
            finally { pw.Clear(); submit.IsEnabled = true; }
        };
    }
    async Task DrawAdmin(CancellationToken ct)
    {
        if (!adminVisible || Catalog.Token == null) { Navigate(Tab.Account); return; }
        Chips([("system", T("Tổng quan", "Dashboard")), ("announcements", T("Thông báo", "Notices")), ("movies", T("Phim", "Movies")), ("reports", T("Báo cáo", "Reports")), ("markers", T("Phân đoạn", "Markers")), ("comments", T("Bình luận", "Comments")), ("users", T("Tài khoản", "Users"))],
            adminSection, id => { adminSection = id; adminQuery = ""; adminPage = 1; Navigate(Tab.Admin); });
        var wait = Text(T("Đang tải…", "Loading…"), 16, Muted); Body.Children.Add(wait);
        try
        {
            var value = await Manage(adminSection + (adminSection == "movies" ? $"?page={adminPage}&limit=30&q={Uri.EscapeDataString(adminQuery)}" : ""), ct);
            ct.ThrowIfCancellationRequested();
            Body.Children.Remove(wait);
            RenderAdmin(value);
        }
        catch (HttpRequestException ex) when (!ct.IsCancellationRequested && ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            Body.Children.Remove(wait); AdminUnlock(ct);
        }
    }
    void RenderAdmin(JsonElement value)
    {
        if (adminSection == "system") { SummaryPanel(value); return; }
        var rows = value.Rows(adminSection == "movies" ? "items" : adminSection).ToArray();
        var pages = int.TryParse(value.S("totalPages"), out int count) ? count : 1;
        var toolbar = Row(); toolbar.Margin = new(0, 0, 0, 14); Body.Children.Add(toolbar);
        var search = new TextBox { Width = 280, Text = adminQuery, Margin = new(0, 0, 10, 0) };
        toolbar.Children.Add(search);
        void Reload(int page) { adminQuery = search.Text.Trim(); adminPage = page; Navigate(Tab.Admin); }
        toolbar.Children.Add(ActionButton(T("Tìm kiếm", "Search"), () => Reload(1)));
        search.KeyDown += (_, e) => { if (e.Key == Key.Enter) Reload(1); };
        if (adminSection is "markers" or "announcements") toolbar.Children.Add(ActionButton(T("Thêm mới", "Add"), () => EditNoticeOrMarker(default), Accent));
        if (adminSection == "movies") toolbar.Children.Add(ActionButton(T("Thêm phim", "Add movie"), () => EditMovie(default), Accent));
        var shown = adminSection == "movies" ? rows : rows.Where(r => r.ToString().Contains(adminQuery, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (adminSection != "movies") pages = Math.Max(1, (shown.Length + 29) / 30);
        if (adminPage > 1) toolbar.Children.Add(Icon("left", T("Trước", "Previous"), () => Reload(adminPage - 1)));
        toolbar.Children.Add(Text($"   {adminPage} / {pages}   ", 15, Muted));
        if (adminPage < pages) toolbar.Children.Add(Icon("right", T("Sau", "Next"), () => Reload(adminPage + 1)));
        if (shown.Length == 0) Heading(T("Không có dữ liệu", "No results"));
        foreach (var item in shown.Skip(adminSection == "movies" ? 0 : (adminPage - 1) * 30).Take(30))
        {
            var line = new DockPanel { Margin = new(14, 10, 10, 10) };
            var actions = Row(); DockPanel.SetDock(actions, Dock.Right); line.Children.Add(actions);
            string id = item.S("id"), slug = item.S("slug"), user = item.S("username");
            var title = adminSection switch
            {
                "announcements" => item.S("title"),
                "movies" => item.S("name"),
                "users" => user,
                "comments" => item.S("author") + " · " + slug,
                _ => slug + "   ·   " + T("Tập ", "Episode ") + item.S("ep")
            };
            string subtitle = adminSection switch
            {
                "announcements" => item.S("message"),
                "movies" => slug + "   ·   " + item.S("year"),
                "comments" => item.S("text"),
                "users" => item.S("displayName"),
                _ => item.S("type") + "   " + item.S("label") + "   " + item.S("start") + " – " + item.S("end") + " s"
            };
            void Act(string label, string route, object? payload, HttpMethod? method = null)
            {
                actions.Children.Add(ActionButton(label, async () =>
                {
                    if (MessageBox.Show(this, label + " · " + title + "?", "ManiFlix", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
                    actions.IsEnabled = false;
                    await ApplyAdmin(route, payload, method);
                    actions.IsEnabled = true;
                }, Active));
            }
            if (adminSection is "markers" or "announcements")
            {
                actions.Children.Add(ActionButton(T("Chỉnh sửa", "Edit"), () => EditNoticeOrMarker(item), Active));
                if (adminSection == "markers") Act(T("Xóa", "Delete"), "markers", new { slug, id, ep = item.S("ep"), start = item.Field("start") }, HttpMethod.Delete);
                else if (id != "")
                {
                    var visible = item.Field("active").ValueKind == JsonValueKind.True;
                    Act(visible ? T("Ẩn", "Hide") : T("Hiện", "Show"), "announcements/toggle", new { id, active = !visible });
                    Act(T("Xóa", "Delete"), "announcements/" + Uri.EscapeDataString(id), null, HttpMethod.Delete);
                }
            }
            if (adminSection == "movies" && slug != "")
            {
                actions.Children.Add(ActionButton(T("Chỉnh sửa", "Edit"), () => EditMovie(item), Active));
                Act(T("Xóa phim", "Delete movie"), "movies/" + Uri.EscapeDataString(slug), null, HttpMethod.Delete);
            }
            if (adminSection == "reports" && id != "")
            {
                Act(T("Duyệt", "Approve"), "reports/action", new { id, action = "approve" });
                Act(T("Từ chối", "Reject"), "reports/action", new { id, action = "reject" });
            }
            if (adminSection == "comments") Act(T("Xóa", "Delete"), "comments", new { slug, id }, HttpMethod.Delete);
            if (adminSection == "users" && user != "" && user != username)
            {
                var muted = item.Field("commentBanned").ValueKind == JsonValueKind.True;
                var isAdmin = item.Field("isAdmin").ValueKind == JsonValueKind.True;
                Act(isAdmin ? T("Gỡ quản trị", "Revoke admin") : T("Cấp quản trị", "Grant admin"), "users/role", new { username = user, isAdmin = !isAdmin });
                var banned = item.Field("banned").ValueKind == JsonValueKind.True;
                Act(muted ? T("Cho bình luận", "Unmute") : T("Cấm bình luận", "Mute"), "users/status", new { username = user, commentBanned = !muted });
                Act(banned ? T("Mở khóa", "Unban") : T("Khóa", "Ban"), "users/status", new { username = user, banned = !banned });
            }
            var copy = new StackPanel(); copy.Children.Add(Text(title, 16, null, true));
            var sub = Text(subtitle, 14, Muted); sub.ToolTip = subtitle; copy.Children.Add(sub); line.Children.Add(copy);
            Body.Children.Add(new Border { Background = PanelBg, CornerRadius = new(10), Margin = new(0, 0, 0, 6), Child = line });
        }
    }
    async Task ApplyAdmin(string route, object? payload, HttpMethod? method)
    {
        var ct = navigation.Token;
        try { await Manage(route, ct, payload, method); if (!ct.IsCancellationRequested) Navigate(Tab.Admin); }
        catch { if (!ct.IsCancellationRequested) Notify(T("Chưa lưu được thay đổi. Kiểm tra quyền và kết nối.", "Could not save. Check permissions and connection.")); }
    }
    void EditMovie(JsonElement movie)
    {
        string slug = movie.S("slug");
        var body = Sheet(slug == "" ? T("Thêm phim", "Add movie") : T("Chỉnh sửa phim", "Edit movie"));
        Dictionary<string, TextBox> fields = [];
        foreach (var (key, vi, en) in new[] { ("name", "Tên phim", "Title"), ("slug", "Slug", "Slug"), ("origin_name", "Tên gốc", "Original title"), ("en_name", "Tên tiếng Anh", "English title"), ("type", "Loại (single, series, hoathinh)", "Type (single, series, hoathinh)"), ("year", "Năm", "Year"), ("quality", "Chất lượng", "Quality"), ("lang", "Ngôn ngữ", "Language"), ("episode_current", "Tập hiện tại", "Current episode"), ("country", "Quốc gia", "Countries"), ("category", "Thể loại", "Genres"), ("poster_url", "Poster", "Poster"), ("thumb_url", "Ảnh ngang", "Backdrop") })
        {
            var text = movie.Field(key).ValueKind == JsonValueKind.Array ? string.Join(", ", movie.Rows(key).Select(v => v.S("name"))) : movie.S(key);
            var field = fields[key] = new TextBox { Text = text, Background = ClearBg, IsReadOnly = key == "slug" && slug != "" };
            body.Children.Add(Text(T(vi, en), 14, Muted)); body.Children.Add(Input(field));
        }
        var save = ActionButton(T("Lưu", "Save"), () => { }, Accent); body.Children.Add(save);
        save.Click += async (_, _) =>
        {
            if (fields["name"].Text.Trim() == "") { fields["name"].Focus(); return; }
            save.IsEnabled = false;
            await ApplyAdmin(slug == "" ? "movies" : "movies/" + Uri.EscapeDataString(slug), fields.ToDictionary(x => x.Key, x => x.Value.Text.Trim()), slug == "" ? HttpMethod.Post : HttpMethod.Put);
            save.IsEnabled = true;
        };
    }
}
