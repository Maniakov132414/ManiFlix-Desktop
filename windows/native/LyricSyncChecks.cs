using System.IO;
using System.Text.Json;
using System.Windows;

namespace ManiFlix;

public partial class Shell
{
    // Both files contain only zero PCM samples. Test the actual VLC clocks, UI and sidecars.
    async Task CheckLyricSync(Func<string, Task> shot)
    {
        List<string> issues = [];
        void Expect(bool ok, string why) { if (!ok) issues.Add(why); }
        async Task Until(Func<bool> done, string name, int limit = 5000)
        {
            for (var wait = 0; wait < limit && !done(); wait += 25) await Task.Delay(25);
            if (!done()) throw new Exception(name + " " + string.Join(", ", issues));
        }

        var sample = new Entry("apple:1001", "Mốc giờ (feat. B)", "A");
        var hit = new { trackName = "Mốc giờ", artistName = "A", duration = 10, syncedLyrics = "[00:01]Test" };
        List<Line> Match(object h) => Catalog.MatchLrc(JsonSerializer.SerializeToElement(h), sample, 10);
        Expect(Match(hit).Count == 1, "featured title vs primary artist");
        Expect(Match(hit with { artistName = "A & B" }).Count == 1, "featured artist in byline");
        Expect(Match(hit with { artistName = "A & C" }).Count == 0 && Match(hit with { artistName = "C" }).Count == 0, "wrong artist");
        Expect(Match(hit with { trackName = "Mốc giờ (Live)" }).Count == 0 &&
               Match(hit with { trackName = "Mốc giờ (feat. C)" }).Count == 0 &&
               Match(hit with { duration = 15 }).Count == 0, "other version");
        Expect(Match(hit with { artistName = "A feat. B" }).Count == 1, "featured credit in artist field");
        var duo = sample with { Name = "Mốc giờ", Artist = "A & B" };
        var split = hit with { trackName = sample.Name };
        Expect(Catalog.MatchLrc(JsonSerializer.SerializeToElement(split), duo, 10).Count == 1, "guest moved into title");
        Expect(Catalog.MatchLrc(JsonSerializer.SerializeToElement(split), duo with { Artist = "A & C" }, 10).Count == 0, "other guest in title");
        var repeated = Catalog.ParseLrc("[offset:+100]\n[00:01][00:06]Một <00:02>hai<00:03>", 10);
        Expect(repeated.Count == 2 && repeated[1].Text == "Một hai" &&
               repeated[1].Parts is [ { Start: 5.9 }, { Start: 6.9, End: 7.9 } ], "repeated LRC with untimed prefix");
        var simulated = new PresentationClock();
        simulated.Read(2000, 100, true, 1);
        simulated.Seek(2220, 120);
        Expect(simulated.Read(2000, 140, false, 1) == 2220, "short paused seek rewound to stale sample");
        Expect(simulated.Read(2220, 180, false, 1) == 2220, "seek settled");
        var dir = Directory.CreateTempSubdirectory("mf-sync-");
        try
        {
            Entry Silence(string id, string title, string lines)
            {
                var path = Path.Combine(dir.FullName, id + ".wav");
                using var writer = new BinaryWriter(File.Create(path));
                writer.Write("RIFF"u8); writer.Write(960036); writer.Write("WAVEfmt "u8);
                writer.Write(16); writer.Write((short)1); writer.Write((short)1);
                writer.Write(48000); writer.Write(96000); writer.Write((short)2); writer.Write((short)16);
                writer.Write("data"u8); writer.Write(960000); writer.Write(new byte[960000]);
                File.WriteAllText(Path.ChangeExtension(path, ".lrc"), lines);
                var uri = new Uri(path).AbsoluteUri;
                return new(uri, title, "ManiFlix · Bản thử im lặng", Source: uri);
            }
            var a = Silence("A", "Đoạn thử A", "[00:00]A · Bắt đầu\n[00:02]A · Giây thứ hai\n[00:04]A · Giây thứ tư\n[00:06]A · Giây thứ sáu");
            var b = Silence("B", "Đoạn thử B", "[00:00]<00:00>B · <00:00.5>Đoạn <00:01.0>thử <00:01.5>thứ <00:02.0>hai<00:02.5>\n[00:03]B · Giây thứ ba\n[00:05]B · Giây thứ năm\n[00:08]B · Giây thứ tám");
            prefs.AutoMix = true; prefs.Shuffle = prefs.Repeat = false;
            string Visible() => activeLine >= 0 && activeLine < verses.Count ? verses[activeLine].Line.Text : "(empty)";
            SelectSong([a, b], 0);
            showLyrics = true; coverOnly = false; Navigate(Tab.Playing);
            await Until(() => player is { IsPlaying:true, Time:>0 } && Visible().StartsWith("A"), "Load A");
            Jump(4200);
            await Until(() => Visible() == "A · Giây thứ tư", "A after seek");
            if (App.Args.Contains("--visual")) await shot("A");
            for (int attempt = 0; attempt < 2; attempt++)
            {
                Jump(6500);
                await Until(() => previewNext || current == b, "AutoMix midpoint");
                Expect(previewNext && current == a && stageTitle?.Text == b.Name, "title at midpoint");
                await Task.Delay(100);
                Expect(Visible().StartsWith("B") && activeLine == 0, "B title but wrong cue " + Visible());
                Expect(mixHint?.Text == "Hòa âm" && Artist.Text.StartsWith("Hòa âm  ·"), "compact Vietnamese mix label");
                Expect(Seek.Fraction is > 0 and < .4 && !Elapsed.Text.StartsWith("0:09"), "timeline still on A");
                if (attempt == 0)
                {
                    if (App.Args.Contains("--visual"))
                    {
                        await shot("mix");
                        Navigate(Tab.Settings);
                        await shot("compact");
                        Navigate(Tab.Playing);
                    }
                    ChangeAutoMix();
                    Expect(current == a && verses.Any(v => v.Line.Text.StartsWith("A")), "disable restores A before seek");
                    Jump(2500);
                    ChangeAutoMix();
                    await Until(() => Visible() == "A · Giây thứ hai", "cancel restores A");
                    Expect(stageTitle?.Text == a.Name && incoming == null, "cancel title");
                    if (App.Args.Contains("--visual")) await shot("cancel");
                }
            }
            await Until(() => current == b && player!.Time >= 3100, "handoff");
            await Until(() => Visible() == "B · Giây thứ ba", "B clock continues", 700);
            if (App.Args.Contains("--visual")) await shot("B");
        }
        finally
        {
            Stop(); await Task.WhenAll(retiring);
            foreach (var f in dir.GetFiles()) f.Delete();
            dir.Delete();
        }
        if (issues.Count > 0) throw new Exception(string.Join(", ", issues));
        EndTest("LYRIC_SYNC_OK", 0);
    }
}
