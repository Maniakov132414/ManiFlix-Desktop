using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ManiFlix;

public partial class Shell
{
    // One native stage for cover, lyrics, queue and cinema. Switching layouts
    // never creates a player, fetches new lyrics or restarts a Canvas clip.
    static readonly Brush Glass = ColorOf("#4214171E"), SelectedTool = ColorOf("#38FFFFFF");
    bool cinema, coverOnly, lyricsFocus, lyricsBeforeQueue;
    bool QueueOpen => tab == Tab.Playing && !showLyrics && !coverOnly;
    int stageGeneration = -1;
    QueueView? queueBox;
    Button? translateButton, mixButton, lyricsButton, queueButton;
    List<Entry> paintedQueue = [];
    List<Line>? paintedLines;
    TextBlock? mixHint, stageTitle, stageArtist;
    Border queuePanel = null!, captionArt = null!, shade = null!, tint = null!;
    Button cinemaButton = null!, focusButton = null!;
    StackPanel topButtons = null!, songLabels = null!, lyricTools = null!;
    Grid stage = null!;
    double hideToolsAt;
    bool toolsHidden, mixShown;

    void InitPlayerSurface()
    {
        PlayerSurface.SizeChanged += (_, _) => LayoutStage();
        PlayerSurface.PreviewMouseMove += (_, _) => WakeTools();
        PlayerSurface.PreviewMouseDown += (_, _) => WakeTools();
        PlayerSurface.PreviewMouseWheel += (_, _) => WakeTools();
        PlayerSurface.PreviewTouchDown += (_, _) => WakeTools();
        PlayerSurface.GotKeyboardFocus += (_, _) => WakeTools();
    }

    void RestoreDock()
    {
        if (!Seek.Expanded) return;
        PlayerSurface.Cursor = null; PlayerSurface.ForceCursor = false;
        foreach (var control in new FrameworkElement[] { Timeline, Transport, Speaker })
        {
            ((Panel)control.Parent).Children.Remove(control);
            control.BeginAnimation(OpacityProperty, null);
            control.Opacity = 1; control.IsHitTestVisible = true;
            control.Width = control.Height = double.NaN; control.Margin = new(0);
            control.VerticalAlignment = VerticalAlignment.Center;
            control.HorizontalAlignment = control == Transport ? HorizontalAlignment.Center :
                control == Speaker ? HorizontalAlignment.Right : HorizontalAlignment.Stretch;
        }
        Toast.VerticalAlignment = VerticalAlignment.Bottom; Toast.MaxWidth = double.PositiveInfinity;
        PlayerSurface.Children.Clear(); PlayerSurface.Visibility = Visibility.Collapsed;
        Page.Visibility = Visibility.Visible;
        StopButton.Visibility = Visibility.Visible;
        Mute.ClearValue(ForegroundProperty);
        Volume.SetResourceReference(ForegroundProperty, "Ink");
        Elapsed.ClearValue(ForegroundProperty); Total.ClearValue(ForegroundProperty);
        DockControls.Children.Add(Transport); DockControls.Children.Add(Timeline); ((Grid)Bar.Child).Children.Add(Speaker);
        stageTitle = stageArtist = mixHint = null;
        paintedLines = null; paintedQueue = []; queueBox = null;
        shuffleButton = repeatButton = mixButton = translateButton = null; stageGeneration = -1;
        // Drop references to the retired visual tree, including the old video brush.
        stage = null!; queuePanel = captionArt = shade = tint = null!;
        cinemaButton = focusButton = null!; topButtons = songLabels = lyricTools = null!;
        Seek.Expanded = false; Seek.Height = 36; Seek.InvalidateVisual();
        Bar.Visibility = current == null ? Visibility.Collapsed : Visibility.Visible;
    }

    void StageIdentity(Entry entry)
    {
        if (stageTitle == null || stageArtist == null) return;
        stageTitle.Text = entry.Name; stageArtist.Text = entry.Artist;
        captionArt.Visibility = cinema && entry.Cover != "" ? Visibility.Visible : Visibility.Collapsed;
        if (cinema && entry.Cover != "") Art(captionArt, entry, 180);
    }

