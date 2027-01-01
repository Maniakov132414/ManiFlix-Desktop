using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ManiFlix;

public partial class Shell
{
    readonly List<(Border Host, Entry Item, int Width)> waitingArt = [];
    readonly List<(Border Host, Entry Item, int Width)> rendered = [];
    static int MaxCovers => Motion.LightLoad ? 60 : 125;
    bool artPending;
    void QueueArt()
    {
        if (artPending || (waitingArt.Count == 0 && rendered.Count < MaxCovers)) return;
        artPending = true;
        Dispatcher.InvokeAsync(() => { artPending = false; ShowArt(); }, System.Windows.Threading.DispatcherPriority.Loaded);
    }
    void ShowArt()
    {
        if (rendered.Count >= MaxCovers)
        {
            foreach (var entry in rendered.ToArray())
            {
                if (!Page.IsAncestorOf(entry.Host)) { rendered.Remove(entry); continue; }
                var point = entry.Host.TranslatePoint(new(), Page);
                if (point.Y >= -Page.ActualHeight * 2 && point.Y <= Page.ActualHeight * 3) continue;
                entry.Host.Tag = null; entry.Host.Background = PanelBg;
                rendered.Remove(entry); waitingArt.Add(entry);
            }
        }
        if (waitingArt.Count == 0) return;
        foreach (var (host, item, width) in waitingArt.ToArray())
        {
            if (!host.IsLoaded || !Page.IsAncestorOf(host)) continue;
            var p = host.TranslatePoint(new Point(0, 0), Page);
            if (p.Y > Page.ActualHeight + 180 || p.Y < -host.ActualHeight - 120 || p.X > Page.ActualWidth + 220 || p.X < -host.ActualWidth) continue;
            waitingArt.Remove((host, item, width)); rendered.Add((host, item, width));
            Art(host, item, width);
        }
    }
    Grid EditorialCard(CollectionCard item, bool hero)
    {
        double width = hero ? 368 : 168;
        var section = new Shelf(item.Title, Collection: item);
        var tile = new StackPanel { Width = width, VerticalAlignment = VerticalAlignment.Top };
        var cover = Frame(width, hero ? 211 : width, 9);
        waitingArt.Add((cover, new Entry(item.Url, item.Title, Cover: item.Cover), hero ? (Motion.LightLoad ? 560 : 800) : (Motion.LightLoad ? 256 : 360)));
        tile.Children.Add(cover);
        if (!hero)
        {
            var title = Text(item.Title, 14, null, true); title.TextWrapping = TextWrapping.Wrap; title.MaxHeight = 40; title.Margin = new(0, 7, 0, 0);
            tile.Children.Add(title); tile.Children.Add(Text(item.Subtitle, 13, Muted));
        }
        var group = new Grid { Margin = new(0, 0, 8, 8), VerticalAlignment = VerticalAlignment.Top };
        var button = ActionButton(tile, () => OpenShelf(section), ClearBg);
        System.Windows.Automation.AutomationProperties.SetName(button, item.Title); button.Padding = new(4); button.Margin = new(0); button.ToolTip = item.Title;
        group.Children.Add(button);
        var play = Icon("play", T("Phát ", "Play ") + item.Title, () => OpenShelf(section, true), ColorOf("#88101013"));
        play.Foreground = Brushes.White; play.Height = play.Width = 32; play.FontSize = 14;
        play.Margin = new(0, 0, 14, hero ? 14 : 58); play.HorizontalAlignment = HorizontalAlignment.Right; play.VerticalAlignment = VerticalAlignment.Bottom;
        if (!hero)
        {
            play.Opacity = 0;
            group.MouseEnter += (_, _) => play.Opacity = 1;
            group.MouseLeave += (_, _) => play.Opacity = 0;
            play.IsKeyboardFocusedChanged += (_, _) => play.Opacity = play.IsKeyboardFocused ? 1 : 0;
        }
        group.Children.Add(play);
        var more = CollectionOptions(section);
        more.Foreground = Brushes.White; more.Background = ColorOf("#AC101114");
        more.Margin = new(0, 12, 13, 0); more.HorizontalAlignment = HorizontalAlignment.Right; more.VerticalAlignment = VerticalAlignment.Top;
        more.Width = more.Height = 32; more.Opacity = 0;
        group.MouseEnter += (_, _) => more.Opacity = 1;
        group.MouseLeave += (_, _) => more.Opacity = 0;
        more.IsKeyboardFocusedChanged += (_, _) => more.Opacity = more.IsKeyboardFocused ? 1 : 0;
        button.PreviewMouseRightButtonUp += (_, e) => { e.Handled = true; more.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); };
        group.Children.Add(more);
        return group;
    }
    void CollectionShelf(EditorialRow section)
    {
        if (section.Tracks.Count > 0) { CompactSongs(new(section.Title, section.Tracks)); return; }
        var row = ShelfRow(section.Title, section.Hero ? null : () => OpenShelf(new(section.Title, Group: section)));
        foreach (var item in section.Cards) row.Children.Add(EditorialCard(item, section.Hero));
        if (row.Parent is ScrollViewer scroller)
        {
            scroller.SizeChanged += (_, _) =>
            {
                var viewport = scroller.ActualWidth;
                if (viewport < 500) return;
                int slots = section.Hero ? (viewport < 1080 ? 2 : 3) : Math.Clamp((int)(viewport / 182), 4, 8);
                var width = Math.Floor(viewport / slots) - 16;
                foreach (Grid grid in row.Children)
                {
                    var tile = (StackPanel)((Button)grid.Children[0]).Content;
                    var cover = tile.Children.OfType<Border>().First();
                    tile.Width = cover.Width = width; cover.Height = section.Hero ? Math.Round(width * 550 / 960) : width;
                }
            };
        }
    }
    void CompactSongs(Shelf shelf)
    {
        var tracks = shelf.Songs!;
        var row = ShelfRow(shelf.Name, () => OpenShelf(shelf));
        StackPanel column = null!;
        for (int i = 0; i < Math.Min(tracks.Count, 24); i++)
        {
            if (i % 4 == 0) { column = new StackPanel { Width = 340, Margin = new(0, 0, 16, 8) }; row.Children.Add(column); }
            var e = tracks[i]; int index = i;
            var dock = new DockPanel();
            var cover = Frame(44, 44, 6); cover.Margin = new(0, 0, 10, 0);
            waitingArt.Add((cover, e, 100)); dock.Children.Add(cover);
            var plus = More(e);
            plus.Foreground = Muted; plus.FontSize = 13; plus.Margin = new(0);
            DockPanel.SetDock(plus, Dock.Right); dock.Children.Add(plus);
            var labels = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            labels.Children.Add(Text(e.Name, 14, null, true)); labels.Children.Add(Text(e.Artist, 13, Muted));
            var b = ActionButton(labels, () => SelectSong(tracks, index), current?.Id == e.Id ? Active : ClearBg);
            b.Padding = new(4, 1, 4, 1); b.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            b.ToolTip = e.Name; dock.Children.Add(b); songButtons.Add((b, e));
            cover.Cursor = System.Windows.Input.Cursors.Hand;
            cover.MouseLeftButtonUp += (_, _) => SelectSong(tracks, index);
            column.Children.Add(new Border { Child = dock, Padding = new(4, 6, 0, 6), BorderBrush = Active, BorderThickness = new(0, 0, 0, i % 4 == 3 ? 0 : 1) });
        }
    }
}
