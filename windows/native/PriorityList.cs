using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace ManiFlix;

// Move visual rows during capture, commit the preference only on drop.
internal sealed class PriorityList : StackPanel
{
    const double Pitch = 46;
    int source = -1, target = -1;
    double start;
    bool moved;
    Action? click;
    public Action<int, int>? Commit;
    public Brush Highlight = Brushes.Transparent;
    readonly DispatcherTimer edge = new() { Interval = TimeSpan.FromMilliseconds(24) };
    ScrollViewer? scroller;

    public PriorityList()
    {
        LostMouseCapture += (_, _) => End(false);
        Unloaded += (_, _) => End(false);
        PreviewMouseMove += (_, e) =>
        {
            if (source < 0) return;
            if (e.LeftButton != MouseButtonState.Pressed) { End(false); return; }
            UpdatePosition(e.GetPosition(this).Y); e.Handled = true;
        };
        PreviewMouseLeftButtonUp += (_, e) =>
        {
            if (source < 0) return;
            var p = e.GetPosition(this);
            UpdatePosition(p.Y);
            End(p.X >= -40 && p.X <= ActualWidth + 40 && p.Y >= -Pitch && p.Y <= ActualHeight + Pitch);
            e.Handled = true;
        };
        edge.Tick += (_, _) =>
        {
            if (scroller == null || !IsMouseCaptured) return;
            var y = Mouse.GetPosition(scroller).Y;
            double step = y < 35 ? -9 : y > scroller.ActualHeight - 35 ? 9 : 0;
            if (step == 0) return;
            scroller.ScrollToVerticalOffset(scroller.VerticalOffset + step);
            UpdatePosition(Mouse.GetPosition(this).Y);
        };
    }
    internal void Bind(DockPanel row, Button label, FrameworkElement grip, Action select)
    {
        int i = Children.Count;
        row.Height = Pitch - 2;
        row.RenderTransform = new TranslateTransform();
        row.Background = Brushes.Transparent;
        Children.Add(row);
        void Start(object sender, MouseButtonEventArgs e)
        {
            label.Focus();
            if (!CaptureMouse()) return;
            e.Handled = true;
            Begin(i, e.GetPosition(this).Y);
            if (sender == label) click = select;
        }
        label.PreviewMouseLeftButtonDown += Start;
        grip.PreviewMouseLeftButtonDown += Start;
        label.PreviewKeyDown += (_, e) =>
        {
            if (Keyboard.Modifiers != ModifierKeys.Control || e.Key is not (Key.Up or Key.Down)) return;
            e.Handled = true;
            int next = i + (e.Key == Key.Up ? -1 : 1);
            if (next >= 0 && next < Children.Count) Commit?.Invoke(i, next);
        };
    }
    internal void Begin(int index, double y)
    {
        source = target = index; start = y; moved = false;
        click = null;
    }
    internal void UpdatePosition(double y)
    {
        if (source < 0) return;
        var delta = y - start;
        if (!moved)
        {
            if (Math.Abs(delta) < SystemParameters.MinimumVerticalDragDistance) return;
            moved = true;
            var row = (DockPanel)Children[source];
            SetZIndex(row, 5); row.Background = Highlight; Cursor = Cursors.SizeNS;
            for (DependencyObject? p = this; p != null; p = VisualTreeHelper.GetParent(p))
                if (p is ScrollViewer v && IsMouseCaptured) { scroller = v; edge.Start(); break; }
        }
        delta = Math.Clamp(delta, -source * Pitch, (Children.Count - 1 - source) * Pitch);
        var t = (TranslateTransform)Children[source].RenderTransform;
        t.BeginAnimation(TranslateTransform.YProperty, null); t.Y = delta;
        var next = source + (int)Math.Round(delta / Pitch);
        if (target == next) return;
        target = next;
        for (int j = 0; j < Children.Count; j++)
        {
            if (j == source) continue;
            double offset = j > source && j <= target ? -Pitch : j < source && j >= target ? Pitch : 0;
            var slide = (TranslateTransform)Children[j].RenderTransform;
            if ((double)slide.GetAnimationBaseValue(TranslateTransform.YProperty) != offset)
                Motion.Ease(slide, TranslateTransform.YProperty, offset, 175);
        }
    }
    internal void End(bool accept)
    {
        if (source < 0) return;
        var from = source;
        var to = target;
        var select = click;
        source = -1; click = null;
        edge.Stop(); scroller = null;
        if (IsMouseCaptured) ReleaseMouseCapture();
        Cursor = null;
        if (!moved) { if (accept) select?.Invoke(); return; }
        var row = (DockPanel)Children[from];
        SetZIndex(row, 0); row.Background = Brushes.Transparent;
        if (accept && from != to) Commit?.Invoke(from, to);
        else foreach (UIElement child in Children) Motion.Ease((TranslateTransform)child.RenderTransform, TranslateTransform.YProperty, 0, 180);
    }
    internal void Reflow(int from, int to)
    {
        for (int j = 0; j < Children.Count; j++)
        {
            int old = j == to ? from : j >= from && j < to ? j + 1 : j > to && j <= from ? j - 1 : j;
            if (old == j) continue;
            double previous = ((TranslateTransform)Children[old].RenderTransform).Y;
            offsets[j] = (old - j) * Pitch + previous;
        }
    }
    readonly Dictionary<int, double> offsets = [];
    internal void Settle(int to)
    {
        foreach (var (j, dy) in offsets) Motion.Ease((TranslateTransform)Children[j].RenderTransform, TranslateTransform.YProperty, 0, 220, dy);
        offsets.Clear();
        if (IsVisible && ((DockPanel)Children[to]).Children[^1] is Button button) button.Focus();
    }
}