    void OpenCover()
    {
        coverOnly = true; showLyrics = lyricsFocus = false;
        Navigate(Tab.Playing);
    }
    void OpenQueue()
    {
        if (QueueOpen)
        {
            showLyrics = lyricsBeforeQueue; coverOnly = !showLyrics;
        }
        else
        {
            lyricsBeforeQueue = tab == Tab.Playing && showLyrics;
            showLyrics = coverOnly = lyricsFocus = false;
        }
        Navigate(Tab.Playing);
    }
    void ToggleLyrics()
    {
        bool open = tab != Tab.Playing || !showLyrics;
        showLyrics = open; coverOnly = !open; lyricsFocus = false;
        Navigate(Tab.Playing);
    }
    void CloseStage()
    {
        if (full) Fullscreen();
        Navigate(Tab.Music);
    }
    void FocusLyrics()
    {
        if (!showLyrics || cinema) return;
        lyricsFocus = !lyricsFocus;
        RefreshSide();
        Motion.Reveal(lyricBox!, 4);
    }

    Button StageTool(string icon, string name, Action action)
    {
        var tool = Icon(icon, name, action, Glass);
        tool.Width = tool.Height = 44; tool.Foreground = Brushes.White; tool.Tag = "round";
        return tool;
    }
    void DrawPlaying()
    {
        if (current?.Song != true) return;
        stageGeneration = generation;
        var song = current;
        Page.Visibility = Bar.Visibility = Visibility.Collapsed;
        PlayerSurface.Visibility = Visibility.Visible;
        Toast.VerticalAlignment = VerticalAlignment.Top; Toast.MaxWidth = Math.Max(300, ActualWidth - 520);
        stage = new Grid { ClipToBounds = true };
        PlayerSurface.Children.Add(stage);
        var cover = Frame(340, 340, 19);
        cover.Background = Glass;
        if (string.IsNullOrEmpty(song.Cover)) cover.Child = Glyph("music", 72, Brushes.White);
        else Art(cover, song, Motion.LightLoad ? 600 : 1000);
        stage.Children.Add(cover);
        shade = new Border { IsHitTestVisible = false, Background = new LinearGradientBrush(
            new GradientStopCollection { new(Color.FromArgb(50, 0, 0, 0), 0), new(Colors.Transparent, .37),
                new(Colors.Transparent, .50), new(Color.FromArgb(197, 3, 5, 10), 1) }, 90) };
        tint = new Border { IsHitTestVisible = false, Background = new LinearGradientBrush(
            new GradientStopCollection { new(Colors.Transparent, .16), new(Color.FromArgb(151, 9, 9, 16), .50),
                new(Color.FromArgb(191, 9, 9, 16), 1) }, 0) };
        stage.Children.Add(shade); stage.Children.Add(tint);
        captionArt = Frame(92, 92, 10); stage.Children.Add(captionArt);
        songLabels = new StackPanel();
        stageTitle = Text(song.Name, 24, Brushes.White, true);
        stageArtist = Text(song.Artist, 18, ColorOf("#CFFFFFFF"));
        stageArtist.Margin = new(0, 4, 0, 0);
        if (song.Id.StartsWith("apple:"))
        {
            stageArtist.Cursor = Cursors.Hand;
            stageArtist.MouseLeftButtonUp += (_, _) => _ = RelatedMusic(previewNext && pendingIndex >= 0 ? queue[pendingIndex] : song, false);
        }
        songLabels.Children.Add(stageTitle); songLabels.Children.Add(stageArtist);
        stage.Children.Add(songLabels);
        DockControls.Children.Clear(); ((Grid)Bar.Child).Children.Remove(Speaker);
        StopButton.Visibility = Visibility.Collapsed;
        Mute.Foreground = Volume.Foreground = Elapsed.Foreground = Total.Foreground = Brushes.White;
        Seek.Expanded = true; Seek.Height = 48; Seek.InvalidateVisual();
        stage.Children.Add(Timeline);
        mixHint = Text(T("Hòa âm", "Mixing"), 13, Brushes.White, true);
        mixHint.Visibility = Visibility.Hidden;
        mixHint.TextAlignment = TextAlignment.Center;
        mixHint.IsHitTestVisible = false;
        stage.Children.Add(mixHint); stage.Children.Add(Transport);

        linesPanel = new StackPanel();
        lyricBox = new ScrollViewer { Content = linesPanel };
        InitVerse(lyricBox);
        stage.Children.Add(lyricBox);
        lyricTools = Row();
        translateButton = StageTool("translate", T("Dịch và phiên âm", "Translation and pronunciation"), TranslationOptions);
        focusButton = StageTool("expandText", T("Phóng to lời bài hát", "Expand lyrics"), FocusLyrics);
        lyricTools.Children.Add(translateButton); lyricTools.Children.Add(focusButton);
        stage.Children.Add(lyricTools);
        stage.Children.Add(Speaker);
        topButtons = Row();
        topButtons.Children.Add(StageTool("art", T("Ưu tiên nền", "Background order"), OpenOrder));
        cinemaButton = StageTool("full", "", Fullscreen);
        topButtons.Children.Add(cinemaButton);
        topButtons.Children.Add(StageTool("close", T("Thu nhỏ", "Minimize"), CloseStage));
        stage.Children.Add(topButtons);

        var panel = new DockPanel { Margin = new(14, 12, 8, 14) };
        var tools = new DockPanel { Margin = new(6, 0, 0, 9) };
        var options = Row();
        options.Children.Add(shuffleButton = Icon("shuffle", T("Trộn bài", "Shuffle"), ChangeShuffle));
        options.Children.Add(repeatButton = Icon("repeat", T("Lặp bài", "Repeat track"), ChangeRepeat));
        options.Children.Add(mixButton = ActionButton("AutoMix", ChangeAutoMix));
        mixButton.Padding = new(10, 8, 10, 8);
        options.Children.Add(Icon("close", T("Đóng hàng đợi", "Close queue"), OpenQueue));
        DockPanel.SetDock(options, Dock.Right); tools.Children.Add(options);
        tools.Children.Add(Text(T("Hàng đợi", "Queue"), 19, Ink, true));
        DockPanel.SetDock(tools, Dock.Top); panel.Children.Add(tools);
        panel.Children.Add(queueBox = new QueueView(this));
        queuePanel = new Border { Child = panel, CornerRadius = new(18), Background = PanelBg };
        stage.Children.Add(queuePanel);
        toolsHidden = mixShown = false;
        _ = StartArtwork(song, cover, stage, navigation.Token);
        StageIdentity(previewNext && pendingIndex >= 0 ? queue[pendingIndex] : song);
        RefreshSide();
    }

