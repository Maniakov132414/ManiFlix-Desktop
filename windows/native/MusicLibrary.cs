using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace ManiFlix;

public partial class Shell
{
    static bool CatalogId(string id) => Regex.IsMatch(id, @"^\d{1,18}$");

    static List<Entry> CatalogSongs(JsonElement response, string field, string id) =>
        response.Rows("results").Where(x => x.S("kind") == "song" && x.S(field) == id && CatalogId(x.S("trackId")))
        .DistinctBy(x => x.S("trackId"))
        .Select(x => new Entry("apple:" + x.S("trackId"), x.S("trackName"), x.S("artistName"), x.S("artworkUrl100"), Genre: x.S("primaryGenreName"))).ToList();

    async Task RelatedMusic(Entry song, bool album)
    {
        var ct = navigation.Token;
        if (!song.Id.StartsWith("apple:") || !CatalogId(song.Id[6..])) return;
        var box = Sheet(album ? T("Album", "Album") : T("Nghệ sĩ", "Artist"));
        box.Children.Add(Text(T("Đang tải…", "Loading…"), 15, Muted));
        var surface = Overlay.Child;
        bool Closed() => ct.IsCancellationRequested || Overlay.Child != surface;
        try
        {
            string root = $"https://itunes.apple.com/lookup?country={lastMarket}&id=";
            var result = await Catalog.Request(root + song.Id[6..], ct);
            if (Closed()) return;
            var hit = result.Rows("results").FirstOrDefault(x => x.S("trackId") == song.Id[6..]);
            string field = album ? "collectionId" : "artistId", key = hit.S(field);
            if (!CatalogId(key)) throw new InvalidOperationException();
            var list = CatalogSongs(await Catalog.Request(root + key + "&entity=song&limit=200", ct), field, key);
            if (Closed()) return;
            if (list.Count == 0) throw new InvalidOperationException();
            var title = hit.S(album ? "collectionName" : "artistName");
            if (full) Fullscreen();
            country = lastMarket;
            OpenShelf(new(title != "" ? title : song.Artist, list));
        }
        catch when (!Closed())
        {
            box.Children.RemoveAt(1);
            box.Children.Add(Text(T("Chưa tìm thấy danh sách.", "No results available."), 15, Muted));
            if (song.Artist != "") box.Children.Add(ActionButton(T("Tìm theo nghệ sĩ", "Search artist"), () => Navigate(Tab.Music, song.Artist)));
        }
        catch (OperationCanceledException) { }
        catch when (Closed()) { }
    }

    static List<Entry> RadioList(Entry seed, IEnumerable<Entry> candidates, Preferences profile)
    {
        var taste = new Preferences { Recent = [seed, .. profile.Recent.Where(t => t.Id != seed.Id).Take(6)], Hidden = profile.Hidden };
        return [seed, .. Rank(taste, candidates.Concat(profile.Liked).Concat(profile.Recent), true)];
    }
    async Task SongRadio(Entry seed)
    {
        var ct = navigation.Token;
        try
        {
            var station = Artists(seed).FirstOrDefault() ?? seed.Artist;
            var tracks = new List<Entry>();
            try { if (station != "") tracks.AddRange(await Catalog.Browse(true, lastMarket, station, 1, ct)); }
            catch when (!ct.IsCancellationRequested) { }
            try { tracks.AddRange((await Chart(lastMarket, ct)).Tracks); }
            catch when (!ct.IsCancellationRequested) { }
            ct.ThrowIfCancellationRequested();
            var mix = RadioList(seed, tracks, privateMode ? new() : prefs);
            if (mix.Count < 2) { Notify(T("Chưa tìm thấy bài tương tự.", "No similar songs found.")); return; }
            if (current?.Id == seed.Id)
            {
                CancelMix(); queue = mix; cursor = 0; shuffledRanks.Clear();
                if (prefs.Shuffle) ShuffleUpcoming();
                if (tab == Tab.Playing && !showLyrics) Navigate(Tab.Playing);
            }
            else SelectSong(mix, 0);
            Notify("Radio · " + seed.Name);
        }
        catch (OperationCanceledException) { }
    }
    void MoveSong(int index, int to)
    {
        if (index < 0 || index >= queue.Count || to < 0 || to >= queue.Count || index == to) return;
        CancelMix();
        var entry = queue[index];
        shuffledRanks.Remove(entry.Id);
        queue.RemoveAt(index); queue.Insert(to, entry);
        if (index == cursor) cursor = to;
        else if (index < cursor && to >= cursor) cursor--;
        else if (index > cursor && to <= cursor) cursor++;
        if (tab == Tab.Playing) Navigate(Tab.Playing);
    }
    void RememberQueue()
    {
        if (privateMode || privateTrack || current == null || !current.Id.StartsWith("apple:") || player == null || cursor < 0) return;
        var items = queue.Skip(cursor).Where(e => e.Id.StartsWith("apple:")).Take(200).ToList();
        if (items.Count == 0 || items[0].Id != current.Id) return;
        prefs.NextSongs = items;
        prefs.LastPosition = ended ? 0 : Math.Max(0, player.Time);
    }
    void ContinueMusic()
    {
        if (privateMode || current != null || prefs.NextSongs is not { Count: > 0 }) return;
        var saved = prefs.NextSongs.Where(e => e.Id.StartsWith("apple:") && CatalogId(e.Id[6..])).ToList();
        if (saved.Count == 0) return;
        var song = saved[0];
        var row = Row(); row.Margin = new(0, 4, 0, 14);
        var label = Labelled("play", T("Nghe tiếp", "Resume") + "   ·   " + song.Name + "    " + TimeLabel(prefs.LastPosition), Ink);
        var resume = ActionButton(label, () =>
        {
            queue = saved; cursor = 0; shuffledRanks.Clear(); row.Visibility = Visibility.Collapsed;
            Play(song with { Resume = prefs.LastPosition });
        });
        row.Children.Add(resume);
        row.Children.Add(Icon("close", T("Bỏ qua", "Dismiss"), () =>
        {
            prefs.NextSongs.Clear(); prefs.LastPosition = 0; prefs.Save(); row.Visibility = Visibility.Collapsed;
        }));
        Body.Children.Add(row);
    }
}
