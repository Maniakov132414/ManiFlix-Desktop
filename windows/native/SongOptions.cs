using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using System.IO;

namespace ManiFlix;

public partial class Shell
{
    readonly DispatcherTimer sleep = new() { Interval = TimeSpan.FromMinutes(30) };
    double Offset() => LyricSong is { } song ? prefs.LyricOffsets.GetValueOrDefault(song.Id) : 0;
    void DismissOverlay() { Overlay.Visibility = Visibility.Collapsed; Overlay.Child = null; }
    StackPanel Sheet(string title)
    {
        var body = new StackPanel { Width = 355 };
        var bar = new DockPanel { Margin = new(0, 0, 0, 10) };
        var close = Icon("close", T("Đóng", "Close"), DismissOverlay);
        DockPanel.SetDock(close, Dock.Right); bar.Children.Add(close);
        bar.Children.Add(Text(title, 21, null, true)); body.Children.Add(bar);
        Overlay.Child = new Border
        {
            Child = new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = Math.Max(210, (tab == Tab.Playing ? PlayerSurface.ActualHeight : Page.ActualHeight) - 78) },
            CornerRadius = new(17),
            Background = PanelBg,
            Padding = new(20),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        Overlay.Visibility = Visibility.Visible; Motion.Reveal((FrameworkElement)Overlay.Child); close.Focus(); return body;
    }
    void Enqueue(Entry item, bool next)
    {
        if (current?.Song != true) return;
        if (item.Id == current.Id) return;
        CancelMix();
        var playing = queue[cursor];
        shuffledRanks.Remove(item.Id);
        queue.RemoveAll(t => t.Id == item.Id);
        cursor = queue.IndexOf(playing);
        queue.Insert(next ? cursor + 1 : queue.Count, item);
        if (QueueOpen) Navigate(Tab.Playing);
        Notify(next ? T("Sẽ phát tiếp theo", "Playing next") : T("Đã thêm vào hàng đợi", "Added to queue"));
    }
    Button More(Entry item, Action? hide = null)
    {
        var button = Icon("more", T("Tùy chọn", "Options") + " · " + item.Name, () => { });
        button.Foreground = Muted;
        button.Click += (_, _) => SongMenu(button, item, hide);
        return button;
    }
    void Options(Button anchor, Action<Action<string, string, Action>> fill)
    {
        var popup = new Popup { PlacementTarget = anchor, Placement = PlacementMode.Bottom, StaysOpen = false, AllowsTransparency = true };
        var items = new StackPanel { Width = 258 };
        popup.Child = new Border
        {
            Background = PanelBg,
            BorderBrush = Active,
            BorderThickness = new(1),
            CornerRadius = new(14),
            Padding = new(6),
            Child = new ScrollViewer { Content = items, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = Math.Min(540, ActualHeight - 100) }
        };
        void Option(string icon, string label, Action click)
        {
            var b = ActionButton(Labelled(icon, label, Ink, 14), () => { popup.IsOpen = false; click(); }, ClearBg);
            b.HorizontalContentAlignment = HorizontalAlignment.Left; b.Padding = new(10, 8, 10, 8); b.Margin = new(0); items.Children.Add(b);
        }
        fill(Option);
        popup.Opened += (_, _) => { Motion.Reveal((FrameworkElement)popup.Child, -5); if (items.Children.Count > 0) items.Children[0].Focus(); };
        popup.PreviewKeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Escape) { popup.IsOpen = false; e.Handled = true; } };
        popup.IsOpen = true;
    }
    Button CollectionOptions(Shelf section)
    {
        var b = Icon("more", T("Tùy chọn", "Options") + " · " + section.Name, () => { });
        b.Click += (_, _) => Options(b, add =>
        {
            async void Choose(bool shuffle, bool? next = null)
            {
                if (section.Collection == null) return;
                var ct = navigation.Token;
                try
                {
                    var songs = await Catalog.Playlist(section.Collection, prefs.English, ct);
                    if (ct.IsCancellationRequested || songs.Count == 0) return;
                    if (shuffle) songs = songs.OrderBy(_ => Random.Shared.Next()).ToList();
                    if (next == null) { SelectSong(songs, 0); return; }
                    if (current?.Song != true) return;
                    CancelMix();
                    var existing = queue.Select(x => x.Id).ToHashSet();
                    var added = songs.Where(x => existing.Add(x.Id)).ToList();
                    queue.InsertRange(next.Value ? cursor + 1 : queue.Count, added);
                    if (QueueOpen) RefreshSide();
                    Notify(T("Đã thêm vào hàng đợi", "Added to queue") + " · " + added.Count);
                }
                catch when (ct.IsCancellationRequested) { }
                catch { Notify(T("Không thể mở danh sách", "Playlist unavailable")); }
            }
            add("play", T("Phát ngay", "Play now"), () => Choose(false));
            add("shuffle", T("Trộn bài", "Shuffle"), () => Choose(true));
            if (current?.Song == true)
            {
                add("next", T("Phát tiếp theo", "Play next"), () => Choose(false, true));
                add("queue", T("Thêm vào hàng đợi", "Add to queue"), () => Choose(false, false));
            }
        }); return b;
    }
    void SongMenu(Button anchor, Entry item, Action? hide) => Options(anchor, Option =>
    {
        var local = item.Id.StartsWith("file:");
        if (!local)
        {
            bool liked = prefs.Liked.Any(e => e.Id == item.Id);
            Option("heart", liked ? T("Bỏ yêu thích", "Remove favorite") : T("Thêm vào yêu thích", "Add to favorites"), () =>
            {
                if (liked) prefs.Liked.RemoveAll(e => e.Id == item.Id); else prefs.Liked.Insert(0, item);
                prefs.Save();
                if (tab == Tab.Music && (shelfDetail?.Songs == prefs.Liked || country == "liked" || (country == lastMarket && shelfDetail == null && keyword == ""))) Navigate(Tab.Music, scroll: Page.VerticalOffset);
                else Notify(liked ? T("Đã bỏ yêu thích", "Removed from favorites") : T("Đã thêm vào yêu thích", "Added to favorites"));
            });
        }
        if (current?.Id != item.Id)
        {
            Option("play", T("Phát ngay", "Play now"), () => { if (current?.Song == true) { Enqueue(item, true); cursor++; Play(queue[cursor]); } else SelectSong([item], 0); });
            if (current?.Song == true) Option("next", T("Phát tiếp theo", "Play next"), () => Enqueue(item, true));
            if (current?.Song == true) Option("queue", T("Thêm vào hàng đợi", "Add to queue"), () => Enqueue(item, false));
            if (QueueOpen && queue.Contains(item))
            {
                var position = queue.IndexOf(item);
                if (position > 0) Option("up", T("Đưa lên", "Move up"), () => MoveSong(position, position - 1));
                if (position < queue.Count - 1) Option("down", T("Đưa xuống", "Move down"), () => MoveSong(position, position + 1));
            }
            if (tab == Tab.Playing && queue.Contains(item)) Option("close", T("Xóa khỏi hàng đợi", "Remove from queue"), () =>
                        {
                            CancelMix(); int i = queue.IndexOf(item); if (i < 0) return; shuffledRanks.Remove(item.Id); queue.RemoveAt(i); if (i < cursor) cursor--; Navigate(Tab.Playing);
                        });
        }
        else
        {
            Option("art", T("Nền phát nhạc", "Playback background"), () => RenderPriority(Sheet(T("Ưu tiên nền phát nhạc", "Playback background order"))));
            Option("lyrics", T("Nguồn lời bài hát", "Lyrics source"), () => { if (LyricSong is { } song) LyricsOptions(song); });
            if (lyrics.Count > 0) Option("clock", T("Căn thời gian lời", "Lyrics timing"), Timing);
            if (QueueOpen && queue.Count > 1)
                Option("close", T("Chỉ giữ bài đang phát", "Keep only current song"), () => { CancelMix(); queue = [queue[cursor]]; cursor = 0; shuffledRanks.Clear(); Navigate(Tab.Playing); });
            else Option("queue", T("Xem hàng đợi", "View queue"), () => { OpenQueue(); });
            Option("repeat", prefs.Repeat ? T("Tắt lặp lại", "Disable repeat") : T("Lặp lại bài hát", "Repeat track"), ChangeRepeat);
            Option("clock", sleep.IsEnabled ? T("Hủy hẹn giờ", "Cancel sleep timer") : T("Hẹn dừng sau 30 phút", "Sleep in 30 minutes"), () => { if (sleep.IsEnabled) sleep.Stop(); else sleep.Start(); });
        }
        Option("music", (prefs.AutoMix ? T("Tắt ", "Disable ") : T("Bật ", "Enable ")) + "AutoMix", ChangeAutoMix);
        if (hide != null) Option("close", T("Không quan tâm", "Not interested"), hide);
        if (!local)
        {
            Option("person", T("Xem nghệ sĩ", "View artist"), () => _ = RelatedMusic(item, false));
            Option("art", T("Xem album", "View album"), () => _ = RelatedMusic(item, true));
            Option("music", T("Tạo radio từ bài hát", "Start song radio"), () => _ = SongRadio(item));
            Option("link", T("Sao chép liên kết bài hát", "Copy song link"), () =>
                        {
                            try { Clipboard.SetText("https://phim.maniakov.bond/Music/" + item.Id[6..]); Notify(T("Đã sao chép liên kết", "Copied link")); }
                            catch { Notify(T("Không thể sao chép", "Could not copy link")); }
                        });
        }
        if (current?.Id == item.Id) Option("close", T("Dừng phát", "Stop playback"), Stop);
    });
    void ShowShortcuts()
    {
        var panel = Sheet(T("Phím tắt", "Shortcuts"));
        void KeyRow(string key, string vi, string en) => Setting(panel, T(vi, en), Text(key, 14, Muted, true));
        KeyRow("Space / K", "Phát hoặc tạm dừng", "Play or pause");
        KeyRow("← / →", "Tua 5 giây", "Seek 5 seconds");
        if (current?.Song == true) KeyRow("J / L", "Tua 5 giây", "Seek 5 seconds");
        else KeyRow("J / L", "Tua 10 giây khi xem phim", "Seek 10s in films");
        KeyRow("F", "Điện ảnh hoặc toàn màn hình", "Cinema or full screen");
        KeyRow("C", "Lời bài hát hoặc phụ đề", "Lyrics or captions");
        KeyRow("M", "Tắt hoặc bật tiếng", "Mute or unmute");
        KeyRow("↑ / ↓", "Âm lượng", "Volume");
        KeyRow("P / N", "Bài hoặc tập trước và sau", "Previous or next");
        KeyRow("Esc", "Quay lại", "Back");
        KeyRow("Ctrl + /", "Mở hoặc đóng phím tắt", "Toggle shortcuts");
    }

    void Timing()
    {
        if (LyricSong is not { } song) return;
        var body = Sheet(T("Căn thời gian lời", "Lyrics timing"));
        var row = Row(); row.HorizontalAlignment = HorizontalAlignment.Center;
        var value = Text("", 21, null, true); value.Width = 120; value.TextAlignment = TextAlignment.Center;
        void Set(double delta)
        {
            if (LyricSong != song) { DismissOverlay(); return; }
            var t = Math.Clamp(Math.Round(delta, 1), -30, 30);
            if (t == 0) prefs.LyricOffsets.Remove(song.Id); else prefs.LyricOffsets[song.Id] = t;
            WakePresentation();
            prefs.Save(); value.Text = t.ToString("+0.0;-0.0;0.0") + " s";
        }
        row.Children.Add(ActionButton("− 0.1", () => Set(Offset() - .1), Active)); row.Children.Add(value);
        row.Children.Add(ActionButton("+ 0.1", () => Set(Offset() + .1), Active));
        body.Children.Add(row); Set(Offset());
        var reset = ActionButton(T("Đặt lại", "Reset"), () => Set(0), ClearBg); reset.Margin = new(0, 14, 0, 0); body.Children.Add(reset);
    }
    void LyricsOptions(Entry song)
    {
        var body = Sheet(T("Nguồn lời bài hát", "Lyrics source"));
        void Source(string name, string choice)
        {
            var b = ActionButton(name, () =>
            {
                if (LyricSong != song) { DismissOverlay(); return; }
                ReplaceSheet(choice); showLyrics = true; coverOnly = false;
                Navigate(Tab.Playing);
            }, VisibleSheet.Source == choice ? Active : ClearBg);
            body.Children.Add(b);
        }
        Source(T("Tự động", "Automatic"), "auto");
        if (!song.Id.StartsWith("file:"))
        {
            Source("LRCLIB", "lrc");
            if (Catalog.Token != null) Source("Spicy Lyrics", "spicy");
        }
        body.Children.Add(ActionButton(T("Mở tệp lời…", "Open lyrics file…"), async () =>
        {
            var picker = new Microsoft.Win32.OpenFileDialog { Filter = "LRC, TTML|*.lrc;*.ttml" };
            if (picker.ShowDialog(this) != true || LyricSong != song) return;
            try
            {
                if (new FileInfo(picker.FileName).Length > 512000) throw new InvalidDataException();
                var rows = await Catalog.ReadLyrics(picker.FileName, (LyricPlayer?.Length ?? 0) / 1000d, default);
                if (LyricSong != song) return;
                if (rows.Count == 0) throw new InvalidDataException();
                ReplaceSheet("file", rows); showLyrics = true; coverOnly = false; Navigate(Tab.Playing);
            }
            catch { DismissOverlay(); Notify(T("Không đọc được lời đồng bộ", "Invalid synced lyrics")); }
        }, ClearBg));
    }
}