    static void Place(FrameworkElement e, double x, double y, double width, double height)
    {
        e.HorizontalAlignment = HorizontalAlignment.Left; e.VerticalAlignment = VerticalAlignment.Top;
        e.Margin = new(Math.Round(x), Math.Round(y), 0, 0);
        e.Width = Math.Max(1, Math.Round(width)); e.Height = Math.Max(1, Math.Round(height));
    }

    void LayoutStage()
    {
        if (stage == null || artHost == null || stageTitle == null || stageArtist == null || lyricBox == null) return;
        double w = PlayerSurface.ActualWidth, h = PlayerSurface.ActualHeight;
        if (w < 1 || h < 1) return;
        var pad = Math.Clamp(.033 * w, 22, 58);
        bool split = !coverOnly && !lyricsFocus;
        double panelX = split ? .488 * w : .14 * w;
        double panelW = split ? Math.Min(w * .47, 920) : Math.Min(w * .72, 1150);
        if (lyricsFocus) panelX = (w - panelW) / 2;
        double center = split ? w * .288 : w / 2;
        double trackWidth = Math.Min(split ? w * .39 : w * .62, 575);
        double edge = Math.Clamp(Math.Min(h - 302, split ? w * .33 : w * .51), 158, 560);
        double top = Math.Max(74, (h - edge - 203) / 2 + 14);
        bool motionArt = actualMode is "canvas" or "album";
        shade.Visibility = cinema ? Visibility.Visible : Visibility.Collapsed;
        tint.Visibility = cinema && split ? Visibility.Visible : Visibility.Collapsed;
        double titleSize = cinema ? Math.Clamp(w * .026, 22, 56) : Math.Clamp(w * .019, 21, 28);
        stageTitle.FontSize = titleSize;
        stageArtist.FontSize = cinema ? Math.Clamp(w * .0165, 15, 34) : titleSize * .75;
        stageTitle.TextAlignment = stageArtist.TextAlignment = cinema ? TextAlignment.Left : TextAlignment.Center;
        artHost.CornerRadius = new(cinema ? 0 : 20);
        artHost.Visibility = lyricsFocus ? Visibility.Collapsed : Visibility.Visible;
        songLabels.Visibility = lyricsFocus || cinema && motionArt && split ? Visibility.Collapsed : Visibility.Visible;
        captionArt.Visibility = cinema && songLabels.Visibility == Visibility.Visible && current?.Cover != "" ? Visibility.Visible : Visibility.Collapsed;
        double controlY, railY;
        if (cinema)
        {
            double cw = motionArt && split ? w * .48 : w;
            Place(artHost, 0, 0, cw, h);
            double thumb = Math.Clamp(w * .078, 54, 150), labelX = w * .056;
            double bottom = h - h * .065 - Math.Min(123, h * .21);
            Place(captionArt, labelX, bottom - thumb, thumb, thumb);
            double inset = captionArt.Visibility == Visibility.Visible ? thumb + w * .015 : 0;
            Place(songLabels, labelX + inset, bottom - (thumb + titleSize * 2.25) / 2,
                w * (split ? .385 : .85) - inset, titleSize * 2.5);
            center = w / 2; trackWidth = .888 * w;
            panelX = w * .49; panelW = w * .46;
            controlY = h - h * .03 - 56; railY = controlY - 44;
        }
        else
        {
            Place(artHost, center - edge / 2, top, edge, edge);
            Place(songLabels, center - trackWidth / 2, top + edge + 18, trackWidth, 72);
            railY = lyricsFocus ? h - 124 : top + edge + 86;
            controlY = railY + 52;
        }
        if (artHost.Child is Border video && motion != null)
        {
            var videoWidth = Math.Min(artHost.Width, artHost.Height * motion.Aspect);
            video.Width = videoWidth;
            video.Height = Math.Min(artHost.Height, videoWidth / Math.Max(motion.Aspect, .01));
            video.CornerRadius = new(cinema ? 0 : 17);
        }
        var bottomSpace = cinema || lyricsFocus ? Math.Max(182, h * .03 + 160) : 64;
        var upperSpace = cinema ? Math.Max(70, .07 * h) : 73;
        Place(lyricBox, panelX, upperSpace, panelW, h - upperSpace - bottomSpace);
        Place(queuePanel, panelX, 80, panelW, h - 80 - (cinema ? bottomSpace : 38));
        Place(lyricTools, panelX + panelW - (cinema ? 50 : 100), h - bottomSpace, cinema ? 50 : 100, 44);
        Toast.MaxWidth = Math.Max(300, w - 520);
        Place(Timeline, center - trackWidth / 2, railY, trackWidth, 48);
        Place(mixHint!, center - trackWidth / 2, railY + 31, trackWidth, 18);
        int transportWidth = Transport.Children.OfType<Button>().Sum(b => (int)b.Width + 8);
        Place(Transport, center - transportWidth / 2, controlY, transportWidth, 56);
        Place(Speaker, pad, 16, 160, 44);
        Place(topButtons, w - pad - 144, 16, 150, 44);
        // On high DPI displays, align in logical pixels and leave the last row reachable.
        ResizeVerse();
        UpdateCaptionPosition(false);
    }

