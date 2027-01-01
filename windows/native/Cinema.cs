using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ManiFlix;

public partial class Shell
{
    readonly Dictionary<string, string> filters = new();
    JsonElement discover;
    DateTime discoverAt;
    void FilmTab(string filter) { category = filter; Navigate(Tab.Home); }
    void FilmTabs()
    {
        var filter = category.Contains(':') ? filters.GetValueOrDefault(category, category.Split(':')[1]) : T("Bộ lọc", "Filters");
        Chips([("you",T("Dành cho bạn","For you")),("",T("Tất cả","All")),("phim-bo",T("Phim bộ","Series")),
             ("phim-le",T("Phim lẻ","Movies")),("hoat-hinh",T("Hoạt hình","Animation")),("sets",T("Bộ sưu tập","Collections")),
             ("calendar",T("Lịch phim","Upcoming")),("random",T("Phim ngẫu nhiên","Surprise me")),("filters",filter)],
             category.Contains(':') ? "filters" : category, id => { if (id == "filters") FilmFilters(); else if (id == "random") RandomFilm(); else FilmTab(id); });
    }
    void FilmFilters()
    {
        var sheet = Sheet(T("Bộ lọc", "Filters"));
        void Group(string title, string key, string options)
        {
            var head = Text(title, 16, Muted, true); head.Margin = new(0, 10, 0, 8); sheet.Children.Add(head);
            var row = new WrapPanel(); sheet.Children.Add(row);
            foreach (var opt in options.Split('|'))
            {
                var parts = opt.Split('/'); var id = key + ":" + parts[0];
                var name = parts.Length == 1 ? parts[0] : T(parts[1], parts[2]);
                filters[id] = name;
                var b = ActionButton(name, () => FilmTab(id), id == category ? Accent : Active);
                b.Padding = new(11, 7, 11, 7); b.Margin = new(0, 0, 5, 6); row.Children.Add(b);
            }
        }
        Group(T("Thể loại", "Genre"), "genre", "hanh-dong/Hành động/Action|co-trang/Cổ trang/Period|tinh-cam/Tình cảm/Romance|kinh-di/Kinh dị/Horror|vien-tuong/Viễn tưởng/Sci-Fi|hai-huoc/Hài hước/Comedy|vo-thuat/Võ thuật/Martial arts|hinh-su/Hình sự/Crime|tam-ly/Tâm lý/Drama|phieu-luu/Phiêu lưu/Adventure|tai-lieu/Tài liệu/Documentary|bi-an/Bí ẩn/Mystery");
        Group(T("Quốc gia", "Country"), "country", "viet-nam/Việt Nam/Vietnam|han-quoc/Hàn Quốc/Korea|trung-quoc/Trung Quốc/China|nhat-ban/Nhật Bản/Japan|thai-lan/Thái Lan/Thailand|au-my/Âu Mỹ/Western|dai-loan/Đài Loan/Taiwan|an-do/Ấn Độ/India");
        Group(T("Loại phim", "Type"), "type", "phim-chieu-rap/Chiếu rạp/In theaters|tv-shows/TV Show/TV Show");
        Group(T("Năm phát hành", "Release year"), "year", string.Join("|", Enumerable.Range(0, 35).Select(i => DateTime.Today.Year - i)));
    }
    async Task Discover(CancellationToken ct)
    {
        if (discoverAt > DateTime.UtcNow) return;
        try
        {
            using var wait = CancellationTokenSource.CreateLinkedTokenSource(ct); wait.CancelAfter(4000);
            var data = await Catalog.Request("bootstrap/discover", wait.Token);
            ct.ThrowIfCancellationRequested(); discover = data; discoverAt = DateTime.UtcNow.AddMinutes(5);
        }
        catch when (!ct.IsCancellationRequested) { }
    }
    void FilmRows()
    {
        if (prefs.Seasonal && Celebration() != "") FilmShelf(Celebration(), festiveFilms);
        if (!privateMode) FilmShelf(T("Xem tiếp", "Continue watching"), prefs.History, () => Navigate(Tab.Library));
        foreach (var (key, name, type) in new[] { ("seriesMovies", T("Phim bộ", "Series"), "phim-bo"), ("singleMovies", T("Phim lẻ", "Movies"), "phim-le"), ("animeMovies", T("Hoạt hình", "Animation"), "hoat-hinh") })
            FilmShelf(name, discover.Rows(key).Select(Catalog.Film), () => FilmTab(type));
    }
    void FilmShelf(string title, IEnumerable<Entry> entries, Action? open = null, Action<Entry>? pick = null)
    {
        var list = entries.Where(e => e.Id != "" && LibraryVisible(e)).ToArray(); if (list.Length == 0) return;
        var row = ShelfRow(title, open);
        foreach (var e in list)
        {
            var tile = new StackPanel { Width = 162 };
            var cover = Frame(162, 235); waitingArt.Add((cover, e, 320)); tile.Children.Add(cover);
            var label = Text(e.Name, 15, null, true); label.Margin = new(0, 8, 0, 3); tile.Children.Add(label);
            tile.Children.Add(Text(e.Artist, 13, Muted));
            var b = ActionButton(tile, () => { if (pick != null) pick(e); else DetailPage(e); }, ClearBg);
            b.Padding = new(3); b.Margin = new(0, 0, 10, 12); b.ToolTip = e.Name; row.Children.Add(b);
        }
        QueueArt();
    }
    async Task FilmSpecials(CancellationToken ct)
    {
        var collections = category == "sets";
        var result = await Catalog.Request(collections ? "collections" : "upcoming?full=1", ct);
        ct.ThrowIfCancellationRequested();
        if (collections)
        {
            foreach (var set in result.Rows("items")) FilmShelf(set.S("name"), set.Rows("parts").Select(Catalog.Film));
            return;
        }
        foreach (var (key, title) in new[] { ("upcoming", T("Sắp ra mắt", "Coming soon")), ("updating", T("Đang cập nhật", "Updating")), ("available", T("Đã có phim", "Now available")) })
        {
            var lookup = result.Rows(key).Where(x => x.S("hidden") != "True").ToLookup(x => x.S("id"));
            FilmShelf(title, lookup.Select(g =>
            {
                var x = g.First();
                return new Entry(g.Key, prefs.English && x.S("enTitle") != "" ? x.S("enTitle") : x.S("title"), x.S("releaseDate"), x.S("poster"));
            }), null, e =>
            {
                var info = lookup[e.Id].First(); var slug = info.S("availableSlug");
                if (slug != "") { DetailPage(e with { Id = slug }); return; }
                CalendarItem(e, info.S("overview"));
            });
        }
    }
}

