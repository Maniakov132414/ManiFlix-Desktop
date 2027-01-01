using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Automation;
using System.Windows.Shapes;

namespace ManiFlix;

public partial class Shell
{
    sealed record VerseRow(Line Line, Button Hit, TextBlock Lead, List<TextBlock> Backing, Ellipse[] Dots, TextBlock Translation, TextBlock Reading);
    List<VerseRow> verses = [];
    readonly List<(Letter note, TextEffect ink, TextEffect light, TranslateTransform lift)> lit = [];
    TextBlock? liveGlow;
    // Resting words never inherit the active word's shadow or mouse-over color.
    static readonly Brush Pending = ColorOf("#82F8F6FF"), Sung = ColorOf("#F8F7FC");
    static Brush Rest => Brushes.White;
    double scrollGoal = -1, scrollElapsed, scrollDuration, scrollFrame, em;
    double? wheelGoal;
    double wheelFrame, lastSweep = double.NaN;
    bool reading;
    void ResetVerse()
    {
        wheelGoal = null; liveGlow = null; lastSweep = double.NaN; CancelTranslations(); verses.Clear(); lit.Clear(); activeLine = -1; scrollGoal = -1; scrollDuration = 0; reading = false;
    }
    void InitVerse(ScrollViewer sc)
    {
        sc.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
        sc.PanningMode = PanningMode.VerticalOnly;
        sc.CanContentScroll = false;
        sc.UseLayoutRounding = false;
        void Read()
        {
            WakePresentation();
            if (!reading && activeLine >= 0) { DimNeighbors(activeLine, true); verses[activeLine].Hit.Opacity = 1; }
            reading = true; scrollGoal = -1; scrollDuration = 0;
            scrollAfter = DateTime.UtcNow.AddSeconds(4);

        }
        sc.PreviewMouseWheel += (_, e) =>
        {
            e.Handled = true;
            if (sc.ScrollableHeight <= 0 || e.Delta == 0) return;
            Read();
            double step = SystemParameters.WheelScrollLines < 0 ? sc.ViewportHeight * .86
                : Math.Clamp(SystemParameters.WheelScrollLines * em * .88, 48, 180);
            if (!wheelGoal.HasValue) wheelFrame = FrameTime;
            wheelGoal = Math.Clamp((wheelGoal ?? sc.VerticalOffset) - e.Delta / 120d * step, 0, sc.ScrollableHeight);
        };
        sc.PreviewTouchMove += (_, _) => { wheelGoal = null; Read(); };
        sc.SizeChanged += (_, _) => { if (sc == lyricBox) { ResizeVerse(); WakePresentation(); } };
    }
    void ResizeVerse()
    {
        if (linesPanel == null || lyricBox == null || verses.Count == 0) return;
        var h = lyricBox.ActualHeight;
        linesPanel.Margin = new(6, h * .40, 6, h * .58);
        em = cinema ? Math.Clamp(ActualWidth * .026, 23, 50) : Math.Clamp(ActualWidth * .0272, 25, 46);
        if (liveGlow != null) { liveGlow.FontSize = em; liveGlow.LineHeight = em * 1.24; }
        foreach (var v in verses)
        {
            v.Hit.Padding = new(v.Dots.Length == 0 ? 0 : .62 * em, .35 * em, 0, .35 * em);
            v.Hit.MinHeight = v.Dots.Length == 0 ? 44 : 1.65 * em;
            v.Lead.FontSize = em; v.Lead.LineHeight = em * 1.24;
            foreach (var b in v.Backing) b.FontSize = em * .68; v.Translation.FontSize = v.Reading.FontSize = em * .68;
            foreach (var dot in v.Dots) { dot.Width = dot.Height = em * .32; dot.Margin = new(0, 0, .25 * em, 0); }
        }
    }
    void BuildVerse()
    {
        if (linesPanel == null) return;
        var score = LyricScore.Arrange(lyrics);
        foreach (var line in score)
        {
            var lead = Text(line.Text, 30, Rest, true);
            lead.TextWrapping = TextWrapping.Wrap;
            lead.FontWeight = FontWeights.ExtraBold;
            lead.TextAlignment = line.Right ? TextAlignment.Right : TextAlignment.Left;
            var group = new StackPanel();
            List<TextBlock> backing = []; Ellipse[] dots = [];
            if (line.BreakUntil.HasValue)
            {
                group.Orientation = Orientation.Horizontal;
                dots = Enumerable.Range(0, 3).Select(_ => new Ellipse
                {
                    Fill = Brushes.White,
                    Opacity = .17,
                    RenderTransformOrigin = new(.5, .5),
                    RenderTransform = new MatrixTransform(),
                    Effect = new DropShadowEffect { ShadowDepth = 0, Opacity = 0, Color = Colors.White }
                }).ToArray();
                foreach (var dot in dots) group.Children.Add(dot);
            }
            else
            {
                group.Children.Add(new Grid { Children = { lead } });
                foreach (var voice in line.Voices ?? [])
                {
                    var v = Text(voice.Text, 20, Rest, true); v.TextWrapping = TextWrapping.Wrap;
                    v.TextAlignment = lead.TextAlignment; backing.Add(v); group.Children.Add(v);
                }
            }
            int index = verses.Count;
            var hit = ActionButton(group, () =>
            {
                if (line.BreakUntil.HasValue) return;
                var first = line.Parts?.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.Value))?.Start ?? line.Start;
                var target = first >= line.Start && (index + 1 >= score.Count || first < score[index + 1].Start) ? first : line.Start;
                wheelGoal = null; scrollAfter = DateTime.MinValue; scrollGoal = -1;
                JumpVisible((long)((target - Offset()) * 1000));
            }, ClearBg);
            if (!line.BreakUntil.HasValue)
            {
                var sync = new MenuItem { Header = T("Khớp dòng này với nhạc đang phát", "Sync this line to playback") };
                sync.Click += (_,_) =>
                {
                    if (LyricSong is not { } song || player == null || !verses.Any(v => v.Hit == hit)) return;
                    double target = line.Parts?.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.Value))?.Start ?? line.Start;
                    double shift = target - (previewNext ? VisibleSheet.Clock : presentation).Position / 1000d;
                    if (Math.Abs(shift) > 30) { Notify(T("Chọn dòng gần hơn", "Select a closer line")); return; }
                    prefs.LyricOffsets[song.Id] = Math.Round(shift, 2);
                    WakePresentation();
                    prefs.Save(); scrollAfter = DateTime.MinValue;
                    Notify(T("Đã căn lời", "Lyrics synced"));
                };
                hit.ContextMenu = new ContextMenu(); hit.ContextMenu.Items.Add(sync);
            }
            hit.IsHitTestVisible = hit.Focusable = !line.BreakUntil.HasValue;
            hit.HorizontalContentAlignment = HorizontalAlignment.Stretch; hit.Margin = new(0);
            hit.RenderTransformOrigin = new(line.Right ? 1 : 0, .5); hit.RenderTransform = new ScaleTransform(.965, .965);
            AutomationProperties.SetName(hit, line.BreakUntil.HasValue ? T("Nhạc dạo", "Instrumental") : line.Text);
            TextBlock Second()
            {
                var extra = Text("", 19, Rest, true); extra.TextAlignment = lead.TextAlignment; extra.TextWrapping = TextWrapping.Wrap;
                extra.Visibility = Visibility.Collapsed; if (dots.Length == 0) group.Children.Add(extra); return extra;
            }
            verses.Add(new(line, hit, lead, backing, dots, Second(), Second()));
            hit.Opacity = .50;
            linesPanel.Children.Add(hit);
        }
        ResizeVerse();
    }
    void DimNeighbors(int index, bool manual)
    {
        if (index < 0) return;
        for (int i = Math.Max(0, index - 5); i <= Math.Min(index + 5, verses.Count - 1); i++)
        {
            int distance = Math.Abs(i - index);
            verses[i].Hit.Opacity = manual || distance < 2 ? .50 : distance == 2 ? .40 : .29;
        }
    }
    void FocusVerse(int next)
    {
        void Zoom(Button hit, double value)
        {
            var transform = (ScaleTransform)hit.RenderTransform;
            var anim = new DoubleAnimation(value, TimeSpan.FromMilliseconds(SystemParameters.ClientAreaAnimation ? 215 : 0)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
            transform.BeginAnimation(ScaleTransform.ScaleXProperty, anim); transform.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
        }
        if (activeLine >= 0)
        {
            var old = verses[activeLine];
            if (liveGlow?.Parent is Grid host) host.Children.Remove(liveGlow);
            liveGlow = null;
            old.Lead.TextEffects = null; old.Lead.Foreground = old.Translation.Foreground = old.Reading.Foreground = Rest; old.Lead.Effect = null;
            Zoom(old.Hit, .965);
            foreach (var b in old.Backing) b.Foreground = Rest;
            foreach (var dot in old.Dots) { dot.Opacity = .17; ((MatrixTransform)dot.RenderTransform).Matrix = Matrix.Identity; ((DropShadowEffect)dot.Effect).Opacity = 0; }
        }
        DimNeighbors(activeLine, true);
        activeLine = next; lastSweep = double.NaN; lit.Clear();
        DimNeighbors(activeLine, reading);
        if (next < 0) return;
        var v = verses[next]; Zoom(v.Hit, 1);
        v.Hit.Opacity = 1;
        v.Translation.Foreground = v.Reading.Foreground = Pending;
        v.Lead.Foreground = Pending;
        foreach (var backing in v.Backing) backing.Foreground = Pending;
        if (v.Dots.Length > 0) return;
        var end = next + 1 < verses.Count ? verses[next + 1].Line.Start : (LyricPlayer?.Length ?? 0) / 1000d;
        // Keep the base text and the light layer metrically identical. Only the
        // current graphemes draw into the layer with a shadow, even on wrapped rows.
        var baseEffects = new TextEffectCollection();
        var glowEffects = new TextEffectCollection();
        foreach (var g in LyricScore.Letters(v.Line, end))
        {
            var lift = new TranslateTransform();
            var ink = new TextEffect(null, Pending, null, g.Index, g.Length);
            var live = new TextEffect(lift, ClearBg, null, g.Index, g.Length);
            baseEffects.Add(ink); glowEffects.Add(live);
            lit.Add((g, ink, live, lift));
        }
        if (lit.Count == 0) { v.Lead.Foreground = Sung; return; }
        v.Lead.TextEffects = baseEffects;
        liveGlow = Text(v.Line.Text, 30, ClearBg, true);
        liveGlow.TextEffects = glowEffects;
        liveGlow.IsHitTestVisible = false;
        liveGlow.TextWrapping = v.Lead.TextWrapping;
        liveGlow.FontWeight = v.Lead.FontWeight;
        liveGlow.FontSize = v.Lead.FontSize;
        liveGlow.LineHeight = v.Lead.LineHeight;
        liveGlow.TextAlignment = v.Lead.TextAlignment;
        liveGlow.Effect = new DropShadowEffect { ShadowDepth = 0, Color = Colors.White, BlurRadius = em * (Motion.LightLoad ? .22 : .36), Opacity = .65 };
        ((Grid)v.Lead.Parent).Children.Add(liveGlow);
    }
    static double Smooth(double x) => x * x * (3 - 2 * x);
    void Breath(VerseRow v, double time)
    {
        double end = v.Line.BreakUntil!.Value, span = Math.Max(.01, end - v.Line.Start);
        double beat = 3 * (time - v.Line.Start) / span, release = Math.Min(.62, span * .15);
        double phase = Math.Clamp(1 - (end - time) / release, 0, 1), fall = Math.Max(0, (phase - .38) / .62);
        double pop = phase < .38 ? Smooth(phase / .38) : 1 - Smooth(fall);
        double drop = .075 * Math.Pow(Math.Sin(Math.PI * fall), 2), fade = Smooth(Math.Max(0, (fall - .22) / .78));
        for (int i = 0; i < 3; i++)
        {
            double turn = i == 2 ? Math.Min(.78, .97 - 3 * release / span) : .78;
            double f = Math.Clamp((beat - i) / turn, 0, 1);
            double lift = f == 1 ? 0 : Math.Pow(Math.Sin(Math.PI * f), 2);
            double lightUp = f < .5 ? lift : 1, glow = (.62 * lightUp + .38 * (lift + pop)) * (1 - fade);
            var dot = v.Dots[i];
            dot.Opacity = Math.Clamp(.4 + .6 * lightUp - .83 * fade, 0, 1);
            if (!SystemParameters.ClientAreaAnimation) continue;
            var scale = 1 + lift * .38 + pop * .42;
            ((MatrixTransform)dot.RenderTransform).Matrix = new(scale, 0, 0, scale, (i - 1) * .15 * pop * em, (drop - .29 * lift) * em);
            var shadow = (DropShadowEffect)dot.Effect; shadow.BlurRadius = .44 * glow * em; shadow.Opacity = Math.Min(1, glow);
        }
    }
    void Sweep(VerseRow row, double seconds)
    {
        if (row.Dots.Length > 0) { Breath(row, seconds); return; }
        double glow = 0;
        foreach (var (g, ink, highlight, lift) in lit)
        {
            var live = seconds >= g.Start && seconds < g.End;
            var color = live ? ClearBg : seconds >= g.End ? Sung : Pending;
            if (ink.Foreground != color) ink.Foreground = color;
            var shine = live ? Brushes.White : ClearBg;
            if (highlight.Foreground != shine) highlight.Foreground = shine;
            if (!live) { if (lift.Y != 0) lift.Y = 0; continue; }
            double edge = Math.Min(.5, (g.End - g.Start) / 2);
            double phase = Math.Min(1, Math.Min(seconds - g.Start, g.End - seconds) / edge);
            double rise = (.5 - .5 * Math.Cos(Math.PI * phase)) * (g.Held ? 1 + .13 * Math.Sin((seconds - g.Start) * Math.PI * 2.6) : 1);
            glow = Math.Max(glow, rise);
            if (SystemParameters.ClientAreaAnimation) lift.Y = -em * g.Height * rise;
        }
        if (liveGlow?.Effect is DropShadowEffect shadow) shadow.Opacity = .46 + .48 * Math.Min(1, glow);
        var extra = lit.Count == 0 || seconds >= lit[0].note.Start ? Sung : Pending;
        row.Translation.Foreground = row.Reading.Foreground = extra;
        for (int j = 0; j < row.Backing.Count; j++)
        {
            var voice = row.Line.Voices![j];
            row.Backing[j].Foreground = seconds >= voice.Start && seconds < (voice.End ?? double.PositiveInfinity) ? Sung : Pending;
        }
    }
    void Follow(double seconds, double now)
    {
        if (lyricBox == null || linesPanel == null || verses.Count == 0) return;
        int lo = 0, hi = verses.Count;
        while (lo < hi) { var mid = (lo + hi) / 2; if (verses[mid].Line.Start <= seconds) lo = mid + 1; else hi = mid; }
        if (lo - 1 != activeLine) FocusVerse(lo - 1);
        var hit = activeLine >= 0 ? verses[activeLine].Hit : null;
        if (hit != null && seconds != lastSweep) Sweep(verses[activeLine], seconds);
        lastSweep = seconds;
        if (wheelGoal is double goal)
        {
            double wheelDt = Math.Clamp(now - wheelFrame, 1, 55);
            wheelFrame = now;
            var diff = goal - lyricBox.VerticalOffset;
            if (Math.Abs(diff) < 1 || !SystemParameters.ClientAreaAnimation)
            {
                lyricBox.ScrollToVerticalOffset(goal); wheelGoal = null;
            }
            else lyricBox.ScrollToVerticalOffset(goal - diff * Math.Exp(-wheelDt / 61));
            return;
        }
        if (reading)
        {
            if (scrollAfter != DateTime.MinValue && (player?.IsPlaying != true || DateTime.UtcNow < scrollAfter)) return;
            reading = false;
            if (activeLine >= 0) { DimNeighbors(activeLine, false); verses[activeLine].Hit.Opacity = 1; }
        }
        if (lyricBox.ViewportHeight <= 0 || !linesPanel.IsArrangeValid) return;
        var target = hit == null ? 0 : VisualTreeHelper.GetOffset(hit).Y + linesPanel.Margin.Top - (lyricBox.ViewportHeight - hit.ActualHeight) * .43;
        target = Math.Clamp(target, 0, lyricBox.ScrollableHeight);
        if (Math.Abs(scrollGoal - target) > .5)
        {
            scrollGoal = target;
            if (scrollDuration == 0)
            {
                double pages = Math.Abs(target - lyricBox.VerticalOffset) / lyricBox.ViewportHeight;
                scrollDuration = 270 + Math.Min(360, 135 * Math.Log(1 + pages));
                scrollElapsed = 0; scrollFrame = now;
            }
        }
        if (scrollDuration <= 0) return;
        var dt = Math.Clamp(now - scrollFrame, 1, 48); scrollFrame = now;
        var delta = scrollGoal - lyricBox.VerticalOffset;
        if (Math.Abs(delta) < 1.1 || scrollElapsed + dt >= scrollDuration || !SystemParameters.ClientAreaAnimation)
        {
            lyricBox.ScrollToVerticalOffset(scrollGoal); scrollDuration = 0; return;
        }
        var before = Smooth(scrollElapsed / scrollDuration); scrollElapsed += dt;
        lyricBox.ScrollToVerticalOffset(lyricBox.VerticalOffset + delta * (Smooth(scrollElapsed / scrollDuration) - before) / (1 - before));
    }
}
