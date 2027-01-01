using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Media.Animation;
using System.Net.Http;
using System.Windows.Automation;
using System.IO;

namespace ManiFlix;

public partial class App : Application
{
    public static string[] Args = Environment.GetCommandLineArgs();
    public static bool Test => Args.Contains("--self-test") || Args.Contains("--preview");
}
enum Tab { Home, Music, Library, Settings, Account, Admin, Detail, Playing, Secret }
public partial class Shell : Window
{
    Preferences prefs = App.Test ? new() : Preferences.Load();
    static SolidColorBrush ColorOf(string hex)
    {
        var b = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!; b.Freeze(); return b;
    }
    static Brush Ink = Brushes.White, Accent = ColorOf("#F65756"), Muted = ColorOf("#A6A6B8"), PanelBg = ColorOf("#1B1B23"), Active = ColorOf("#343440"), ClearBg = Brushes.Transparent;

    static TextBlock Text(string str, int size = 14, Brush? color = null, bool bold = false) => new()
    {
        Text = str,
        FontSize = size,
        FontFamily = Reading,
        Foreground = color ?? Ink,
        FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal,
        TextTrimming = TextTrimming.CharacterEllipsis,
        VerticalAlignment = VerticalAlignment.Center
    };
    static StackPanel Row() => new() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
    static Button ActionButton(object content, Action click, Brush? bg = null)
    {
        Button b = new() { Content = content, Margin = new Thickness(0, 0, 6, 0) };
        if (bg != null) b.Background = bg; if (bg == Accent) b.Foreground = AccentInk;
        b.Click += (_, _) => click(); return b;
    }
    static new Button Icon(string code, string name, Action click, Brush? bg = null)
    {
        var b = ActionButton(Glyph(code), click, bg ?? ClearBg);
        b.Width = 40; b.Height = 40; b.Padding = new(0); AutomationProperties.SetName(b, name);
        return b;
    }
    string T(string vi, string en) => prefs.English ? en : vi;
    Tab tab;
    string category = "", country = "vn", keyword = "", selected = "", username = "";
    int pageNo = 1, heroIndex, generation;
    bool rebuilding;
    CancellationTokenSource navigation = new();
    readonly DispatcherTimer heroTimer = new() { Interval = TimeSpan.FromSeconds(7) };
    readonly DispatcherTimer notifications = new() { Interval = TimeSpan.FromSeconds(4) };
    readonly Dictionary<string, (DateTime Time, List<Entry> Items)> lists = [];
    List<Entry> visible = [];
    Entry? detailBack;
    Tab origin;
    double previousScroll;
    void Notify(string text)
    {
        Notice.Text = text; Toast.Visibility = Visibility.Visible; Motion.Reveal(Toast);
        notifications.Stop(); notifications.Start();
    }
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property != WindowStateProperty && e.Property != IsVisibleProperty) return;
        bool hidden = !IsVisible || WindowState == WindowState.Minimized;
        motion?.SetSuspended(hidden);
        if (hidden) SuspendPresentation(); else WakePresentation();
    }
    public Shell()
    {
        InitializeComponent(); ApplyTheme(); InitPlayerSurface();
        BackgroundOrder.Click += (_,_) => OpenOrder();
        Settings.Content = Glyph("settings", 23); SearchButton.Content = Glyph("search", 19);
        Clear.Content = Glyph("close", 15); StopButton.Content = Glyph("close", 19); Mute.Content = Glyph("volume");
        Clear.Visibility = Visibility.Hidden;
        Page.ScrollChanged += (_, e) => { QueueArt(); if (e.OriginalSource == Page && e.VerticalChange > 0) LoadNearEnd(); };
        Activated += (_, _) => { if (prefs.Theme == "system" && IsLight() != light && Movie.Visibility != Visibility.Visible) { ApplyTheme(); Navigate(tab, keyword, pageNo, Page.VerticalOffset); } };
        if (App.Test) { ShowActivated = false; Left = -16000; Top = 0; WindowStartupLocation = WindowStartupLocation.Manual; ShowInTaskbar = false; }
        var refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
        refreshTimer.Tick += (_, _) =>
        {
            if (IsActive && shelfDetail == null && tab == Tab.Music && keyword == "" && country != "you" && Query.Text == "" &&
                charts.TryGetValue(country, out var old) && DateTime.UtcNow - old.Checked > TimeSpan.FromMinutes(15))
            {
                charts[country] = old with { Checked = DateTime.MinValue };
                Navigate(Tab.Music, scroll: Page.VerticalOffset);
            }
        };
        if (!App.Test)
        {
            refreshTimer.Start();
            Activated += (_, _) => RefreshTheme();
            refreshTimer.Tick += (_, _) => RefreshTheme();
            var noticeTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(30) };
            noticeTimer.Tick += (_, _) => _ = CheckReminders(); noticeTimer.Start();
            Closed += (_, _) => noticeTimer.Stop();
        }
        notifications.Tick += (_, _) => { Toast.Visibility = Visibility.Collapsed; notifications.Stop(); };
        Account.Click += (_, _) => Navigate(Tab.Account);
        EnableDrop();
        SizeChanged += (_, ev) =>
        {
            if (!ev.WidthChanged) return;
            var narrow = ActualWidth < 1100;
            SearchBox.Width = narrow ? 182 : 228;
            Account.MaxWidth = narrow && adminVisible ? 44 : 135;
            if (adminVisible && narrow) Account.Content = Glyph("person", 20);
            else if (Account.Content is Viewbox) Account.Content = Labelled("person", Catalog.Token == null ? T("Đăng nhập", "Sign in") : username, Ink, 14);
        };
        Settings.Click += (_, _) => Navigate(Tab.Settings);
        Clear.Click += (_, _) => { Query.Clear(); Search(); };
        SearchButton.Click += (_, _) => Search();
        Query.KeyDown += (_, e) => { if (e.Key == Key.Enter) { Search(); e.Handled = true; } };
        Query.TextChanged += (_, _) =>
        {
            Clear.Visibility = Query.Text == "" ? Visibility.Hidden : Visibility.Visible;
            Hint.Visibility = Query.Text == "" ? Visibility.Visible : Visibility.Collapsed;
            if (!rebuilding && Query.Text == "" && keyword != "") Search();
        };
        heroTimer.Tick += (_, _) => { if (IsActive && Page.VerticalOffset < 260 && hero != null && !hero.IsMouseOver) ChangeHero(1); };
        Loaded += async (_, _) =>
        {
            try
            {
                SetupPlayer();

                if (App.Test) { await SelfTest(); return; }
                Header.IsEnabled = false;
                await ResumeSession(); Volume.Value = prefs.Volume;
                Header.IsEnabled = true;
                if (!IsLoaded) return;
                if (Catalog.Token != null) _ = SyncLibrary();
                EnableController();
                Grid.SetRowSpan(ornaments, 3);
                ((Grid)Content).Children.Add(ornaments);
                Activated += (_, _) => SeasonalEffects();
                Deactivated += (_, _) => ornaments.Children.Clear();
                var settleSeason = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(160) };
                settleSeason.Tick += (_, _) => { settleSeason.Stop(); SeasonalEffects(); };
                SizeChanged += (_, _) =>
                {
                    if (season != "newyear") return;
                    ornaments.Children.Clear(); settleSeason.Stop(); settleSeason.Start();
                };
                StateChanged += (_, _) => SeasonalEffects();
                _ = LoadSeason();
                try { StartUpdates(); } catch { updates = null; }
                if (prefs.Watched.Count > 0) category = "you";
                Navigate(Tab.Home);
                _ = CheckReminders(); _ = ActiveNotice();
                if (resumeFailed) Notify(T("Chưa thể xác thực. Phiên vẫn được lưu để thử lại.", "Session retained. Could not verify account."));
            }
            catch (Exception e)
            {
                if (App.Test) { EndTest(e.ToString(), 1); return; }
                MessageBox.Show(T("Không khởi động được ứng dụng. Hãy thử cài đặt lại.", "Please reinstall the application.") + "\n" + e.Message, "ManiFlix");
                Close();
            }
        };
        Closing += (_, _) => { StopArtwork(); navigation.Cancel(); SaveProgress(); RememberQueue(); prefs.Save(); DisposePlayer(); };
        PreviewKeyDown += Keys;
    }
    void Search()
    {
        var q = Query.Text.Trim();
        Navigate(tab == Tab.Music || tab == Tab.Playing ? Tab.Music : Tab.Home, q);
    }
    void RefreshHeader()
    {
        Nav.Children.Clear(); Categories.Children.Clear();
        void Add(Tab dest, string text, bool active)
        {
            var name = dest == Tab.Home ? "home" : dest == Tab.Music ? "music" : "library";
            var b = ActionButton(Labelled(name, text, active ? Ink : Muted), () =>
            {
                shelfDetail = null;
                if (dest == Tab.Home) category = !privateMode && prefs.Watched.Count > 0 ? "you" : "";
                if (dest == Tab.Music) country = !privateMode && prefs.Recent.Count > 0 ? "you" : lastMarket;
                Navigate(dest);
            }, active ? PanelBg : ClearBg);
            AutomationProperties.SetName(b, text);
            b.Foreground = active ? Ink : Muted; b.Padding = new(10, 8, 10, 8);
            Nav.Children.Add(b);
        }
        var music = tab is Tab.Music or Tab.Playing;
        Title = privateMode ? T("ManiFlix  ·  Ẩn danh", "ManiFlix  ·  Private") : "ManiFlix";
        Add(Tab.Home, T("Trang chủ", "Home"), tab == Tab.Home || tab == Tab.Detail);
        Add(Tab.Music, T("Nhạc", "Music"), music);
        Add(Tab.Library, T("Tủ phim", "Library"), tab == Tab.Library);
        if (prefs.Secret) Add(Tab.Secret, T("Bí mật", "Secret"), tab == Tab.Secret);
        var identity = Catalog.Token == null ? T("Đăng nhập", "Sign in") : username;
        Account.MaxWidth = ActualWidth < 1100 && adminVisible ? 44 : 135; Account.Content = Account.MaxWidth == 44 ? Glyph("person", 20) : Labelled("person", identity, Ink, 14); Account.ToolTip = identity;
        Account.Background = tab == Tab.Account ? Active : PanelBg;
        if (adminVisible && Catalog.Token != null)
        {
            var admin = Icon("admin", T("Quản trị", "Admin"), OpenAdmin);
            admin.Content = Labelled("admin", "Admin", Ink, 14);
            admin.Background = tab == Tab.Admin ? Active : ClearBg; admin.Width = 86; Nav.Children.Add(admin);
        }
        Settings.ToolTip = T("Cài đặt", "Settings");
        Settings.Background = tab == Tab.Settings ? Active : ClearBg;
        BackgroundOrder.Visibility = tab == Tab.Music ? Visibility.Visible : Visibility.Collapsed;
        BackgroundOrder.Content = Labelled("art", T("Ưu tiên nền", "Background order"), Ink, 14);
        Hint.Text = music ? T("Tìm bài hát, nghệ sĩ", "Search songs, artists") : T("Tìm phim", "Search titles");
        SearchButton.ToolTip = T("Tìm kiếm", "Search"); Clear.ToolTip = T("Xóa", "Clear");
        rebuilding = true; Query.Text = keyword; rebuilding = false;
        Controls();
    }
    async void Navigate(Tab dest, string q = "", int page = 1, double scroll = 0)
    {
        if (dest == Tab.Playing && tab == Tab.Playing && artGrid != null && stageGeneration == generation)
        {
            DismissOverlay(); RefreshSide(); return;
        }
        if (tab == Tab.Playing && dest != Tab.Playing)
        {
            if (cinema) Fullscreen();
            lyricsFocus = coverOnly = false;
        }
        if (dest != Tab.Music || q != "" || shelfDetail == null) { shelfDetail = null; parentShelf = null; }
        if (Movie.Visibility == Visibility.Visible) Stop();
        heroTimer.Stop(); hero = null; backdrop = null; heroLoads.Clear();
        DismissOverlay(); StopArtwork(); navigation.Cancel(); navigation.Dispose(); navigation = new();
        var ct = navigation.Token;
        savedFeed = dest == Tab.Detail ? feed ?? savedFeed : tab == Tab.Detail && dest == Tab.Home && scroll > 0 ? savedFeed : null;
        feed = null; filmGrid = null;
        if (dest == Tab.Settings && tab != dest) { settingsVisits++; }
        if (tab != dest && scroll == 0 && SystemParameters.ClientAreaAnimation)
        {
            var shift = new TranslateTransform();
            Body.RenderTransform = shift;
            Motion.Ease(shift, TranslateTransform.YProperty, 0, 165, 8);
        }
        tab = dest; Header.Visibility = tab == Tab.Playing || full ? Visibility.Collapsed : Visibility.Visible; keyword = q; pageNo = page;
        waitingArt.Clear(); rendered.Clear(); Body.Children.Clear(); Page.ScrollToTop(); Toast.Visibility = Visibility.Collapsed;
        SeasonalEffects(); RestoreDock(); RefreshHeader(); ResetVerse(); lyricBox = null; linesPanel = null; songButtons.Clear();
        try
        {
            switch (tab)
            {
                case Tab.Home: case Tab.Music: await Browse(ct); break;
                case Tab.Detail: await DrawDetail(ct); break;
                case Tab.Library: DrawLibrary(); break;
                case Tab.Playing: DrawPlaying(); break;
                case Tab.Settings: DrawSettings(); break;
                case Tab.Account: DrawAccount(); break;
                case Tab.Admin: await DrawAdmin(ct); break;
                case Tab.Secret: await SecretPage(ct); break;
            }
            if (!ct.IsCancellationRequested && scroll > 0) Page.ScrollToVerticalOffset(scroll);
        }
        catch (Exception) when (ct.IsCancellationRequested) { }
        catch (Exception)
        {
            Body.Children.Clear();
            if (shelfDetail != null) Body.Children.Add(Icon("back", T("Quay lại", "Back"), BackToExplore));
            Heading(T("Không tải được nội dung", "Unable to load content"));
            var retry = ActionButton(T("Thử lại", "Retry"), () => Navigate(dest, q, page)); retry.HorizontalAlignment = HorizontalAlignment.Left; Body.Children.Add(retry);
        }
    }
    void Heading(string title)
    {
        var titleBlock = Text(title, 26, null, true); titleBlock.Margin = new(0, 16, 0, 16); Body.Children.Add(titleBlock);
    }
    void Chips((string id, string name)[] options, string currentCategory, Action<string> onSelect)
    {
        var r = new WrapPanel { Margin = new(0, 5, 0, 14) };
        foreach (var option in options)
        {
            var chosen = option.id == currentCategory;
            var button = ActionButton(option.name, () => onSelect(option.id), chosen ? Ink : PanelBg);
            button.Foreground = chosen ? Background : Ink;
            button.Padding = new(16, 8, 16, 8); button.Margin = new(0, 0, 9, 6);
            r.Children.Add(button);
        }
        Categories.Children.Add(r);
    }
    async Task Browse(CancellationToken ct)
    {
        var music = tab == Tab.Music;
        if (keyword == "" && (!music || shelfDetail == null))
        {
            if (music)
            {
                Chips([("you", T("Dành cho bạn", "For you")), ("charts", T("Khám phá", "Explore")), ("liked", T("Yêu thích", "Favorites")), ("recent", T("Đã nghe", "Recent"))],
                    country is "you" or "liked" or "recent" ? country : "charts",
                    id => { country = id == "charts" ? lastMarket : id; Navigate(Tab.Music); });
                ContinueMusic();
                if (country is "liked" or "recent")
                {
                    visible = country == "liked" ? prefs.Liked : privateMode ? [] : prefs.Recent.ToList();
                    if (visible.Count == 0) Heading(country == "liked" ? T("Chưa có bài yêu thích", "No favorites yet") : T("Chưa có lịch sử nghe", "No listening history yet"));
                    else SongRows(Body, visible, true);
                    return;
                }
            }
            else
            {
                FilmTabs();
                if (category is "sets" or "calendar") { await FilmSpecials(ct); return; }
                if (category == "") await Discover(ct);
                ct.ThrowIfCancellationRequested();
            }
        }
        if (!music && savedFeed is { } previous && previous.Query == keyword && previous.Filter == category)
        {
            savedFeed = null; StartFeed(previous); return;
        }
        if (keyword == "" && (!music || shelfDetail == null) && (music ? country : category) == "you")
        {
            await ForYou(music, ct); return;
        }
        if (music && keyword == "")
        {
            var autoStart = playOnLoad == country;
            playOnLoad = null;
            await Explore(ct);
            if (autoStart && !ct.IsCancellationRequested && visible.Count > 0) SelectSong(visible, 0);
            return;
        }
        var key = $"{music}/{(music ? lastMarket : category)}/{keyword}/{pageNo}";
        if (!lists.TryGetValue(key, out var cached) || DateTime.UtcNow - cached.Time > TimeSpan.FromMinutes(4))
        {
            var loading = Text(T("Đang tải…", "Loading…"), 18, Muted);
            Body.Children.Add(loading);
            var items = await Catalog.Browse(music, music ? lastMarket : category, keyword, pageNo, ct);
            ct.ThrowIfCancellationRequested();
            Body.Children.Remove(loading);
            if (lists.Count >= 20) lists.Remove(lists.Keys.First());
            cached = lists[key] = (DateTime.UtcNow, items);
        }
        visible = cached.Items;
        if (music) { DrawMusic(); return; }
        var films = new Feed(false, false, category, keyword) { Page = pageNo, End = visible.Count == 0 };
        films.Add(visible); StartFeed(films);
    }
    async void Art(Border host, Entry item, int width, bool wide = false, BitmapImage? ready = null)
    {
        var path = wide && item.Wide != "" ? item.Wide : item.Cover;
        host.Tag = item; if (host == SmallArt) host.Child = item.Cover == "" ? Glyph("music", 26, Muted) : null;
        if (host == SmallArt) host.Background = PanelBg;
        var ct = navigation.Token;
        var img = ready ?? await Catalog.Art(path, width, ct);
        if (img != null && !ct.IsCancellationRequested && ReferenceEquals(host.Tag, item))
        {
            host.Background = new ImageBrush(img) { Stretch = wide ? Stretch.Uniform : Stretch.UniformToFill, AlignmentX = wide ? AlignmentX.Right : AlignmentX.Center };
            if (wide)
            {
                void Mask()
                {
                    if (host.ActualWidth <= 0) return;
                    var x = Math.Clamp(1 - img.Width / img.Height * host.ActualHeight / host.ActualWidth, .38, .94);
                    host.OpacityMask = new LinearGradientBrush
                    {
                        StartPoint = new(0, 0),
                        EndPoint = new(1, 0),
                        GradientStops = { new(Colors.Transparent, x), new(Colors.White, Math.Min(1, x + .18)) }
                    };
                }
                Mask(); host.SizeChanged += (_, _) => Mask();
            }
            if (!wide && SystemParameters.ClientAreaAnimation)
                host.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, Motion.Speed(140)) { FillBehavior = FillBehavior.Stop });
        }
    }
    static Border Frame(double width, double height, int radius = 12) => new() { Width = width, Height = height, Background = PanelBg, CornerRadius = new(radius) };
    Grid? hero;
    Border? backdrop;
    List<Entry> heroFilms = [];
    void DrawHero()
    {
        heroFilms = category == "" ? discover.Rows("heroMovies").Select(Catalog.Film).Where(x => x.Id != "" && LibraryVisible(x)).Take(5).ToList() : [];
        if (heroFilms.Count == 0) heroFilms = visible.Take(5).ToList();
        heroLoads.Clear(); heroIndex = 0; hero = new() { Height = 376 };
        hero.SizeChanged += (sender, e) => { if (e.WidthChanged) ((Grid)sender).Height = Math.Clamp(e.NewSize.Width * .32, 318, 590); };
        Body.Children.Add(hero); backdrop = null; ChangeHero(0);
        if (heroFilms.Count > 1) heroTimer.Start();
    }
    readonly Dictionary<string, Task<BitmapImage?>> heroLoads = [];
    int heroRequest;
    Task<BitmapImage?> PrepareHero(Entry film)
    {
        var path = film.Wide != "" ? film.Wide : film.Cover;
        if (!heroLoads.TryGetValue(path, out var load)) heroLoads[path] = load = Catalog.Art(path, Motion.LightLoad ? 1100 : 1600, navigation.Token);
        return load;
    }
    async void ChangeHero(int delta)
    {
        if (hero == null || heroFilms.Count == 0) return;
        var count = heroFilms.Count;
        heroIndex = (heroIndex + count + delta) % count;
        var film = heroFilms[heroIndex];
        int request = ++heroRequest;
        var target = hero;
        var ct = navigation.Token;
        var pending = PrepareHero(film);
        var img = await pending;
        if (ct.IsCancellationRequested || hero != target || request != heroRequest) return;
        if (img == null && film.Cover != "" && film.Wide != "") img = await Catalog.Art(film.Cover, 720, ct);
        if (ct.IsCancellationRequested || hero != target || request != heroRequest) return;
        if (img == null && backdrop != null) return;
        hero.Tag = film.Id;
        hero.Children.Clear();
        hero.Children.Add(new Border { CornerRadius = new(21), Background = ColorOf("#181A22") });

        backdrop = Frame(double.NaN, double.NaN, 21);
        backdrop.Background = ClearBg;
        hero.Children.Add(backdrop);
        if (img != null) Art(backdrop, film, 1600, true, img);
        if (count > 1) _ = PrepareHero(heroFilms[(heroIndex + 1) % count]);
        hero.Children.Add(new Border { CornerRadius = new(21), Background = new LinearGradientBrush(Color.FromArgb(0, 12, 12, 19), Color.FromArgb(100, 8, 8, 13), 90) });
        var meta = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left, Margin = new(42, 24, 34, 24), MaxWidth = 490 };
        meta.Children.Add(Text(T("TIÊU ĐIỂM", "SPOTLIGHT") + "     " + (heroIndex + 1).ToString("00") + "  /  " + count.ToString("00"), 13, ColorOf("#FF9693"), true));
        var title = Text(film.Name, 40, Brushes.White, true); title.TextWrapping = TextWrapping.Wrap; title.MaxHeight = 120; title.Margin = new(0, 6, 0, 6); meta.Children.Add(title);
        meta.Children.Add(Text(film.Artist, 15, Brushes.White));
        var r = Row(); r.Margin = new(0, 19, 0, 0);
        r.Children.Add(ActionButton(Labelled("play", T("Xem ngay", "Watch now"), AccentInk), () => DetailPage(film), Accent));
        r.Children.Add(Favorite(film)); meta.Children.Add(r); hero.Children.Add(meta);
        Motion.Reveal(meta, 14);
        Motion.Reveal(backdrop, 0);
        var arrows = Row(); arrows.VerticalAlignment = VerticalAlignment.Bottom; arrows.HorizontalAlignment = HorizontalAlignment.Right; arrows.Margin = new(20);
        arrows.Children.Add(Icon("left", T("Trước", "Previous"), () => ChangeHero(-1), PanelBg));
        arrows.Children.Add(Icon("right", T("Sau", "Next"), () => ChangeHero(1), PanelBg));
        hero.Children.Add(arrows);
    }
    Button Favorite(Entry item)
    {
        bool Saved() => prefs.Saved.Any(x => x.Id == item.Id);
        StackPanel Label() => Saved() ? Labelled("saved", T("Đã lưu", "Saved"), Ink) : Labelled("add", T("Tủ phim", "My list"), Ink);
        var button = ActionButton(Label(), () => { });
        button.Click += async (_, _) =>
        {
            if (Saved()) prefs.Saved.RemoveAll(x => x.Id == item.Id); else prefs.Saved.Insert(0, item);
            prefs.Save(); button.Content = Label();
            if (Catalog.Token != null) try
                {
                    await Catalog.Request("user/favorites/toggle", default, new { slug = item.Id, name = item.Name, poster = item.Cover });
                }
                catch { Notify(T("Chỉ lưu trên máy", "Saved on this device only")); }
        };
        return button;
    }
    void Cards(IEnumerable<Entry> entries, WrapPanel? target = null)
    {
        entries = entries.Where(LibraryVisible);
        if (!entries.Any()) { if (feed is { Personal: true, End: false }) return; Body.Children.Add(Text(T("Chưa có nội dung.", "Nothing here yet."), 16, Muted)); return; }
        var wrap = target ?? new WrapPanel(); var fresh = wrap.Parent == null; if (fresh) Body.Children.Add(wrap);
        void Layout()
        {
            var span = wrap.ActualWidth;
            if (span < 200) return;
            var width = Math.Floor(span / Math.Max(1, Math.Floor(span / 170))) - 14;
            foreach (Button b in wrap.Children)
            {
                var card = (StackPanel)b.Content;
                card.Width = width; ((Border)card.Children[0]).Height = width * 1.46;
            }
        }
        if (fresh) wrap.SizeChanged += (_, e) => { if (e.WidthChanged) Layout(); };
        foreach (var e in entries)
        {
            var card = new StackPanel { Width = 168 }; var art = Frame(double.NaN, 245);
            card.Children.Add(art); waitingArt.Add((art, e, 320));
            var name = Text(e.Name, 15, null, true); name.Margin = new(0, 9, 0, 4);
            card.Children.Add(name); card.Children.Add(Text(e.Artist, 13, Muted));
            var b = ActionButton(card, () => DetailPage(e), ClearBg); b.Margin = new(0, 0, 14, 22); b.Padding = new(0); b.ToolTip = e.Name;
            if (category == "you" && tab == Tab.Home && keyword == "") AddHideMenu(b, e, wrap);
            wrap.Children.Add(b);
        }
        if (!fresh) Layout(); QueueArt();
    }
    void DrawLibrary()
    {
        FilmShelf(T("Đã nhắc lịch", "Reminders"), prefs.Reminders.Select(e => e.Source == "" ? e : e with { Artist = T("Đã có phim", "Available") }), null, e => CalendarItem(prefs.Reminders.First(x => x.Id == e.Id), e.Genre));
        var history = prefs.History.Where(LibraryVisible).ToList();
        if (history.Count > 0) Body.Children.Add(ActionButton(T("Xóa lịch sử xem", "Clear viewing history"), ClearHistory, ClearBg));
        Heading(T("Xem tiếp", "Continue watching")); Cards(history);
        if (history.Count > 0 && Body.Children[Body.Children.Count - 1] is WrapPanel wrap)
        {
            foreach (Button button in wrap.Children)
            {
                var entry = history[wrap.Children.IndexOf(button)];
                var menu = new ContextMenu();
                var remove = new MenuItem { Header = T("Xóa khỏi Xem tiếp", "Remove from Continue watching") };
                remove.Click += async (_, _) =>
                {
                    var ct = navigation.Token;
                    try
                    {
                        if (Catalog.Token != null) await Catalog.Request("user/history/delete", ct, new { slug = entry.Id });
                        if (ct.IsCancellationRequested) return;
                        prefs.History.RemoveAll(e => e.Id == entry.Id); prefs.Save(); Navigate(Tab.Library);
                    }
                    catch { if (!ct.IsCancellationRequested) Notify(T("Không xóa được lịch sử", "Could not remove history item")); }
                };
                menu.Items.Add(remove); button.ContextMenu = menu;
            }
        }
        Heading(T("Phim đã lưu", "My list")); Cards(prefs.Saved.Where(LibraryVisible));
    }
    string oldQuery = ""; int oldPage;
    void DetailPage(Entry film)
    {
        if (!LibraryVisible(film)) return;
        if (tab != Tab.Detail) { previousScroll = Page.VerticalOffset; origin = tab; oldQuery = keyword; oldPage = pageNo; }
        selected = film.Id; detailBack = film;
        Navigate(Tab.Detail);
    }
    async Task DrawDetail(CancellationToken ct)
    {
        var back = ActionButton(Labelled("back", T("Quay lại", "Back"), Ink), () => Navigate(origin, oldQuery, oldPage, previousScroll), ClearBg);
        back.HorizontalAlignment = HorizontalAlignment.Left; Body.Children.Add(back);
        var data = await Catalog.Movie(selected, ct); ct.ThrowIfCancellationRequested();
        if (detailBack?.Restricted == true) data = data with { Title = data.Title with { IsSecret = true } };
        var title = data.Title;
        var dock = new DockPanel { Margin = new(0, 16, 0, 10) }; var poster = Frame(204, 298, 16); poster.Margin = new(0, 0, 32, 0);
        Art(poster, title, 420); dock.Children.Add(poster);
        var info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        var name = Text(title.Name, 32, null, true); name.TextWrapping = TextWrapping.Wrap; info.Children.Add(name);
        info.Children.Add(Text(title.Artist, 15, Muted)); FilmInfo(data, info);
        var desc = Text(data.Description, 15); desc.TextWrapping = TextWrapping.Wrap; desc.MaxHeight = 105; desc.Margin = new(0, 16, 18, 18); info.Children.Add(desc);
        if (data.Description.Length > 220)
        {
            var more = ActionButton(T("Giới thiệu", "Synopsis"), () =>
            {
                var parent = Sheet(title.Name);
                var summary = Text(data.Description, 16);
                summary.TextWrapping = TextWrapping.Wrap;
                parent.Children.Add(summary);
            }, PanelBg);
            info.Children.Add(more);
            more.HorizontalAlignment = HorizontalAlignment.Left;
            more.Margin = new(0, 0, 0, 10);
        }

        var buttons = new WrapPanel(); info.Children.Add(buttons); dock.Children.Add(info); Body.Children.Add(dock);
        void Actions()
        {
            buttons.Children.Add(Favorite(title));
            buttons.Children.Add(ActionButton(T("Bình luận", "Comments"), () => Community(title)));
            buttons.Children.Add(ActionButton(T("Chia sẻ", "Share"), () =>
            {
                try { Clipboard.SetText("https://phim.maniakov.bond/phim/" + Uri.EscapeDataString(title.Id)); Notify(T("Đã sao chép liên kết", "Link copied")); } catch { Notify(T("Không sao chép được.", "Could not copy.")); }
            }));
        }
        _ = MoreFilms(title, ct);
        if (data.Servers.Count == 0) { Actions(); Heading(T("Chưa có tập để xem", "No playable episodes")); return; }
        var servers = new WrapPanel(); var episodes = new WrapPanel(); Body.Children.Add(servers); Body.Children.Add(episodes);
        var last = prefs.History.FirstOrDefault(x => x.Id == selected);
        void Choose(Season season)
        {
            buttons.Children.Clear(); servers.Children.Clear(); episodes.Children.Clear();
            var start = Math.Clamp(last?.Episode ?? 0, 0, season.Episodes.Count - 1);
            void Open(int index)
            {
                var ep = season.Episodes[index];
                try
                {
                    StartEpisode(data, season, index, index == last?.Episode ? last.Resume : 0);
                }
                catch { Notify(T("Không mở được tập này", "Cannot open episode")); }
            }
            buttons.Children.Add(ActionButton(Labelled("play", last == null ? T("Xem ngay", "Play") : T("Xem tiếp", "Resume"), AccentInk), () => Open(start), Accent));
            Actions();
            foreach (var s in data.Servers) servers.Children.Add(ActionButton(s.Name, () => Choose(s), season == s ? Active : ClearBg));
            for (var i = 0; i < season.Episodes.Count; i++)
            {
                int id = i;
                var ep = ActionButton(season.Episodes[id].Name, () => Open(id), start == id ? Accent : PanelBg);
                ep.Margin = new(0, 8, 8, 0); ep.MinWidth = 66; episodes.Children.Add(ep);
            }
        }
        Choose(data.Servers[0]);
    }

}
