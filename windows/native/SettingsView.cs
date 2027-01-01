using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Automation;
using System.IO;

namespace ManiFlix;

public partial class Shell
{
    static Border Input(Control field) => new() { Child = field, CornerRadius = new(9), Background = Active, Margin = new(0, 6, 0, 14) };

    static StackPanel Section(StackPanel parent, string icon, string name)
    {
        var content = new StackPanel();
        var title = Labelled(icon, name, Ink, 19);
        title.Margin = new(0, 0, 0, 14); content.Children.Add(title);
        parent.Children.Add(new Border
        {
            CornerRadius = new(18),
            Background = PanelBg,
            Padding = new(22, 20, 22, 20),
            Margin = new(0, 0, 0, 16),
            Child = content
        });
        return content;
    }
    static void Setting(StackPanel parent, string label, FrameworkElement value)
    {
        var row = new DockPanel { Margin = new(0, 6, 0, 6), MinHeight = 32 };
        DockPanel.SetDock(value, Dock.Right); row.Children.Add(value);
        row.Children.Add(Text(label, 15)); parent.Children.Add(row);
    }

    Button Switch(string name, bool on, Action action)
    {
        var dot = new System.Windows.Shapes.Ellipse
        {
            Width = 18,
            Height = 18,
            Fill = Brushes.White,
            HorizontalAlignment = on ? HorizontalAlignment.Right : HorizontalAlignment.Left
        };
        var track = new Border { Width = 42, Height = 24, Padding = new(3), Child = dot, Background = on ? Accent : Muted, CornerRadius = new(12) };
        var b = ActionButton(track, action, ClearBg);
        b.Click += (_,_) =>
        {
            on = !on;
            track.Background = on ? Accent : Muted;
            dot.HorizontalAlignment = on ? HorizontalAlignment.Right : HorizontalAlignment.Left;
            var slide = new TranslateTransform(); dot.RenderTransform = slide;
            Motion.Ease(slide, TranslateTransform.XProperty, 0, 145, on ? -18 : 18);
            AutomationProperties.SetItemStatus(b, on ? "On" : "Off");
        };
        b.Padding = new(0, 4, 0, 4); b.Margin = new(0); b.VerticalAlignment = VerticalAlignment.Center;
        AutomationProperties.SetName(b, name); AutomationProperties.SetItemStatus(b, on ? "On" : "Off");
        return b;
    }
    static Border Segment(string[] labels, int current, Action<int> select)
    {
        var row = Row();
        foreach (var i in Enumerable.Range(0, labels.Length))
        {
            var b = ActionButton(labels[i], () => select(i), current == i ? Ink : ClearBg);
            b.Foreground = current == i ? PanelBg : Ink; b.Padding = new(11, 7, 11, 7); b.Margin = new(0);
            row.Children.Add(b);
        }
        return new Border { Background = Active, CornerRadius = new(12), Padding = new(3), Child = row };
    }
    void DrawSettings()
    {
        var panel = new StackPanel { MaxWidth = 1080 };
        var heading = Text(T("Cài đặt", "Settings"), 32, null, true); heading.Margin = new(0, 16, 0, 22);
        panel.Children.Add(heading); Body.Children.Add(panel);
        var layout = new Grid(); panel.Children.Add(layout);
        layout.ColumnDefinitions.Add(new() { Width = new(1.18, GridUnitType.Star) });
        layout.ColumnDefinitions.Add(new());
        var left = new StackPanel { Margin = new(0, 0, 10, 0) };
        var right = new StackPanel { Margin = new(10, 0, 0, 0) };
        Grid.SetColumn(right, 1); layout.Children.Add(left); layout.Children.Add(right);
        void Save() { prefs.Save(); ApplyTheme(); Navigate(Tab.Settings, scroll: Page.VerticalOffset); }
        var ui = Section(left, "settings", T("Giao diện", "Appearance"));
        string[] themes = ["system", "dark", "light"];
        Setting(ui, T("Chủ đề", "Theme"), Segment([T("Hệ thống", "System"), T("Tối", "Dark"), T("Sáng", "Light")], Array.IndexOf(themes, prefs.Theme), i => { ChooseThemeMode(themes[i]); Save(); }));
        ThemePanel(ui);
        Setting(ui, T("Ngôn ngữ", "Language"), Segment(["Tiếng Việt", "English"], prefs.English ? 1 : 0, i => { prefs.English = i == 1; Save(); }));
        Setting(ui, T("Hiệu ứng lễ hội", "Festive effects"), Switch("Seasonal", prefs.Seasonal, () => { prefs.Seasonal = !prefs.Seasonal; Save(); }));
        var audio = Section(left, "music", T("Phát nhạc", "Playback"));
        Setting(audio, "AutoMix", Switch("AutoMix", prefs.AutoMix, ChangeAutoMix));
        var video = Section(left, "full", T("Xem phim", "Films"));
        Setting(video, T("Tự phát tập tiếp", "Autoplay next episode"), Switch("Autoplay", prefs.AutoNext, () => { prefs.AutoNext = !prefs.AutoNext; Save(); }));
        Setting(video, T("Bỏ qua giới thiệu", "Skip intro"), Segment([T("Tắt", "Off"), T("Hiện nút", "Button"), T("Tự động", "Auto")], prefs.IntroSkip, i => { prefs.IntroSkip = i; Save(); }));
        Setting(video, T("Tự bỏ qua quảng cáo đã đánh dấu", "Skip marked ads"), Switch("Skip ads", prefs.AutoCutAds, () => { prefs.AutoCutAds = !prefs.AutoCutAds; Save(); }));
        Setting(video, T("Đổi nguồn khi lỗi", "Retry another source"), Switch("Retry", prefs.AutoSource, () => { prefs.AutoSource = !prefs.AutoSource; Save(); }));
        VideoOptions(video, Save);
        var privacy = Section(left, "library", T("Lịch sử và đề xuất", "History and suggestions"));
        var privacyLabel = T("Tạm dừng lưu lịch sử", "Pause history");
        Setting(privacy, privacyLabel, Switch(privacyLabel, privateMode, TogglePrivate));
        if (prefs.Secret || settingsVisits >= 5) Setting(privacy, T("Bí mật", "Secret"), Switch("Secret", prefs.Secret, () => ToggleCatalog()));
        Setting(privacy, T("Nội dung đã ẩn", "Hidden items"), ActionButton(prefs.Hidden.Count + "  ›", HiddenItems, Active));
        var reset = ActionButton(T("Đặt lại", "Reset"), ResetSuggestions, Active);
        reset.Margin = new(0); reset.Padding = new(14, 7, 14, 7);
        Setting(privacy, T("Gợi ý trên máy này", "Local suggestions"), reset);
        var orderBox = Section(right, "art", T("Ưu tiên nền phát nhạc", "Playback background order"));
        RenderPriority(orderBox);
        var keys = Section(right, "keys", T("Phím tắt", "Shortcuts"));
        void Shortcut(string key, string label) => Setting(keys, label, Text(key, 14, Muted, true));
        Shortcut("Space / K", T("Phát hoặc dừng", "Play or pause"));
        Shortcut("J / L", T("Tua 5 giây nhạc, 10 giây phim", "Seek 5s in music, 10s in films"));
        Shortcut("← / →", T("Tua 5 giây", "Seek 5 seconds"));
        Shortcut("C", T("Lời bài hát hoặc phụ đề", "Lyrics or captions"));
        Shortcut("F", T("Điện ảnh hoặc toàn màn hình", "Cinema or full screen"));
        Shortcut("Ctrl + /", T("Tất cả phím tắt", "All shortcuts"));
        Setting(right, T("Kết nối", "Connection"), ActionButton(T("Kiểm tra", "Check"), () => _ = ConnectionPanel(), Active));
        Setting(left, "ManiFlix  3.6.13", ActionButton(T("Kiểm tra cập nhật", "Check for updates"), () => _ = CheckUpdates(true)));
    }

