using System.Text.RegularExpressions;

namespace ManiFlix;

static class Backing
{
    // Don't move translations, stage directions or complete parenthesized lines.
    static readonly Regex Adlib = new(
        @"[(（]\s*(?:(?:ye+a+h*|ya+h+|oh+|ooh+|uh+|ah+|hey|woo+|woah+|la|na|ha+|mm+|hmm+)\b[\s,!.…\-]*)+[)）]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    static string Key(string value) => Regex.Replace(value.ToLowerInvariant(), @"[^\p{L}]", "");

    public static Line Separate(Line row, double? until)
    {
        var matches = Adlib.Matches(row.Text);
        if (matches.Count == 0 || !Adlib.Replace(row.Text, "").Any(char.IsLetterOrDigit)) return row;
        List<Harmony> voices = [..row.Voices ?? []];
        var parts = row.Parts is { Count: >0 } source && string.Concat(source.Select(p => p.Value)) == row.Text
            ? source : [new Cue(row.Start, until, row.Text)];
        List<Cue> lead = [];
        var spans = new List<(Cue part, int start, int end)>();
        int index = 0;
        foreach (var p in parts) { spans.Add((p,index,index+p.Value.Length)); index += p.Value.Length; }
        int cursor = 0;
        void Keep(int end)
        {
            foreach (var (p,a,b) in spans)
            {
                if (b <= cursor || a >= end) continue;
                string text = row.Text[Math.Max(a,cursor)..Math.Min(b,end)];
                if (lead.Count == 0 || char.IsWhiteSpace(lead[^1].Value[^1])) text = text.TrimStart();
                if (text.Length == 0) continue;
                if (lead.Count > 0 && lead[^1].Start == p.Start)
                    lead[^1] = lead[^1] with { Value = lead[^1].Value + text, End = p.End };
                else lead.Add(p with { Value = text });
            }
        }
        foreach (Match m in matches)
        {
            Keep(m.Index);
            cursor = m.Index + m.Length;
            var first = spans.First(s => s.end > m.Index).part;
            var last = spans.Last(s => s.start < cursor).part;
            var end = last.End ?? parts.FirstOrDefault(p => p.Start > last.Start)?.Start ?? until;
            if (!voices.Any(v => Key(v.Text) == Key(m.Value) &&
                (Math.Abs(v.Start - first.Start) < .5 || v.Start <= (end ?? first.Start) && (v.End ?? v.Start) >= first.Start)))
                voices.Add(new(first.Start, end, m.Value));
        }
        Keep(row.Text.Length);
        while (lead.Count > 0 && string.IsNullOrWhiteSpace(lead[^1].Value)) lead.RemoveAt(lead.Count-1);
        if (lead.Count == 0) return row;
        lead[^1] = lead[^1] with { Value = lead[^1].Value.TrimEnd() };
        return row with { Text = string.Concat(lead.Select(p => p.Value)), Parts = lead, Voices = voices.OrderBy(v => v.Start).ToList() };
    }
}
