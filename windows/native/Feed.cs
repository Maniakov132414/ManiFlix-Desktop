using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ManiFlix;

public partial class Shell
{
    sealed class Feed(bool music, bool personal, string filter, string query)
    {
        public readonly bool Music = music, Personal = personal;
        public readonly string Filter = filter, Query = query;
        public readonly List<Entry> Items = [], Pool = [];
        public readonly HashSet<string> Seen = [], Keys = [];
        public int Page;
        public bool Busy, End;
        public string Key(Entry e) => Music ? e.Name.ToLowerInvariant().Trim() + "|" + Artists(e).FirstOrDefault() : e.Id;
        public List<Entry> Add(IEnumerable<Entry> entries)
        {
            var added = entries.Where(e => e.Id.Length > 0 && Seen.Add(e.Id) && Keys.Add(Key(e))).ToList();
            Items.AddRange(added);
            return added;
        }
    }
    Feed? feed, savedFeed;
    WrapPanel? filmGrid;

    void StartFeed(Feed data)
    {
        feed = data;
        visible = data.Items;
        if (data.Music)
        {
            if (data.Personal && visible.Count > 0)
            {
                var actions = Row(); actions.Margin = new(0, 8, 0, 16);
                actions.Children.Add(ActionButton(Labelled("play", T("Phát", "Play"), AccentInk), () => SelectSong(data.Items, 0), Accent));
                actions.Children.Add(ActionButton(Labelled("shuffle", T("Trộn bài", "Shuffle"), Ink), () => SelectSong(data.Items.OrderBy(_ => Random.Shared.Next()).ToList(), 0), Active));
                Body.Children.Add(actions);
            }
            SongRows(Body, visible, true, true);
        }
        else
        {
            if (data.Query == "" && visible.Count > 0 && (data.Filter == "" || data.Personal)) DrawHero();
            if (data.Query == "" && data.Filter == "" && !data.Personal) FilmRows();
            Heading(data.Personal ? T("Dành cho bạn", "For you") : data.Query == "" ? T("Mới cập nhật", "Recently updated") : T("Kết quả cho ", "Results for ") + "“" + data.Query + "”");
            filmGrid = new WrapPanel();
            Cards(visible, filmGrid);
        }
        QueueArt();
        Dispatcher.InvokeAsync(LoadNearEnd, DispatcherPriority.ContextIdle);
    }

    async void LoadNearEnd()
    {
        if (feed is not { Busy: false, End: false } data || Page.ViewportHeight <= 0 ||
           Page.ScrollableHeight - Page.VerticalOffset > Page.ViewportHeight * .85) return;
        var ct = navigation.Token;
        data.Busy = true;
        // ScrollToEnd may follow the extent while more rows are appended.
        if (Page.ScrollableHeight > 0) Page.ScrollToVerticalOffset(Page.VerticalOffset);
        var loading = Text(T("Đang tải…", "Loading…"), 14, Muted);
        loading.HorizontalAlignment = HorizontalAlignment.Center;
        Body.Children.Add(loading);
        try
        {
            for (int attempt = 0; attempt < 4; attempt++)
            {
                var items = data.Pool;
                if (items.Count == 0)
                {
                    List<Entry> next;
                    if (data.Music)
                    {
                        if (data.Page >= Markets.Length) { data.End = true; break; }
                        next = (await Chart(Markets[data.Page].Code, ct)).Tracks;
                    }
                    else next = await Catalog.Browse(false, data.Personal ? "" : data.Filter, data.Query, data.Page + 1, ct);
                    ct.ThrowIfCancellationRequested();
                    data.Page++;
                    if (next.Count == 0 || (!data.Personal && next.All(e => data.Seen.Contains(e.Id)))) { data.End = true; break; }
                    items.AddRange(next.Where(e => !data.Seen.Contains(e.Id) && !data.Keys.Contains(data.Key(e))));
                }
                var candidates = data.Personal ? Rank(prefs, items, data.Music) : items.ToList();
                if (candidates.Count == 0) { items.Clear(); continue; }
                var start = visible.Count;
                var batch = data.Add(candidates);
                items.RemoveAll(e => data.Seen.Contains(e.Id));
                if (batch.Count == 0) continue;
                if (data.Music) SongRows(Body, visible, true, true, start);
                else Cards(batch, filmGrid);
                QueueArt();
                return;
            }
            if (!data.End) Retry();
        }
        catch when (ct.IsCancellationRequested) { }
        catch { Retry(); }
        finally
        {
            data.Busy = false;
            Body.Children.Remove(loading);
            if (!ct.IsCancellationRequested && !data.End) _ = Dispatcher.InvokeAsync(() =>
            {
                if (feed == data && Page.ScrollableHeight <= 0) LoadNearEnd();
            }, DispatcherPriority.ContextIdle);
        }
        void Retry()
        {
            data.End = true;
            var retry = ActionButton(T("Tải thêm", "Load more"), () => { });
            retry.HorizontalAlignment = HorizontalAlignment.Center;
            retry.Click += (_, _) => { Body.Children.Remove(retry); data.End = false; LoadNearEnd(); };
            Body.Children.Add(retry);
        }
    }
}