    bool adminVisible;
    void OpenAdmin() { if (adminVisible && Catalog.Token != null) Navigate(Tab.Admin); }
    async Task SyncLibrary()
    {
        var account = prefs;
        var newAccount = !File.Exists(account.FileName);
        try
        {
            var f = await Catalog.Request("user/favorites", default); if (prefs != account) return;
            var h = await Catalog.Request("user/history", default);
            if (prefs != account) return;
            prefs.Saved = f.Rows("favorites").Select(Catalog.Film).Concat(prefs.Saved).DistinctBy(e => e.Id).ToList();
            prefs.History = h.Rows("history").Select(x => Catalog.Film(x) with
            {
                Episode = int.TryParse(x.S("episodeIndex"), out var i) ? i : 0,
                Resume = x.Field("currentTime").ValueKind == System.Text.Json.JsonValueKind.Number ? (long)(1000 * x.Field("currentTime").GetDouble()) : 0
            })
                .Concat(prefs.History).DistinctBy(e => e.Id).Take(40).ToList();
            if (newAccount && prefs.Watched.Count == 0)
                prefs.Watched = prefs.History.Where(x => !x.Restricted && x.Resume >= 30000).ToList();
            prefs.Save();
        }
        catch { Notify(T("Chưa đồng bộ được tủ phim.", "Library sync failed.")); }
        if (tab == Tab.Library && prefs == account) Navigate(Tab.Library);
    }
    void DrawAccount()
    {
        var right = new StackPanel { Width = 420, HorizontalAlignment = HorizontalAlignment.Center, Margin = new(0, 55, 0, 0) };
        Body.Children.Add(right);
        var accountBox = Section(right, "person", T("Tài khoản ManiFlix", "ManiFlix account"));
        if (Catalog.Token == null)
        {
            if (resumeFailed)
            {
                var retryButton = ActionButton(T("Khôi phục phiên đã lưu", "Retry saved session"), async () =>
                {
                    Header.IsEnabled = Page.IsEnabled = false;
                    try
                    {
                        await ResumeSession(true);
                        if (!IsLoaded) return;
                        if (Catalog.Token != null) { Navigate(Tab.Home); await SyncLibrary(); _ = CheckReminders(); }
                        else { Navigate(Tab.Account); Notify(resumeFailed ? T("Chưa kết nối được máy chủ.", "Could not connect to the server.") : T("Vui lòng đăng nhập lại.", "Please sign in again.")); }
                    }
                    finally { Header.IsEnabled = Page.IsEnabled = true; }
                }, PanelBg);
                accountBox.Children.Add(retryButton);
            }
            var form = new StackPanel { Margin = new(0, 4, 0, 10) };
            var user = new TextBox { Background = ClearBg };
            var pass = new PasswordBox { Padding = new(12, 9, 12, 9), Background = ClearBg, Foreground = Ink, CaretBrush = Ink, BorderThickness = new(0) };
            form.Children.Add(Text(T("Tên đăng nhập", "Username"), 14, Muted)); form.Children.Add(Input(user));
            var register = false;
            var display = new TextBox { Background = ClearBg };
            var more = new StackPanel { Visibility = Visibility.Collapsed };
            more.Children.Add(Text(T("Tên hiển thị", "Display name"), 14, Muted)); more.Children.Add(Input(display)); form.Children.Add(more);
            form.Children.Add(Text(T("Mật khẩu", "Password"), 14, Muted)); form.Children.Add(Input(pass));
            var submit = ActionButton(T("Đăng nhập", "Sign in"), () => { }, Accent);
            var change = ActionButton(T("Tạo tài khoản", "Create account"), () => { }, ClearBg);
            change.Click += (_, _) =>
            {
                register = !register;
                more.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
                submit.Content = register ? T("Đăng ký", "Sign up") : T("Đăng nhập", "Sign in");
                change.Content = register ? T("Quay lại đăng nhập", "Back to sign in") : T("Tạo tài khoản", "Create account");
                pass.Clear(); user.Focus();
            };
            submit.Click += async (_, _) =>
            {
                change.IsEnabled = submit.IsEnabled = false;
                try
                {
                    var id = user.Text.Trim(); var ct = navigation.Token;
                    if (id == "" || pass.Password == "") { Notify(T("Vui lòng nhập tài khoản và mật khẩu.", "Enter a username and password.")); return; }
                    var result = register ? await Catalog.Request("auth/register", ct, new { username = id, displayName = display.Text.Trim() == "" ? id : display.Text.Trim(), password = pass.Password })
                        : await Catalog.Request("auth/login", ct, new { username = id, password = pass.Password });
                    if (ct.IsCancellationRequested) return;
                    if (result.S("token") == "") throw new Exception();
                    var canonical = result.Field("user").S("username");
                    SwitchProfile(canonical == "" ? id : canonical, result.S("token"));
                    adminVisible = AdminLink(result.Field("user"));
                    if (!LoadTheme(result)) RefreshTheme();
                    resumeFailed = false; bool persisted = true;
                    try { new Session(username, result.S("token")).Save(Session.Location); }
                    catch { persisted = false; try { File.Delete(Session.Location); } catch (IOException) { } }

                    Navigate(Tab.Home);
                    if (!persisted) Notify(T("Không lưu được phiên trên máy.", "Could not save session."));
                    await SyncLibrary(); _ = CheckReminders();
                }
                catch (OperationCanceledException) when (navigation.IsCancellationRequested) { }
                catch { Notify(register ? T("Chưa tạo được tài khoản. Kiểm tra tên và mật khẩu.", "Could not create this account. Check the username and password.") : T("Không đăng nhập được. Kiểm tra tài khoản hoặc kết nối.", "Sign-in failed. Check your account or connection.")); }
                finally { pass.Clear(); change.IsEnabled = submit.IsEnabled = true; }
            };
            pass.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter && submit.IsEnabled) submit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); }; form.Children.Add(submit); form.Children.Add(change); accountBox.Children.Add(form);
        }
        else
        {
            var row = Row(); row.Children.Add(Text(username + "     ", 16));
            row.Children.Add(ActionButton(T("Đăng xuất", "Sign out"), Logout));
            accountBox.Children.Add(row);
        }

    }
    // Same visibility rule as the web header. The server checks every privileged request.
    static bool AdminLink(System.Text.Json.JsonElement user) =>
        user.Field("isAdmin").ValueKind == System.Text.Json.JsonValueKind.True ||
        user.S("username").Trim().Equals("maniakov", StringComparison.OrdinalIgnoreCase);
}
