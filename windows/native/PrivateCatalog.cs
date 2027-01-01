using System.Windows;
using System.Windows.Controls;

namespace ManiFlix;

public partial class Shell
{
    int settingsVisits;
    string genreKey = "", genreName = "";
    bool LibraryVisible(Entry e) => prefs.Secret || !e.Restricted;
    void ToggleCatalog(int step = 0)
    {
        if (!prefs.Secret && step < 3)
        {
            var text = step switch
            {
                0 => T("Tôi đã đủ 18 tuổi và muốn xem nội dung dành cho người trưởng thành.", "I am 18 or older and want to see mature content."),
                1 => T("Phim đã xem có thể hiện trong Xem tiếp và đồng bộ với tài khoản.", "Watched films may show in Continue watching and sync to your account."),
                _ => T("Bạn có thể ẩn lại tab này trong Cài đặt.", "You can hide this tab again in Settings.")
            };
            var box = Sheet(T("Mở tab Bí mật?", "Enable the Secret tab?"));
            var label = Text(text, 16); label.TextWrapping = TextWrapping.Wrap; label.Margin = new(0, 5, 0, 18);
            box.Children.Add(label);
            var row = Row();
            var cancel = ActionButton(T("Hủy", "Cancel"), DismissOverlay);
            row.Children.Add(cancel);
            row.Children.Add(ActionButton(step < 2 ? T("Tiếp tục", "Continue") : T("Bật", "Enable"), () => ToggleCatalog(step + 1), Accent));
            box.Children.Add(row); cancel.Focus(); return;
        }
        prefs.Secret = !prefs.Secret; genreKey = genreName = ""; prefs.Save();
        Navigate(Tab.Settings, scroll: Page.VerticalOffset);
    }
    async Task SecretPage(CancellationToken ct)
    {
        if (!prefs.Secret || App.Test) return;
        int page = pageNo;
        var bar = Row();
        var search = new TextBox { Width = 228, Background = ClearBg };
        bar.Children.Add(Input(search));
        var tags = new WrapPanel { Margin = new(0, 6, 0, 6) };
        int lookup = 0;
        async Task Find()
        {
            int stamp = ++lookup;
            try
            {
                var response = await Catalog.Request("secret/filters?kind=genre&q=" + Uri.EscapeDataString(search.Text.Trim()), ct);
                if (stamp != lookup || ct.IsCancellationRequested) return;
                tags.Children.Clear();
                foreach (var tag in response.Rows("items").Take(36))
                {
                    tags.Children.Add(ActionButton(tag.S("label"), () =>
                    {
                        genreKey = tag.S("slug"); genreName = tag.S("label"); Navigate(Tab.Secret);
                    }));
                }
                if (tags.Children.Count == 0) tags.Children.Add(Text(T("Không có kết quả", "No results"), 15, Muted));
            }
            catch when (!ct.IsCancellationRequested) { Notify(T("Chưa tải được thể loại", "Genres unavailable")); }
            catch (OperationCanceledException) { }
        }
        bar.Children.Add(ActionButton(T("Tìm thể loại", "Find genre"), () => _ = Find()));
        search.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) { e.Handled = true; _ = Find(); } };
        if (genreKey != "") bar.Children.Add(ActionButton(genreName + " ×", () => { genreKey = genreName = ""; Navigate(Tab.Secret); }, Active));
        Body.Children.Add(bar); Body.Children.Add(tags);
        var response = await Catalog.Request("secret/movies?filters=0&page=" + page + (genreKey == "" ? "" : "&genre=" + Uri.EscapeDataString(genreKey)), ct);
        ct.ThrowIfCancellationRequested();
        var pages = int.TryParse(response.Field("pagination").S("totalPages"), out int count) ? Math.Max(page, count) : page;
        var buttons = Row(); buttons.Margin = new(0, 8, 0, 14);
        if (page > 1) buttons.Children.Add(Icon("left", T("Trang trước", "Previous page"), () => Navigate(Tab.Secret, page: page - 1)));
        buttons.Children.Add(Text($" {page} / {pages} ", 15, Muted));
        if (page < pages) buttons.Children.Add(Icon("right", T("Trang sau", "Next page"), () => Navigate(Tab.Secret, page: page + 1)));
        Body.Children.Add(buttons);
        Cards(response.Rows("items").Select(x => Catalog.Film(x) with { IsSecret = true }).ToList());
    }
}