    void UpdateStageButtons()
    {
        if (stage == null) return;
        foreach (Button button in Transport.Children)
        {
            bool selected = button == lyricsButton && showLyrics || button == queueButton && QueueOpen;
            button.Tag = "round";
            button.Margin = new(4, 0, 4, 0);
            button.Width = button.Height = button == pause ? 54 : 43;
            button.Foreground = button == pause ? Brushes.Black : selected ? Brushes.White : ColorOf("#EBFFFFFF");
            button.Background = button == pause ? Brushes.White : selected ? SelectedTool : Glass;
        }
        void ToggleStyle(Button button, bool on)
        {
            button.Foreground = on ? AccentInk : Ink;
            button.Background = on ? Accent : ClearBg;
            AutomationProperties.SetItemStatus(button, on ? T("Bật", "On") : T("Tắt", "Off"));
        }
        ToggleStyle(mixButton!, prefs.AutoMix);
        ToggleStyle(repeatButton!, prefs.Repeat);
        ToggleStyle(shuffleButton!, prefs.Shuffle);
        cinemaButton.Content = Glyph(cinema ? "restore" : "full");
        AutomationProperties.SetName(cinemaButton, cinema ? T("Thoát chế độ điện ảnh", "Exit Cinema Mode") : T("Chế độ điện ảnh", "Cinema Mode"));
        focusButton.Content = Glyph(lyricsFocus ? "shrinkText" : "expandText");
        focusButton.Visibility = cinema ? Visibility.Collapsed : Visibility.Visible;
        AutomationProperties.SetName(focusButton, lyricsFocus ? T("Thu nhỏ lời", "Restore lyrics") : T("Phóng to lời", "Expand lyrics"));
    }
    void RefreshSide()
    {
        if (current == null || queueBox == null || lyricBox == null || linesPanel == null) return;
        WakeTools(); WakePresentation();
        bool changed = lyricBox.Visibility != (showLyrics ? Visibility.Visible : Visibility.Collapsed);
        lyricBox.Visibility = lyricTools.Visibility = showLyrics ? Visibility.Visible : Visibility.Collapsed;
        queuePanel.Visibility = QueueOpen ? Visibility.Visible : Visibility.Collapsed;
        UpdateStageButtons();
        LayoutStage();
        if (changed && !coverOnly) Motion.Reveal(showLyrics ? lyricBox : queuePanel, 5);
        if (showLyrics) ShowSheet();
        else if (QueueOpen && !queue.SequenceEqual(paintedQueue))
        {
            paintedQueue = queue.ToList();
            var slots = paintedQueue.Select((_, i) => new QueueView.Slot(paintedQueue, i)).ToArray();
            queueBox.ItemsSource = slots;
            if (cursor >= 0 && cursor < slots.Length) queueBox.ScrollIntoView(slots[cursor]);
        }
    }

