using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;
using LibVLCSharp.Shared;

namespace ManiFlix;

public partial class Shell
{
    void VideoOptions(StackPanel parent, Action save)
    {
        Setting(parent, T("Cỡ phụ đề", "Subtitle size"), Segment([T("Nhỏ", "Small"), T("Vừa", "Medium"), T("Lớn", "Large")], prefs.CaptionSize, i => { prefs.CaptionSize = i; save(); }));
        Setting(parent, T("Màu phụ đề", "Caption color"), Segment([T("Trắng", "White"), T("Vàng", "Yellow"), T("Xanh", "Cyan")], prefs.CaptionColor, i => { prefs.CaptionColor = i; save(); }));
        Setting(parent, T("Nền phụ đề", "Subtitle background"), Switch("Caption box", prefs.CaptionBox, () => { prefs.CaptionBox = !prefs.CaptionBox; save(); }));
    }
    readonly Dictionary<LibVLCSharp.Shared.MediaPlayer, LibVLC> movieEngines = [];
    LibVLC FilmEngine()
    {
        int color = prefs.CaptionColor switch { 1 => 0xFFDF54, 2 => 0x88EBFF, _ => 0xFFFFFF };
        if (prefs.CaptionSize == 1 && prefs.CaptionColor == 0 && !prefs.CaptionBox && prefs.MaxResolution == 0) return engine;
        int size = prefs.CaptionSize switch { 0 => 22, 2 => 12, _ => 16 };
        try
        {
            var video = new LibVLC("--adaptive-maxheight=" + Math.Clamp(prefs.MaxResolution, 0, 4320), "--audio-time-stretch", "--no-video-title-show", "--no-metadata-network-access", "--intf=dummy", "--http-user-agent=" + Catalog.Agent,
            "--freetype-rel-fontsize=" + size, "--freetype-color=" + color, "--freetype-background-opacity=" + (prefs.CaptionBox ? 165 : 0));
            video.SetUserAgent("ManiFlix", Catalog.Agent);
            return video;
        }
        catch
        {
            Notify(T("Đang dùng phụ đề mặc định.", "Using default subtitles."));
            return engine;
        }
    }
    async Task ConnectionPanel()
    {
        var body = Sheet(T("Kết nối", "Connection"));
        using var process = Process.GetCurrentProcess();
        Setting(body, "RAM", Text($"{process.WorkingSet64 / 1048576} MB", 15));
        var status = Text(T("Đang kiểm tra…", "Checking…"), 15, Muted);
        body.Children.Add(status);
        var surface = Overlay.Child;
        using var wait = CancellationTokenSource.CreateLinkedTokenSource(navigation.Token);
        wait.CancelAfter(9000);
        try
        {
            var timings = new List<double>();
            for (int i = 0; i < 4; i++)
            {
                var clock = Stopwatch.StartNew();
                await Catalog.Request("announcements/active", wait.Token);
                if (surface != Overlay.Child) return;
                timings.Add(clock.Elapsed.TotalMilliseconds);
                status.Text = $"{i + 1} / 4";
            }
            body.Children.Remove(status);
            var jitter = timings.Skip(1).Select((ms, i) => Math.Abs(ms - timings[i])).Average();
            Setting(body, T("Phản hồi API", "API response"), Text($"{timings.Average():0} ms", 15));
            Setting(body, T("Dao động", "Jitter"), Text($"{jitter:0} ms", 15));
        }
        catch { status.Text = T("Không kết nối được máy chủ.", "Cannot reach server."); }
        if (surface == Overlay.Child) body.Children.Add(ActionButton(T("Đo lại", "Retest"), () => _ = ConnectionPanel()));
    }
}
