using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.IO;

namespace ManiFlix;

public partial class Shell
{
    static readonly string[] modes = ["canvas", "album", "fluid", "fill", "colors", "still", "black", "photo"];
    internal static List<string> Order(IEnumerable<string> stored) => stored.Concat(modes).Where(modes.Contains).Distinct().ToList();
    string ModeName(string code) => code switch
    {
        "canvas" => "Spotify Canvas",
        "album" => T("Bìa động Apple Music", "Apple Music animated art"),
        "fluid" => "Fluid",
        "fill" => T("Bìa toàn màn hình", "Fill"),
        "colors" => T("Màu bìa", "Cover colors"),
        "still" => T("Tĩnh", "Still"),
        "black" => T("Đen tuyền", "Pure black"),
        "photo" => T("Ảnh của bạn", "Your photo"),
        _ => code
    };
    void RenderPriority(StackPanel box)
    {
        var list = new PriorityList { Highlight = Active };
        box.Children.Add(list);
        var order = Order(prefs.Backgrounds);
        void Move(int i, int to)
        {
            if (i == to || to < 0 || to >= order.Count) return;
            list.Reflow(i, to);
            var item = order[i]; order.RemoveAt(i); order.Insert(to, item);
            prefs.Backgrounds = order; prefs.Save(); Draw(); list.Settle(to);
            if (tab == Tab.Playing) RestartArtwork();
        }
        list.Commit = Move;
        void Draw()
        {
            list.Children.Clear();
            foreach (var i in Enumerable.Range(0, order.Count))
            {
                var code = order[i];
                var line = new DockPanel { Margin = new(0, 1, 0, 1) };
                var grip = new Border { Child = Glyph("grip", 19, Muted), Width = 32, Background = ClearBg, Cursor = System.Windows.Input.Cursors.SizeNS };
                line.Children.Add(grip);
                void Arrow(int step)
                {
                    var icon = Icon(step > 0 ? "down" : "up", step > 0 ? T("Hạ ưu tiên", "Move down") : T("Tăng ưu tiên", "Move up"), () => Move(i, i + step));
                    icon.IsEnabled = i + step >= 0 && i + step < order.Count;
                    icon.Width = icon.Height = 34; icon.Margin = new(0);
                    DockPanel.SetDock(icon, Dock.Right); line.Children.Add(icon);
                }
                Arrow(1); Arrow(-1);
                void SelectMode()
                {
                    if (code == "photo")
                    {
                        var open = new Microsoft.Win32.OpenFileDialog { Filter = "JPG, PNG|*.jpg;*.jpeg;*.png" };
                        if (open.ShowDialog(this) != true) return;
                        prefs.Wallpaper = open.FileName;
                        if (i == 0) { prefs.Save(); if (tab == Tab.Playing) RestartArtwork(); return; }
                    }
                    Move(i, 0);
                }
                var label = ActionButton(ModeName(code), SelectMode, ClearBg);
                label.Padding = new(6, 6, 0, 6); label.HorizontalContentAlignment = HorizontalAlignment.Left;
                label.Foreground = code == actualMode ? AccentAlt : Ink;
                line.Children.Add(label);
                list.Bind(line, label, grip, SelectMode);
            }
        }
        Draw();
    }
    string actualMode = "";
    CancellationTokenSource? artJob;
    MotionLoop? motion;
    Border? artHost;
    Grid? artGrid;
    void RestartArtwork()
    {
        if (current == null || artHost == null || artGrid == null) return;
        var host = artHost; var grid = artGrid;
        StopArtwork(); Art(host, current, 600); host.Child = current.Cover == "" ? Glyph("music", 72, Muted) : null;
        _ = StartArtwork(current, host, grid, navigation.Token);
    }
    void StopArtwork()
    {
        artJob?.Cancel(); artJob?.Dispose(); artJob = null;
        if (motion != null) { retiring.Add(motion.Close()); motion = null; }
        MusicBackdrop.Children.Clear(); MusicBackdrop.Background = null; actualMode = ""; artHost = null; artGrid = null;
    }
    internal static IEnumerable<string> MotionUrls(JsonElement metadata, string code, string id)
    {
        if (code == "canvas" && metadata.S("trackClip") == id && metadata.S("visual") == "spotify-canvas")
            yield return Catalog.Base + "music/track-art?id=" + Uri.EscapeDataString(id);
        if (code == "album") foreach (var key in new[] { "mp4", "hls" })
        {
            if (Uri.TryCreate(metadata.S(key), UriKind.Absolute, out var u) && u.Scheme == "https" && u.IsDefaultPort && u.UserInfo == "" &&
                u.Host == "mvod.itunes.apple.com" && Regex.IsMatch(u.AbsolutePath, @"^/itunes-assets/HLSVideo\d+/")) yield return u.AbsoluteUri;
        }
    }
    void Paint(string mode, ImageSource? art)
    {
        actualMode = mode;
        LayoutStage(); Motion.Reveal(MusicBackdrop, 0);
        MusicBackdrop.Children.Clear();
        MusicBackdrop.Background = ColorOf("#111117");
        if (mode == "still") return;
        if (mode == "black")
        {
            MusicBackdrop.Children.Add(new Border { Background = Brushes.Black }); return;
        }
        if (art == null) return;
        var soft = mode is "fluid" or "colors" or "canvas" or "album";
        // Sample cover colors once. Interpolating this small texture avoids a
        // real-time full-window blur on top of the moving video and karaoke.
        if (soft && art is BitmapSource bitmap && bitmap.PixelWidth > 6 && bitmap.PixelHeight > 6)
        {
            var colors = new TransformedBitmap(bitmap, new ScaleTransform(5d / bitmap.PixelWidth, 5d / bitmap.PixelHeight));
            colors.Freeze(); art = colors;
        }
        var brush = new ImageBrush(art) { Stretch = Stretch.UniformToFill };
        var layer = new Border { Background = brush, RenderTransformOrigin = new(.5, .5) };
        if (soft)
        {
            RenderOptions.SetBitmapScalingMode(layer, BitmapScalingMode.Linear);
            layer.Margin = new(-85);
            if (mode == "fluid" && SystemParameters.ClientAreaAnimation)
            {
                var transform = new RotateTransform();
                brush.RelativeTransform = new TransformGroup { Children = { new ScaleTransform(1.6, 1.6, .5, .5), transform } };
                transform.CenterX = transform.CenterY = .5;
                var animation = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(72)) { RepeatBehavior = RepeatBehavior.Forever };
                System.Windows.Media.Animation.Timeline.SetDesiredFrameRate(animation, Motion.LightLoad ? 15 : 30);
                transform.BeginAnimation(RotateTransform.AngleProperty, animation);
            }
        }
        MusicBackdrop.Children.Add(layer);
        MusicBackdrop.Children.Add(new Border { Background = ColorOf("#090A11"), Opacity = soft ? .59 : .71 });
    }
    async Task StartArtwork(Entry song, Border host, Grid grid, CancellationToken nav)
    {
        artHost = host; artGrid = grid; MusicBackdrop.Background = ColorOf("#111117");
        artJob = CancellationTokenSource.CreateLinkedTokenSource(nav);
        var ct = artJob.Token;
        try
        {
            var order = Order(prefs.Backgrounds);
            var still = await Catalog.Art(song.Cover, order.IndexOf("fill") < order.IndexOf("fluid") ? 1000 : 100, ct);
            ct.ThrowIfCancellationRequested();
            string fallback = "still"; ImageSource? image = still;
            foreach (var mode in order)
            {
                if (mode is "canvas" or "album") continue;
                if (mode == "photo")
                {
                    try
                    {
                        if (!File.Exists(prefs.Wallpaper)) continue;
                        var photo = new BitmapImage(); photo.BeginInit(); photo.CacheOption = BitmapCacheOption.OnLoad;
                        photo.DecodePixelWidth = 1440; photo.UriSource = new Uri(prefs.Wallpaper); photo.EndInit(); photo.Freeze(); image = photo;
                    }
                    catch { continue; }
                }
                else if (still == null && mode is not ("still" or "black")) continue;
                fallback = mode; break;
            }
            Paint(fallback, image);
            var priorities = order.TakeWhile(name => name != fallback).Where(m => m is "canvas" or "album").ToArray();
            if (!song.Id.StartsWith("apple:") || App.Test || priorities.Length == 0) return;
            using var lookup = CancellationTokenSource.CreateLinkedTokenSource(ct);
            lookup.CancelAfter(9500);
            var meta = await Catalog.Request("music/motion?id=" + Uri.EscapeDataString(song.Id), lookup.Token);
            foreach (var mode in priorities)
                foreach (var url in MotionUrls(meta, mode, song.Id))
                {
                    ct.ThrowIfCancellationRequested();
                    MotionLoop? clip = null;
                    try
                    {
                        clip = motion = new MotionLoop(engine, Dispatcher);
                        var frame = await clip.Start(new Uri(url), ct);
                        ct.ThrowIfCancellationRequested();
                        if (frame != null)
                        {
                            clip.SetSuspended(!IsVisible || WindowState == WindowState.Minimized);
                            var visual = new Border
                            {
                                CornerRadius = new(16),
                                Background = new ImageBrush(frame) { Stretch = Stretch.Fill },
                                Width = Math.Min(host.Height, host.Height * clip.Aspect),
                                HorizontalAlignment = HorizontalAlignment.Center
                            };
                            host.Child = visual; host.Background = ClearBg;
                            host.Tag = null;
                            Paint(mode, still);
                            await clip.Finished.WaitAsync(ct);
                            ct.ThrowIfCancellationRequested();
                            host.Child = null;
                            Art(host, song, 600); Paint(fallback, image);
                        }
                    }
                    catch when (!ct.IsCancellationRequested) { }
                    finally { if (clip != null && motion == clip) { motion = null; retiring.Add(clip.Close()); } }
                }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { System.Diagnostics.Trace.WriteLine(ex.Message); }
    }
}
