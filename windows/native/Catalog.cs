using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Media.Imaging;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace ManiFlix;

record Entry(string Id, string Name, string Artist = "", string Cover = "", string Wide = "", string Source = "", int Episode = 0, long Resume = 0, string Genre = "")
{
    public bool IsSecret { get; init; }
    [System.Text.Json.Serialization.JsonIgnore]
    public bool Restricted => IsSecret || Id.StartsWith("bm-", StringComparison.OrdinalIgnoreCase);
    public bool Song => Id.StartsWith("apple:") || Id.StartsWith("file:");
    public string Stream => Id.StartsWith("apple:") ? Catalog.Base + "music/audio?id=" + Uri.EscapeDataString(Id) : Source;
}
record Episode(string Name, string Url);
record Season(string Name, List<Episode> Episodes);
record Detail(Entry Title, string Description, List<Season> Servers, JsonElement Info);
record Line(double Start, string Text, List<Cue>? Parts = null, bool Right = false, List<Harmony>? Voices = null, bool Instrumental = false, double? BreakUntil = null);
class Preferences
{
    public bool Imported { get; set; }
    public List<string> Backgrounds { get; set; } = [];
    public long LastPosition { get; set; }
    public List<Entry> NextSongs { get; set; } = [];
    public List<Entry> Liked { get; set; } = [];
    public Dictionary<string, double> LyricOffsets { get; set; } = [];
    public string Wallpaper { get; set; } = "";
    public string Dismissed { get; set; } = "";
    public ThemeColors? Colors { get; set; }
    public bool LocalTheme { get; set; }
    public string Theme { get; set; } = "system";
    public bool English { get; set; }
    public int Volume { get; set; } = 65;
    public List<Entry> Saved { get; set; } = [];
    public List<Entry> History { get; set; } = [];
    public List<Entry> Recent { get; set; } = [];
    public bool AutoMix { get; set; } = true;
    public int MaxResolution { get; set; }
    public int CaptionColor { get; set; }
    public int CaptionSize { get; set; } = 1;
    public bool CaptionBox { get; set; }
    public bool Seasonal { get; set; } = true;
    public bool Secret { get; set; }
    public bool AutoCutAds { get; set; } = true;
    public int IntroSkip { get; set; } = 1;
    public bool AutoNext { get; set; } = true;
    public bool AutoSource { get; set; } = true;
    public List<Entry> Reminders { get; set; } = [];
    public bool Repeat { get; set; }
    public bool Shuffle { get; set; }
    public static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ManiFlixNative");
    public bool MigratedMusic { get; set; }
    public List<Entry> Watched { get; set; } = [];
    public Dictionary<string, int> Plays { get; set; } = [];
    public Dictionary<string, string> HiddenTitles { get; set; } = [];
    public HashSet<string> Hidden { get; set; } = [];
    [System.Text.Json.Serialization.JsonIgnore] public string FileName { get; private set; } = "";
    public static string ProfileFile(string username) => Path.Combine(Folder, username == "" ? "settings.json" :
        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(username))) + ".json");
    public static Preferences Load(string username = "")
    {
        string path = ProfileFile(username);
        Preferences result;
        try { result = JsonSerializer.Deserialize<Preferences>(File.ReadAllText(path)) ?? new(); }
        catch { result = new(); }
        result.FileName = path;
        if (!result.MigratedMusic && !App.Test)
        {
            // Import only this profile's music fields. Leave film data and identity alone.
            var old = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ManiFlix-Rust", "Music", Path.GetFileName(path));
            try
            {
                if (File.Exists(old) && JsonSerializer.Deserialize<Preferences>(File.ReadAllText(old)) is { } music)
                {
                    result.Backgrounds = music.Backgrounds; result.Wallpaper = music.Wallpaper;
                    result.Liked = music.Liked.Concat(result.Liked).DistinctBy(t => t.Id).ToList();
                    result.Recent = music.Recent.Concat(result.Recent).DistinctBy(t => t.Id).Take(100).ToList();
                    result.NextSongs = music.NextSongs; result.LastPosition = music.LastPosition;
                    result.AutoMix = music.AutoMix; result.Volume = music.Volume;
                    result.Shuffle = music.Shuffle; result.Repeat = music.Repeat;
                    foreach (var pair in music.LyricOffsets) result.LyricOffsets[pair.Key] = pair.Value;
                    foreach (var pair in music.Plays) result.Plays[pair.Key] = pair.Value;
                    if (music.Colors is { IsValid:true }) { result.Colors = music.Colors; result.Theme = music.Theme; }
                    result.English = music.English;
                }
                result.MigratedMusic = true;
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
        }
        return result;
    }
    public void Save()
    {
        if (App.Test) return;
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FileName + ".tmp", JsonSerializer.Serialize(this));
            File.Move(FileName + ".tmp", FileName, true);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

static partial class Catalog
{
    public const string Base = "https://phim.maniakov.bond/api/";
    public const string Agent = "ManiFlixDesktop-Native/3.6.13";
    static readonly HttpClient Client = new(new SocketsHttpHandler { AutomaticDecompression = System.Net.DecompressionMethods.All, MaxConnectionsPerServer = 8 })
    {
        Timeout = TimeSpan.FromSeconds(19),
        MaxResponseContentBufferSize = 12 * 1024 * 1024
    };
    static Catalog() { Client.DefaultRequestHeaders.UserAgent.ParseAdd(Agent); }
    public static string? Token;
    public static async Task<JsonElement> Request(string path, CancellationToken ct, object? post = null, string? sessionToken = null, HttpClient? transport = null)
    {
        bool ext = path.StartsWith("https://itunes.apple.com/") || path.StartsWith("https://rss.marketingtools.apple.com/");
        using var req = new HttpRequestMessage(post == null ? HttpMethod.Get : HttpMethod.Post, ext ? path : Base + path);
        if (!ext && (sessionToken ?? Token) is string bearer) req.Headers.Authorization = new("Bearer", bearer);
        if (post != null) req.Content = JsonContent.Create(post);
        using var response = await (transport ?? Client).SendAsync(req, ct);
        response.EnsureSuccessStatusCode();
        if (response.StatusCode == System.Net.HttpStatusCode.NoContent) return default;
        return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
    }
    public static JsonElement Field(this JsonElement e, string k) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(k, out var v) ? v : default;
    public static string S(this JsonElement e, string k) => e.Field(k).ToString();
    public static IEnumerable<JsonElement> Rows(this JsonElement e, string k) => e.Field(k).ValueKind == JsonValueKind.Array ? e.Field(k).EnumerateArray() : [];
    public static Entry Film(JsonElement x) => new Entry(x.S("slug"), x.S("name"),
        string.Join("   ·   ", new[] { x.S("year"), x.S("quality"), x.S("lang") }.Where(v => v != "")),
        x.S("poster_url") != "" ? x.S("poster_url") : x.S("poster"), x.S("thumb_url"), Genre: string.Join("|",
            x.Rows("category").Select(g => "genre:" + g.S("slug"))
            .Concat(x.Rows("country").Select(g => "country:" + g.S("slug")))
            .Append("type:" + x.S("type")).Where(key => !key.EndsWith(':'))))
    { IsSecret = x.Field("isSecret").ValueKind == JsonValueKind.True };
    public static async Task<List<Entry>> Browse(bool music, string category, string q, int page, CancellationToken ct)
    {
        var term = Uri.EscapeDataString(q);
        if (!music)
        {
            var split = category.Split(':', 2);
            var key = split.Length == 2 && split[0] is "year" or "country" or "genre" or "type" ? split[0] : "type";
            var path = q != "" ? $"search?q={term}&" : category == "" ? "movies?" : $"category?{key}={Uri.EscapeDataString(split[^1])}&";
            return (await Request(path + "page=" + page, ct)).Rows("items").Select(Film).Where(f => f.Id != "").ToList();
        }
        bool search = q != "";
        var data = await Request(search ? "https://itunes.apple.com/search?country=" + category + "&entity=song&limit=45&term=" + term : "music/charts?country=" + category, ct);
        return data.Rows(search ? "results" : "items").Select(x => new Entry(search ? "apple:" + x.S("trackId") : x.S("id"),
            x.S(search ? "trackName" : "title"), x.S(search ? "artistName" : "artist"), x.S(search ? "artworkUrl100" : "artwork"), Genre: x.S("primaryGenreName")))
            .Where(t => Regex.IsMatch(t.Id, @"^apple:\d{3,16}$")).DistinctBy(t => t.Id).ToList();
    }
    public static async Task<Detail> Movie(string slug, CancellationToken ct)
    {
        var r = await Request("movie/" + Uri.EscapeDataString(slug), ct);
        var movie = r.Field("movie");
        var servers = r.Rows("episodes").Select(s => new Season(s.S("server_name"), s.Rows("server_data")
           .Select(e => new Episode(e.S("name"), e.S("link_m3u8"))).Where(e => e.Url.Length > 0 && Uri.TryCreate(new Uri(Base), e.Url, out var link) && link.Scheme is "http" or "https").ToList())).Where(s => s.Episodes.Count > 0).ToList();
        return new(Film(movie), System.Net.WebUtility.HtmlDecode(Regex.Replace(movie.S("content"), "<[^>]*>", " ")).Trim(), servers, movie);
    }
    public static string Hls(string url, bool en)
    {
        var u = new Uri(new Uri(Base), url);
        if (u.Scheme != "https" && u.Scheme != "http") throw new ArgumentException();
        var lang = en ? "en" : "vi";
        if (u.Host == new Uri(Base).Host && u.AbsolutePath.StartsWith("/api/"))
            return u.AbsoluteUri + (u.Query == "" ? "?" : "&") + "sub=" + lang;
        return Base + "clean-m3u8?url=" + Uri.EscapeDataString(u.AbsoluteUri) + "&sub=" + lang;
    }
    static readonly SemaphoreSlim Downloads = new(Motion.LightLoad ? 3 : 6);
    // Limit both encoded bytes and decoded pixels. A large film banner can
    // cost as much as hundreds of small queue thumbnails.
    internal static readonly long ArtBudget = (Motion.LightLoad ? 24L : 64L) << 20;
    static long cachedBytes;
    static readonly LinkedList<(string, int)> recency = new();
    static readonly Dictionary<(string, int), (BitmapImage Image, long Size, LinkedListNode<(string, int)> Node)> cache = new();
    static BitmapImage? Cached((string, int) key)
    {
        lock (cache)
        {
            if (!cache.TryGetValue(key, out var entry)) return null;
            recency.Remove(entry.Node);
            recency.AddLast(entry.Node);
            return entry.Image;
        }
    }
    static BitmapImage Remember((string, int) key, BitmapImage image, int bytes)
    {
        var cost = bytes + (long)image.PixelWidth * image.PixelHeight * 4;
        if (cost > ArtBudget) return image;
        lock (cache)
        {
            if (cache.TryGetValue(key, out var existing)) return existing.Image;
            while ((cachedBytes + cost > ArtBudget || cache.Count >= 160) && recency.First is { } oldest)
            {
                cachedBytes -= cache[oldest.Value].Size;
                cache.Remove(oldest.Value);
                recency.RemoveFirst();
            }
            cache.Add(key, (image, cost, recency.AddLast(key)));
            cachedBytes += cost;
            return image;
        }
    }
    public static async Task<BitmapImage?> Art(string path, int width, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        try
        {
            if (width > 120) path = path.Replace("100x100bb", "600x600bb");
            var key = (path, width);
            if (Cached(key) is { } hit) return hit;
            var uri = new Uri(new Uri(Base), path);
            if (uri.Scheme != "https") return null;
            await Downloads.WaitAsync(ct);
            try
            {
                if (Cached(key) is { } recent) return recent;
                var bytes = await Client.GetByteArrayAsync(uri, ct).ConfigureAwait(false);
                var img = await Task.Run(() =>
                {
                    using var stream = new MemoryStream(bytes);
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.DecodePixelWidth = width;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    return bitmap;
                }, ct).ConfigureAwait(false);
                return Remember(key, img, bytes.Length);
            }
            finally { Downloads.Release(); }
        }
        catch { return null; }
    }
}
