using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ManiFlix;

record CollectionCard(string Title, string Url, string Cover, string Heading, string Subtitle);
record EditorialRow(string Title, List<CollectionCard> Cards, List<Entry> Tracks, bool Hero);

static partial class Catalog
{
    static readonly Dictionary<string, (DateTime Until, List<EditorialRow> Rows)> editorial = [];
    static readonly Dictionary<string, (DateTime Until, List<Entry> Tracks)> collections = [];
    static string Link(JsonElement item, string key) => item.Rows(key).FirstOrDefault().S("title");
    static string TitleOf(JsonElement item) => item.S("title") is { Length: > 0 } text ? text : Link(item, "titleLinks");
    static string Artwork(JsonElement item, bool wide = false)
    {
        var image = item.Field("artwork");
        var url = image.Field("dictionary").S("url");
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https" || !uri.Host.EndsWith(".mzstatic.com", StringComparison.OrdinalIgnoreCase)) return "";
        var crop = wide ? image.S("cropStyle") : "cc";
        if (!Regex.IsMatch(crop, "^[a-zA-Z0-9.]{1,12}$")) crop = wide ? "sr" : "cc";
        return url.Replace("{w}", wide ? "960" : "400").Replace("{h}", wide ? "550" : "400").Replace("{c}", crop).Replace("{f}", "jpg");
    }
    static List<Entry> Tracks(JsonElement section, string fallback = "")
    {
        List<Entry> list = [];
        foreach (var item in section.Rows("items"))
        {
            var descriptor = item.Field("contentDescriptor");
            var id = descriptor.Field("identifiers").S("storeAdamID");
            if (descriptor.S("kind") != "song" || !Regex.IsMatch(id, @"^[0-9]{3,16}$") || item.Field("isDisabled").ValueKind == JsonValueKind.True) continue;
            var artist = item.S("artistName"); var art = Artwork(item);
            list.Add(new Entry("apple:" + id, TitleOf(item), artist.Length > 0 ? artist : Link(item, "subtitleLinks"), art.Length > 0 ? art : fallback));
        }
        return list;
    }
    static bool Allowed(string path) => Uri.TryCreate(path, UriKind.Absolute, out var u) && u.Scheme == "https" && u.Host == "music.apple.com" && u.IsDefaultPort && u.UserInfo == "" && Regex.IsMatch(u.AbsolutePath, @"^/vn/(playlist|album)/");
    static async Task<JsonElement> Sections(string url, CancellationToken ct)
    {
        // Read just the public page metadata. Never send ManiFlix account headers.
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(9));
        var html = await Client.GetStringAsync(url, timeout.Token).ConfigureAwait(false);
        return await Task.Run(() =>
        {
            int marker = html.IndexOf("id=\"serialized-server-data\"", StringComparison.Ordinal);
            int start = marker < 0 ? -1 : html.IndexOf('>', marker);
            int end = start < 0 ? -1 : html.IndexOf("</script>", start, StringComparison.Ordinal);
            if (end <= start) throw new InvalidOperationException();
            using var doc = JsonDocument.Parse(html.AsMemory(start + 1, end - start - 1));
            return doc.RootElement.Rows("data").FirstOrDefault().Field("data").Field("sections").Clone();
        }, ct);
    }
    public static void RefreshFeatured() => editorial.Clear();
    public static async Task<List<EditorialRow>> Featured(bool english, CancellationToken ct)
    {
        string key = english ? "en-GB" : "vi";
        editorial.TryGetValue(key, out var cache);
        if (cache.Until > DateTime.UtcNow) return cache.Rows;
        try
        {
            var sections = await Sections("https://music.apple.com/vn/new?l=" + key, ct);
            var rows = new List<EditorialRow>();
            foreach (var section in sections.EnumerateArray())
            {
                var kind = section.S("itemKind");
                var hero = kind == "flowcaseLockup";
                var title = section.Field("header").Field("item").Field("titleLink").S("title");
                if (!hero && title == "") continue;
                if (kind == "trackLockup")
                {
                    var songs = Tracks(section);
                    if (songs.Count > 0) rows.Add(new(title, [], songs, false));
                    continue;
                }
                if (!hero && kind != "squareLockup") continue;
                var cards = new List<CollectionCard>();
                foreach (var item in section.Rows("items"))
                {
                    var url = item.Field("contentDescriptor").S("url");
                    var art = Artwork(item, hero);
                    if (!Allowed(url) || art == "" || TitleOf(item) == "") continue;
                    var line = Link(item, "subtitleLinks");
                    cards.Add(new(TitleOf(item), url, art, item.S("heading"), line.StartsWith("Apple Music") ? "" : line));
                }
                if (cards.Count > 0) rows.Add(new(title, cards, [], hero));
            }
            ct.ThrowIfCancellationRequested();
            if (rows.Count == 0) throw new InvalidOperationException();
            editorial[key] = (DateTime.UtcNow.AddMinutes(30), rows);
            return rows;
        }
        catch when (!ct.IsCancellationRequested) { return cache.Rows ?? []; }
    }
    public static async Task<List<Entry>> Playlist(CollectionCard item, bool english, CancellationToken ct)
    {
        if (!Allowed(item.Url)) throw new ArgumentException();
        string key = new Uri(item.Url).GetLeftPart(UriPartial.Path) + (english ? "?l=en-GB" : "?l=vi");
        collections.TryGetValue(key, out var cached);
        if (cached.Until > DateTime.UtcNow) return cached.Tracks;
        try
        {
            var data = await Sections(key, ct);
            var songs = data.EnumerateArray().Where(x => x.S("itemKind") == "trackLockup" && x.S("id").StartsWith("track-list"))
                .SelectMany(x => Tracks(x, item.Cover)).ToList();
            ct.ThrowIfCancellationRequested();
            if (songs.Count == 0) throw new InvalidOperationException();
            if (collections.Count >= 24) collections.Remove(collections.Keys.First());
            collections[key] = (DateTime.UtcNow.AddMinutes(15), songs);
            return songs;
        }
        catch when (!ct.IsCancellationRequested && cached.Tracks != null) { return cached.Tracks; }
    }
}
