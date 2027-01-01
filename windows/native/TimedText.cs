using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
namespace ManiFlix;

static partial class Catalog
{
    static double? CueTime(string? stamp)
    {
        if (string.IsNullOrWhiteSpace(stamp)) return null;
        var raw = stamp.Trim();
        double scale = 1;
        if (raw.EndsWith("ms")) { scale = .001; raw = raw[..^2]; }
        else if (raw.EndsWith('s')) raw = raw[..^1];
        var fields = raw.Split(':');
        if (fields.Length > 3) return null;
        double result = 0;
        foreach (var field in fields)
        {
            if (!double.TryParse(field, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value)) return null;
            result = result * 60 + value;
        }
        return result * scale < 86400 ? result * scale : null;
    }
    internal static List<Line> ParseTtml(string raw, double duration)
    {
        if (raw.Length > 512000) return [];
        using var xml = XmlReader.Create(new StringReader(raw), new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = 512000
        });
        var root = XDocument.Load(xml, LoadOptions.PreserveWhitespace);
        static string? Attr(XElement e, string key) => e.Attributes().FirstOrDefault(a => a.Name.LocalName == key)?.Value;
        static bool Backing(XElement e) => Attr(e, "role") == "x-bg";
        var lines = new List<Line>();
        string? lead = null;
        foreach (var p in root.Descendants().Where(e => e.Name.LocalName == "p").Take(1500))
        {
            var start = CueTime(Attr(p, "begin")) ?? CueTime(p.Descendants().FirstOrDefault(e => e.Attribute("begin") != null)?.Attribute("begin")?.Value);
            if (start == null || duration > 0 && start >= duration) continue;
            var end = CueTime(Attr(p, "end"));
            var who = Attr(p, "agent");
            lead ??= who;
            var cues = new List<Cue>();
            foreach (var text in p.DescendantNodes().OfType<XText>())
            {
                if (text.Ancestors().TakeWhile(a => a != p).Any(Backing)) continue;
                string value = Regex.Replace(text.Value.Normalize(), @"\s+", " ");
                if (cues.Count == 0) value = value.TrimStart();
                if (value.Length == 0) continue;
                var time = text.Ancestors().FirstOrDefault(a => a.Attribute("begin") != null) ?? p;
                if (string.IsNullOrWhiteSpace(value) && cues.Count > 0)
                {
                    cues[^1] = cues[^1] with { Value = cues[^1].Value + " " };
                    continue;
                }
                var from = CueTime(Attr(time, "begin")) ?? start.Value;
                var to = CueTime(Attr(time, "end"));
                cues.Add(new(from, to > from ? to : null, value));
                if (cues.Count >= 256) break;
            }
            if (cues.Count == 0) continue;
            cues[^1] = cues[^1] with { Value = cues[^1].Value.TrimEnd(), End = cues[^1].End ?? end };
            var voices = p.Descendants().Where(Backing).Take(6).Select(v => new Harmony(
                CueTime(Attr(v, "begin")) ?? start.Value, CueTime(Attr(v, "end")) ?? end, v.Value.Trim())).ToList();
            lines.Add(new(start.Value, string.Concat(cues.Select(c => c.Value)), cues, who != null && who != lead, voices));
        }
        return lines.OrderBy(l => l.Start).ToList();
    }
    internal static async Task<List<Line>> ReadLyrics(string file, double duration, CancellationToken ct)
    {
        if (!File.Exists(file) || new FileInfo(file).Length > 512000) return [];
        var raw = await File.ReadAllTextAsync(file, ct);
        return Path.GetExtension(file).Equals(".ttml", StringComparison.OrdinalIgnoreCase) ? ParseTtml(raw, duration) : ParseLrc(raw, duration);
    }
    static List<Cue>? Enhanced(string label, int offset, double firstStamp, double lineStamp)
    {
        var stamps = Regex.Matches(label, @"<(\d{1,3}:[0-5]\d(?:\.\d{1,3})?)>");
        if (stamps.Count is 0 or > 256) return null;
        // An enhanced LRC can start with untimed text and repeat a line at multiple timestamps.
        double At(int i) => Math.Max(0, Math.Round((CueTime(stamps[i].Groups[1].Value) ?? 0)
            - offset / 1000d + (lineStamp - firstStamp), 3));
        List<Cue> parts = [];
        if (stamps[0].Index > 0) parts.Add(new(Math.Max(0, lineStamp), At(0), label[..stamps[0].Index]));
        for (int i = 0; i < stamps.Count; i++)
        {
            var stamp = stamps[i];
            string value = label[(stamp.Index + stamp.Length)..(i + 1 < stamps.Count ? stamps[i+1].Index : label.Length)];
            if (value.Length > 0) parts.Add(new(At(i), i + 1 < stamps.Count ? At(i + 1) : null, value));
        }
        return parts;
    }
}
