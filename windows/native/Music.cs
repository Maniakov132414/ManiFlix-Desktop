using System.IO;
using System.Windows.Documents;
using System.Windows.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace ManiFlix;

public partial class Shell
{
    List<Entry> queue = [];
    int cursor = -1;
    readonly List<(Button Button, Entry Item)> songButtons = [];
    // Keep each sheet and its request with its own decoder during an overlap.
    sealed class SongSheet(string source = "auto") : IDisposable
    {
        public readonly CancellationTokenSource Request = new();
        public readonly string Source = source;
        public PresentationClock Clock { get; init; } = new();
        public List<Line> Rows = [];
        public bool Loading, Loaded;
        public void Dispose() { Request.Cancel(); Request.Dispose(); }
    }
    SongSheet mainSheet = new();
    SongSheet? nextSheet;
    SongSheet VisibleSheet => previewNext && nextSheet != null ? nextSheet : mainSheet;
    Entry? LyricSong => previewNext && pendingIndex >= 0 && pendingIndex < queue.Count ? queue[pendingIndex] : current;
    LibVLCSharp.Shared.MediaPlayer? LyricPlayer => previewNext ? incoming : player;
    List<Line> lyrics
    {
        get => VisibleSheet.Rows;
        set { VisibleSheet.Rows = value; VisibleSheet.Loaded = value.Count > 0; }
    }
    void ReplaceSheet(string source, List<Line>? rows = null)
    {
        var fresh = new SongSheet(source) { Clock = VisibleSheet.Clock };
        if (rows != null) { fresh.Rows = rows; fresh.Loaded = true; }
        VisibleSheet.Dispose();
        if (previewNext) nextSheet = fresh; else mainSheet = fresh;
    }
    int activeLine = -1;
    ScrollViewer? lyricBox;
    StackPanel? linesPanel;
    bool showLyrics;
    DateTime scrollAfter;
    void DrawMusic()
    {
        if (keyword != "") Heading(T("Kết quả tìm kiếm", "Search results"));
        if (!visible.Any()) Body.Children.Add(Text(T("Không tìm thấy bài hát.", "No songs found."), 15, Muted));
        SongRows(Body, visible, true);
    }
    void SongRows(StackPanel parent, List<Entry> tracks, bool add, bool picks = false, int start = 0)
    {
        for (int i = start; i < tracks.Count; i++)
        {
            parent.Children.Add(SongRow(parent, tracks, i, picks));
        }
        QueueArt();
    }
    DockPanel SongRow(StackPanel? parent, List<Entry> tracks, int idx, bool picks)
    {
        var e = tracks[idx];
        var row = new DockPanel { Margin = new(0, 1, 8, 1) };
        var more = More(e, picks ? () => { prefs.HiddenTitles[e.Id] = e.Name; prefs.Hidden.Add(e.Id); prefs.Save(); parent!.Children.Remove(row); songButtons.RemoveAll(x => x.Item == e); tracks.Remove(e); } : null);
        DockPanel.SetDock(more, Dock.Right); row.Children.Add(more);
        var content = new DockPanel();
        var rank = Text((idx + 1).ToString("00"), 13, Muted); rank.Width = 38; content.Children.Add(rank);
        var cover = Frame(48, 48, 7); if (parent == Body && (shelfDetail != null || picks || country is "recent" or "liked")) waitingArt.Add((cover, e, 100)); else Art(cover, e, 100); cover.Margin = new(0, 0, 14, 0); content.Children.Add(cover);
        var labels = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        labels.Children.Add(Text(e.Name, 15, null, true)); labels.Children.Add(Text(e.Artist, 13, Muted));
        content.Children.Add(labels);
        var b = ActionButton(content, () =>
        {
            if (parent != null) SelectSong(tracks, picks ? tracks.IndexOf(e) : idx);
            else if (tracks == paintedQueue && idx < queue.Count && queue[idx] == e)
            {
                if (idx == cursor) Toggle();
                else { cursor = idx; Play(queue[idx]); }
            }
        }, (parent == null ? idx == cursor : e.Id == current?.Id) ? Active : ClearBg);
        b.HorizontalContentAlignment = HorizontalAlignment.Stretch; b.Padding = new(12, 7, 12, 7); b.ToolTip = e.Name;
        b.PreviewMouseRightButtonUp += (_, ev) => { ev.Handled = true; more.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); };
        if (parent != null) songButtons.Add((b, e));
        row.Children.Add(b);
        return row;
    }
    // Realize covers and commands only around the viewport, even for long playlists.
    sealed class QueueView : ListBox
    {
        readonly Shell owner;
        internal sealed record Slot(List<Entry> Tracks, int Index);
        public QueueView(Shell owner)
        {
            this.owner = owner;
            Background = ClearBg;
            BorderThickness = Padding = new(0);
            ItemContainerStyle = (Style)FindResource("QueueItem");
            ScrollViewer.SetHorizontalScrollBarVisibility(this, ScrollBarVisibility.Disabled);
            ScrollViewer.SetCanContentScroll(this, true);
            VirtualizingPanel.SetIsVirtualizing(this, true);
            VirtualizingPanel.SetVirtualizationMode(this, VirtualizationMode.Recycling);
            VirtualizingPanel.SetScrollUnit(this, ScrollUnit.Pixel);
            VirtualizingPanel.SetCacheLength(this, new VirtualizationCacheLength(.5));
        }
        protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
        {
            base.PrepareContainerForItemOverride(element, item);
            var slot = (Slot)item;
            ((ListBoxItem)element).Content = owner.SongRow(null, slot.Tracks, slot.Index, false);
        }
    }
    static bool SupportedFile(string path) => Path.IsPathFullyQualified(path) && !path.StartsWith(@"\\") &&
        Path.GetExtension(path).ToLowerInvariant() is ".mp3" or ".m4a" or ".flac" or ".wav" or ".opus" or ".ogg" or ".aac" or ".wma";
    void EnableDrop()
    {
        AllowDrop = true;
        static IEnumerable<string> Paths(IDataObject data) => data.GetData(DataFormats.FileDrop) is string[] paths ? paths.Where(SupportedFile) : [];
        PreviewDragOver += (_, e) => { e.Effects = Paths(e.Data).Any() ? DragDropEffects.Copy : DragDropEffects.None; e.Handled = true; };
        PreviewDrop += (_, e) =>
        {
            e.Handled = true;
            var tracks = Paths(e.Data).Where(File.Exists).Distinct(StringComparer.OrdinalIgnoreCase).Select(path =>
            {
                var uri = new Uri(path).AbsoluteUri;
                return new Entry(uri, Path.GetFileNameWithoutExtension(path), Path.GetExtension(path).TrimStart('.').ToUpperInvariant(), Source: uri);
            }).ToList();
            if (tracks.Count == 0 || App.Test) return;
            if (Movie.IsVisible) Stop();
            SelectSong(tracks, 0);
            if (tab != Tab.Playing) { showLyrics = false; coverOnly = true; Navigate(Tab.Playing); }
        };
    }
    void SelectSong(List<Entry> tracks, int index)
    {
        if (index < 0 || index >= tracks.Count) return;
        queue = tracks.ToList(); cursor = index;
        shuffledRanks.Clear();
        if (prefs.Shuffle) ShuffleUpcoming();
        Play(queue[cursor]);
    }
    void Advance(int direction, bool auto = false)
    {
        if (queue.Count == 0 || current?.Song != true) return;
        var next = cursor + direction;
        if (auto && prefs.Repeat) next = cursor;
        if (next < 0 || next >= queue.Count) { if (!auto) Jump(0); return; }
        cursor = next; Play(queue[next]);
    }
    async Task LoadSheet(SongSheet sheet, Entry song, LibVLCSharp.Shared.MediaPlayer media)
    {
        sheet.Loading = true;
        var ct = sheet.Request.Token;
        try
        {
            if (!song.Id.StartsWith("file:"))
            {
                for (int i = 0; i < 50 && media.Length <= 0; i++)
                {
                    await Task.Delay(100, ct);
                    ct.ThrowIfCancellationRequested();
                }
            }
            var rows = await Catalog.Lyrics(song, media.Length / 1000d, ct, sheet.Source);
            if (!ct.IsCancellationRequested) sheet.Rows = rows;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Lyrics lookup: " + ex.GetType().Name); }
        finally
        {
            sheet.Loading = false;
            sheet.Loaded = true;
            if (!ct.IsCancellationRequested && sheet == VisibleSheet && showLyrics && tab == Tab.Playing)
                RenderLines();
        }
    }

    void ShowSheet()
    {
        if (!showLyrics || tab != Tab.Playing || linesPanel == null || LyricSong is not { } song || LyricPlayer is not { } media) return;
        var sheet = VisibleSheet;
        if (paintedLines == sheet.Rows) return;
        if (sheet.Loaded) { RenderLines(); return; }
        paintedLines = sheet.Rows;
        linesPanel.Children.Clear(); ResetVerse();
        linesPanel.Children.Add(Text(T("Đang tải lời…", "Loading lyrics…"), 16, Pending));
        if (!sheet.Loading) _ = LoadSheet(sheet, song, media);
    }
    void RenderLines()
    {
        if (linesPanel == null) return;
        WakePresentation();
        paintedLines = lyrics;
        linesPanel.Children.Clear();
        ResetVerse();
        if (lyrics.Count == 0)
        {
            linesPanel.Children.Add(Text(T("Chưa tìm thấy lời đồng bộ.", "No synced lyrics found."), 17, Pending));
            var retry = ActionButton(T("Thử lại", "Try again"), () => { if (paintedLines == lyrics && !VisibleSheet.Loading) { ReplaceSheet(VisibleSheet.Source); ShowSheet(); } });
            retry.HorizontalAlignment = HorizontalAlignment.Left; retry.Margin = new(0, 12, 0, 0); linesPanel.Children.Add(retry);
            return;
        }
        BuildVerse();
    }
}
