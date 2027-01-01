using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ManiFlix;

public static class Motion
{
    // Lower decorative work first. Never throttle the media clock or lyric timing.
    internal static bool LightLoad { get; } = Environment.ProcessorCount <= 2 ||
        RenderOptions.ProcessRenderMode == System.Windows.Interop.RenderMode.SoftwareOnly ||
        (RenderCapability.Tier >> 16) < 2 ||
        GC.GetGCMemoryInfo().TotalAvailableMemoryBytes is > 0 and <= 4L * 1024 * 1024 * 1024;
    public static Duration Speed(int ms) => new(TimeSpan.FromMilliseconds(SystemParameters.ClientAreaAnimation ? ms : 0));
    public static Duration Fast => Speed(110);
    public static Duration Settle => Speed(140);

    internal static void Ease(Animatable target, DependencyProperty property, double to, int ms, double? from = null)
    {
        var d = new DoubleAnimation(from ?? (double)target.GetValue(property), to, Speed(ms)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }, FillBehavior = FillBehavior.Stop };

        target.SetValue(property, to);
        target.BeginAnimation(property, d);
    }
    internal static void Reveal(FrameworkElement element, double offset = 10)
    {
        if (!SystemParameters.ClientAreaAnimation) return;
        var y = new TranslateTransform();
        element.RenderTransform = y;
        Ease(y, TranslateTransform.YProperty, 0, 165, offset);
        element.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, Speed(140)) { FillBehavior = FillBehavior.Stop });
    }
}

public sealed class VolumeRail : RangeBase
{
    static DependencyProperty VisualNumber(string name, double initial) => DependencyProperty.Register(name, typeof(double), typeof(VolumeRail),
        new FrameworkPropertyMetadata(initial, FrameworkPropertyMetadataOptions.AffectsRender));
    static readonly DependencyProperty FillProperty = VisualNumber("FillAmount", 0);
    static readonly DependencyProperty SizeProperty = VisualNumber("RailSize", 4);
    internal double Display => (double)GetValue(FillProperty);
    bool held;
    public VolumeRail()
    {
        Cursor = Cursors.Hand;
        UseLayoutRounding = false;
        Focusable = true;
        MouseEnter += (_, _) => Expand();
        MouseLeave += (_, _) => Expand();
        IsKeyboardFocusedChanged += (_, _) => Expand();
        LostMouseCapture += (_, _) => Release();
        Unloaded += (_, _) => Release();
    }
    protected override AutomationPeer OnCreateAutomationPeer() => new RangeBaseAutomationPeer(this);
    void Glide(DependencyProperty dp, double value, int ms)
    {
        double from = (double)GetValue(dp);
        SetValue(dp, value);
        BeginAnimation(dp, ms > 0 && IsLoaded && SystemParameters.ClientAreaAnimation ?
            new DoubleAnimation(from, value, Motion.Speed(ms)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }, FillBehavior = FillBehavior.Stop } : null);
    }
    void Expand() => Glide(SizeProperty, held ? 10 : IsMouseOver || IsKeyboardFocused ? 7 : 4, held ? 135 : 230);
    protected override void OnValueChanged(double oldValue, double newValue)
    {
        base.OnValueChanged(oldValue, newValue);
        Glide(FillProperty, newValue / 100, held ? 0 : 190);
    }
    internal void SetAt(double x)
    {
        if (ActualWidth > 0) Value = Math.Round(Math.Clamp(x / ActualWidth, 0, 1) * 100);
    }
    void Release()
    {
        if (!held) return;
        held = false;
        if (IsMouseCaptured) ReleaseMouseCapture();
        Expand();
    }
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (!CaptureMouse()) return;
        SetAt(e.GetPosition(this).X);
        held = true; Expand(); e.Handled = true;
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (!held) return;
        if (e.LeftButton != MouseButtonState.Pressed) { Release(); return; }
        SetAt(e.GetPosition(this).X); e.Handled = true;
    }
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if (!held) return;
        SetAt(e.GetPosition(this).X); Release(); e.Handled = true;
    }
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        Value = Math.Clamp(Value + Math.Sign(e.Delta) * 3, 0, 100); e.Handled = true;
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down)
        {
            Value = Math.Clamp(Value + (e.Key is Key.Left or Key.Down ? -5 : 5), 0, 100);
            e.Handled = true;
        }
        else base.OnKeyDown(e);
    }
    protected override void OnRender(DrawingContext dc)
    {
        double h = (double)GetValue(SizeProperty), r = h / 2, y = (ActualHeight - h) / 2;
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
        dc.PushOpacity(.22 + .015 * (h - 4));
        dc.DrawRoundedRectangle(Foreground, null, new Rect(0, y, ActualWidth, h), r, r);
        dc.Pop();
        if (Display > 0) dc.DrawRoundedRectangle(Foreground, null, new Rect(0, y, ActualWidth * Display, h), r, r);
    }
}
