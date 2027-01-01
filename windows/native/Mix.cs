using System.Diagnostics;
using System.Windows.Threading;
using LibVLCSharp.Shared;
using Player = LibVLCSharp.Shared.MediaPlayer;

namespace ManiFlix;

public partial class Shell
{
    Player? incoming;
    int pendingIndex = -1;
    readonly Stopwatch overlap = new();
    readonly DispatcherTimer fadeClock = new() { Interval = TimeSpan.FromMilliseconds(35) };
    double fadeDuration;
    long nextTime, nextAdvanced;
    bool Advancing(long ms)
    {
        if (ms <= 0) return false;
        if (ms != nextTime) { nextTime = ms; nextAdvanced = Environment.TickCount64; }
        return Environment.TickCount64 - nextAdvanced < 600;
    }
    bool mixFailed, mixPaused, previewNext;
    bool inMix => incoming != null && overlap.IsRunning;
    void CancelMix(bool restore = true)
    {
        bool revert = previewNext;
        nextSheet?.Dispose(); nextSheet = null;
        fadeClock.Stop();
        syncPlan = null; nextEstimate = 3350; overlap.Reset(); mixPaused = false; previewNext = false;
        var extra = incoming; incoming = null; pendingIndex = -1;
        if (extra == null) return;
        Retire(extra);
        if (player != null && !ended) { Level(player, prefs.Volume); Silence(player, muted); }
        if (restore && revert) ShowSheet();
        if (restore && current != null) { StageIdentity(current); TitleLine.Text = current.Name; Artist.Text = current.Artist; Art(SmallArt, current, 100); }
    }
    void ConsiderMix(long time, long length)
    {
        if (!prefs.AutoMix || prefs.Repeat || mixFailed || scrubbing || incoming != null || current?.Song != true ||
            length < 6000 || time < 1500 || queue.Count < 2 || cursor < 0) return;
        var remaining = length - time;
        if (remaining < 450 || remaining > Math.Min(10500, length * .35)) return;
        var index = cursor + 1;
        if (index >= queue.Count || queue[index].Id == current.Id) return;
        var next = queue[index];
        if (next.Stream == current.Stream || (next.Name == current.Name && next.Artist == current.Artist)) return;
        var compatible = next.Genre != "" && next.Genre == current.Genre;
        var window = compatible ? 6200 : 3800;
        if (player != null && outputs.TryGetValue(player, out var audio) && audio.Pulse != null && (compatible || next.Genre == "" || current.Genre == "")) window = 10500;
        if (lyrics.Count > 0)
        {
            var last = lyrics[^1].Start * 1000;
            if (last > length - window - 1800) window = 1600;
        }
        if (remaining > window) return;
        pendingIndex = index; nextTime = nextAdvanced = 0;
        var deck = incoming = NewMusic(next);
        Level(deck, 0); Silence(deck, true);
        void Fail() => Dispatcher.BeginInvoke(new Action(() =>
        {
            if (incoming != deck) return;
            mixFailed = true; CancelMix();
        }));
        deck.EncounteredError += (_, _) => Fail();
        deck.EndReached += (_, _) => Fail();
        deck.Playing += (_, _) => Dispatcher.BeginInvoke(new Action(() =>
        {
            if (incoming != deck) return;
            if (mixPaused) { deck.SetPause(true); return; }
            if (overlap.ElapsedMilliseconds == 0) { Level(deck, 0); Silence(deck, true); }
        }));
        using var media = new Media(engine, new Uri(next.Stream));
        media.AddOption(":no-video");
        if (!deck.Play(media)) { Fail(); return; }
        nextSheet = new();
        if (showLyrics && tab == Tab.Playing) _ = LoadSheet(nextSheet, next, deck);
        fadeClock.Start();
    }
    void Fade()
    {
        var deck = incoming;
        if (deck == null || player == null || mixPaused || ended) return;
        if (!deck.IsPlaying || !Advancing(deck.Time) || outputs.TryGetValue(deck, out var incomingAudio) && !incomingAudio.Ready)
        {
            if (overlap.IsRunning)
            {
                if (previewNext) { mixFailed = true; CancelMix(); return; }
                overlap.Reset(); syncPlan = null; Level(player, prefs.Volume); Level(deck, 0);
            }
            return;
        }
        if (!player.IsPlaying) { overlap.Stop(); return; }
        if (!overlap.IsRunning)
        {
            if (overlap.ElapsedMilliseconds == 0)
            {
                fadeDuration = Math.Max(350, player.Length - player.Time);
                Artist.Text = T("Hòa âm", "Mixing") + "  ·  " + queue[pendingIndex].Name;
                Level(deck, 0);
            }
            Silence(deck, muted);
            overlap.Start();
        }
        SyncBeats(player, deck);
        var progress = Math.Min(1, overlap.Elapsed.TotalMilliseconds / fadeDuration);
        var ratio = progress * progress * (3 - 2 * progress);
        // An equal-power fade is driven by the playback clock, independent of the active tab.
        Level(player, (int)Math.Round(prefs.Volume * Math.Cos(ratio * Math.PI / 2)), (float)(.8 * Math.Clamp(2 * ratio - .35, 0, 1)));
        Level(deck, (int)Math.Round(prefs.Volume * Math.Sin(ratio * Math.PI / 2)), (float)(.72 * Math.Clamp(1.48 - 2 * ratio, 0, 1)));
        if (!previewNext && !scrubbing && ratio >= .5)
        {
            previewNext = true;
            var next = queue[pendingIndex];
            StageIdentity(next); TitleLine.Text = next.Name;
            ShowSheet();
            Artist.Text = T("Hòa âm", "Mixing") + "  ·  " + next.Artist;
            Art(SmallArt, next, 100);
        }
        if (ratio >= 1) TakeOver();
    }
    bool TakeOver(bool seeking = false)
    {
        if (incoming == null || pendingIndex < 0 || pendingIndex >= queue.Count) return false;
        if (!(seeking && previewNext && mixPaused) &&
            (!incoming.IsPlaying || !Advancing(incoming.Time) || outputs.TryGetValue(incoming, out var pending) && !pending.Ready)) return false;
        var deck = incoming; incoming = null; cursor = pendingIndex;
        var next = queue[cursor];
        Play(next, deck);
        return true;
    }
    record MatchPlan(double Tempo, double CatchUp, double Until);
    MatchPlan? syncPlan;
    double nextEstimate = 3350;
    void SyncBeats(Player outgoing, Player deck)
    {
        var ms = overlap.Elapsed.TotalMilliseconds;
        if (syncPlan == null && ms >= nextEstimate && fadeDuration - ms > 2200)
        {
            nextEstimate = ms + 430;
            if (!outputs.TryGetValue(outgoing, out var source) || !outputs.TryGetValue(deck, out var target) ||
               source.Pulse is not Pulse a || target.Pulse is not Pulse b || Pulse.Match(a, b) is not { } match) return;
            // Aim to land on the same beat before the tail. Leave incompatible grids alone.
            var seconds = (fadeDuration - ms - 900) / 1000;
            var correction = match.Phase * match.Tempo / seconds;
            var rate = match.Tempo + correction;
            if (rate < .94 || rate > 1.06 || Math.Abs(correction) > .045) return;
            syncPlan = new(match.Tempo, rate, ms + seconds * 1000);
        }
        if (syncPlan is { } plan)
        {
            var target = ms < plan.Until ? plan.CatchUp : plan.Tempo;
            Approach(deck, (float)target, .005f);
        }
    }
    static void Approach(Player deck, float target, float step)
    {
        var old = deck.Rate;
        if (old > 0 && Math.Abs(old - target) > .0001f) deck.SetRate(old + Math.Clamp(target - old, -step, step));
    }
    void ChangeAutoMix()
    {
        prefs.AutoMix = !prefs.AutoMix;
        if (!prefs.AutoMix) CancelMix();
        prefs.Save();
        if (tab == Tab.Playing) UpdateStageButtons();
    }
}