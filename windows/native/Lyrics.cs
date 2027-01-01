using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Globalization;

namespace ManiFlix;

record Cue(double Start, double? End, string Value);

static partial class Catalog
{
    internal static List<Line> ParseSheet(JsonElement sheet, double duration)
    {
        var lines = new List<Line>();
        foreach (var row in sheet.Rows("rows").Take(1500))
        {
            if (row.Field("start") is not { ValueKind: JsonValueKind.Number } at || !at.TryGetDouble(out var start)
               || !double.IsFinite(start) || start < 0 || (duration > 0 && start >= duration)) continue;
            var parts = new List<Cue>();
            foreach (var word in row.Rows("parts").Take(256))
            {
                var text = word.S("value");
                if (text == "") continue;
                text = text.Normalize();
                var t = word.Field("time");
                var end = word.Field("end");
                double time = t.ValueKind == JsonValueKind.Number ? t.GetDouble() : start;
                if (!double.IsFinite(time) || time < 0) time = start;
                parts.Add(new(time, end.ValueKind == JsonValueKind.Number && end.GetDouble() > time && double.IsFinite(end.GetDouble()) ? end.GetDouble() : null, text));
            }
            var label = parts.Count == 0 ? row.S("text") : string.Concat(parts.Select(c => c.Value));
            if (row.Field("instrumental").ValueKind == JsonValueKind.True) { lines.Add(new(start, "", Instrumental: true)); continue; }
            if (string.IsNullOrWhiteSpace(label)) continue;
            var voices = new List<Harmony>();
            foreach (var note in row.Rows("voices").Take(6))
            {
                var raw = note.S("text").Trim(); if (raw.Length == 0) continue;
                var from = note.Field("start").ValueKind == JsonValueKind.Number ? note.Field("start").GetDouble() : start;
                double? to = note.Field("end").ValueKind == JsonValueKind.Number ? note.Field("end").GetDouble() : null;
                voices.Add(new(from, to, raw));
            }
            if (parts.Count == 0 && row.Field("end").ValueKind == JsonValueKind.Number && row.Field("end").GetDouble() > start)
                parts.Add(new(start, row.Field("end").GetDouble(), label));
            lines.Add(new(start, label, parts.Count > 0 ? parts : null, row.Field("opposite").ValueKind == JsonValueKind.True, voices));
        }
        return lines.OrderBy(l => l.Start).ToList();
    }

