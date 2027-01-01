using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ManiFlix;

// The two web tracks share one gesture and one playhead. Draw in DIPs, including
// fractional pixels. Only the visible fill is rounded, never a separate thumb.
public sealed class TimeRail : RangeBase
{
    static readonly KeySpline Glide = new(.22, .75, .2, 1), Tap = new(.2, .72, .24, 1);
    static double Ease(double t, KeySpline spline) => SystemParameters.ClientAreaAnimation ? spline.GetSplineProgress(Math.Clamp(t, 0, 1)) : 1;
    internal bool Expanded, Light, Buffered;
    internal double Fraction { get; private set; }
    internal bool Held { get; private set; }
    internal long Duration;
    internal readonly List<FilmMarker> Markers = [];
    static readonly Brush CutColor = new SolidColorBrush(Color.FromRgb(247, 176, 76));
    static readonly Brush IntroColor = new SolidColorBrush(Color.FromRgb(100, 192, 255));
    internal Action<long>? Commit;
    double rail = 4, oldRail = 4, goal = 4, start, from, tipX, tipStart, tipAlpha, tipFrom, lastX;
    double? travel;
    bool preview;
    static double Now => Stopwatch.GetTimestamp() * 1000d / Stopwatch.Frequency;
    static readonly Brush TipBg = new SolidColorBrush(Color.FromArgb(239, 21, 21, 27));
    FormattedText? label;
    public TimeRail()
    {
        Focusable = true; Cursor = Cursors.Hand; UseLayoutRounding = false;
        Maximum = 1; Minimum = 0;
        MouseLeave += (_, _) => { if (!Held) ShowTip(false); };
        LostMouseCapture += (_, _) => Cancel();
        Unloaded += (_, _) => Cancel();
    }
    internal void Reset()
    {
        Cancel(); Markers.Clear(); Duration = 0; travel = null; Value = Fraction = 0; tipAlpha = tipFrom = 0; Buffered = false; InvalidateVisual();
    }
    internal void Cancel()
    {
        Held = false; ShowTip(false); if (IsMouseCaptured) ReleaseMouseCapture();
    }
    void ShowTip(bool on)
    {
        if (on == preview) return;
        preview = on; tipStart = Now; tipFrom = tipAlpha;
    }
    internal void Press(double x)
    {
        if (Duration <= 0 || !IsEnabled) return;
        Held = true; from = Fraction; travel = Now;
        MoveTo(x, true);
    }
    internal void MoveTo(double x, bool initial = false)
    {
        if (Duration <= 0 || ActualWidth <= 0) return;
        ShowTip(true); tipX = Math.Clamp(x / ActualWidth, 0, 1);
        if (Held && (initial || Math.Abs(x - lastX) > .5))
        {
            if (!initial) travel = null;
            lastX = x; Value = tipX;
        }
        InvalidateVisual();
    }
    internal void Finish()
    {
        if (!Held) return;
        var target = (long)(Duration * Value); Cancel(); Commit?.Invoke(target);
    }
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (Duration <= 0 || !CaptureMouse()) return;
        e.Handled = true; Press(e.GetPosition(this).X);
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (Held && e.LeftButton != MouseButtonState.Pressed) { Cancel(); return; }
        MoveTo(e.GetPosition(this).X);
    }
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if (!Held) return; MoveTo(e.GetPosition(this).X); Finish(); e.Handled = true;
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key is Key.Home or Key.End && Duration > 0) { Commit?.Invoke(e.Key == Key.Home ? 0 : Duration - 1); e.Handled = true; }
        else base.OnKeyDown(e);
    }
    internal void Step(double progress)
    {
        double now = Now;
        var target = Held ? 12 : IsMouseOver || IsKeyboardFocused ? 8 : Expanded ? 5 : 4;
        if (goal != target) { start = now; oldRail = rail; goal = target; }
        double height = oldRail + (goal - oldRail) * Ease((now - start) / (Held ? 200 : 320), Glide);
        double alpha = tipFrom + ((preview ? 1 : 0) - tipFrom) * Ease((now - tipStart) / 160, Glide);
        if (!Held) Value = Math.Clamp(progress, 0, 1);
        var fraction = Value;
        if (travel is double t)
        {
            double u = Ease((now - t) / 290, Tap);
            fraction = from + (fraction - from) * u; if (u >= 1) travel = null;
        }
        if (height == rail && fraction == Fraction && tipAlpha == alpha) return;
        rail = height; Fraction = fraction; tipAlpha = alpha;
        InvalidateVisual();
    }
    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight, y = (h - rail) / 2;
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
        var ink = Light ? Brushes.Black : Brushes.White;
        void Paint(double width, double opacity)
        {
            dc.PushOpacity(opacity);
            dc.DrawRoundedRectangle(ink, null, new Rect(0, y, width, rail), rail / 2, rail / 2);
            dc.Pop();
        }
        Paint(w, Held ? .32 : IsMouseOver ? .28 : .22);
        if (Buffered) Paint(w, .26);
        if (Fraction > 0) Paint(w * Fraction, Held ? 1 : .89);
        if (Duration > 0) foreach (var marker in Markers)
        {
            var x = w * Math.Min(1, marker.Start * 1000 / Duration);
            var end = w * Math.Min(1, marker.Until(Duration) * 1000 / Duration);
            if (end > x) dc.DrawRoundedRectangle(marker.Mode == "cut" ? CutColor : IntroColor, null, new Rect(x, y, end - x, rail), rail / 2, rail / 2);
        }
        if (tipAlpha <= 0 || Duration <= 0) return;
        var time = Shell.TimeLabel((long)(Duration * tipX));
        if (label?.Text != time) label = new FormattedText(time, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(Shell.Reading, FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal), 13, Brushes.White, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        double width = Math.Max(56, label.Width + 22), center = Math.Clamp(tipX * w, width / 2 + 3, Math.Max(width / 2 + 3, w - width / 2 - 3));
        double top = h / 2 - 41 + 4 * (1 - tipAlpha);
        dc.PushOpacity(tipAlpha);
        dc.DrawRoundedRectangle(TipBg, null, new Rect(center - width / 2, top, width, 28), 14, 14);
        dc.DrawText(label, new Point(center - label.Width / 2, top + (28 - label.Height) / 2));
        dc.Pop();
    }
}