public partial class Shell
{
    int randomRequest;
    async void RandomFilm()
    {
        var ct = navigation.Token;
        var index = ++randomRequest;
        var exclude = prefs.Hidden.Where(x => !x.Contains(':')).Take(80);
        try
        {
            var result = await Catalog.Request("movie/random?excludeSlugs=" + Uri.EscapeDataString(string.Join(",", exclude)), ct);
            if (index != randomRequest || ct.IsCancellationRequested) return;
            var film = Catalog.Film(result.Field("movie"));
            if (film.Id == "") throw new InvalidOperationException();
            DetailPage(film);
        }
        catch { if (index == randomRequest && !ct.IsCancellationRequested) Notify(T("Chưa chọn được phim.", "Could not pick a film.")); }
    }

    void FilmInfo(Detail data, StackPanel info)
    {
        var m = data.Info;
        var names = m.Rows("category").Concat(m.Rows("country"));
        var tags = new WrapPanel { Margin = new(0, 7, 0, 0) };
        foreach (var item in names)
        {
            var key = item.S("slug");
            if (key == "" || item.S("name") == "") continue;
            var id = (m.Rows("category").Any(g => g.S("slug") == key) ? "genre:" : "country:") + key;
            filters[id] = item.S("name");
            var tag = ActionButton(item.S("name"), () => FilmTab(id), PanelBg);
            tag.Padding = new(11, 5, 11, 5); tag.Margin = new(0, 2, 6, 2); tags.Children.Add(tag);
        }
        info.Children.Add(tags);
        void Add(string label, string content)
        {
            if (content == "") return;
            var line = Text(label + content, 14, Muted);
            line.Margin = new(0, 6, 18, 0); line.ToolTip = content; info.Children.Add(line);
        }
        var original = m.S("origin_name");
        Add("", string.Join("   ·   ", new[] { original == data.Title.Name ? "" : original, m.S("time"), m.S("episode_current"), m.S("showtimes") }.Where(x => x != "0" && !string.IsNullOrWhiteSpace(x))));
        foreach (var (key, label) in new[] { ("director", T("Đạo diễn", "Directed by")), ("actor", T("Diễn viên", "Cast")) })
        {
            var people = m.Rows(key).Select(x => x.ToString()).Where(x => x != "").Distinct();
            Add(label + "    ", string.Join(", ", people));
        }
    }
}
