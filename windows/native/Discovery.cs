using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;

namespace ManiFlix;

public partial class Shell
{
    bool privateMode;
    string lastMarket = "vn";
    record ChartData(DateTime Checked, DateTimeOffset? Updated, List<Entry> Tracks, bool Backup);
    readonly Dictionary<string, ChartData> charts = [];
    async Task<ChartData> Chart(string code, CancellationToken ct)
    {
        charts.TryGetValue(code, out var data);
        if (data == null || DateTime.UtcNow - data.Checked > TimeSpan.FromMinutes(15))
        {
            try
            {
                using var shortWait = CancellationTokenSource.CreateLinkedTokenSource(ct);
                shortWait.CancelAfter(7000);
                var feed = (await Catalog.Request("https://rss.marketingtools.apple.com/api/v2/" + code + "/music/most-played/100/songs.json", shortWait.Token)).Field("feed");
                var entries = feed.Rows("results").Where(s => s.S("kind") == "songs" && Regex.IsMatch(s.S("id"), @"^\d{3,16}$"))
                    .Select(s => new Entry("apple:" + s.S("id"), s.S("name"), s.S("artistName"), s.S("artworkUrl100"),
                        Genre: s.Rows("genres").Select(g => g.S("name")).FirstOrDefault(g => g != "Music") ?? ""))
                    .DistinctBy(e => e.Id).Take(100).ToList();
                if (entries.Count == 0) throw new InvalidOperationException();
                data = new(DateTime.UtcNow, DateTimeOffset.TryParse(feed.S("updated"), out var date) ? date : null, entries, false);
                ct.ThrowIfCancellationRequested(); charts[code] = data;
            }
            catch when (!ct.IsCancellationRequested)
            {
                if (data == null && code != "us" && code != "vn") throw;
                if (data == null) data = new(DateTime.UtcNow, null, await Catalog.Browse(true, code, "", 1, ct), true);
                else data = data with { Backup = true };
                charts[code] = data with { Checked = DateTime.UtcNow };
            }
        }
        ct.ThrowIfCancellationRequested();
        return data;
    }
    void SwitchProfile(string name, string? token)
    {
        RememberQueue(); Stop();
        prefs.Save();
        var old = prefs;
        prefs = Preferences.Load(name);
        prefs.English = old.English; ApplyTheme(); prefs.Volume = old.Volume;
        checkThemeAt = default; settingsVisits = 0; genreKey = genreName = ""; adminKey = null; adminVisible = false; discover = default; discoverAt = default; username = name; Catalog.Token = token; queue = []; cursor = -1; shuffledRanks.Clear(); privateMode = false; lists.Clear();
        visible = []; selected = ""; country = "vn"; category = "";
    }
    void ResetSuggestions()
    {
        if (MessageBox.Show(this, T("Xóa sở thích phim và nhạc trên máy này?", "Clear music and movie preferences on this device?"), "ManiFlix", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        prefs.NextSongs.Clear(); prefs.LastPosition = 0; prefs.Recent.Clear(); prefs.Plays.Clear(); prefs.Watched.Clear(); prefs.Hidden.Clear(); prefs.HiddenTitles.Clear(); prefs.Save();
        Notify(T("Đã đặt lại gợi ý", "Suggestions reset"));
    }
    void Record(Entry item)
    {
        if (privateMode || item.Restricted || item.Id.StartsWith("file:")) return;
        var history = item.Song ? prefs.Recent : prefs.Watched;
        history.RemoveAll(t => t.Id == item.Id);
        history.Insert(0, item with { Source = "" });
        if (history.Count > 80) history.RemoveAt(80);
        prefs.Plays[item.Id] = Math.Min(25, prefs.Plays.GetValueOrDefault(item.Id) + 1);
        if (prefs.Plays.Count > 200)
        {
            var keep = prefs.Recent.Concat(prefs.Watched).Select(t => t.Id).ToHashSet();
            prefs.Plays = prefs.Plays.Where(p => keep.Contains(p.Key)).ToDictionary();
        }
        prefs.Save();
    }
    static IEnumerable<string> Artists(Entry item) => Regex.Split(item.Artist, @"\s*(?:,|&| feat\. | ft\. )\s*", RegexOptions.IgnoreCase)
        .Select(s => s.ToLowerInvariant().Trim()).Where(s => s.Length > 0);
    static List<Entry> Taste(Preferences profile) => profile.Recent.Concat(profile.Liked)
        .Where(song => !profile.Hidden.Contains(song.Id) && !song.Id.StartsWith("file:"))
        .DistinctBy(song => song.Id).Take(120).ToList();
    static List<Entry> Rank(Preferences profile, IEnumerable<Entry> pool, bool songs)
    {
        var recent = songs ? Taste(profile) : profile.Watched;
        var exclude = recent.Select(s => s.Id).Concat(profile.Hidden).ToHashSet();
        if (!songs) exclude.UnionWith(profile.History.Select(t => t.Id));
        Dictionary<string, double> artists = [], genres = [];
        for (int i = 0; i < recent.Count; i++)
        {
            var item = recent[i];
            double weight = (1 + Math.Log(1 + profile.Plays.GetValueOrDefault(item.Id))) / Math.Sqrt(1 + i);
            if (songs && profile.Liked.Any(t => t.Id == item.Id)) weight *= 1.6;
            if (songs) foreach (var key in Artists(item)) artists[key] = artists.GetValueOrDefault(key) + weight;
            foreach (var tag in item.Genre.Split('|', StringSplitOptions.RemoveEmptyEntries))
                genres[tag] = genres.GetValueOrDefault(tag) + weight;
        }
        double Match(Entry entry)
        {
            if (songs) return Artists(entry).Sum(k => artists.GetValueOrDefault(k)) * 2 + genres.GetValueOrDefault(entry.Genre);
            var tags = entry.Genre.Split('|', StringSplitOptions.RemoveEmptyEntries);
            return tags.Sum(t => Math.Log(1 + genres.GetValueOrDefault(t)) *
                (t.StartsWith("genre:") ? .38 : t.StartsWith("country:") ? .24 : .08)) / Math.Sqrt(1 + tags.Length);
        }
        var ordered = pool.DistinctBy(s => s.Id).Where(s => !exclude.Contains(s.Id))
            .Select((s, i) => (s, score: 1.0 / Math.Sqrt(1 + i) + Match(s)))
            .OrderByDescending(pair => pair.score);
        Dictionary<string, int> counts = [];
        List<Entry> picks = [];
        static string Normalize(Entry e) => Regex.Replace(e.Name.ToLowerInvariant(), @"[（(].*?[)）]|[^\p{L}\p{N}]+", "");
        var seen = recent.Select(Normalize).ToHashSet();
        foreach (var (item, score) in ordered)
        {
            if (songs)
            {
                var credits = Artists(item).Distinct().ToArray();
                if (credits.Any(key => counts.GetValueOrDefault(key) >= 3) || !seen.Add(Normalize(item))) continue;
                foreach (var key in credits) counts[key] = counts.GetValueOrDefault(key) + 1;
            }
            else
            {
                // Separate seasons should not crowd out other titles in the first row.
                var series = Regex.Replace(item.Name, @"(?i)\s*[-:(]?\s*(phần|season)\s+\d+.*$", "").Trim().ToLowerInvariant();
                if (!seen.Add("series:" + series)) continue;
            }
            picks.Add(item);
            if (picks.Count == 18) break;
        }
        return picks;
    }
    void AddHideMenu(Button button, Entry entry, Panel panel)
    {
        var menu = new ContextMenu();
        var hide = new MenuItem { Header = T("Không quan tâm", "Not interested") };
        hide.Click += (_, _) =>
        {
            prefs.HiddenTitles[entry.Id] = entry.Name; prefs.Hidden.Add(entry.Id); prefs.Save();
            panel.Children.Remove(button); feed?.Items.RemoveAll(e => e.Id == entry.Id);
        };
        menu.Items.Add(hide); button.ContextMenu = menu;
    }
    async Task ForYou(bool music, CancellationToken ct)
    {

        var history = music ? Taste(prefs) : prefs.Watched;
        if (privateMode || history.Count == 0)
        {
            var empty = new StackPanel { Margin = new(0, 55, 0, 40), HorizontalAlignment = HorizontalAlignment.Center };
            empty.Children.Add(Text(privateMode ? T("Đang ẩn danh", "Private mode") : music ?
                T("Nghe một bài để bắt đầu", "Play a song to get started") : T("Xem một phim để bắt đầu", "Watch something to get started"), 22, null, true));
            empty.Children[0].SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 20));
            empty.Children.Add(ActionButton(music ? T("Khám phá bảng xếp hạng", "Explore charts") : T("Khám phá phim", "Discover films"), () =>
            {
                if (music) country = "vn"; else category = ""; Navigate(tab);
            }, Accent)); Body.Children.Add(empty); return;
        }
        var loading = Text(T("Đang chọn gợi ý…", "Finding picks…"), 16, Muted); Body.Children.Add(loading);
        List<Entry> pool = [];
        if (music)
        {
            var artists = history.SelectMany(Artists).Distinct().Take(2);
            var requests = artists.Select(async name =>
            {
                try { return await Catalog.Browse(true, "vn", name, 1, ct); }
                catch { return new List<Entry>(); }
            });
            foreach (var matches in await Task.WhenAll(requests)) pool.AddRange(matches);
            if (charts.TryGetValue(lastMarket, out var chart)) pool.AddRange(chart.Tracks);
            else try { pool.AddRange(await Catalog.Browse(true, lastMarket == "us" ? "us" : "vn", "", 1, ct)); }
                catch when (pool.Count > 0 && !ct.IsCancellationRequested) { }
        }
        else
        {
            var seeds = history.Select((t, i) => (t, score: (1 + Math.Log(1 + prefs.Plays.GetValueOrDefault(t.Id))) / Math.Sqrt(i + 1)))
                .OrderByDescending(x => x.score).Take(6).Select(x => x.t.Id).ToArray();
            var response = await Catalog.Request("recommendations?limit=36&seeds=" + Uri.EscapeDataString(string.Join(",", seeds)), ct);
            pool.AddRange(response.Rows("items").Select(Catalog.Film));
        }
        ct.ThrowIfCancellationRequested(); Body.Children.Remove(loading);
        var picks = Rank(prefs, pool, music);
        var feedData = new Feed(music, true, music ? lastMarket : category, "");
        feedData.Add(picks);
        feedData.Pool.AddRange(pool.Where(e => !feedData.Seen.Contains(e.Id)));
        StartFeed(feedData);
    }
}
