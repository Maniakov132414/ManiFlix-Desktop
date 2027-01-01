namespace ManiFlix;

public partial class Shell
{
    static void SignalChecks()
    {
        Pulse Analyze(int spacing)
        {
            var grid = new BeatGrid();
            for (int i = 0; i < 48000 * 6; i++)
            {
                int t = i % spacing; var x = t < 1800 ? .08f * MathF.Sin(.055f * t) * MathF.Sin(MathF.PI * t / 1800) : 0;
                grid.Push(x, x, i / 48000d);
            }
            return grid.Estimate() ?? throw new Exception("Missing pulse " + spacing);
        }
        var a = Analyze(24000); var b = Analyze(23040);
        if (Math.Abs(a.Bpm - 120) > .6 || Math.Abs(b.Bpm - 125) > .6 || Pulse.Match(a, b) is not { } match || Math.Abs(match.Tempo - .96) > .005 ||
           Pulse.Match(a, Analyze(32000)) != null || new BeatGrid().Estimate() != null) throw new Exception("Pulse matching");
        var filter = new VocalMask();
        double center = 0, width = 0;
        for (int i = 0; i < 48000; i++)
        {
            float m = .3f * MathF.Sin(.123f * i), s = .1f * MathF.Sin(.38f * i), l = m + s, r = m - s;
            filter.Process(ref l, ref r, .8f);
            if (i > 4800) { center += (l + r) * (l + r); width += (l - r) * (l - r); }
        }
        if (center > 600 || Math.Abs(width - 864) > 5) throw new Exception($"Stereo mask {center}/{width}");
    }
}
