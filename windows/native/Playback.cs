using LibVLCSharp.Shared;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;
using System.IO;
using Player = LibVLCSharp.Shared.MediaPlayer;

namespace ManiFlix;

public partial class Shell
{
    LibVLC engine = null!;
    Player? player;
    Entry? current;
    bool full, ended, muted, logged;
    long lastSave, listenMs;
    WindowState previousState;
    readonly DispatcherTimer clock = new() { Interval = TimeSpan.FromMilliseconds(150) };
    Button pause = null!;
    void SetupPlayer()
    {
        Seek.MouseEnter += (_, _) => WakePresentation();
        Seek.MouseLeave += (_, _) => WakePresentation();
        Seek.IsKeyboardFocusedChanged += (_, _) => WakePresentation();
        Seek.PreviewMouseLeftButtonDown += (_, _) => WakePresentation();
        Core.Initialize();
        engine = new LibVLC("--audio-time-stretch", "--no-video-title-show", "--no-metadata-network-access", "--intf=dummy", "--http-user-agent=" + Catalog.Agent);
        engine.SetUserAgent("ManiFlix", Catalog.Agent);
        Volume.Value = muted ? 0 : prefs.Volume;
        int restore = Math.Max(1, prefs.Volume);
        bool reflecting = false;
        string lastIcon = "";
        void Reflect()
        {
            string name = muted || prefs.Volume == 0 ? "mute" : prefs.Volume < 45 ? "quiet" : "volume";
            if (lastIcon != name) { Mute.Content = Glyph(name, 19); lastIcon = name; }
        }
        void SilenceBoth()
        {
            if (player != null) Silence(player, muted);
            if (incoming != null && overlap.IsRunning) Silence(incoming, muted);
        }
        Volume.ValueChanged += (_, _) =>
        {
            if (reflecting) return;
            prefs.Volume = (int)Math.Round(Volume.Value);
            if (prefs.Volume > 0) restore = prefs.Volume;
            if (player != null && !inMix) Level(player, prefs.Volume);
            if (muted) { muted = false; SilenceBoth(); }
            Reflect();
        };
        Mute.Click += (_, _) =>
        {
            if (!muted && prefs.Volume == 0) { Volume.Value = restore; return; }
            muted = !muted;
            SilenceBoth();
            reflecting = true;
            try { Volume.Value = muted ? 0 : prefs.Volume; } finally { reflecting = false; }
            Reflect();
        };
        Reflect();
        StopButton.Click += (_, _) => Stop();
        PlayingInfo.Click += (_, _) => { if (current?.Song == true) OpenCover(); };
        fadeClock.Tick += (_, _) => Fade();
        clock.Tick += (_, _) => Tick();
        Overlay.MouseLeftButtonDown += (_, e) => { if (e.OriginalSource == Overlay) DismissOverlay(); };
        sleep.Tick += (_, _) => { sleep.Stop(); if (current?.Song == true && player?.IsPlaying == true) Toggle(); };

    }
    void Controls()
    {
        Transport.Children.Clear();
        var music = current?.Song == true;
        Transport.Children.Add(Icon(music ? "previous" : "rewind", music ? T("Bài trước", "Previous") : T("Lùi 10 giây", "Back 10s"), () => { if (music) Advance(-1); else Relative(-10); }));
        pause = Icon(player?.IsPlaying == true ? "pause" : "play", T("Phát / Tạm dừng", "Play / Pause"), Toggle, Ink);
        pause.Background = Ink; pause.Foreground = Background; pause.Width = pause.Height = 44;
        Transport.Children.Add(pause);
        Transport.Children.Add(Icon(music ? "next" : "forward", music ? T("Bài sau", "Next") : T("Tiến 10 giây", "Forward 10s"), () => { if (music) Advance(1); else Relative(10); }));
        if (music)
        {
            Transport.Children.Add(lyricsButton = Icon("lyrics", T("Lời bài hát", "Lyrics"), ToggleLyrics, tab == Tab.Playing && showLyrics ? Active : ClearBg));
            Transport.Children.Add(queueButton = Icon("queue", T("Hàng đợi", "Queue"), OpenQueue, QueueOpen ? Active : ClearBg));
        }
        else Transport.Children.Add(Icon("full", T("Toàn màn hình", "Full screen"), Fullscreen));
        if (music && current is { } song) Transport.Children.Add(More(song));
        System.Windows.Automation.AutomationProperties.SetName(Volume, T("Âm lượng", "Volume"));
        System.Windows.Automation.AutomationProperties.SetName(Seek, T("Vị trí phát", "Playback position"));
        Mute.ToolTip = T("Tắt / bật âm thanh", "Mute / unmute");
        StopButton.ToolTip = T("Đóng trình phát", "Close player");
        if (tab == Tab.Playing && stage != null) UpdateStageButtons();
    }
    void Release(SongSheet? promote = null)
    {
        recovery?.Cancel(); recovery = null; CancelMix(false); mixFailed = false; generation++; StopPresentation(); clock.Stop();
        mainSheet.Dispose(); mainSheet = promote ?? new(); activeLine = -1;
        var old = player; player = null;
        Screen.MediaPlayer = null;
        if (old != null) Retire(old);
        retiring.RemoveAll(t => t.IsCompleted);
    }
    readonly List<Task> retiring = [];
    void DisposePlayer()
    {
        Release();
        Task.WhenAll(retiring).ContinueWith(_ => engine?.Dispose());
    }
    void Stop()
    {
        sleep.Stop(); SaveProgress(); Release();
        if (full) Fullscreen();
        watching = null; source = null; delay = 0; rate = 1; ratio = null; current = null; Bar.Visibility = Movie.Visibility = Visibility.Collapsed;
        Page.Visibility = Visibility.Visible; SeasonalEffects();
        foreach (var pair in songButtons) pair.Button.Background = ClearBg;
        if (tab == Tab.Playing) Navigate(Tab.Music);
    }
    void Play(Entry entry, Player? prepared = null, byte[]? buffered = null, bool pauseOnStart = false)
    {
        if (!entry.Song) { RememberQueue(); sleep.Stop(); }
        else if (!privateMode && prefs.NextSongs.Count != 0) { prefs.NextSongs.Clear(); prefs.LastPosition = 0; }
        SaveProgress();
        var promote = prepared != null ? nextSheet : null;
        if (promote != null) nextSheet = null;
        Release(promote); var id = generation;
        current = entry; privateTrack = privateMode; logged = ended = false; listenMs = 0; lastSave = 0;
        Bar.Visibility = Visibility.Visible;
        Movie.Visibility = entry.Song ? Visibility.Collapsed : Visibility.Visible;
        Page.Visibility = entry.Song ? Visibility.Visible : Visibility.Collapsed;
        TitleLine.Text = entry.Name; Artist.Text = entry.Artist;
        Art(SmallArt, entry, 100);
        StartPresentation(promote?.Clock); Seek.Buffered = buffered != null || entry.Id.StartsWith("file:");
        var playbackEngine = entry.Song ? engine : FilmEngine();
        var p = player = prepared ?? (entry.Song ? NewMusic(entry) : new Player(playbackEngine));
        if (playbackEngine != engine) movieEngines.Add(p, playbackEngine);
        Controls();
        if (!entry.Song)
        {
            ornaments.Children.Clear();
            Screen.MediaPlayer = p;
            FilmControls(entry, p);
        }
        else if (tab == Tab.Playing) Navigate(Tab.Playing);
        foreach (var pair in songButtons) pair.Button.Background = pair.Item.Id == entry.Id ? Active : ClearBg;
        bool first = true;
        void Dispatch(Action action) => Dispatcher.BeginInvoke(new Action(() => { if (id == generation && !ended) action(); }));
        p.Playing += (_, _) => Dispatch(() =>
        {
            WakePresentation(); pause.Content = Glyph("pause"); if (!inMix) Level(p, prefs.Volume); Silence(p, muted);
            if (first && !entry.Song) { p.SetRate(rate); p.AspectRatio = ratio; p.SetSpuDelay(delay); }
            if (first && entry.Resume > 0) Jump(entry.Resume);
            if (first && pauseOnStart) p.SetPause(true);
            first = false;
        });
        p.Paused += (_, _) => Dispatch(() => pause.Content = Glyph("play"));
        p.EndReached += (_, _) => Dispatch(() =>
        {
            if ((!entry.Song || entry.Id.StartsWith("apple:")) && (first || p.Time <= 0 && listenMs == 0)) { Failed(); return; }
            if (entry.Song && TakeOver()) return;
            CancelMix();
            ended = true; pause.Content = Glyph("play");
            if (entry.Song) Advance(1, true); else if (!prefs.AutoNext || !StepEpisode(1)) Stop();
        });
        void Failed()
        {
            if (ended) return;
            clock.Stop();
            CancelMix();
            ended = true; pause.Content = Glyph("play");
            if (entry.Id.StartsWith("apple:") && buffered == null)
            {
                _ = RecoverTrack(entry with { Resume = Math.Max(0, p.Time) }, playbackClient);
                return;
            }
            if (!entry.Song && prefs.AutoSource && SwitchSource(Math.Max(entry.Resume, p.Time))) return;
            if (!entry.Song) Stop();
            Notify(entry.Song ? T("Không giải mã được âm thanh. Bấm Phát để thử lại.", "Cannot decode audio. Press Play to retry.") : T("Không mở được tập này. Thử nguồn khác.", "Cannot open this episode. Try another source."));
        }
        p.EncounteredError += (_, _) => Dispatch(Failed);
        if (prepared != null)
        {
            first = false; Level(p, prefs.Volume); Silence(p, muted);
            clock.Start(); return;
        }
        using var media = buffered == null ? new Media(playbackEngine, new Uri(entry.Stream)) :
            new Media(engine, mediaInputs[p] = new StreamMediaInput(new MemoryStream(buffered, false)));
        if (App.Test && !entry.Song) media.AddOption(":no-audio");
        if (entry.Song) { media.AddOption(":no-video"); Silence(p, muted); Level(p, prefs.Volume); }
        else media.AddOption(prefs.English ? ":sub-language=eng,en" : ":sub-language=vie,vi");
        if (!p.Play(media)) { Failed(); return; }
        clock.Start();
    }
    void Toggle()
    {
        if (current == null || player == null) return;
        if (ended) { Play(current with { Resume = 0 }); return; }
        var nextPause = player.IsPlaying;
        if (incoming != null)
        {
            mixPaused = nextPause;
            if (nextPause) overlap.Stop();
            incoming.SetPause(nextPause);
        }
        player.SetPause(nextPause);
    }
    long seekSettles;
    void Jump(long time)
    {
        if (player?.IsSeekable != true) return;
        CancelMix(); mixFailed = false;
        if (outputs.ContainsKey(player)) player.SetRate(1);
        seekSettles = Environment.TickCount64 + 400;
        long goal = Math.Clamp(time, 0, player.Length > 0 ? player.Length - 1 : long.MaxValue);
        WakePresentation(); presentation.Seek(goal, FrameTime);
        scrollAfter = DateTime.MinValue;
        player.Time = goal;
    }
    void JumpVisible(long time)
    {
        if (!previewNext || TakeOver(seeking: true)) Jump(time);
    }
    void Relative(int seconds) => JumpVisible((long)(Seek.Duration * Seek.Value) + seconds * 1000L);
    internal static string TimeLabel(long ms) => TimeSpan.FromMilliseconds(Math.Max(ms, 0)).ToString(ms >= 3600000 ? @"h\:mm\:ss" : @"m\:ss");
    void Tick()
    {
        if (player == null || current == null || ended) return;
        var pos = player.Time; var len = player.Length;
        if (!current.Song) CheckMarker(pos / 1000d);
        if (!player.IsPlaying || pos <= 0) return;
        if (current.Song && outputs.ContainsKey(player)) Approach(player, 1, .003f);
        if (Environment.TickCount64 >= seekSettles) ConsiderMix(pos, len);
        listenMs += 150;
        if (!logged && listenMs >= (current.Song ? 10000 : 30000))
        {
            logged = true; if (!privateTrack) Record(current);
        }
        if (listenMs - lastSave > 30000) { SaveProgress(); lastSave = listenMs; }
    }
    void SaveProgress()
    {
        if (player == null || current == null || current.Song || listenMs < 5000 || privateMode || privateTrack) return;
        var item = current with { Resume = ended ? 0 : Math.Max(0, player.Time), Source = "" };
        prefs.History.RemoveAll(t => t.Id == item.Id);
        prefs.History.Insert(0, item); prefs.History = prefs.History.Take(40).ToList(); prefs.Save();
        if (Catalog.Token != null) _ = SyncMovie(item, player.Length);
    }
    async Task SyncMovie(Entry item, long length)
    {
        try { await Catalog.Request("user/history", default, new { slug = item.Id, name = item.Name, poster = item.Cover, episodeIndex = item.Episode, episodeName = item.Artist, currentTime = item.Resume / 1000, duration = length / 1000 }); } catch { }
    }
    void Captions()
    {
        if (current?.Song == true) { ToggleLyrics(); return; }
        if (player == null) return;
        var list = player.SpuDescription;
        if (list.Length == 0) { Notify(T("Không có phụ đề rời", "No separate subtitles")); return; }
        var t = list[(Array.FindIndex(list, x => x.Id == player.Spu) + 1) % list.Length]; player.SetSpu(t.Id); Notify(t.Name);
    }
    void Fullscreen()
    {
        bool song = current?.Song == true;
        if (song)
        {
            if (tab != Tab.Playing) OpenCover();
            if (QueueOpen) OpenQueue();
            lyricsFocus = false;
            cinema = !full;
            WakeTools();
        }
        if (!full)
        {
            previousState = WindowState;
            WindowState = WindowState.Normal; WindowStyle = WindowStyle.None;
            Header.Visibility = Visibility.Collapsed;
            // Keep the offline test window off the visible desktop.
            if (!App.Test) WindowState = WindowState.Maximized;
        }
        else
        {
            WindowState = WindowState.Normal; WindowStyle = WindowStyle.SingleBorderWindow;
            WindowState = previousState;
            Header.Visibility = tab == Tab.Playing ? Visibility.Collapsed : Visibility.Visible;
        }
        full = !full;
        if (!song || stage == null) return;
        StageIdentity(previewNext && pendingIndex >= 0 ? queue[pendingIndex] : current!);
        RefreshSide();
        Motion.Reveal(shade, 0);
    }
    void Keys(object sender, KeyEventArgs e)
    {
        if (tab == Tab.Playing) WakeTools();
        if (e.Key == Key.Escape && Mouse.Captured is PriorityList drag) { drag.End(false); e.Handled = true; return; }
        if (Overlay.IsVisible) { if (e.Key == Key.Escape || e.Key == Key.OemQuestion && Keyboard.Modifiers == ModifierKeys.Control) { DismissOverlay(); e.Handled = true; } return; }
        if (e.OriginalSource is TextBox or PasswordBox) return;
        if (e.OriginalSource == Volume && e.Key is Key.Right or Key.Left or Key.Up or Key.Down) return;
        if (cinema && e.Key is Key.Back or Key.BrowserBack) { Fullscreen(); e.Handled = true; return; }
        if (e.Key == Key.Escape) { e.Handled = true; if (lyricsFocus) FocusLyrics(); else if (QueueOpen) OpenQueue(); else if (full) Fullscreen(); else if (Movie.IsVisible) Stop(); else if (tab == Tab.Playing) Navigate(Tab.Music); else if (tab == Tab.Music && shelfDetail != null) BackToExplore(); return; }
        if (e.Key == Key.OemQuestion && Keyboard.Modifiers == ModifierKeys.Control)
        {
            e.Handled = true;
            if (!e.IsRepeat) ShowShortcuts();
            return;
        }
        if (current == null || Keyboard.Modifiers != ModifierKeys.None) return;
        switch (e.Key)
        {
            case Key.Space: case Key.K: if (!e.IsRepeat) Toggle(); break;
            case Key.Up: Volume.Value += 5; break;
            case Key.Down: Volume.Value -= 5; break;
            case Key.M: if (!e.IsRepeat) Mute.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); break;
            case Key.N: if (!e.IsRepeat) { if (current.Song) Advance(1); else StepEpisode(1); } break;
            case Key.P: if (!e.IsRepeat) { if (current.Song) Advance(-1); else StepEpisode(-1); } break;
            case Key.Left: Relative(-5); break;
            case Key.Right: Relative(5); break;
            case Key.J: Relative(current.Song ? -5 : -10); break;
            case Key.L: Relative(current.Song ? 5 : 10); break;
            case Key.F: if (!e.IsRepeat) Fullscreen(); break;
            case Key.C: if (!e.IsRepeat) Captions(); break;
            default: return;
        }
        e.Handled = true;
    }
}
