using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ManiFlix;

record Harmony(double Start, double? End, string Text, List<Cue>? Parts = null);
record Letter(int Index, int Length, double Start, double End, bool Held, double Height);
static class LyricScore
{
    static bool Marker(Line line) => line.Instrumental || Regex.IsMatch(line.Text.Trim(), @"^[-–—…♪♫・]{2,}$");
    static string Key(Line line) => Regex.Replace(line.Text.ToLowerInvariant(), @"[^\p{L}\p{M}\p{N}]+", " ").Trim();
    // Match trimLineGaps / withBreaths. Line timestamps alone do not imply silence.
    internal static List<Line> Arrange(List<Line> rows)
    {
        rows = rows.Select((row, i) => Backing.Separate(row, i + 1 < rows.Count ? rows[i+1].Start : null)).ToList();
        var limits = rows.Where(l => !Marker(l) && l.Parts is { Count: 1 } && l.Parts[0].End - l.Start >= .5)
            .GroupBy(Key).Where(g => g.Count() > 1).ToDictionary(g => g.Key, g => g.Select(l => l.Parts![0].End!.Value - l.Start).Order().ElementAt((g.Count() - 1) / 2));
        List<Line> result = [];
        double? previous = 0, marker = null;
        for (int i = 0; i < rows.Count; i++)
        {
            var line = rows[i];
            if (Marker(line)) { marker ??= line.Start; continue; }
            var boundary = i + 1 < rows.Count ? rows[i + 1].Start : (double?)null;
            var end = line.Parts?.LastOrDefault()?.End;
            if (line.Parts is null or { Count: 1 })
            {
                var key = Key(line);
                int units = Regex.Matches(Regex.Replace(key, @"[\u3040-\u30ff\u3400-\u9fff]", " $& "), @"\S+").Count;
                var repeat = limits.TryGetValue(key, out double limit);
                if (!repeat) limit = Math.Max(3.5, units * .65 + 1.5);
                var span = (end ?? boundary) - line.Start;
                if (units > 0 && (repeat || !end.HasValue || (boundary.HasValue && Math.Abs(end.Value - boundary.Value) < .08)) &&
                   span > Math.Max(limit * 1.5, limit + 1.5))
                {
                    end = line.Start + limit;
                    line = line with { Parts = [new(line.Start, end, line.Text)] };
                }
            }
            double? gap = previous ?? marker;
            if (gap is double start && line.Start > start && (marker.HasValue || line.Start - start >= 3.8))
                result.Add(new(start, "", BreakUntil: line.Start));
            result.Add(line);
            previous = end;
            if (previous.HasValue && line.Voices != null) foreach (var v in line.Voices) previous = Math.Max(previous.Value, v.End ?? v.Start);
            marker = null;
        }
        return result;
    }

    static bool Vowel(string g) => "aeiouyAEIOUY".Contains(g.Normalize(NormalizationForm.FormD)[0]);
    static double Weight(string g) => string.IsNullOrWhiteSpace(g) ? 0 : char.IsPunctuation(g, 0) || char.IsSymbol(g, 0) ? .16 : 1;
    internal static List<Letter> Letters(Line line, double next)
    {
        List<Letter> letters = [];
        if (line.Text.Length > 500 || line.BreakUntil.HasValue) return letters;
        var parts = line.Parts;
        var end = parts?.LastOrDefault()?.End;
        if (parts == null || parts.Count == 0 || (parts.Count > 1 && parts[^1].Start <= parts[0].Start) ||
           string.Concat(parts.Select(p => p.Value)) != line.Text ||
           parts.Where((x, i) => x.Start < line.Start || i > 0 && x.Start < parts[i - 1].Start).Any())
        {
            parts = [new(line.Start, end, line.Text)];
        }
        if (parts.Count == 1 && parts[0].Start == line.Start)
        {
            var m = Regex.Match(line.Text, @"^(.*\s)(\S+)\s*$");
            if (m.Success && end - line.Start > 1.5)
            {
                int count = Regex.Matches(m.Groups[1].Value, @"\S+").Count;
                double stop = line.Start + Math.Min((end!.Value - line.Start) * count / (count + 1), count * .59);
                parts = [new(line.Start, stop, m.Groups[1].Value), new(stop, end, line.Text[m.Groups[1].Length..])];
            }
        }
        int index = 0;
        for (int i = 0; i < parts.Count; i++)
        {
            var p = parts[i];
            var glyphs = new List<string>();
            var segments = StringInfo.GetTextElementEnumerator(p.Value);
            while (segments.MoveNext()) glyphs.Add(segments.GetTextElement());
            var count = glyphs.Sum(Weight); if (count == 0) { index += p.Value.Length; continue; }
            double stop = i + 1 < parts.Count ? parts[i + 1].Start : next;
            bool timed = p.End > p.Start;
            var cap = parts.Count == 1 ? Math.Max(1.2, count * .23) : Math.Max(.65, count * .32);
            double span = (timed ? p.End!.Value : Math.Min(stop > p.Start ? stop : double.PositiveInfinity, p.Start + cap)) - p.Start;
            int vowel = timed && span > .85 && span > count * .23 && !p.Value.Trim().Any(char.IsWhiteSpace) ? glyphs.FindLastIndex(Vowel) : -1;
            double unit = vowel < 0 ? span / count : .14, at = p.Start;
            for (int j = 0; j < glyphs.Count; j++)
            {
                var g = glyphs[j]; var w = Weight(g);
                if (w > 0)
                {
                    var length = w * unit + (j == vowel ? span - count * unit : 0);
                    double wing = Math.Max(.045, (.32 - length) * .5);
                    bool held = timed && length >= .55 && j == vowel;
                    double height = held ? .19 + .10 * Math.Min(1, length / 1.15) : (.077 + .062 * Math.Min(1, length / .19)) * (Vowel(g) ? 1.15 : .79) * w;
                    letters.Add(new(index, g.Length, Math.Max(p.Start, at - wing * .8), Math.Min(timed ? p.End!.Value : double.PositiveInfinity, at + length + wing * 1.2), held, height));
                    at += length;
                }
                index += g.Length;
            }
        }
        return letters;
    }
}
