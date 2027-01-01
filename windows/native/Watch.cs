using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Windows.Input;
using Player = LibVLCSharp.Shared.MediaPlayer;
namespace ManiFlix;

internal record FilmMarker(double Start, double End, bool Open, string Mode, string Label)
{
    public double Until(long length) => Open && length > Start * 1000 ? length / 1000d : End;
    public static FilmMarker? Parse(JsonElement x)
    {
        if (x.Field("start").ValueKind != JsonValueKind.Number || x.Field("end").ValueKind != JsonValueKind.Number) return null;
        double a = x.Field("start").GetDouble(), b = x.Field("end").GetDouble();
        bool open = x.Field("openEnd").ValueKind == JsonValueKind.True;
        if (!double.IsFinite(a) || !double.IsFinite(b) || a < 0 || !open && b <= a) return null;
        string mode = x.S("mode");
        return new(a, b, open, mode != "" ? mode : x.S("type") == "ad" ? "cut" : "skip", x.S("label"));
    }
}
public partial class Shell
{
    Detail? watching;
    Season? source;
    readonly HashSet<string> attempted = [];
    float rate = 1;
    long delay;
    string? ratio;
    Button? skip;
    readonly HashSet<FilmMarker> skipped = [];
    double destination;
    static string EpisodeNumber(string name) => Regex.Match(name, @"\d+").Value.TrimStart('0');
    internal static int MatchEpisode(Season server, Episode old, int index)
    {
        int exact = server.Episodes.FindIndex(ep => ep.Name.Equals(old.Name, StringComparison.OrdinalIgnoreCase));
        if (exact >= 0) return exact;
        var number = EpisodeNumber(old.Name);
        if (number != "") return server.Episodes.FindIndex(ep => EpisodeNumber(ep.Name) == number);
        return server.Episodes.Count == 1 && index == 0 ? 0 : -1;
    }
    void StartEpisode(Detail film, Season server, int index, long resume, bool fallback = false)
    {
        if (index < 0 || index >= server.Episodes.Count) return;
        var ep = server.Episodes[index];
        if (!fallback) attempted.Clear();
        attempted.Add(ep.Url);
        watching = film; source = server;
        Play(film.Title with { Source = Catalog.Hls(ep.Url, prefs.English), Artist = server.Name + "   ·   " + ep.Name, Episode = index, Resume = resume });
    }
    bool StepEpisode(int step)
    {
        if (watching == null || source == null || current?.Id != watching.Title.Id) return false;
        int index = current.Episode + step;
        if (index < 0 || index >= source.Episodes.Count) return false;
        StartEpisode(watching, source, index, 0); return true;
    }
    bool SwitchSource(long time, Season? preferred = null)
    {
        if (watching == null || source == null || current?.Id != watching.Title.Id) return false;
        var ep = source.Episodes[current.Episode];
        foreach (var server in watching.Servers)
        {
            if (server == source || preferred != null && preferred != server) continue;
            int index = MatchEpisode(server, ep, current.Episode);
            if (index < 0 || preferred == null && attempted.Contains(server.Episodes[index].Url)) continue;
            StartEpisode(watching, server, index, time, preferred == null);
            return true;
        }
        return false;
    }
    static MenuItem Choice(string title, Action action, bool chosen = false)
    {
        var item = new MenuItem { Header = title, IsChecked = chosen };
        item.Click += (_, _) => action(); return item;
    }
    void FilmControls(Entry film, Player p)
    {
        MovieTools.Children.Clear(); skipped.Clear();
        MovieTools.Children.Add(ActionButton(Labelled("back", T("Quay lại", "Back"), Ink), Stop));
        void Picker(string name, Action<ItemCollection> fill)
        {
            var button = ActionButton(name, () => { });
            button.Click += (_, _) =>
            {
                var menu = new ContextMenu { PlacementTarget = button, Placement = System.Windows.Controls.Primitives.PlacementMode.Top };
                fill(menu.Items); menu.IsOpen = true;
            };
            MovieTools.Children.Add(button);
        }
        if (watching != null && source != null && watching.Title.Id == film.Id)
        {
            var series = watching; var season = source;
            Picker(season.Episodes[film.Episode].Name, items =>
            {
                for (int i = 0; i < season.Episodes.Count; i++)
                {
                    int slot = i; items.Add(Choice(season.Episodes[i].Name, () => StartEpisode(series, season, slot, 0), i == film.Episode));
                }
            });
            if (film.Episode + 1 < season.Episodes.Count) MovieTools.Children.Add(Icon("next", T("Tập tiếp theo", "Next episode"), () => StepEpisode(1)));
            Picker(T("Nguồn", "Source"), items =>
            {
                foreach (var server in series.Servers)
                {
                    var pick = Choice(server.Name, () => SwitchSource(Math.Max(0, p.Time), server), server == season);
                    pick.IsEnabled = server != season && MatchEpisode(server, season.Episodes[film.Episode], film.Episode) >= 0;
                    items.Add(pick);
                }
            });
            _ = LoadMarkers(film, season.Episodes[film.Episode], generation, mainSheet.Request.Token);
        }
        Picker(T("Phụ đề", "Subtitles"), items =>
        {
            items.Add(Choice(T("Tắt", "Off"), () => p.SetSpu(-1), p.Spu < 0));
            foreach (var track in p.SpuDescription.Where(x => x.Id >= 0)) items.Add(Choice(track.Name, () => p.SetSpu(track.Id), p.Spu == track.Id));
            items.Add(Choice(T("Mở tệp phụ đề…", "Open subtitle file…"), () =>
            {
                var file = new Microsoft.Win32.OpenFileDialog { Filter = "Subtitles|*.srt;*.vtt;*.ass;*.ssa" };
                if (file.ShowDialog(this) == true && p == player) p.AddSlave(LibVLCSharp.Shared.MediaSlaveType.Subtitle, new Uri(file.FileName).AbsoluteUri, true);
            }));
            items.Add(new Separator());
            foreach (int direction in new[] { -1, 1, 0 })
                items.Add(Choice(direction == 0 ? T("Đặt lại thời gian", "Reset timing") : direction < 0 ? "−0.1 s" : "+0.1 s", () =>
                {
                    delay = direction == 0 ? 0 : delay + direction * 100000;
                    p.SetSpuDelay(delay); Notify($"{delay / 1000000d:+0.0;-0.0;0.0} s");
                }));
        });
        Picker(T("Âm thanh", "Audio"), items =>
        {
            foreach (var track in p.AudioTrackDescription.Where(x => x.Id >= 0))
                items.Add(Choice(track.Name, () => p.SetAudioTrack(track.Id), p.AudioTrack == track.Id));
        });
        Picker(T("Tốc độ", "Speed"), items =>
        {
            foreach (float v in new[] { .5f, .75f, 1f, 1.25f, 1.5f, 1.75f, 2f })
                items.Add(Choice(v + "×", () => { rate = v; p.SetRate(rate); }, rate == v));
        });
        Picker(prefs.MaxResolution == 0 ? T("Chất lượng", "Quality") : $"≤ {prefs.MaxResolution}p", items =>
        {
            foreach (int limit in new[] { 0, 2160, 1440, 1080, 720, 480, 360 })
            {
                items.Add(Choice(limit == 0 ? T("Tự động", "Auto") : T("Tối đa ", "Up to ") + limit + "p", () =>
                {
                    if (p != player || prefs.MaxResolution == limit) return;
                    prefs.MaxResolution = limit; prefs.Save();
                    Play(film with { Resume = Math.Max(0, p.Time) }, pauseOnStart: p.State == LibVLCSharp.Shared.VLCState.Paused);
                }, prefs.MaxResolution == limit));
            }
        });
        Picker(T("Khung hình", "Aspect"), items =>
                {
                    foreach (var track in p.VideoTrackDescription.Where(x => x.Id >= 0))
                        items.Add(Choice(track.Name, () => p.SetVideoTrack(track.Id), p.VideoTrack == track.Id));
                    if (items.Count > 0) items.Add(new Separator());
                    foreach (var r in new string?[] { null, "16:9", "4:3", "21:9", "1:1" })
                        items.Add(Choice(r ?? T("Gốc", "Original"), () => p.AspectRatio = ratio = r, ratio == r));
                });
        skip = ActionButton("", () => Jump((long)(destination * 1000) + 100), Accent);
        skip.Visibility = Visibility.Collapsed; MovieTools.Children.Add(skip);
    }
    async Task LoadMarkers(Entry film, Episode episode, int stamp, CancellationToken ct)
    {
        if (App.Test) return;
        try
        {
            var num = EpisodeNumber(episode.Name);
            var data = await Catalog.Request($"ads/{Uri.EscapeDataString(film.Id)}/{(num == "" ? "1" : num)}?title={Uri.EscapeDataString(film.Name)}", ct);
            if (stamp != generation || ct.IsCancellationRequested) return;
            foreach (var x in data.Rows("markers")) if (FilmMarker.Parse(x) is { } marker) Seek.Markers.Add(marker);
            Seek.InvalidateVisual();
        }
        catch (Exception) { /* Optional timeline metadata. */ }
    }
    void CheckMarker(double time)
    {
        if (skip == null || player == null) return;
        skip.Visibility = Visibility.Collapsed;
        if (!player.IsSeekable || scrubbing || Environment.TickCount64 < seekSettles) return;
        foreach (var m in Seek.Markers)
        {
            destination = m.Until(player.Length);
            if (time < m.Start || time >= destination || skipped.Contains(m)) continue;
            if (m.Mode == "cut" ? prefs.AutoCutAds : m.Mode == "skip" && prefs.IntroSkip == 2)
            {
                if (!player.IsPlaying) continue;
                skipped.Add(m);
                Jump((long)(destination * 1000) + 100); return;
            }
            if (m.Mode != "skip" || prefs.IntroSkip == 0) continue;
            skip.Content = T("Bỏ qua", "Skip") + " " + m.Label;
            skip.Visibility = Visibility.Visible; return;
        }
    }
}
