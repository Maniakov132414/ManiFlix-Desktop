using System.Windows;
using System.Windows.Controls;
using System.Text.Json;
namespace ManiFlix;

public partial class Shell
{
    async Task MoreFilms(Entry film, CancellationToken ct)
    {
        async Task<List<Entry>> Items(string route, string key)
        {
            try
            {
                var res = await Catalog.Request(route, ct);
                return res.Rows(key).Select(Catalog.Film)
                    .Where(it => it.Id != "" && it.Id != film.Id && !prefs.Hidden.Contains(it.Id))
                    .DistinctBy(it => it.Id).ToList();
            }
            catch { return []; }
        }
        string id = Uri.EscapeDataString(film.Id);
        var franchise = Items("franchise?slug=" + id, "seasons");
        var related = Items("recommendations?context=" + id + "&limit=20", "items");
        await Task.WhenAll(franchise, related);
        if (ct.IsCancellationRequested) return;
        FilmShelf(T("Cùng loạt phim", "More in this series"), franchise.Result);
        FilmShelf(T("Có thể bạn thích", "You may also like"), related.Result);
    }
    void Community(Entry film)
    {
        var body = Sheet(T("Bình luận", "Comments"));
        var ct = navigation.Token;
        string path = "movie/" + Uri.EscapeDataString(film.Id);
        var status = Text(T("Đang tải…", "Loading…"), 14, Muted);
        var like = ActionButton("", () => { }, Active); like.Visibility = Visibility.Collapsed;
        var author = new TextBox { Text = username, MaxLength = 50 };
        var message = new TextBox { MinHeight = 62, TextWrapping = TextWrapping.Wrap, AcceptsReturn = true, MaxLength = 1000 };
        var list = new StackPanel();
        var send = ActionButton(T("Gửi bình luận", "Post comment"), () => { }, Accent);
        body.Children.Add(like); body.Children.Add(status);
        if (username == "") { body.Children.Add(Text(T("Tên hiển thị", "Display name"))); body.Children.Add(Input(author)); }
        body.Children.Add(Input(message)); body.Children.Add(send); body.Children.Add(list);
        void Likes(JsonElement r)
        {
            like.Visibility = Visibility.Visible;
            like.Content = (r.Field("userLiked").ValueKind == JsonValueKind.True ? T("Đã thích", "Liked") : T("Thích", "Like")) + "   " + r.S("likes");
        }
        void Comments(JsonElement r)
        {
            list.Children.Clear();
            foreach (var c in r.Rows("comments"))
            {
                var name = Text(c.S("author"), 14, Muted, true); name.Margin = new(0, 14, 0, 4);
                var content = Text(c.S("text"), 15); content.TextWrapping = TextWrapping.Wrap;
                list.Children.Add(name); list.Children.Add(content);
            }
        }
        async Task Execute(string route, object? data = null)
        {
            send.IsEnabled = like.IsEnabled = false;
            try
            {
                var r = await Catalog.Request(path + route, ct, data); if (ct.IsCancellationRequested) return;
                if (r.S("error") != "" || r.Field("success").ValueKind == JsonValueKind.False) throw new InvalidOperationException();
                if (r.Field("likes").ValueKind == JsonValueKind.Number) Likes(r);
                if (r.Field("comments").ValueKind == JsonValueKind.Array) Comments(r);
                if (route == "/comment") message.Clear();
                status.Text = "";
            }
            catch { status.Text = T("Chưa thực hiện được. Kiểm tra kết nối và tài khoản.", "Check connection and account."); }
            finally { send.IsEnabled = like.IsEnabled = true; }
        }
        like.Click += async (_, _) => await Execute("/like", new { });
        send.Click += async (_, _) => { if (message.Text.Trim() != "") await Execute("/comment", new { text = message.Text.Trim(), authorName = author.Text.Trim() }); };
        _ = Execute("/community");
    }
    void HiddenItems()
    {
        var sheet = Sheet(T("Đã ẩn", "Hidden"));
        var filter = new TextBox();
        sheet.Children.Add(Input(filter));
        var list = new StackPanel();
        void Update()
        {
            list.Children.Clear();
            foreach (var id in prefs.Hidden.Order())
            {
                string name = prefs.HiddenTitles.GetValueOrDefault(id, id);
                if (!name.Contains(filter.Text, StringComparison.OrdinalIgnoreCase)) continue;
                var row = new DockPanel { Margin = new(0, 8, 0, 0) };
                var restore = ActionButton(T("Hiện lại", "Unhide"), () =>
                {
                    prefs.Hidden.Remove(id); prefs.HiddenTitles.Remove(id); prefs.Save(); list.Children.Remove(row);
                }, Active);
                DockPanel.SetDock(restore, Dock.Right); row.Children.Add(restore); row.Children.Add(Text(name)); list.Children.Add(row);
            }
        }
        filter.TextChanged += (_, _) => Update(); sheet.Children.Add(list); Update();
    }
    void ClearHistory()
    {
        var ct = navigation.Token;
        if (MessageBox.Show(this, T("Xóa lịch sử xem phim?", "Clear viewing history?"), "ManiFlix", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        _ = Clear();
        async Task Clear()
        {
            try
            {
                if (Catalog.Token != null) await Catalog.Request("user/history/clear", ct, new { });
                if (ct.IsCancellationRequested) return;
                prefs.History.Clear(); prefs.Save(); Navigate(Tab.Library);
            }
            catch { if (!ct.IsCancellationRequested) Notify(T("Chưa xóa được lịch sử.", "Unable to clear history.")); }
        }
    }
    void CalendarItem(Entry film, string description)
    {
        var box = Sheet(film.Name); box.Children.Add(Text(film.Artist, 16, Muted));
        var desc = Text(description, 16); desc.TextWrapping = TextWrapping.Wrap; desc.Margin = new(0, 12, 0, 12); box.Children.Add(desc);
        bool active = prefs.Reminders.Any(x => x.Id == film.Id);
        box.Children.Add(ActionButton(active ? T("Hủy nhắc lịch", "Remove reminder") : T("Nhắc khi có phim", "Remind me"), () =>
        {
            if (active) prefs.Reminders.RemoveAll(x => x.Id == film.Id); else prefs.Reminders.Add(film with { Genre = description });
            prefs.Save(); DismissOverlay(); if (tab == Tab.Library) Navigate(Tab.Library);
        }, Active));
        if (film.Source != "") box.Children.Add(ActionButton(T("Xem phim", "Watch"), () => DetailPage(film with { Id = film.Source }), Accent));
    }
    async Task CheckReminders()
    {
        var owner = prefs;
        if (App.Test || privateMode || owner.Reminders.Count == 0) return;
        try
        {
            var statuses = (await Catalog.Request("upcoming/check-reminders", default, new { items = owner.Reminders.Select(e => new { id = e.Id, title = e.Name, releaseDate = e.Artist }).ToArray() })).Field("statuses");
            if (owner != prefs || privateMode) return;
            int added = 0;
            for (int i = 0; i < owner.Reminders.Count; i++)
            {
                var film = owner.Reminders[i]; var slug = statuses.Field(film.Id).S("availableSlug");
                if (slug == "" || film.Source == slug) continue;
                owner.Reminders[i] = film with { Source = slug }; added++;
            }
            if (added == 0) return;
            owner.Save();
            if (tab == Tab.Library) Navigate(Tab.Library);
            Notify(T($"{added} phim đã có trong Tủ phim", $"{added} titles now available in Library"));
        }
        catch { }
    }
}
