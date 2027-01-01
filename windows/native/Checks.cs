using System.IO;
using System.Net.Http;
using System.Windows.Input;
using System.Windows.Controls;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace ManiFlix;

public partial class Shell
{
    sealed class TestSource(byte[]? data) : HttpMessageHandler
    {
        public int Requests;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Requests++;
            if (request.RequestUri?.AbsoluteUri != Catalog.Base + "music/audio?id=apple%3A1000")
                throw new InvalidOperationException("Unexpected audio endpoint");
            return Task.FromResult(data == null ? new HttpResponseMessage(System.Net.HttpStatusCode.BadGateway) :
                new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new ByteArrayContent(data) });
        }
    }
    sealed class ThemeAccount : HttpMessageHandler
    {
        public ThemeColors? Saved;
        public Action? BeforeRead;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            if (req.Headers.Authorization?.ToString() != "Bearer test-token") throw new Exception("Theme token");
            if (req.RequestUri?.AbsoluteUri == Catalog.Base + "user/theme" && req.Method == HttpMethod.Post)
            {
                Saved = ThemeColors.Parse(JsonSerializer.Deserialize<JsonElement>(await req.Content!.ReadAsStringAsync(ct)));
                return new(System.Net.HttpStatusCode.NoContent);
            }
            if (req.RequestUri?.AbsoluteUri != Catalog.Base + "auth/me" || req.Method != HttpMethod.Get) throw new Exception("Unexpected route");
            BeforeRead?.Invoke();
            var themeConfig = JsonSerializer.SerializeToElement(Saved!.Payload()).Field("themeConfig");
            return new(System.Net.HttpStatusCode.OK) { Content = System.Net.Http.Json.JsonContent.Create(new { user = new { username = "mock", themeConfig } }) };
        }
    }
    static string TestPath => Path.GetFullPath(App.Args[2]);
    void EndTest(string message, int code)
    {
        if (App.Args.Length > 2) File.WriteAllText(TestPath, System.Text.Json.JsonSerializer.Serialize(new { result = message }));
        Application.Current.Shutdown(code);
    }
    async Task SelfTest()
    {
        static void Check(bool ok, string msg) { if (!ok) throw new Exception(msg); }
        async Task Shot(string name)
        {
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            UpdateLayout();
            var bm = new RenderTargetBitmap((int)ActualWidth, (int)ActualHeight, 96, 96, PixelFormats.Pbgra32);
            bm.Render((Visual)Content);
            var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(bm));
            using var file = File.Create(TestPath + "-" + name + ".png");
            png.Save(file);
        }
        if (App.Args.Contains("--check-lyrics")) { await CheckLyricSync(Shot); return; }
        if (App.Args.Contains("--measure-queue"))
        {
            await MeasureQueue();
            return;
        }
        SignalChecks();
        var fixture = new byte[] { 1, 2, 3, 4 };
        var release = JsonSerializer.SerializeToElement(new {
            tag_name = "v3.6.13", prerelease = false, draft = false,
            assets = new[] { new { name = "ManiFlix-Setup.exe", size = fixture.Length, digest = "sha256:" + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(fixture)) } }
        });
        Check(ReleaseInstaller.Parse(release, new Version(3, 6, 13)) == null, "No update loop");
        var installer = ReleaseInstaller.Parse(release, new Version(3, 6, 12))!;
        await installer.VerifyAndCopy(new MemoryStream(fixture), Stream.Null, _ => { }, default);
        fixture[0]++;
        try { await installer.VerifyAndCopy(new MemoryStream(fixture), Stream.Null, _ => { }, default); Check(false, "Modified update"); }
        catch (InvalidDataException) { }
        var custom = new ThemeColors("custom", "#18fabc", "#fb6163", "#0a0b11", "#242734");
        var wire = JsonSerializer.SerializeToElement(new { user = custom.Payload() });
        Check(ThemeColors.Parse(wire) == custom && ThemeColors.Parse(JsonSerializer.SerializeToElement(custom.Payload())) == custom, "Account theme roundtrip");
        Check(ThemeColors.Parse(JsonSerializer.SerializeToElement((custom with { Accent = "bad" }).Payload())) == null, "Invalid theme");
        Check(ThemeColors.Presets.Length == 6 && ThemeColors.Presets.All(x => !x.Dark.IsLight && x.Light.IsLight), "Web theme variants");
        var initialMode = prefs.Theme;
        SetColors(ThemeColors.Presets[1].Light, true);
        Check(!LoadTheme(wire) && light, "Keep local edits");
        Check(LoadTheme(wire, true) && !light && prefs.Colors == custom && !prefs.LocalTheme, "Apply account colors");
        var api = new ThemeAccount();
        using (var testClient = new HttpClient(api))
        {
            username = "mock"; Catalog.Token = "test-token";
            SetColors(custom, true);
            await SyncTheme(true, transport: testClient);
            Check(api.Saved == custom && !prefs.LocalTheme, "Account theme POST and verify");
            api.BeforeRead = () => SetColors(ThemeColors.Presets[1].Dark, true);
            await SyncTheme(false, transport: testClient);
            Check(prefs.LocalTheme && prefs.Colors == ThemeColors.Presets[1].Dark, "Do not replace a newer edit");
            api.BeforeRead = null;
            await SyncTheme(false, transport: testClient);
            Check(prefs.Colors == custom && !prefs.LocalTheme, "Receive remote palette");
            Catalog.Token = null; username = "";
        }
        prefs.Theme = initialMode; prefs.Colors = null; ApplyTheme();

        var marker = FilmMarker.Parse(JsonSerializer.SerializeToElement(new { start = 10, end = 11, openEnd = true, type = "ad" }));
        Check(marker?.Mode == "cut" && marker.Until(40000) == 40, "Open end marker");
        var alt = new Season("Alternative", [new Episode("Tập 02", "sample"), new Episode("Tập 01", "sample2")]);
        Check(MatchEpisode(alt, new Episode("1", "x"), 0) == 1 && MatchEpisode(alt, new Episode("3", "y"), 0) < 0, "Episode fallback by number");
        Check(ReadingParts(["Xin chào", "こんにちは", "한국어"]).Select(x => x.Language).SequenceEqual(new[] { "ja", "ko" }), "Mixed languages");
        var sim = new PresentationClock();
        double lastFrame = 0;
        for (int t = 0; t < 4000; t += 16)
        {
            var now = sim.Read(t / 250 * 250, t, true, 1);
            Check(now >= lastFrame && now - lastFrame < 24, "Smooth clock");
            lastFrame = now;
        }
        Check(sim.Read(3750, 4300, false, 1) == lastFrame, "Paused clock");
        sim.Seek(1300, 4400);
        Check(sim.Read(3750, 4416, true, 1) == 1300, "Seek fence");
        var idleClock = new PresentationClock();
        Check(idleClock.Read(0, 0, true, 1) == 0 && idleClock.Read(0, 400, true, 1) == 0, "No lyrics before playback");
        Check(idleClock.Read(30000, 30000, true, 1) == 30000, "Restore uses the media timestamp");
        var backing = Backing.Separate(new(2, "A (yeah) B", [new(2, 3, "A "), new(3, 3.2, "(ye"), new(3.2, 4, "ah) "), new(4, 5, "B")]), 5);
        Check(backing.Text == "A B" && backing.Parts![1].Start == 4 && backing.Voices is [{ Start: 3, End: 4 }], "Split backing preserves word times");
        Check(Backing.Separate(new(1, "A (yeah) B", Voices: [new(1,2,"yeah")]),3).Voices!.Count == 1, "Duplicate backing");
        Check(Backing.Separate(new(1, "A (Tokyo) B"),3).Text == "A (Tokyo) B", "Keep other parentheses");
        var demoScore = LyricScore.Arrange([new(4, "A", [new(4, 5, "A")]), new(8.5, "B", [new(8.5, 9, "B")]), new(14, "C")]);
        Check(demoScore.Count == 5 && demoScore[0].BreakUntil == 4 && demoScore[3].Start == 9, "Intro and long gap");
        Check(LyricScore.Letters(new(1, "á!"), 3).Count == 2, "Grapheme grouping");
        var temporary = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".session");
        try
        {
            var dummy = new Session("example", "dummy-token-" + Guid.NewGuid());
            dummy.Save(temporary);
            Check(Session.Read(temporary) == dummy && !System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(temporary)).Contains(dummy.Token), "Protected sign-in");
            dummy = (dummy with { Token = "changed" });
            dummy.Save(temporary);
            Check(Session.Read(temporary) == dummy, "Replace sign-in");
        }
        finally { File.Delete(temporary); }
        Check(Session.Read(temporary) == null, "Cleared session");
        Check(Order(["album", "album", "bad", "canvas"]).SequenceEqual(new[] { "album", "canvas", "fluid", "fill", "colors", "still", "black", "photo" }), "Artwork ordering");
        var clips = JsonSerializer.SerializeToElement(new { visual = "spotify-canvas", trackClip = "apple:100", mp4 = "https://mvod.itunes.apple.com/itunes-assets/HLSVideo11/clip.mp4", hls = "https://invalid.test/x" });
        Check(MotionUrls(clips, "canvas", "apple:100").Count() == 1 && !MotionUrls(clips, "canvas", "apple:101").Any() && MotionUrls(clips, "album", "apple:100").Count() == 1, "Artwork source validation");
        Check(SupportedFile(@"C:\demo.flac") && !SupportedFile(@"C:\demo.bat") && !SupportedFile("https://invalid.test/a.mp3"), "Drop files");
        Check(!AdminLink(JsonSerializer.SerializeToElement(new { username = "guest" })) && AdminLink(JsonSerializer.SerializeToElement(new { isAdmin = true })), "Admin link");
        Navigate(Tab.Account);
        Check(!adminVisible && Body.Children.Count > 0 && Catalog.Token == null, "Guest account");
        Body.Children.Clear();
        RenderAdmin(JsonSerializer.SerializeToElement(new { items = new[] { new { name = "Example title", slug = "sample", year = 2026 } }, totalPages = 1 }));
        Check(Body.Children.Count == 2, "Admin movie row");
        EditMovie(default);
        Check(Overlay.Visibility == Visibility.Visible, "Admin form"); DismissOverlay();
        foreach (var section in new[] { "announcements", "markers", "system" })
        {
            Body.Children.Clear(); adminSection = section;
            RenderAdmin(JsonSerializer.SerializeToElement(new { announcements = new[] { new { title = "Notice", id = "n" } }, markers = new[] { new { ep = "1", slug = "test" } }, moviesCount = 5 }));
            Check(Body.Children.Count >= 1, section);
            if (section != "system") { EditNoticeOrMarker(default); Check(Overlay.Visibility == Visibility.Visible, section + " editor"); DismissOverlay(); }
        }
        adminSection = "movies";
        Navigate(Tab.Account);
        var optionsBox = new StackPanel(); RenderPriority(optionsBox);
        var orderList = (StackPanel)optionsBox.Children[0];
        var firstChoice = (DockPanel)orderList.Children[0];
        ((Button)firstChoice.Children[1]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Check(prefs.Backgrounds.Take(2).SequenceEqual(new[] { "album", "canvas" }), "Reorder setting"); var priority = (PriorityList)orderList;
        priority.Begin(0, 20); priority.UpdatePosition(165); priority.End(true);
        Check(prefs.Backgrounds[3] == "album" && prefs.Backgrounds[0] == "canvas", "Drag multiple positions");
        priority.Begin(3, 165); priority.UpdatePosition(20); priority.End(false);
        Check(prefs.Backgrounds[3] == "album", "Cancel reorder");
        priority.Begin(3, 165); priority.UpdatePosition(20); priority.End(true);
        Check(prefs.Backgrounds[0] == "album", "Drag back to first");
        prefs.Backgrounds.Clear();
        var mock = JsonSerializer.SerializeToElement(new { trackName = "Sample", artistName = "Test", duration = 8, syncedLyrics = "[00:01.20][00:03.00]A\n[00:02.50]B" });
        var sample = new Entry("apple:1000", "Sample", "Test");
        Check(Catalog.Token == null && Catalog.MatchLrc(mock, sample, 8).Select(l => l.Start).SequenceEqual(new[] { 1.2, 2.5, 3.0 }), "Guest lyrics");
        Check(Catalog.MatchLrc(mock, sample, 15).Count == 0 && Catalog.MatchLrc(mock, sample with { Artist = "Other" }, 8).Count == 0, "Mismatched recording");
        var line = Catalog.ParseTtml("<tt xmlns:t='urn:test'><body><p begin='00:01' end='4s'><span begin='1s' end='1500ms'>A</span> <span begin='2s'>B</span><span t:role='x-bg'>C</span></p></body></tt>", 6).Single();
        Check(line.Text == "A B" && line.Parts?[0].End == 1.5 && line.Voices?.Single().Text == "C", "TTML voices");
        Check(Catalog.ParseLrc("[00:01]<00:01.00>A <00:02.00>B<00:03>", 4).Single().Parts?[1].End == 3, "Enhanced LRC");
        var cues = Catalog.ParseSheet(JsonSerializer.SerializeToElement(new { rows = new[] { new { start = 0, parts = new[] { new { time = 0, value = "One " }, new { time = 1, value = "two" } } } } }), 8);
        Check(cues.Count == 1 && cues[0].Parts?.Count == 2 && cues[0].Text == "One two", "Word cues");
        foreach (var weight in new[] { FontWeights.Normal, FontWeights.SemiBold, FontWeights.Bold, FontWeights.ExtraBold })
        {
            var tf = new Typeface(Reading, FontStyles.Normal, weight, FontStretches.Normal);
            Check(tf.TryGetGlyphTypeface(out var glyph)
                && "Đđ".All(c => glyph.CharacterToGlyphMap.ContainsKey(c))
                && Enumerable.Range(0x1ea0, 90).All(glyph.CharacterToGlyphMap.ContainsKey), "System Vietnamese UI font " + weight);
        }
        var song = new Entry("apple:1001", "A", "Test", "", Genre: "Pop");
        var other = song with { Id = "apple:1002", Name = "B" };
        var last = song with { Id = "apple:1003", Name = "C", Artist = "Different", Genre = "Rock" };
        Check(Preferences.ProfileFile("a") != Preferences.ProfileFile("b"), "Profile isolation");
        Check(RadioList(song, [last, song, other], new Preferences()).SequenceEqual([song, other, last]), "Radio picks");
        Check(CatalogSongs(JsonSerializer.SerializeToElement(new { results = new[] { new { trackId = 120, collectionId = 123, kind = "song" }, new { trackId = 121, collectionId = 124, kind = "song" } } }), "collectionId", "123").Single().Id == "apple:120", "Album filter");
        privateMode = true; Record(song);
        Check(prefs.Recent.Count == 0, "Private history");
        privateMode = false; Record(song);
        Check(prefs.Watched.Count == 0 && Rank(prefs, [last, song, other, other with { Id = "apple:1005" }], true).SequenceEqual([other, last]), "Listening rank/exclusion");
        prefs.Hidden.Add(other.Id);
        Check(Rank(prefs, [song, other, last], true).SequenceEqual([last]), "Hidden tracks");
        prefs.Hidden.Clear(); prefs.Recent.Clear(); prefs.Plays.Clear();
        Check(!LibraryVisible(new Entry("bm-test", "Test")) && !LibraryVisible(new Entry("example", "Test") { IsSecret = true }), "Library filtering");
        ToggleCatalog(); DismissOverlay(); Check(!prefs.Secret, "Confirmation cancellation");
        var movie = new Entry("sample", "Sample");
        Record(movie);
        Check(prefs.Recent.Count == 0 && prefs.Watched.Count == 1 && Rank(prefs, [movie, movie with { Id = "next" }], false).Count == 1, "Film ranking");
        prefs.Watched.Clear();
        Record(movie with { Genre = "genre:comedy|country:vn" });
        var comedy = new Entry("comedy", "Comedy", Genre: "genre:comedy|country:vn");
        var drama = new Entry("drama", "Drama", Genre: "genre:drama");
        Check(Rank(prefs, [drama, comedy], false)[0] == comedy, "Genre and region match");
        prefs.Watched.Clear(); prefs.Plays.Clear();
        country = "you"; Navigate(Tab.Music);
        Check(Hint.Text.StartsWith("Tìm"), "Vietnamese music");
        prefs.English = true; Navigate(Tab.Music);
        Check(Hint.Text.StartsWith("Search"), "English music");
        prefs.English = false; country = "vn";
        if (App.Args.Contains("--preview"))
        {
            Navigate(Tab.Music);
            for (int i = 0; i < 120 && visible.Count == 0; i++) await Task.Delay(200);
            Check(visible.Count > 0, "Chart empty");
            await Task.Delay(3000); await Shot("music");
            var shelf = Body.Children.OfType<ScrollViewer>().First();
            shelf.RaiseEvent(new MouseWheelEventArgs(Mouse.PrimaryDevice, Environment.TickCount, -120) { RoutedEvent = Mouse.PreviewMouseWheelEvent, Source = shelf });
            await Task.Delay(160);
            Check(Page.VerticalOffset > 0 && shelf.HorizontalOffset == 0, "Banner wheel");
            Page.ScrollToTop();
            async Task More(string name)
            {
                var initial = visible.Count;
                Page.ScrollToVerticalOffset(Page.ScrollableHeight - 10);
                for (int k = 0; k < 120 && visible.Count == initial; k++) await Task.Delay(150);
                Check(visible.Count > initial && visible.DistinctBy(x => x.Id).Count() == visible.Count, name + " pagination " + initial + " -> " + visible.Count);
                File.AppendAllText(TestPath + ".pages", name + " " + initial + " -> " + visible.Count + "\n");
            }
            File.WriteAllText(TestPath + ".pages", "");
            Check(songButtons.Count >= Math.Min(18, visible.Count), "Music shelf");
            var featured = await Catalog.Featured(false, default);
            Check(featured.Any(r => r.Hero), "Missing banners");
            var heroCard = featured.First(r => r.Hero).Cards.First();
            var firstList = await Catalog.Playlist(heroCard, false, default);
            Check(firstList.Count > 0, "Missing songs");
            File.WriteAllText(TestPath + ".editorial", featured.Count + " rows, " + featured.Sum(r => r.Cards.Count) + " cards, " + firstList.Count + " tracks in first playlist");
            var list = visible;
            OpenShelf(new Shelf(heroCard.Title, Collection: heroCard));
            await Task.Delay(1000); Check(songButtons.Count == firstList.Count, "Banner detail");
            await Shot("collection");
            BackToExplore(); await Task.Delay(220);
            OpenShelf(new Shelf("Test", list)); await Task.Delay(220);
            Check(songButtons.Count == list.Count, "Full list");
            BackToExplore(); await Task.Delay(300);
            prefs.Theme = light ? "dark" : "light"; ApplyTheme(); Navigate(Tab.Music); await Task.Delay(1000);
            Page.ScrollToBottom(); await Task.Delay(1800); await Shot("charts");
            var seed = visible.First();
            Record(seed);
            country = "you"; Navigate(Tab.Music);
            for (int i = 0; i < 200 && songButtons.Count == 0; i++) await Task.Delay(150);
            Check(songButtons.Count > 0 && songButtons.All(b => b.Item.Id != seed.Id), "Music suggestions");
            await Task.Delay(600); await Shot("music-picks"); await More("music");
            Navigate(Tab.Home);
            for (int i = 0; i < 90 && hero == null; i++) await Task.Delay(200);
            Check(hero != null, "Home empty");
            await Task.Delay(3500); await Shot("home");
            Check(backdrop?.Tag is Entry cover && cover.Id == hero!.Tag as string, "Hero mismatch");
            ChangeHero(1); ChangeHero(1);
            var target = heroFilms[heroIndex];
            for (int j = 0; j < 90 && hero!.Tag as string != target.Id; j++) await Task.Delay(100);
            Check(backdrop?.Tag is Entry swapped && swapped.Id == target.Id && target.Id == hero!.Tag as string, "Hero rapid navigation");
            Width = 1920; Height = 1030; await Task.Delay(330); await Shot("wide");
            Width = 1260; Height = 810; await Task.Delay(300);
            await More("home");
            var before = Page.VerticalOffset; var total = visible.Count;
            DetailPage(visible.Last());
            for (int j = 0; j < 90 && !Body.Children.OfType<DockPanel>().Any(); j++) await Task.Delay(100);
            Check(Body.Children.OfType<DockPanel>().Any(), "Movie details");
            await Task.Delay(900); await Shot("detail");
            Navigate(origin, oldQuery, oldPage, previousScroll);
            await Task.Delay(600);
            Check(visible.Count >= total && Math.Abs(Page.VerticalOffset - before) < 30, "Back position " + before + " -> " + Page.VerticalOffset);
            var video = visible.First();
            Record(video); category = "you"; Navigate(Tab.Home);
            for (int i = 0; i < 130 && !Body.Children.OfType<System.Windows.Controls.WrapPanel>().Any(); i++) await Task.Delay(150);
            Check(Body.Children.OfType<System.Windows.Controls.WrapPanel>().Any(), "Film suggestions");
            await Task.Delay(1000); await Shot("film-picks"); await More("film-picks");
            foreach (var filter in new[] { "sets", "calendar" })
            {
                FilmTab(filter);
                for (int j = 0; j < 100 && Body.Children.Count < 2; j++) await Task.Delay(100);
                Check(Body.Children.Count >= 2, "Empty " + filter);
                await Shot(filter);
            }
            Navigate(Tab.Account); await Task.Delay(160); await Shot("account");
            Navigate(Tab.Settings); await Task.Delay(200); await Shot("settings");
            prefs.Theme = "dark"; ApplyTheme(); Navigate(Tab.Settings); await Task.Delay(200); await Shot("dark");
            IEnumerable<DependencyObject> Elements(DependencyObject root)
            {
                for (int k = 0; k < VisualTreeHelper.GetChildrenCount(root); k++)
                {
                    var child = VisualTreeHelper.GetChild(root, k);
                    yield return child; foreach (var nested in Elements(child)) yield return nested;
                }
            }
            var live = Elements(Body).OfType<PriorityList>().Single();
            Check(live.IsVisible && live.ActualHeight >= 8 * 44, "Priority list layout");
            live.Begin(0, 22); live.UpdatePosition(144); await Task.Delay(200);
            await Shot("drag"); live.End(true);
            Check(prefs.Backgrounds[3] == "canvas", "Drop in live settings");
            await Task.Delay(260); await Shot("reordered");
            prefs.Backgrounds.Clear();
            Navigate(Tab.Settings); await Task.Delay(200);
            EditColors(Palette());
            await Task.Delay(340);
            var fields = Elements(Overlay).OfType<TextBox>().ToArray();
            Check(fields.Length == 4, "Palette fields");
            fields[0].Text = "#31d7b4";
            await Shot("colors");
            DismissOverlay();
        }
        {
            var demo = TestPath + ".mp4";
            if (File.Exists(demo))
            {
                var probe = new MotionLoop(engine, Dispatcher);
                try
                {
                    var frame = await probe.Start(new Uri(demo), default);
                    Check(frame != null && probe.Aspect > 0, "Video-only artwork");
                    Check(frame!.PixelWidth == (Motion.LightLoad ? 320 : 480), "Canvas resolution");
                    probe.SetSuspended(true);
                    int frames = probe.PresentedFrames;
                    await Task.Delay(220);
                    Check(frames == probe.PresentedFrames, "Suspended video stays still");
                    probe.SetSuspended(false);
                    for (int j = 0; j < 40 && probe.PresentedFrames < frames + 2; j++) await Task.Delay(50);
                    Check(probe.PresentedFrames >= frames + 2, "Video resume");
                }
                finally { await probe.Close(); }
                prefs.MaxResolution = 720; prefs.CaptionBox = true; Play(new Entry("demo", "Native video", Source: new Uri(demo).AbsoluteUri));
                for (int i = 0; i < 50 && (player?.Time ?? 0) <= 0; i++) await Task.Delay(100);
                Check(player?.IsPlaying == true && player.Time > 0, "Native video");
                Check(movieEngines.Count == 1, "Caption options");
                prefs.MaxResolution = 0; prefs.CaptionBox = false;
                Stop(); await Task.WhenAll(retiring);
            }
        }
        var path = Path.Combine(Path.GetTempPath(), "mf-" + Guid.NewGuid() + ".wav");
        try
        {
            using (var writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write("RIFF"u8); writer.Write(768036); writer.Write("WAVEfmt "u8);
                writer.Write(16); writer.Write((short)1); writer.Write((short)1);
                writer.Write(48000); writer.Write(96000); writer.Write((short)2); writer.Write((short)16);
                writer.Write("data"u8); writer.Write(768000); writer.Write(new byte[768000]);
            }
            var uri = new Uri(path).AbsoluteUri;
            File.Copy(path, path + "2.wav");
            prefs.Volume = 50;
            SelectSong([new(uri, "Audio test", Source: uri), new(uri + "#2", "Next", Source: new Uri(path + "2.wav").AbsoluteUri)], 0);
            for (int i = 0; i < 45 && player!.Time <= 0; i++) await Task.Delay(100);
            Check(player!.Time > 0 && player.IsPlaying, "Native audio");
            Check(outputs.Count == 0, "Direct renderer");
            Volume.SetAt(Volume.ActualWidth * .35);
            Check(prefs.Volume == 35, "Volume position");
            Mute.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(muted && Volume.Value == 0 && prefs.Volume == 35, "Mute remembers volume");
            Mute.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(!muted && Volume.Value == 35, "Unmute restores volume");
            Volume.Value = 50;
            for (int i = 0; i < 40 && Seek.Fraction <= 0; i++) await Task.Delay(20);
        Check(Seek.Duration > 0 && Seek.Fraction > 0, "Mini rail time");
            if (App.Args.Contains("--preview") || App.Args.Contains("--visual")) { await Task.Delay(220); await Shot("mini"); }
            lyrics = [.. cues, new(2.5, "B"), new(4.5, "C")];
            showLyrics = true; Navigate(Tab.Playing); await Task.Delay(180);
            Check(activeLine == 0, "First cue");
        var keptArt = artHost; var keptJob = artJob; var keptPlayer = player; var keptLyrics = lyricBox;
        Check(keptArt != null && keptLyrics != null && keptLyrics.OpacityMask == null && pause.ToolTip == null, "Clean lyrics and controls");
        showLyrics = false; Navigate(Tab.Playing); ChangeAutoMix(); ChangeAutoMix();
        TogglePrivate(); TogglePrivate();
        Check(privateTrack && current != null && queue.Count == 2 && cursor == 0 && player == keptPlayer && player!.IsPlaying, "Privacy keeps playback");
        showLyrics = true; Navigate(Tab.Playing);
        Check(keptArt == artHost && keptJob == artJob && keptLyrics == lyricBox && keptLyrics!.IsVisible, "Player surface reused");
        var wheel = new MouseWheelEventArgs(Mouse.PrimaryDevice, Environment.TickCount, -120) { RoutedEvent = Mouse.PreviewMouseWheelEvent, Source = lyricBox };
        lyricBox!.RaiseEvent(wheel);
        Check(wheel.Handled && wheelGoal.HasValue, "Wheel enters smooth scroll");
        await Task.Delay(110);
        Check(lyricBox.VerticalOffset > 0 && reading, "Manual lyrics scroll");
        scrollAfter = DateTime.MinValue; wheelGoal = null;
            var nowPlaying = current!;
            var queued = queue[1];
            var extra = new Entry(uri + "#q", "Queue", Source: uri);
            Enqueue(extra, true); Enqueue(queued, true);
            Check(queue.Count == 3 && queue[1] == queued && queue[2] == extra && current == nowPlaying, "Queue actions");
            MoveSong(2, 0);
            Check(cursor == 1 && queue[cursor] == nowPlaying, "Move across active track");
            MoveSong(0, 2); queue.RemoveAt(2);
            if (App.Args.Contains("--preview") || App.Args.Contains("--visual"))
            {
                Toggle(); await Task.Delay(220);
                await CheckPlayerSurface(Shot);
                lyrics = [new(0, "Kiểm tra lời đồng bộ"), new(1.4, "Chuyển dòng theo thời gian"), new(2.4, "Chữ sáng dần", [new(2.4, 2.8, "Chữ sáng dần")]), new(7.5, "Kết thúc nhạc dạo"), new(7.8, "Dòng cuối")];
                RenderLines(); await Task.Delay(660); await Shot("player");
                Jump(4500); await Task.Delay(820);
                Check(activeLine == 3 && verses[3].Dots.Length == 3, "Three dot row");
                Seek.Press(Seek.ActualWidth * .4); await Task.Delay(320);
                Check(Math.Abs(Seek.Fraction - .4) < .01, "Tap easing");
                await Shot("dots");
                Seek.MoveTo(Seek.ActualWidth * .2); Seek.Finish();
                await Task.Delay(120);
                Check(!scrubbing && !player!.IsPlaying && Math.Abs(player.Time - 1600) < 300, "Drag while paused");
                lyrics = [.. cues, new(2.5, "B"), new(4.5, "C")]; RenderLines(); Toggle(); await Task.Delay(180);
            }
            Jump(5000);
            for (int i = 0; i < 15 && player.Time < 4900; i++) await Task.Delay(100);
            Check(player.Time >= 4900, "Seek");
            await Task.Delay(120);
            Check(activeLine == 2, "Lyrics after seek");
            lyrics = [];
            WindowState = WindowState.Minimized;
            for (int i = 0; i < 40 && !inMix; i++) await Task.Delay(75);
            Check(!rendering, $"Suspended UI while minimized. State={WindowState} Visible={IsVisible}");
        Check(inMix, "AutoMix never overlapped");
            var second = incoming!;
            await Task.Delay(600);
            Check(LevelOf(player) > 0 && LevelOf(second) > 0 && LevelOf(second) < 50 && LevelOf(second) != LevelOf(player), "Independent volume ramps " + LevelOf(player) + "/" + LevelOf(second));
            Toggle(); await Task.Delay(350);
            Check(!player.IsPlaying && !second.IsPlaying, "Pause both decks");
            Toggle();
            for (int i = 0; i < 60 && cursor == 0; i++) await Task.Delay(100);
            Check(cursor == 1 && player == second && player.IsPlaying && player.Time > 500, "AutoMix continuity");
            Check(TitleLine.Text == "Next", "Now playing handoff");
            WindowState = WindowState.Normal;
            for (int j = 0; j < 20 && Seek.Fraction <= 0; j++) await Task.Delay(50);
            Check(rendering && Seek.Fraction > 0 && Math.Abs(presentation.Position - player.Time) < 650, "Restore position after AutoMix");
            Check(incoming == null && LevelOf(player) == prefs.Volume, "Mix cleanup");
            prefs.AutoMix = false;
            queue.Add(new Entry(uri + "#3", "Third", Source: uri));
            queue.Add(new Entry(uri + "#4", "Fourth", Source: uri));
            OpenQueue();
            ChangeShuffle();
            Check(paintedQueue[cursor + 1].Name == "Fourth" && queue[cursor] == current, "Shuffle after AutoMix");
            ConsiderMix(6000, 8000);
            Check(incoming == null, "AutoMix disabled");
            prefs.AutoMix = true;
            ConsiderMix(6000, 8000);
            Check(incoming != null && pendingIndex == cursor + 1 && paintedQueue[pendingIndex].Name == "Fourth", "AutoMix follows visible shuffle");
            Jump(1000);
            await Task.Delay(350);
            Check(incoming == null && player == second && LevelOf(player) == prefs.Volume, $"Seek cancels transition. Incoming={incoming != null}, same={player == second}, level={LevelOf(player)}, expected={prefs.Volume}, time={player.Time}, seekable={player.IsSeekable}");
            Advance(1);
            Check(current?.Name == "Fourth" && queue[cursor] == current, "Next uses shuffled order");
            ChangeShuffle();
            Stop(); await Task.WhenAll(retiring);
            Navigate(Tab.Account);
            using var bad = new HttpClient(new TestSource(null));
            try { await ReadTrack(bad, sample, default); Check(false, "Missing error"); }
            catch (HttpRequestException e) { Check(e.StatusCode == System.Net.HttpStatusCode.BadGateway, "Unexpected HTTP status"); }
            var source = new TestSource(File.ReadAllBytes(path));
            using var fake = new HttpClient(source);
            var pending = RecoverTrack(sample, fake);
            Stop(); await pending;
            Check(source.Requests == 0 && current == null, "Cancelled recovery");
            await RecoverTrack(sample, fake);
            for (int j = 0; j < 45 && (player?.Time ?? 0) <= 0; j++) await Task.Delay(100);
            Check(source.Requests == 1 && player?.IsPlaying == true && mediaInputs.Count == 1, "HTTP recovery");
            Stop(); await Task.WhenAll(retiring);
            Check(mediaInputs.Count == 0, "Release retry input");
            testProcessed = true;
            SelectSong([new(uri, "Local", Source: uri), new(uri + "#2", "Same", Source: uri)], 0);
            for (int j = 0; j < 40 && player!.Time <= 0; j++) await Task.Delay(100);
            Check(outputs.Count == 1 && player!.Time > 0, "Local AutoMix");
            ConsiderMix(6400, 8000); Check(incoming == null, "Duplicate source");
            Stop(); await Task.WhenAll(retiring);
        }
        finally { File.Delete(path); File.Delete(path + "2.wav"); }
        EndTest("SELF_TEST_OK", 0);
    }
}