using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Automation;

namespace ManiFlix;

public partial class Shell
{
    void ThemePanel(StackPanel parent)
    {
        var swatches = Row();
        var active = Palette();
        foreach (string hex in new[] { active.Accent, active.Accent2, active.Bg, active.Surface })
            swatches.Children.Add(new Border { Width = 23, Height = 23, CornerRadius = new(12), Margin = new(0, 0, 4, 0), Background = ColorOf(hex), BorderThickness = new(1), BorderBrush = Muted });
        swatches.Children.Add(Glyph("right", 17, Muted));
        var edit = ActionButton(swatches, () => EditColors(Palette()), Active);
        edit.Padding = new(10, 6, 6, 6);
        AutomationProperties.SetName(edit, T("Chỉnh màu", "Edit colors"));
        Setting(parent, T("Bảng màu", "Colors"), edit);
        if (Catalog.Token == null) return;
        var sync = Row();
        sync.Children.Add(ActionButton(T("Lấy về", "Pull"), () => _ = SyncTheme(false), Active));
        sync.Children.Add(ActionButton(T("Đồng bộ", "Sync"), () => _ = SyncTheme(true), Accent));
        Setting(parent, T("Màu tài khoản", "Account colors"), sync);
    }
    void EditColors(ThemeColors initial)
    {
        var draft = initial;
        var box = Sheet(T("Bảng màu", "Colors"));
        var preview = new Border { Height = 98, Padding = new(13), CornerRadius = new(15), Margin = new(0, 0, 0, 10) };
        box.Children.Add(preview);
        var grids = new System.Windows.Controls.Primitives.UniformGrid { Columns = 3, Margin = new(0, 0, 0, 8) };
        box.Children.Add(grids);
        var entries = new List<TextBox>();
        var dots = new List<Border>();
        var apply = ActionButton(T("Áp dụng", "Apply"), () => { }, Accent);
        bool updating = false;
        void ShowPreview()
        {
            apply.Background = ColorOf(draft.Accent); apply.Foreground = Contrast(draft.Accent);
            var bg = ColorOf(draft.Bg); var tile = ColorOf(draft.Surface);
            preview.Background = bg;
            var card = new DockPanel();
            var names = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            names.Children.Add(Text("ManiFlix", 18, Contrast(draft.Surface), true));
            names.Children.Add(Text(T("Nhạc", "Music"), 13, ColorOf(draft.Accent2)));
            card.Children.Add(new Border { CornerRadius = new(11), Width = 42, Height = 42, Child = Glyph("play", 20, Contrast(draft.Accent)), Background = ColorOf(draft.Accent), Margin = new(0, 0, 12, 0) });
            card.Children.Add(names);
            preview.Child = new Border { Background = tile, CornerRadius = new(12), Child = card, Padding = new(12) };
            for (int i = 0; i < dots.Count; i++) dots[i].Background = ColorOf(entries[i].Text);
        }
        void Set(ThemeColors t)
        {
            draft = t;
            updating = true;
            int i = 0;
            foreach (var s in new[] { t.Accent, t.Accent2, t.Bg, t.Surface }) entries[i++].Text = s;
            updating = false; apply.IsEnabled = true; ShowPreview();
        }
        void Changed()
        {
            if (updating || entries.Count < 4) return;
            var hex = entries.Select(e => e.Text.Trim().ToLowerInvariant()).ToArray();
            apply.IsEnabled = hex.All(ThemeColors.Valid);
            if (!apply.IsEnabled) return;
            draft = new("custom", hex[0], hex[1], hex[2], hex[3]); ShowPreview();
        }
        foreach (var pair in ThemeColors.Presets)
        {
            var sample = initial.IsLight ? pair.Light : pair.Dark;
            var label = Text(pair.Title.Split(" (")[0], 12, Contrast(sample.Bg), true);
            var group = new StackPanel();
            group.Children.Add(new Border { Background = new LinearGradientBrush(ColorOf(sample.Accent).Color, ColorOf(sample.Accent2).Color, 0), Height = 6, CornerRadius = new(3), Margin = new(0, 0, 0, 7) });
            group.Children.Add(label);
            var button = ActionButton(group, () => Set(sample), ColorOf(sample.Bg));
            button.HorizontalContentAlignment = HorizontalAlignment.Stretch; button.Padding = new(9); button.Margin = new(2);
            button.ToolTip = pair.Title; grids.Children.Add(button);
        }
        foreach (var title in new[] { T("Màu nhấn", "Accent"), T("Màu phụ", "Secondary"), T("Nền", "Background"), T("Bề mặt", "Surface") })
        {
            var field = new TextBox { Width = 104, MaxLength = 7, Background = ClearBg, Padding = new(9, 6, 9, 6) };
            entries.Add(field);
            AutomationProperties.SetName(field, title);
            var dot = new Border { Width = 24, Height = 24, CornerRadius = new(12), BorderThickness = new(1), BorderBrush = Muted };
            dots.Add(dot);
            int slot = entries.Count - 1;
            var btn = ActionButton(dot, () =>
            {
                var pick = new WindowsColorDialog();
                var chosen = pick.Pick(this, ((SolidColorBrush)dot.Background).Color);
                if (chosen is Color c) entries[slot].Text = $"#{c.R:x2}{c.G:x2}{c.B:x2}";
            }, ClearBg);
            btn.Padding = new(5); AutomationProperties.SetName(btn, title);
            field.TextChanged += (_, _) => Changed();
            var line = Row(); line.Children.Add(btn); line.Children.Add(new Border { Child = field, Background = Active, CornerRadius = new(9) });
            Setting(box, title, line);
        }
        var actions = Row(); actions.Margin = new(0, 16, 0, 0);
        apply.Click += (_, _) =>
        {
            SetColors(draft, true);
            Navigate(Tab.Settings, scroll: Page.VerticalOffset);
        };
        actions.Children.Add(apply);
        actions.Children.Add(ActionButton(T("Mặc định", "Reset"), () => Set(initial.IsLight ? ThemeColors.Presets[0].Light : ThemeColors.Presets[0].Dark), Active));
        box.Children.Add(actions); Set(initial);
    }
}