// LibVLC emits positions in coarse steps. Predict between samples, correct
// gradually, and stop predicting when the media clock stops advancing.
internal sealed class PresentationClock
{
    long raw = -1, beforeSeek = -1;
    public double Position => position;
    double stamp, position, frame, seekUntil, requested;
    public void Seek(long ms, double now)
    {
        if (raw >= 0) beforeSeek = raw;
        raw = -1; stamp = frame = now; requested = position = ms; seekUntil = now + 650;
    }
    public double Read(long ms, double now, bool moving, double speed)
    {
        double dt = Math.Max(0, now - frame); frame = now;
        if (ms < 0) return position;
        // VLC can still report the old sample immediately after a short paused seek.
        if (seekUntil > now && (Math.Abs(ms - requested) > 400 || ms == beforeSeek && ms != requested)) return position;
        seekUntil = 0;
        // A delayed first timestamp is not evidence that sound has started.
        if (ms == 0 && raw <= 0 && requested == 0) { stamp = now; raw = 0; return position = 0; }
        if (raw < 0 || Math.Abs(ms - position) > 750 || dt > 750)
        {
            raw = ms; stamp = now; position = ms; dt = 0;
        }
        if (raw != ms) { raw = ms; stamp = now; }
        if (!moving) { stamp = now; return position; }
        if (now - stamp > 480) return position;
        var wanted = ms + (now - stamp) * speed;
        position += dt * speed + Math.Clamp((wanted - position - dt * speed) * .12, -dt * .36, dt * .36);
        return position;
    }
}

public partial class Shell
{
    PresentationClock presentation = new();
    bool scrubbing => Seek.Held;
    bool lastHeld;
    long lastElapsed = -1, lastTotal = -1;
    static double FrameTime => Stopwatch.GetTimestamp() * 1000d / Stopwatch.Frequency;
    void StartPresentation(PresentationClock? carried)
    {
        // At handoff the UI already follows the incoming player. Keep its smooth clock.
        presentation = carried ?? new();
        lastElapsed = lastTotal = -1;
        if (carried == null || !IsVisible || WindowState == WindowState.Minimized)
        {
            Elapsed.Text = "0:00"; Total.Text = "–:––"; Seek.Reset();
        }
        else Seek.Cancel();
        Seek.Commit = JumpVisible;
        WakePresentation();
    }
    bool rendering;
    double idleAt;
    void WakePresentation()
    {
        if (current == null || !IsVisible || WindowState == WindowState.Minimized) return;
        idleAt = FrameTime + 900;
        if (rendering) return;
        rendering = true;
        CompositionTarget.Rendering += RenderPlayer;
    }
    void SuspendPresentation()
    {
        if (!rendering) return;
        rendering = false;
        CompositionTarget.Rendering -= RenderPlayer;
    }
    void StopPresentation()
    {
        SuspendPresentation();
        Seek.Cancel();
    }
    void RenderPlayer(object? sender, EventArgs args)
    {
        if (player == null || current == null || !IsVisible || WindowState == WindowState.Minimized) return;
        double now = FrameTime;
        var length = player.Length;
        bool playing = !ended && player.IsPlaying;
        if (playing || scrubbing || lyricBox?.IsVisible == true && (wheelGoal.HasValue || scrollDuration > 0)) idleAt = now + 900;
        else if (now > idleAt) { SuspendPresentation(); return; }
        var time = presentation.Read(player.Time, now, playing, Math.Max(.1, player.Rate));
        if (incoming is { } deck && nextSheet != null)
        {
            var nextTime = nextSheet.Clock.Read(deck.Time, now, deck.IsPlaying && !mixPaused, Math.Max(.1, deck.Rate));
            if (previewNext) { time = nextTime; length = deck.Length; }
        }
        if (length > 0) time = Math.Min(time, length);
        Seek.Duration = Math.Max(0, length);
        Seek.IsEnabled = length > 0 && LyricPlayer?.IsSeekable == true;
        Seek.Light = light && tab != Tab.Playing;
        Seek.Step(length > 0 ? time / length : 0);
        var value = (long)(scrubbing ? length * Seek.Value : time) / 1000;
        if (value != lastElapsed) { Elapsed.Text = TimeLabel(value * 1000); lastElapsed = value; }
        if (lastTotal != length) { Total.Text = length > 0 ? TimeLabel(length) : "–:––"; lastTotal = length; }
        if (lastHeld != scrubbing)
        {
            lastHeld = scrubbing;
            foreach (var label in new[] { Elapsed, Total })
            {
                var scale = new ScaleTransform();
                label.RenderTransform = scale; label.RenderTransformOrigin = new(.5, .5);
                var anim = new DoubleAnimation(scrubbing ? 1 : 1.06, scrubbing ? 1.06 : 1, TimeSpan.FromMilliseconds(220));
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, anim); scale.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
            }
        }
        if (lyricBox?.IsVisible == true) Follow(time / 1000 + Offset(), now);
        if (mixHint != null)
        {
            mixHint.Visibility = inMix && !scrubbing ? Visibility.Visible : Visibility.Hidden;
            UpdateIdleControls(playing, now);
        }
    }
}
