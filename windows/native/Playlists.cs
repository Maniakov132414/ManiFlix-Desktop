using System.Windows.Input;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace ManiFlix;

public partial class Shell
{
    // Artwork from each playlist's public Apple Music metadata, loaded from its CDN.
    record Market(string Code, string Vi, string En, string Image);
    static readonly Market[] Markets = [
        new("vn","Việt Nam","Vietnam","1d/d6/98/1dd69820-a953-756e-c05a-0a5b97b83313/3653ab8a-c2a8-438d-b43d-1131c491b347"),
        new("us","Mỹ","USA","5a/2d/d7/5a2dd754-88c1-9de9-766d-a589be23a9c9/1a26f042-49d1-4cc1-aec9-26956c88f1a2"),
        new("kr","Hàn Quốc","South Korea","b3/95/7c/b3957cc8-84ee-a3d5-3ced-2356cea5ae75/8e815c58-d2e8-4328-b057-6a1f9a19e806"),
        new("jp","Nhật Bản","Japan","6e/f9/8c/6ef98cac-42df-ab4e-a987-9345ef6e5936/90983955-97f3-4770-8d2c-fd15c85e4761"),
        new("gb","Anh","UK","4a/75/e6/4a75e6b1-a9d8-417b-c777-fcc3083b7b41/b25fec6b-9e04-4963-875c-183240efaa5b"),
        new("th","Thái Lan","Thailand","ab/a4/22/aba4224d-8fa8-b9f0-594c-0e9743d65101/038ef370-0d53-433a-a45d-0078ca07122c")
    ];
    string PlaylistTitle(Market m) => "Top 100: " + T(m.Vi, m.En);
    string? playOnLoad;
    record Shelf(string Name, List<Entry>? Songs = null, Market? Market = null, CollectionCard? Collection = null, EditorialRow? Group = null);
    Shelf? shelfDetail;
    double exploreOffset;
    Shelf? parentShelf;
    double parentOffset;
    void OpenShelf(Shelf section, bool play = false)
    {
        parentShelf = shelfDetail?.Group != null ? shelfDetail : null;
        if (parentShelf != null) parentOffset = Page.VerticalOffset;
        else exploreOffset = Page.VerticalOffset;
        shelfDetail = section;
        if (section.Market is Market m) country = m.Code;
        playOnLoad = play ? country : null;
        Navigate(Tab.Music);
    }
    void BackToExplore()
    {
        shelfDetail = parentShelf; parentShelf = null; country = lastMarket;
        Navigate(Tab.Music, scroll: shelfDetail == null ? exploreOffset : parentOffset);
    }
    async Task Explore(CancellationToken ct)
    {
        var header = new DockPanel { Margin = new(0, 0, 0, 8) };
        if (shelfDetail != null)
            header.Children.Add(Icon("back", T("Quay lại", "Back"), BackToExplore));
        if (shelfDetail?.Collection is CollectionCard entry)
        {
            var banner = Frame(entry.Heading.Length > 0 ? 352 : 198, 198, 14);
            banner.Margin = new(10, 0, 28, 0); Art(banner, new Entry(entry.Url, entry.Title, Cover: entry.Cover), 800);
            System.Windows.Automation.AutomationProperties.SetName(banner, entry.Title);
            header.Children.Add(banner);
            var summary = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var title = Text(entry.Title, 30, null, true); title.TextWrapping = TextWrapping.Wrap;
            summary.Children.Add(title);
            header.Children.Add(summary);
        }
        if (shelfDetail?.Collection == null)
        {
            var heading = Text(shelfDetail?.Name ?? T("Nghe ngay", "Listen Now"), 30, null, true);
            heading.TextWrapping = TextWrapping.Wrap;
            header.Children.Add(heading);
        }
        Body.Children.Add(header);
        if (shelfDetail?.Group is EditorialRow group)
        {
            var wrap = new WrapPanel();
            foreach (var card in group.Cards) wrap.Children.Add(EditorialCard(card, false));
            Body.Children.Add(wrap); _ = Dispatcher.InvokeAsync(ShowArt, System.Windows.Threading.DispatcherPriority.Loaded); return;
        }
        var status = Text(T("Đang tải…", "Loading…"), 14, Muted);
        Body.Children.Add(status);
        visible = [];
        ChartData? data = null;
        List<EditorialRow> rows = [];
        List<Entry>? playlist = null;
        if (shelfDetail?.Collection is CollectionCard item)
            playlist = await Catalog.Playlist(item, prefs.English, ct);
        else if (shelfDetail?.Songs == null)
        {
            var news = shelfDetail == null ? Catalog.Featured(prefs.English, ct) : null;
            try { data = await Chart(country, ct); } catch when (news != null && !ct.IsCancellationRequested) { }
            if (news != null) rows = await news;
            if (data == null && rows.Count == 0) throw new InvalidOperationException();
        }
        ct.ThrowIfCancellationRequested();
        visible = playlist ?? shelfDetail?.Songs ?? data?.Tracks ?? [];
        Body.Children.Remove(status);
        if (shelfDetail != null)
        {
            var actions = Row(); actions.Margin = new(0, 10, 0, 16);
            actions.Children.Add(ActionButton(Labelled("play", T("Phát", "Play"), AccentInk), () => { if (visible.Count > 0) SelectSong(visible, 0); }, Accent));
            var count = visible.Count + T(" bài hát", " songs");
            if (data != null) count += (data.Backup ? T(" (dự phòng)", " (backup)") : data.Updated?.LocalDateTime.ToString("   ·   dd/MM HH:mm"));
            actions.Children.Add(Text("   " + count + "   ", 14, Muted));
            if (shelfDetail.Collection != null) actions.Children.Add(CollectionOptions(shelfDetail));
            if (shelfDetail.Collection != null && header.Children[header.Children.Count - 1] is StackPanel info) info.Children.Add(actions);
            else Body.Children.Add(actions);
            DrawMusic(); _ = Dispatcher.InvokeAsync(ShowArt, System.Windows.Threading.DispatcherPriority.Loaded); return;
        }
        var daily = rows.FirstOrDefault(r => r.Title.StartsWith("Daily Top 100") || r.Title.StartsWith("Top 100 H", StringComparison.OrdinalIgnoreCase));
        foreach (var section in rows.Where(r => r != daily).Take(3))
        {
            CollectionShelf(section);
            if (section.Hero && prefs.Liked.Count > 0) SongsShelf(new(T("Yêu thích", "Favorites"), prefs.Liked));
        }
        if (!rows.Take(3).Any(r => r.Hero) && prefs.Liked.Count > 0) SongsShelf(new(T("Yêu thích", "Favorites"), prefs.Liked));
        if (visible.Count > 0)
        {
            CompactSongs(new(T("Đang gây nghiện", "On repeat"), visible));
            foreach (var section in rows.Where(r => r != daily).Skip(3).Take(4)) CollectionShelf(section);
            var groups = visible.Where(s => s.Genre.Length > 0).GroupBy(s => s.Genre).Where(g => g.Count() >= 3)
                .OrderByDescending(g => g.Count()).Take(6);
            foreach (var g in groups)
            {
                var title = g.Key.ToLowerInvariant() switch
                {
                    "pop" => T("Pop bắt tai", "Pop on repeat"),
                    "hip-hop/rap" or "rap" or "hip-hop" => T("Rap căng đét", "Bars for days"),
                    "r&b/soul" => T("Đêm trôi cùng R&B", "R&B after hours"),
                    "k-pop" => T("Trạm K-Pop", "K-Pop station"),
                    "rock" => T("Rock hết cỡ", "Rock out"),
                    "dance" or "electronic" => T("Lên sàn thôi", "Hit the floor"),
                    "alternative" => T("Một chút khác biệt", "Off the beaten track"),
                    "indie pop" => T("Góc Indie", "Indie corner"),
                    _ => g.Key
                };
                var sorted = g.OrderBy(song => visible.IndexOf(song) < 18).ToList(); SongsShelf(new(title, sorted));
            }
        }
        foreach (var section in rows.Where(r => r != daily).Skip(visible.Count == 0 ? 3 : 7)) CollectionShelf(section);
        if (daily != null) CollectionShelf(daily);
        else
        {
            var cards = ShelfRow(T("Top 100 hằng ngày", "Daily Top 100"), null);
            foreach (var market in Markets) cards.Children.Add(MarketCard(market));
        }
        _ = Dispatcher.InvokeAsync(ShowArt, System.Windows.Threading.DispatcherPriority.Loaded);
    }