    internal static List<Line> ParseLrc(string lrc, double duration)
    {
        if (lrc.Length > 256000) return [];
        var result = new List<Line>();
        int.TryParse(Regex.Match(lrc, @"(?i)\[offset:([+-]?\d+)\]").Groups[1].Value, out int offset);
        foreach (var line in lrc.Split('\n'))
        {
            var times = Regex.Matches(line, @"\[(\d{1,3}):([0-5]\d(?:\.\d{1,3})?)\]");
            if (times.Count == 0) continue;
            var last = times[^1];
            var label = line[(last.Index + last.Length)..].Trim();
            if (label == "") continue; label = label.Normalize();
            double Seconds(Match m) => Math.Round(int.Parse(m.Groups[1].Value) * 60 + double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) - offset / 1000d, 3);
            double firstStamp = Seconds(times[0]);
            foreach (Match m in times)
            {
                var time = Seconds(m);
                var words = Enhanced(label, offset, firstStamp, time);
                if (words?.Count == 0) continue;
                if (duration <= 0 || time < duration) result.Add(new(Math.Max(0, time), words == null ? label : string.Concat(words.Select(c => c.Value)), words));
                if (result.Count >= 1500) break;
            }
            if (result.Count >= 1500) break;
        }
        return result.OrderBy(l => l.Start).ToList();
    }

    static (string Title, string Guest) Credits(string title)
    {
        // Strip only a terminal featured credit. An edition, live performance or remix stays significant.
        var m = Regex.Match(title.Trim(), @"^(.+?)\s*[\(\[]\s*(?:feat(?:uring)?|ft)\.?\s+([^\[\]()]+)[\)\]]$", RegexOptions.IgnoreCase);
        return m.Success ? (m.Groups[1].Value.Trim(), m.Groups[2].Value.Trim()) : (title, "");
    }
    static string MainArtist(string artist) => Regex.Split(artist, @"\s+(?:&|feat\.?|ft\.?)\s+|,\s+", RegexOptions.IgnoreCase)[0];
    static bool SameRecording(Entry item, string track, string byline)
    {
        static string Key(string s) => Regex.Replace(s.Normalize().ToLowerInvariant(), @"[^\p{L}\p{M}\p{N}]+", " ").Trim();
        static string Artist(string s) => string.Join("|",
            Regex.Split(s, @"\s+(?:&|feat(?:uring)?\.?|ft\.?)\s+|,\s+", RegexOptions.IgnoreCase).Select(Key));
        var (title, guest) = Credits(item.Name);
        var (candidate, other) = Credits(track);
        if (Key(title) == "" || Key(title) != Key(candidate) || Key(item.Artist) == "" || Key(byline) == "") return false;
        var wanted = Artist(item.Artist);
        var found = Artist(byline);
        // A credit may move between the title and byline. Never drop a different guest.
        if (other.Length > 0 && guest.Length == 0) return wanted == found + "|" + Artist(other);
        if (other.Length > 0 && Artist(other) != Artist(guest)) return false;
        return wanted == found || guest.Length > 0 && wanted + "|" + Artist(guest) == found;
    }
    static DateTime retryLyrics;
    internal static List<Line> MatchLrc(JsonElement hit, Entry item, double duration)
    {
        if (hit.Field("instrumental").ValueKind == JsonValueKind.True
            || !SameRecording(item, hit.S("trackName"), hit.S("artistName"))
            || hit.Field("duration") is not { ValueKind: JsonValueKind.Number } len ||
            duration > 0 && Math.Abs(duration - len.GetDouble()) > 2) return [];
        return ParseLrc(hit.S("syncedLyrics"), duration);
    }
    public static async Task<List<Line>> Lyrics(Entry item, double duration, CancellationToken ct, string source = "auto")
    {
        if (item.Id.StartsWith("file:"))
        {
            var path = new Uri(item.Source).LocalPath;
            foreach (var ext in new[] { "ttml", "lrc" })
            {
                try
                {
                    var rows = await ReadLyrics(Path.ChangeExtension(path, ext), duration, ct);
                    if (rows.Count > 0) return rows;
                }
                catch (Exception e) when (e is System.Xml.XmlException or IOException or UnauthorizedAccessException) { }
            }
            return [];
        }
        if (!item.Id.StartsWith("apple:") || App.Test) return [];
        using var wait = CancellationTokenSource.CreateLinkedTokenSource(ct);
        wait.CancelAfter(4400);
        try
        {
            if (source != "lrc" && (Token != null || (await Request("music/providers", wait.Token)).Field("guest").ValueKind == JsonValueKind.True))
            {
                var lines = ParseSheet(await Request("music/lyrics", wait.Token, new { id = item.Id, catalog = "spicy" }), duration);
                if (lines.Count > 0) return lines;
            }
        }
        catch (Exception ex) when (!ct.IsCancellationRequested && ex is HttpRequestException or OperationCanceledException or JsonException) { }
        ct.ThrowIfCancellationRequested();
        if (source == "spicy" || DateTime.UtcNow < retryLyrics || item.Artist == "") return [];
        if (duration <= 0)
        {
            using var lookup = CancellationTokenSource.CreateLinkedTokenSource(ct);
            lookup.CancelAfter(3000);
            var id = Uri.EscapeDataString(item.Id[6..]);
            var meta = await Request($"https://itunes.apple.com/lookup?country=vn&id={id}", lookup.Token);
            var length = meta.Rows("results").FirstOrDefault(t => t.S("trackId") == id).Field("trackTimeMillis");
            if (length.ValueKind != JsonValueKind.Number || length.GetDouble() <= 0) return [];
            duration = length.GetDouble() / 1000d;
        }
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(6500);
        string title = Uri.EscapeDataString(item.Name), artist = Uri.EscapeDataString(item.Artist);
        var first = Uri.EscapeDataString(MainArtist(item.Artist));
        var baseTitle = Uri.EscapeDataString(Credits(item.Name).Title);
        foreach (var route in new[] { $"get?artist_name={artist}&track_name={title}&duration={Math.Round(duration)}", $"search?artist_name={first}&track_name={baseTitle}" })
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, "https://lrclib.net/api/" + route);
            req.Headers.Add("X-User-Agent", "ManiFlix Desktop (https://phim.maniakov.bond/)");
            using var response = await Client.SendAsync(req, timeout.Token);
            if ((int)response.StatusCode == 404) continue;
            if ((int)response.StatusCode is 429 or 503)
            {
                retryLyrics = DateTime.UtcNow + (response.Headers.RetryAfter?.Delta ?? TimeSpan.FromMinutes(1)); break;
            }
            response.EnsureSuccessStatusCode();
            var data = await response.Content.ReadFromJsonAsync<JsonElement>(timeout.Token);
            IEnumerable<JsonElement> candidates = data.ValueKind == JsonValueKind.Array ? data.EnumerateArray() : [data];
            foreach (var hit in candidates.OrderBy(t => t.Field("duration") is { ValueKind: JsonValueKind.Number } length && length.TryGetDouble(out var d) ? Math.Abs(d - duration) : double.MaxValue))
            {
                var rows = MatchLrc(hit, item, duration);
                if (rows.Count > 0) return rows;
            }
        }
        return [];
    }
}
