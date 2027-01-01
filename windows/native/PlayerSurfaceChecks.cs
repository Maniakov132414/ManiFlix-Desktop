using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ManiFlix;

public partial class Shell
{
    sealed class TranslationSample : HttpMessageHandler
    {
        public int Hits;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Hits++;
            var uri = req.RequestUri!;
            if (uri.Host != "translate.googleapis.com") throw new Exception("Unexpected translation service");
            string input = Uri.UnescapeDataString(uri.Query.Split("&q=")[1]);
            string answer = input.Contains('\n') ? "joined" : input switch
            {
                "テスト" => "Kiểm tra",
                "東京" => "Tokyo",
                _ => throw new Exception("Unexpected translation input")
            };
            object[][] rows = [[answer, input]];
            return Task.FromResult(new HttpResponseMessage { Content = JsonContent.Create(new[] { rows }) });
        }
    }

    async Task CheckPlayerSurface(Func<string, Task> shot)
    {
        static void Check(bool ok, string msg) { if (!ok) throw new Exception(msg); }
        var title = current!; var active = player; var token = artJob;
        Check(active != null && !active.IsPlaying, "Pause before UI checks");
        var cover = artHost!;
        var initial = queue.ToList();
        var startArt = cover.Background;
        var child = cover.Child;
        // Exercise the same timed/untimed mix as a multilingual track, offline.
        lyrics = [new(0, "Màn hình thử"), new(2, "テスト"), new(3, "東京")];
        RenderLines();
        var http = new TranslationSample();
        using var client = new HttpClient(http);
        await Translate("vi", client);
        Check(http.Hits == 3 && verses[0].Translation.Visibility == Visibility.Collapsed &&
            verses[1].Translation.Text == "Kiểm tra" && verses[2].Translation.Text == "Tokyo", "Split joined replies and skip original language");
        await Translate("vi", client);
        Check(http.Hits == 3, "Reuse valid lines");
        lyrics = [new(0, "Đợi đến lượt mình", [new(.6,1.3,"Đợi "), new(2,3,"đến "), new(3,4,"lượt mình")]),
            new(4, "Bản kiểm tra chuyển dòng"), new(5, "Giữ nguyên thứ tự"), new(6, "Hết đoạn thử")];
        RenderLines();
        Follow(.4, FrameTime);
        Check(lit.Count > 8 && lit.All(x => x.ink.Foreground == Pending && x.light.Foreground == ClearBg) &&
            verses.All(v => v.Lead.Effect == null), "No premature glow");
        Follow(.8, FrameTime);
        Check(lit.Any(x => x.light.Foreground == Brushes.White) &&
            lit.Where(x => x.note.Index >= 4).All(x => x.light.Foreground == ClearBg && x.ink.Foreground == Pending) &&
            verses.Skip(1).All(x => x.Hit.Opacity <= .5), "Only live glyphs shine");
        Follow(2.5, FrameTime); Follow(.3, FrameTime);
        Check(lit.All(x => x.ink.Foreground == Pending && x.light.Foreground == ClearBg), "Clear stale highlights on backward seek");
        Jump(850);
        await Task.Delay(160);
        cover.Child = null;
        cover.Background = new LinearGradientBrush(Color.FromRgb(22,76,108),Color.FromRgb(168,77,104),45);
        var swatch = new Border { Background = new ImageBrush(base.Icon) { Stretch = Stretch.UniformToFill }, Opacity = .9, CornerRadius = new(18) };
        cover.Child = swatch;
        stageTitle!.Text = "ManiFlix"; stageArtist!.Text = "Bản thử im lặng";
        Toast.Visibility = Visibility.Collapsed;
        FocusLyrics(); UpdateLayout();
        Check(lyricsFocus && !cover.IsVisible && lyricBox!.IsVisible, "Lyrics focus");
        FocusLyrics(); ToggleLyrics(); UpdateLayout();
        Check(coverOnly && !queuePanel.IsVisible && !lyricBox!.IsVisible, "Cover-only view");
        ToggleLyrics();
        queue.AddRange(Enumerable.Range(1, 12).Select(i => initial[1] with { Id = "file:demo" + i, Name = "Bài thử " + i }));
        OpenQueue(); UpdateLayout();
        var previous = queue.ToArray();
        shuffleButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        UpdateLayout();
        Check(prefs.Shuffle && queuePanel.IsVisible && queue[0] == title && queue[1] != previous[1] &&
            queue.SequenceEqual(paintedQueue) && ((QueueView.Slot)queueBox!.Items[1]).Tracks[1] == queue[1], "Shuffle visible and scheduled order");
        await Task.Delay(200); await shot("queue");
        ChangeShuffle();
        Check(previous.SequenceEqual(queue) && paintedQueue.SequenceEqual(previous), "Undo shuffle");
        ChangeShuffle();
        var next = queue[2]; Enqueue(next, true); ChangeShuffle();
        Check(queue.Count == previous.Length && queue[1] == next && queue.Distinct().Count() == queue.Count, "Play next survives shuffle");
        queue = initial; OpenQueue(); UpdateLayout();
        Check(showLyrics && !queuePanel.IsVisible && !coverOnly, "Return from queue");
        cinemaButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); UpdateLayout();
        Check(full && cinema && shade.IsVisible && lyricBox!.IsVisible && Timeline.Width > .85 * PlayerSurface.ActualWidth, "Cinema with lyrics");
        var titleDemo = title with { Name = "ManiFlix", Artist = "Bản thử im lặng" };
        StageIdentity(titleDemo);
        Toast.Visibility = Visibility.Collapsed;
        Check(lyricTools.Margin.Top + lyricTools.Height < Timeline.Margin.Top, "Keep translation off cinema timeline");
        await Task.Delay(320); await shot("cinema");
        ToggleLyrics(); UpdateLayout();
        Check(!lyricBox!.IsVisible && !queuePanel.IsVisible && cover.Width == Math.Round(PlayerSurface.ActualWidth), "Cinema art");
        SetIdle(true, false);
        Check(!Transport.IsHitTestVisible && !Timeline.IsHitTestVisible && !Speaker.IsHitTestVisible, "Cinema idle");
        SetIdle(true, true);
        Check(!Transport.IsHitTestVisible && Timeline.IsHitTestVisible, "Keep mix rail visible in idle Cinema");
        WakeTools(); ToggleLyrics(); Fullscreen();
        Check(!full && !cinema && showLyrics && active == player && !player!.IsPlaying &&
            cover == artHost && token == artJob && Transport.IsHitTestVisible, "Cinema preserves deck, controls and art");
        double width = Width, height = Height;
        Width = MinWidth; Height = MinHeight; UpdateLayout();
        Check(Transport.Margin.Top + Transport.Height <= PlayerSurface.ActualHeight &&
            artHost!.Margin.Top + artHost.Height < Timeline.Margin.Top && lyricBox.ActualHeight > 200, "Compact stage");
        await Task.Delay(190); await shot("compact");
        Width = width; Height = height; UpdateLayout();
        cover.Background = startArt; cover.Child = child;
        StageIdentity(title);
        NewYearLights();
        Check(ornaments.Children.Count > 8 && ornaments.Children.OfType<FrameworkElement>().All(item => Canvas.GetTop(item) < ActualHeight - 18), "New Year lights");
        ornaments.Children.Clear();
    }
}
