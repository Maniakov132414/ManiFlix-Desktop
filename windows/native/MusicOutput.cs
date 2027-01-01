using System.Runtime.InteropServices;
using System.Diagnostics;
using LibVLCSharp.Shared;
using NAudio.Wave;
using Player = LibVLCSharp.Shared.MediaPlayer;

namespace ManiFlix;

// Only music uses the PCM path. Movie decoding and AV sync stay with VLC.
sealed class MusicOutput : ISampleProvider, IDisposable
{
    readonly BufferedWaveProvider buffer = new(new WaveFormat(48000, 16, 2))
    { BufferDuration = TimeSpan.FromSeconds(1), DiscardOnBufferOverflow = true, ReadFully = false };
    readonly WaveOutEvent device = new() { DesiredLatency = 70, NumberOfBuffers = 3 };
    readonly BeatGrid grid = new();
    readonly VocalMask mask = new();
    volatile bool stopped, paused;
    long lastSamples;
    public bool Ready { get { var time = Interlocked.Read(ref lastSamples); return time > 0 && Environment.TickCount64 - time < 230; } }
    public volatile int Level;
    public volatile bool Silent;
    public volatile float Duck;
    float gain;
    byte[] read = [], write = [];
    public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);
    public Pulse? Pulse { get { lock (grid) return grid.Estimate(); } }
    public MusicOutput(Player p)
    {
        try
        {
            device.Init(this.ToWaveProvider16());
            device.Play();
            p.SetAudioFormat("S16N", 48000, 2);
            p.SetAudioCallbacks(Receive, (_, _) => paused = true, (_, _) => paused = false, (_, _) => Flush(), _ => Drain());
        }
        catch { device.Dispose(); throw; }
    }
    void Flush()
    {
        lock (grid) { buffer.ClearBuffer(); grid.Clear(); mask.Clear(); }
    }
    void Drain()
    {
        var start = Environment.TickCount64;
        while (!stopped && !paused && buffer.BufferedBytes > 0 && Environment.TickCount64 - start < 500) Thread.Sleep(4);
    }
    void Receive(IntPtr _, IntPtr samples, uint frames, long pts)
    {
        if (stopped || frames > 48000) return;
        // Bound lookahead without calling into libvlc from its decoding thread.
        var start = Environment.TickCount64;
        while (!stopped && !paused && buffer.BufferedBytes > 48000 * 4 * .09 && Environment.TickCount64 - start < 400) Thread.Sleep(3);
        if (stopped) return;
        int bytes = (int)frames * 4;
        if (write.Length < bytes) write = new byte[bytes];
        Marshal.Copy(samples, write, 0, bytes);
        buffer.AddSamples(write, 0, bytes);
    }
    public int Read(float[] samples, int offset, int count)
    {
        Array.Clear(samples, offset, count);
        if (stopped || paused) return count;
        if (read.Length < count * 2) read = new byte[count * 2];
        lock (grid)
        {
            int size = buffer.Read(read, 0, count * 2);
            if (size == 0) return count; Interlocked.Exchange(ref lastSamples, Environment.TickCount64);
            var pcm = MemoryMarshal.Cast<byte, short>(read.AsSpan(0, size));
            double now = (double)Stopwatch.GetTimestamp() / Stopwatch.Frequency;
            float target = Silent || App.Test ? 0 : Level * .01f;
            for (int i = 0; i < size / 2; i += 2)
            {
                int j = offset + i;
                float a = pcm[i] / 32768f, b = pcm[i + 1] / 32768f;
                grid.Push(a, b, now + i / 96000d);
                mask.Process(ref a, ref b, Duck);
                gain += (target - gain) * .005f;
                samples[j] = Math.Clamp(a * gain, -1f, 1f);
                samples[j + 1] = Math.Clamp(b * gain, -1f, 1f);
            }
        }
        return count;
    }
    public void Retire() { stopped = true; }
    public void Dispose() { stopped = true; device.Dispose(); }
}

public partial class Shell
{
    bool testProcessed;
    readonly Dictionary<Player, MusicOutput> outputs = [];
    Player NewMusic(Entry entry)
    {
        var p = new Player(engine);
        // WASAPI volume/mute can be shared across this process. A DirectSound
        // buffer has its own gain, so starting/retiring the next deck cannot mute the first.
        p.SetAudioOutput("directsound");
        if (!prefs.AutoMix || !entry.Id.StartsWith("file:") || queue.Count < 2 || (App.Test && !testProcessed)) return p;
        try { outputs[p] = new MusicOutput(p); }
        catch (Exception e) { Trace.WriteLine(e.Message); }
        return p;
    }
    void Retire(Player p)
    {
        Silence(p, true);
        outputs.Remove(p, out var output);
        output?.Retire();
        movieEngines.Remove(p, out var dedicated);
        mediaInputs.Remove(p, out var input);
        retiring.Add(Task.Run(() => { try { p.Stop(); p.Dispose(); } finally { input?.Dispose(); output?.Dispose(); dedicated?.Dispose(); } }));
    }
    void Level(Player p, int level, float duck = 0)
    {
        if (outputs.TryGetValue(p, out var o)) { o.Level = level; o.Duck = duck; }
        else p.Volume = level;
    }
    int LevelOf(Player p) => outputs.TryGetValue(p, out var o) ? o.Level : p.Volume;
    void Silence(Player p, bool value)
    {
        if (outputs.TryGetValue(p, out var o)) o.Silent = value;
        else p.Mute = value || App.Test;
    }
}