    void WakeTools()
    {
        hideToolsAt = FrameTime + 3100;
        if (toolsHidden) SetIdle(false, inMix);
    }

    void UpdateIdleControls(bool playing, double now)
    {
        bool idle = playing && now >= hideToolsAt && !scrubbing && !Overlay.IsVisible && !QueueOpen &&
            Mouse.Captured == null && !(IsActive && !IsKeyboardFocusWithin);
        if (idle != toolsHidden || mixShown != inMix) SetIdle(idle, inMix);
    }

    void UpdateCaptionPosition(bool animate)
    {
        double target = cinema && toolsHidden && !mixShown ? Math.Min(123, PlayerSurface.ActualHeight * .21) : 0;
        foreach (var item in new FrameworkElement[] { songLabels, captionArt })
        {
            if (item.RenderTransform is not TranslateTransform shift) item.RenderTransform = shift = new TranslateTransform();
            if (animate) Motion.Ease(shift, TranslateTransform.YProperty, target, 320);
            else { shift.BeginAnimation(TranslateTransform.YProperty, null); shift.Y = target; }
        }
    }

    void SetIdle(bool idle, bool mixing)
    {
        if (stage == null) return;
        toolsHidden = idle; mixShown = mixing;
        PlayerSurface.ForceCursor = cinema && idle;
        PlayerSurface.Cursor = cinema && idle ? Cursors.None : null;
        void FadeControl(FrameworkElement e, bool hide)
        {
            e.IsHitTestVisible = !hide;
            double value = hide ? 0 : 1, start = e.Opacity;
            e.Opacity = value;
            e.BeginAnimation(OpacityProperty, new DoubleAnimation(start, value, Motion.Speed(hide ? 330 : 145)) { FillBehavior = FillBehavior.Stop });
        }
        FadeControl(Speaker, idle); FadeControl(topButtons, idle); FadeControl(lyricTools, idle);
        FadeControl(Timeline, cinema && idle && !mixing); FadeControl(Transport, cinema && idle);
        UpdateCaptionPosition(true);
    }
}
