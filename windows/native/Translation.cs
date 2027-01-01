using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace ManiFlix;

public partial class Shell
{
    static readonly HttpClient translator = new(new HttpClientHandler { UseCookies = false })
        { Timeout = TimeSpan.FromSeconds(6), MaxResponseContentBufferSize = 384000 };
    const string Scripts = @"[\u3040-\u30ff\u3400-\u9fff々ー]+|[\uac00-\ud7af]+|[\u0400-\u04ff]+|[\u0e00-\u0e7f]+|[\u0600-\u06ff]+";
    static string Script(string part, bool kana) => part[0] switch
    {
        >= '\uac00' and <= '\ud7af' => "ko",
        >= '\u0400' and <= '\u04ff' => "ru",
        >= '\u0e00' and <= '\u0e7f' => "th",
        >= '\u0600' and <= '\u06ff' => "ar",
        _ => kana ? "ja" : "zh-CN"
    };
    static bool Kana(string[] lines, int i) =>
        Enumerable.Range(Math.Max(i - 1, 0), Math.Min(i + 2, lines.Length) - Math.Max(i - 1, 0))
            .Any(j => Regex.IsMatch(lines[j], @"[\u3040-\u30ff]"));
    static IEnumerable<(int Index, string Language, string Input)> ReadingParts(string[] lines)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            bool kana = Kana(lines, i);
            foreach (Match m in Regex.Matches(lines[i], Scripts)) yield return (i, Script(m.Value, kana), m.Value);
        }
    }
    static string DetectLanguage(string[] lines, int index)
    {
        string text = lines[index];
        var part = Regex.Match(text, Scripts);
        bool vi = Regex.IsMatch(text, @"[ăâđêôơưạ-ỹ]", RegexOptions.IgnoreCase);
        if (!part.Success) return vi ? "vi" : "auto";
        if (vi || Regex.Matches(text, Scripts).Select(m => Script(m.Value, Kana(lines,index))).Distinct().Skip(1).Any()) return "auto";
        return Script(part.Value, Kana(lines, index));
    }

    // Never index a shortened result by the original line numbers.
    static string[] DecodeTranslation(JsonElement response, bool reading, int count)
    {
        if (response.ValueKind != JsonValueKind.Array || response.GetArrayLength() == 0 || response[0].ValueKind != JsonValueKind.Array) return [];
        var chunks = new List<string>();
        foreach (var segment in response[0].EnumerateArray())
        {
            if (segment.ValueKind != JsonValueKind.Array) continue;
            foreach (int index in reading ? new[] { 3, 2 } : new[] { 0 })
            {
                if (segment.GetArrayLength() <= index || segment[index].ValueKind != JsonValueKind.String) continue;
                chunks.Add(segment[index].GetString()!); break;
            }
        }
        string text = string.Join(reading ? " " : "", chunks).Trim();
        if (count == 1) return [Regex.Replace(text, @"\s+", " ")];
        return Regex.Split(text, reading ? @"\s*\|\s*\|\s*\|\s*" : @"\r?\n").Select(x => x.Trim()).ToArray();
    }

    enum TranslationFailure { None, Limited, Denied, Timeout, Unmatched, Network }
    static DateTime retryTranslation;
    static async Task<TranslationFailure> FetchTranslations(
        IEnumerable<(int Index, string Language, string Input)> parts, string lang,
        Dictionary<(string Source, string Input), string> results, HttpClient client, CancellationToken ct)
    {
        bool reading = lang == "rm";
        var failure = TranslationFailure.None;
        int budget = 36, retries = 2;
        bool blocked = false;
        async Task Batch(string source, string[] words)
        {
            if (blocked || words.Length == 0 || ct.IsCancellationRequested) return;
            if (DateTime.UtcNow < retryTranslation) { failure = TranslationFailure.Limited; blocked = true; return; }
            if (--budget < 0) { failure = TranslationFailure.Unmatched; blocked = true; return; }
            var url = "https://translate.googleapis.com/translate_a/single?client=gtx&sl=" + source +
                "&tl=" + (reading ? "en" : lang) + "&dt=" + (reading ? "rm" : "t") + "&q=" +
                Uri.EscapeDataString(string.Join(reading ? " ||| " : "\n", words));
            try
            {
                using var response = await client.GetAsync(url, ct);
                if (response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.Forbidden)
                {
                    blocked = true;
                    failure = response.StatusCode == HttpStatusCode.Forbidden ? TranslationFailure.Denied : TranslationFailure.Limited;
                    if (failure == TranslationFailure.Limited)
                        retryTranslation = DateTime.UtcNow.AddSeconds(Math.Max(15, response.Headers.RetryAfter?.Delta?.TotalSeconds ?? 60));
                    return;
                }
                if ((int)response.StatusCode is not (413 or 414))
                {
                    response.EnsureSuccessStatusCode();
                    var rows = DecodeTranslation(await response.Content.ReadFromJsonAsync<JsonElement>(ct), reading, words.Length);
                    if (rows.Length == words.Length && rows.All(x => x.Length > 0 && (!reading || Regex.IsMatch(x, @"[a-zA-Z]") && !x.Contains('|'))))
                    {
                        for (int j = 0; j < rows.Length; j++) results[(source, words[j])] = rows[j];
                        return;
                    }
                }
            }
            catch (JsonException) { /* Retry with fewer lines. */ }
            catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
            {
                if (ct.IsCancellationRequested) return;
                failure = ex is OperationCanceledException ? TranslationFailure.Timeout : TranslationFailure.Network;
                if (retries-- > 0)
                {
                    await Task.Delay(300, ct);
                    await Batch(source, words);
                }
                else blocked = true;
                return;
            }
            if (words.Length < 2) { failure = TranslationFailure.Unmatched; return; }
            int mid = (words.Length + 1) / 2;
            await Batch(source, words[..mid]); await Batch(source, words[mid..]);
        }

        foreach (var group in parts.GroupBy(t => t.Language))
        {
            if (!reading && group.Key == lang)
            {
                foreach (var row in group) results[(group.Key, row.Input)] = row.Input;
                continue;
            }
            List<string> batch = []; int length = 0;
            foreach (var input in group.Select(t => t.Input).Distinct())
            {
                if (results.ContainsKey((group.Key, input))) continue;
                if (input.Length > 1200) { failure = TranslationFailure.Unmatched; continue; }
                int size = Uri.EscapeDataString(input).Length + (reading ? 15 : 3);
                if (batch.Count == 16 || batch.Count > 0 && size + length > 1750)
                {
                    await Batch(group.Key, batch.ToArray()); batch.Clear(); length = 0;
                }
                batch.Add(input); length += size;
            }
            await Batch(group.Key, batch.ToArray());
        }
        return ct.IsCancellationRequested ? TranslationFailure.Timeout : failure;
    }

    readonly Dictionary<string, Dictionary<(string, string), string>> translatedText = [];
    CancellationTokenSource? translationRequest, readingRequest;
    string translatedLanguage = "";
    bool pronunciation;
    void CancelTranslations()
    {
        translationRequest?.Cancel(); readingRequest?.Cancel();
        translationRequest = readingRequest = null;
        pronunciation = false; translatedLanguage = ""; translatedText.Clear();
    }
    void TranslationOptions()
    {
        var body = Sheet(T("Dịch và phiên âm", "Translation and pronunciation"));
        string reading = T("Phiên âm", "Pronunciation");
        Setting(body, reading, Switch(reading, pronunciation, () => { DismissOverlay(); _ = Translate("rm"); }));
        foreach (var (id, name) in new[] { ("", T("Tắt bản dịch", "Translation off")), ("vi", "Tiếng Việt"), ("en", "English"), ("ja", "日本語"), ("ko", "한국어"), ("zh-CN", "中文"), ("fr", "Français"), ("es", "Español") })
        {
            var button = ActionButton(name, () => { DismissOverlay(); _ = Translate(id); }, id == translatedLanguage ? Active : ClearBg);
            button.HorizontalContentAlignment = HorizontalAlignment.Left; body.Children.Add(button);
        }
    }
    async Task Translate(string lang, HttpClient? client = null)
    {
        bool reading = lang == "rm";
        if (reading) { readingRequest?.Cancel(); readingRequest = null; }
        else { translationRequest?.Cancel(); translationRequest = null; }
        var list = verses.ToArray();
        if (lang == "" || reading && pronunciation)
        {
            foreach (var row in list) (reading ? row.Reading : row.Translation).Visibility = Visibility.Collapsed;
            if (reading) pronunciation = false; else translatedLanguage = "";
            WakePresentation();
            return;
        }
        if (list.Length == 0 || App.Test && client == null) return;
        using var job = CancellationTokenSource.CreateLinkedTokenSource(navigation.Token);
        job.CancelAfter(22000);
        if (reading) readingRequest = job; else translationRequest = job;
        bool Stale() => job != (reading ? readingRequest : translationRequest);
        try
        {
            var lines = list.Select(v => Regex.Replace(v.Line.Text.Trim(), @"\s+", " ")).ToArray();
            var parts = reading ? ReadingParts(lines).ToArray() : lines.Select((t, i) => (Index: i, Language: DetectLanguage(lines, i), Input: t)).Where(a => a.Input != "").ToArray();
            if (parts.Length == 0) { Notify(T("Không có dòng cần phiên âm.", "No lines need romanization.")); return; }
            if (!translatedText.TryGetValue(lang, out var results)) translatedText[lang] = results = [];
            var failure = await FetchTranslations(parts, lang, results, client ?? translator, job.Token);
            if (Stale()) return;
            bool missing = parts.Any(t => !results.ContainsKey((t.Language, t.Input)));
            if (missing && results.Count == 0)
            {
                Notify(failure switch
                {
                    TranslationFailure.Limited => T("Dịch vụ đang giới hạn lượt dịch. Thử lại sau.", "Translation rate limit reached. Try again later."),
                    TranslationFailure.Denied => T("Dịch vụ đã từ chối yêu cầu dịch.", "The translation service declined the request."),
                    TranslationFailure.Timeout => T("Dịch lời quá thời gian chờ.", "Translation timed out."),
                    TranslationFailure.Unmatched => T("Chưa ghép được bản dịch với từng dòng.", "Could not align the translated lines."),
                    _ => T("Không kết nối được dịch vụ dịch.", "Translation service unavailable.")
                });
                return;
            }
            foreach (var row in list) (reading ? row.Reading : row.Translation).Visibility = Visibility.Collapsed;
            foreach (var row in parts.GroupBy(r => r.Index))
            {
                var block = reading ? list[row.Key].Reading : list[row.Key].Translation;
                block.Text = string.Join(" ", row.Select(r => results.GetValueOrDefault((r.Language, r.Input))).Where(x => !string.IsNullOrWhiteSpace(x)));
                if (block.Text.Length != 0 && block.Text != lines[row.Key]) block.Visibility = Visibility.Visible;
            }
            if (reading) pronunciation = true; else translatedLanguage = lang;
            if (missing) Notify(T("Một số dòng còn thiếu. Chọn lại để thử tiếp.", "Select again to retry missing lines."));
            else if (!reading && list.All(row => row.Translation.Visibility == Visibility.Collapsed))
                Notify(T("Lời đã ở ngôn ngữ bạn chọn.", "Lyrics are already in the selected language."));
            WakePresentation();
        }
        catch (Exception ex)
        {
            if (!Stale()) Notify(ex is OperationCanceledException ? T("Dịch lời quá thời gian chờ.", "Translation timed out.") : T("Không xử lý được bản dịch.", "Could not process translation."));
        }
        finally
        {
            if (!Stale()) { if (reading) readingRequest = null; else translationRequest = null; }
        }
    }
}