    StackPanel ShelfRow(string name, Action? open)
    {
        var row = Row();
        var scroll = new ScrollViewer { Content = row, HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled, PanningMode = PanningMode.HorizontalOnly, Focusable = false };
        var bar = new DockPanel { Margin = new(0, 10, 0, 6) };
        void Arrow(string glyph, int dir)
        {
            var b = Icon(glyph, dir > 0 ? T("Sau", "Next") : T("Trước", "Previous"), () => scroll.ScrollToHorizontalOffset(scroll.HorizontalOffset + dir * Math.Max(184, Math.Floor(scroll.ViewportWidth / 184) * 184)));
            b.Foreground = Muted; b.Width = 32; b.Height = 32;
            DockPanel.SetDock(b, Dock.Right); bar.Children.Add(b);
            void Refresh() { b.Visibility = scroll.ScrollableWidth > 0 ? Visibility.Visible : Visibility.Collapsed; b.IsEnabled = dir > 0 ? scroll.HorizontalOffset < scroll.ScrollableWidth - 1 : scroll.HorizontalOffset > 1; }
            scroll.ScrollChanged += (_, _) => Refresh(); scroll.Loaded += (_, _) => Refresh();
        }
        Arrow("right", 1); Arrow("left", -1);
        var title = Text(name, 22, null, true);
        if (open != null)
        {
            var label = Row(); label.Children.Add(title); label.Children.Add(Glyph("right", 20, Muted)); var b = ActionButton(label, open, ClearBg); b.Padding = new(0, 3, 10, 3); b.HorizontalAlignment = HorizontalAlignment.Left; bar.Children.Add(b);
        }
        else bar.Children.Add(title);
        Point? down = null; double origin = 0;
        scroll.PreviewMouseLeftButtonDown += (_, e) => { if (e.StylusDevice == null) { down = e.GetPosition(scroll); origin = scroll.HorizontalOffset; } };
        scroll.PreviewMouseMove += (_, e) =>
        {
            if (down is not Point p || e.LeftButton != MouseButtonState.Pressed) return;
            var dx = e.GetPosition(scroll).X - p.X;
            if (!scroll.IsMouseCaptured && Math.Abs(dx) < 6) return;
            scroll.CaptureMouse(); scroll.ScrollToHorizontalOffset(origin - dx); e.Handled = true;
        };
        scroll.PreviewMouseLeftButtonUp += (_, e) => { down = null; if (scroll.IsMouseCaptured) { scroll.ReleaseMouseCapture(); e.Handled = true; } };
        scroll.PreviewMouseWheel += (_, e) => { if (Keyboard.Modifiers != ModifierKeys.Shift) Page.ScrollToVerticalOffset(Page.VerticalOffset - e.Delta); else scroll.ScrollToHorizontalOffset(scroll.HorizontalOffset - e.Delta * 1.5); e.Handled = true; };
        if (name != "") Body.Children.Add(bar);
        else if (Body.Children.OfType<DockPanel>().FirstOrDefault() is DockPanel head)
        {
            var left = bar.Children[1]; var right = bar.Children[0]; bar.Children.Clear();
            head.Children.Insert(0, left); head.Children.Insert(0, right);
        }
        Body.Children.Add(scroll); scroll.ScrollChanged += (_, _) => QueueArt(); return row;
    }
    void SongsShelf(Shelf shelf)
    {
        var row = ShelfRow(shelf.Name, () => OpenShelf(shelf));
        var songs = shelf.Songs!;
        for (int i = 0; i < Math.Min(18, songs.Count); i++)
        {
            var item = songs[i]; var index = i;
            var column = new StackPanel { Width = 168 };
            var art = Frame(168, 168, 10); art.Margin = new(0, 0, 0, 7);
            waitingArt.Add((art, item, 340)); column.Children.Add(art);
            column.Children.Add(Text(item.Name, 15, null, true)); column.Children.Add(Text(item.Artist, 14, Muted));
            var button = ActionButton(column, () => SelectSong(songs, index), item.Id == current?.Id ? Active : ClearBg);
            button.Padding = new(4, 5, 4, 6); button.Margin = new(0, 0, 8, 6); button.ToolTip = item.Name + " · " + item.Artist;
            songButtons.Add((button, item));
            var cell = new Grid(); cell.Children.Add(button);
            var more = More(item); more.HorizontalAlignment = HorizontalAlignment.Right; more.VerticalAlignment = VerticalAlignment.Top;
            more.Margin = new(0, 12, 18, 0); more.Foreground = Brushes.White; more.Background = ColorOf("#A5101014");
            more.Width = more.Height = 31; more.Opacity = 0;
            cell.MouseEnter += (_, _) => more.Opacity = 1; cell.MouseLeave += (_, _) => more.Opacity = 0;
            more.IsKeyboardFocusedChanged += (_, _) => more.Opacity = more.IsKeyboardFocused ? 1 : 0;
            button.PreviewMouseRightButtonUp += (_, e) => { e.Handled = true; more.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); };
            cell.Children.Add(more); row.Children.Add(cell);
        }
    }
    Grid MarketCard(Market m)
    {
        var section = new Shelf(PlaylistTitle(m), Market: m);
        var tile = Frame(178, 178, 9);
        Art(tile, new Entry(m.Code, section.Name, Cover: "https://is1-ssl.mzstatic.com/image/thumb/Features/v4/" + m.Image + ".png/400x400cc.jpg"), 400);
        var group = new Grid { Margin = new(0, 0, 14, 20) };
        var button = ActionButton(tile, () => OpenShelf(section), PanelBg);
        button.ToolTip = section.Name; button.Padding = new(0); button.Margin = new(0);
        group.Children.Add(button);
        var play = Icon("play", T("Phát ", "Play ") + section.Name, () => OpenShelf(section, true), ColorOf("#AA101013"));
        play.Foreground = Brushes.White; play.Margin = new(16, 0, 0, 16); play.HorizontalAlignment = HorizontalAlignment.Left; play.VerticalAlignment = VerticalAlignment.Bottom;
        group.Children.Add(play); return group;
    }
}
