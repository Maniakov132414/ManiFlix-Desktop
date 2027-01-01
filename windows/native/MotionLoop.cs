using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using LibVLCSharp.Shared;
using Player = LibVLCSharp.Shared.MediaPlayer;

namespace ManiFlix;

// Video-only memory surface so transport controls stay above the art.
sealed class MotionLoop
{
    static readonly int Edge = Motion.LightLoad ? 320 : 480, Pitch = Edge * 4, Bytes = Edge * Pitch;
    readonly LibVLC engine;
    readonly Player clip;
    readonly Dispatcher ui;
    readonly WriteableBitmap frame = new(Edge, Edge, 96, 96, PixelFormats.Bgr32, null);
    readonly byte[] copy = new byte[Bytes];
    readonly IntPtr storage;
    readonly TaskCompletionSource<bool> ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    readonly TaskCompletionSource<bool> finished = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public Task Finished => finished.Task;
    public double Aspect { get; private set; } = 1;
    volatile bool stopped, suspended;
    int busy, frames;
    internal int PresentedFrames => frames;

    public MotionLoop(LibVLC engine, Dispatcher dispatcher)
    {
        this.engine = engine; ui = dispatcher;
        clip = new Player(engine);
        storage = Marshal.AllocHGlobal(Bytes + 32);
        var aligned = new IntPtr((storage.ToInt64() + 31) & ~31L);
        clip.SetVideoFormat("RV32", (uint)Edge, (uint)Edge, (uint)Pitch);
        clip.SetVideoCallbacks((_, planes) =>
        {
            Marshal.WriteIntPtr(planes, aligned); return IntPtr.Zero;
        }, null, (_, _) =>
        {
            if (stopped || suspended || Interlocked.Exchange(ref busy, 1) != 0) return;

            Marshal.Copy(aligned, copy, 0, Bytes);
            ui.InvokeAsync(() =>
            {
                try
                {
                    // Drop a late video frame instead of waiting on the compositor on the UI thread.
                    if (stopped || suspended || !frame.TryLock(new Duration(TimeSpan.Zero))) return;
                    try
                    {
                        Marshal.Copy(copy, 0, frame.BackBuffer, Bytes);
                        frame.AddDirtyRect(new Int32Rect(0, 0, Edge, Edge));
                    }
                    finally { frame.Unlock(); }
                    if (++frames == 2) ready.TrySetResult(true);
                }
                finally { Interlocked.Exchange(ref busy, 0); }
            }, DispatcherPriority.Render);
        });
        void Done() { ready.TrySetResult(false); finished.TrySetResult(true); }
        clip.EncounteredError += (_, _) => Done();
        clip.EndReached += (_, _) => Done();
    }
    public async Task<WriteableBitmap?> Start(Uri url, CancellationToken ct)
    {
        using var media = new Media(engine, url);
        media.AddOption(":no-audio"); media.AddOption(":avcodec-hw=none"); media.AddOption(":no-spu"); media.AddOption(":input-repeat=65535");
        clip.Mute = true;
        if (!clip.Play(media) || !await ready.Task.WaitAsync(TimeSpan.FromSeconds(7), ct)) return null;
        ct.ThrowIfCancellationRequested();
        uint width = 0, height = 0;
        clip.Size(0, ref width, ref height);
        if (width > 0 && height > 0) Aspect = Math.Clamp((double)width / height, .4, 2.4);
        return frame;
    }
    public void SetSuspended(bool value)
    {
        if (stopped || suspended == value || !ready.Task.IsCompletedSuccessfully || !ready.Task.Result) return;
        suspended = value;
        clip.SetPause(value);
    }
    public Task Close()
    {
        stopped = true;
        return Task.Run(() => { try { clip.Stop(); clip.Dispose(); } finally { Marshal.FreeHGlobal(storage); } });
    }
}
