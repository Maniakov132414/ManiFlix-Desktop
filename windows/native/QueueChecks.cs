using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Threading;

namespace ManiFlix;

public partial class Shell
{
    // Offline layout benchmark. No audio, cover downloads or session data.
    async Task MeasureQueue()
    {
        queue = Enumerable.Range(1, 1000).Select(i => new Entry("file:test" + i, "Bài thử " + i, "ManiFlix")).ToList();
        cursor = 0; current = queue[cursor]; showLyrics = true;
        lyrics = [new(0, "Kiểm tra")];
        Navigate(Tab.Playing);
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
        UpdateLayout();
        var bytes = GC.GetAllocatedBytesForCurrentThread();
        var start = Stopwatch.GetTimestamp();
        showLyrics = false;
        RefreshSide(); UpdateLayout();
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
        var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        var allocated = GC.GetAllocatedBytesForCurrentThread() - bytes;
        var rows = Enumerable.Range(0, queue.Count).Count(i => queueBox!.ItemContainerGenerator.ContainerFromIndex(i) != null);
        if (rows is < 1 or > 80) throw new Exception("Queue virtualization");
        queueBox!.ScrollIntoView(queueBox.Items[999]);
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
        if (queueBox.ItemContainerGenerator.ContainerFromIndex(999) is not System.Windows.Controls.ListBoxItem { Content: System.Windows.Controls.DockPanel })
            throw new Exception("Last queue row missing");
        MoveSong(999, 0);
        if (cursor != 1 || paintedQueue[0].Name != "Bài thử 1000" || paintedQueue[1] != current) throw new Exception("Queue order");
        ChangeShuffle(); UpdateLayout();
        if (queue[1] != current || !queue.SequenceEqual(paintedQueue) || queue[2].Name == "Bài thử 2") throw new Exception("Shuffle long queue");
        ChangeShuffle(); UpdateLayout();
        if (queue[2].Name != "Bài thử 2" || !queue.SequenceEqual(paintedQueue)) throw new Exception("Restore long queue");
        File.WriteAllText(TestPath, JsonSerializer.Serialize(new {
            count = queue.Count, rows, elapsed, allocated,
            cpu = Environment.ProcessorCount, tier = RenderCapability.Tier >> 16,
            mode = RenderOptions.ProcessRenderMode.ToString()
        }));
        Application.Current.Shutdown(0);
    }
}
