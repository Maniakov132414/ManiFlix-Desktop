using NAudio.Dsp;
namespace ManiFlix;

readonly record struct Pulse(double Period, double Last)
{
    public double Bpm => 60 / Period;
    public static (double Tempo, double Phase)? Match(Pulse a, Pulse b)
    {
        var tempo = b.Period / a.Period;
        if (Math.Abs(tempo - 1) > .055) return null;
        // Phase error in seconds. A late incoming kick needs a positive rate correction.
        var phase = Math.IEEERemainder((b.Last - a.Last) / a.Period, 1) * a.Period;
        return (tempo, phase);
    }
}

// 10 ms onset envelope, up to 12 seconds per deck. Compare normalized energy
// at a candidate beat and its double to reject isolated hits and long silences.
sealed class BeatGrid
{
    readonly float[] flux = new float[1200];
    int frames, total;
    float energy, baseline, bass;
    double stamp;
    public void Clear() { frames = total = 0; energy = baseline = bass = 0; }
    public void Push(float left, float right, double seconds)
    {
        var mid = (left + right) * .5f;
        bass += .022f * (mid - bass);
        energy += mid * mid + 4 * bass * bass;
        if (++frames != 480) return;
        var level = MathF.Sqrt(energy / 480);
        flux[total++ % flux.Length] = Math.Max(0, level - baseline);
        baseline = baseline * .65f + level * .35f;
        stamp = seconds;
        frames = 0; energy = 0;
    }
    public Pulse? Estimate()
    {
        var n = Math.Min(total, flux.Length);
        if (n < 325) return null;
        var x = new double[n]; double sum = 0;
        for (int i = 0; i < n; i++) { x[i] = flux[(total - n + i) % flux.Length]; sum += x[i]; }
        if (sum / n < .00035) return null;
        for (int i = 0; i < n; i++) x[i] = Math.Max(0, Math.Min(x[i], sum / n * 14) - sum / n);
        double Corr(int k)
        {
            double dot = 0, p = 0, q = 0;
            for (int i = k; i < n; i++) { dot += x[i] * x[i - k]; p += x[i] * x[i]; q += x[i - k] * x[i - k]; }
            return dot / Math.Sqrt(p * q + 1e-14);
        }
        int lag = 0; double best = .32;
        for (int k = 34; k <= 85; k++)
        {
            var score = Corr(k) * .7 + .30 * Math.Max(Corr(2 * k), Math.Max(Corr(2 * k - 1), Corr(2 * k + 1)));
            if (score > best) { lag = k; best = score; }
        }
        if (lag == 0) return null;
        var left = Corr(lag - 1); var right = Corr(lag + 1);
        var period = lag + Math.Clamp(.5 * (right - left) / Math.Max(.001, 2 * Corr(lag) - left - right), -.5, .5);
        int offset = 0; double max = 0;
        for (int start = 0; start < lag; start++)
        {
            double value = 0;
            for (double j = start; j < n - 1; j += period) value += x[n - 1 - (int)Math.Round(j)];
            if (value > max) { max = value; offset = start; }
        }
        if (max < sum * .09 || x.TakeLast(lag * 2).Max() < sum / n) return null;
        return new Pulse(period * .01, stamp - offset * .01);
    }
}

// A soft stereo mask estimates a center vocal stem in the speech band.
// Overlap-add the stem only. The untouched L/R path retains the original
// phase and stereo width even when the mask is zero or the input is mono.
sealed class VocalMask
{
    const int N = 1024, Hop = N / 2;
    readonly Complex[] mid = new Complex[N], side = new Complex[N];
    readonly float[] l = new float[N], r = new float[N], voice = new float[N], window = new float[N];
    int at;
    float wet;
    public VocalMask() { for (int i = 0; i < N; i++) window[i] = MathF.Sin(MathF.PI * i / N); }
    public void Clear() { Array.Clear(l); Array.Clear(r); Array.Clear(voice); at = 0; wet = 0; }
    public void Process(ref float left, ref float right, float amount)
    {
        wet += (amount - wet) * .003f;
        var v = voice[at] * wet;
        var a = l[at] - v; var b = r[at] - v;
        l[at] = left; r[at] = right; voice[at] = 0;
        left = a; right = b;
        at = (at + 1) % N;
        if (at % Hop != 0 || wet < .0001f) return;
        double center = 0, width = 0;
        for (int i = 0; i < N; i++)
        {
            var j = (at + i) % N;
            var m = (l[j] + r[j]) * .5f * window[i]; var s = (l[j] - r[j]) * .5f * window[i];
            center += m * m; width += s * s;
            mid[i] = new Complex { X = m }; side[i] = new Complex { X = s };
        }
        if (width < center * .0001 || center < 1e-8) return;
        FastFourierTransform.FFT(true, 10, mid);
        FastFourierTransform.FFT(true, 10, side);
        static float Power(Complex c) => c.X * c.X + c.Y * c.Y;
        for (int i = 0; i < N; i++)
        {
            var hz = Math.Min(i, N - i) * 48000f / N;
            var band = Math.Clamp((hz - 140) / 140, 0, 1) * Math.Clamp((6800 - hz) / 2300, 0, 1);
            var m = Power(mid[i]); var s = Power(side[i]);
            var mask = band * Math.Clamp((m - 2 * s) / (m + 3 * s + 1e-12f), 0, 1);
            mid[i].X *= mask; mid[i].Y *= mask;
        }
        FastFourierTransform.FFT(false, 10, mid);
        for (int i = 0; i < N; i++) voice[(at + i) % N] += window[i] * mid[i].X;
    }
}
