using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;

namespace ManiFlix;

internal record ThemeColors(string PresetId, string Accent, string Accent2, string Bg, string Surface)
{
    // Shared with theme-engine.js. Store resolved colors, including for presets.
    internal static readonly (string Title, ThemeColors Dark, ThemeColors Light)[] Presets = [
        ("Editorial Noir",new("noir_obsidian","#e5482e","#f25a40","#0a0a0c","#121216"),new("noir_obsidian","#d9381e","#b91c1c","#f5f2eb","#ffffff")),
        ("Noir Crimson",new("noir_crimson","#f43f5e","#fb7185","#0b080b","#151015"),new("noir_crimson","#e11d48","#be123c","#fdf2f4","#ffffff")),
        ("Cinema OLED",new("noir_oled","#f97316","#fb923c","#000000","#0a0a0c"),new("noir_oled","#ea580c","#c2410c","#fafaf9","#ffffff")),
        ("Matcha Noir",new("noir_matcha","#34d399","#10b981","#090e0b","#111a14"),new("noir_matcha","#059669","#047857","#f0f7f2","#ffffff")),
        ("Midnight Noir",new("noir_indigo","#6366f1","#818cf8","#090b12","#111522"),new("noir_indigo","#4f46e5","#4338ca","#f3f5fc","#ffffff")),
        ("Backrooms (Level 0)",new("noir_backrooms","#d4b84a","#a1862a","#15130b","#1f1c11"),new("noir_backrooms","#9e7614","#7a5a0d","#e6dcad","#efe7c2")),
    ];

    internal static bool Valid(string? s) => s != null && Regex.IsMatch(s, @"\A#[a-fA-F0-9]{6}\z");
    internal bool IsValid => Valid(Accent) && Valid(Accent2) && Valid(Bg) && Valid(Surface);
    internal static double Luma(string value)
    {
        var c = (Color)ColorConverter.ConvertFromString(value);
        return (.299 * c.R + .587 * c.G + .114 * c.B) / 255;
    }
    internal bool IsLight => Luma(Bg) > .55;
    internal object Payload() => new { themeConfig = new { presetId = PresetId, accent = Accent, accent2 = Accent2, bg = Bg, surface = Surface } };
    internal static ThemeColors? Parse(JsonElement root)
    {
        var config = root.Field("user").Field("themeConfig");
        if (config.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) config = root.Field("themeConfig");
        if (config.ValueKind == JsonValueKind.String)
        {
            try { config = JsonSerializer.Deserialize<JsonElement>(config.GetString()!); }
            catch (JsonException) { return null; }
        }
        string Hex(string field) => config.S(field).Trim().ToLowerInvariant();
        string id = config.S("presetId"), second = Hex("accent2");
        var colors = new ThemeColors(Presets.Any(p => p.Dark.PresetId == id) ? id : "custom", Hex("accent"), second == "" ? Hex("accent") : second, Hex("bg"), Hex("surface"));
        return colors.IsValid ? colors : null;
    }
}

public partial class Shell
{
    static Brush AccentInk = Brushes.White;
    static Brush AccentAlt = Brushes.White;
    ThemeColors Palette() => prefs.Colors is { IsValid: true } custom ? custom : light ?
        new("custom", "#cb2440", "#be123c", "#ffffff", "#f2f2f6") :
        new("custom", "#e43650", "#fb7185", "#101114", "#202126");
    static SolidColorBrush Blend(Brush a, Brush b, double amount)
    {
        var x = ((SolidColorBrush)a).Color; var y = ((SolidColorBrush)b).Color;
        byte Mix(byte m, byte n) => (byte)Math.Round(m + (n - m) * amount);
        return new(Color.FromRgb(Mix(x.R, y.R), Mix(x.G, y.G), Mix(x.B, y.B)));
    }
    static Brush Contrast(string color)
    {
        var c = (Color)ColorConverter.ConvertFromString(color);
        return (.2126 * c.ScR + .7152 * c.ScG + .0722 * c.ScB) > .179 ? Brushes.Black : Brushes.White;
    }
    void SetColors(ThemeColors colors, bool local)
    {
        themeRevision++; prefs.Colors = colors;
        prefs.Theme = colors.IsLight ? "light" : "dark";
        prefs.LocalTheme = local;
        prefs.Save(); ApplyTheme();
    }
    void ChooseThemeMode(string mode)
    {
        themeRevision++; prefs.Theme = mode;
        var prior = prefs.Colors;
        if (mode == "system" || prior == null) prefs.Colors = null;
        else
        {
            var pair = ThemeColors.Presets.FirstOrDefault(t => t.Dark.PresetId == prior.PresetId);
            if (pair.Dark != null) prefs.Colors = mode == "light" ? pair.Light : pair.Dark;
            else if (prior.IsLight != (mode == "light")) prefs.Colors = prior with
            {
                Bg = mode == "light" ? "#ffffff" : "#101114",
                Surface = mode == "light" ? "#f2f2f6" : "#202126"
            };
        }
        prefs.LocalTheme = true;
    }
    bool LoadTheme(JsonElement account, bool force = false)
    {
        if (!force && prefs.LocalTheme) return false;
        if (ThemeColors.Parse(account) is not { } colors) return false;
        if (prefs.Colors != colors || prefs.LocalTheme) SetColors(colors, false);
        return true;
    }
    async Task SyncTheme(bool upload, bool silent = false, System.Net.Http.HttpClient? transport = null)
    {
        var profile = prefs;
        var token = Catalog.Token;
        if (App.Test && transport == null || token == null) return;
        if (syncingTheme) { if (!silent) Notify(T("Đang đồng bộ…", "Sync in progress…")); return; }
        bool Current() => IsLoaded && profile == prefs && token == Catalog.Token;
        var initial = Palette(); var revision = themeRevision;
        syncingTheme = true;
        try
        {
            using var timeout = new CancellationTokenSource(8500);
            if (upload) await Catalog.Request("user/theme", timeout.Token, initial.Payload(), token, transport);
            var account = await Catalog.Request("auth/me", timeout.Token, sessionToken: token, transport: transport);
            if (!Current() || revision != themeRevision || initial != Palette()) return;
            if (!account.Field("user").S("username").Equals(username, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
            if (silent && (prefs.LocalTheme || Overlay.IsVisible || Movie.IsVisible || tab is Tab.Account or Tab.Admin || System.Windows.Input.Mouse.Captured != null || System.Windows.Input.Keyboard.FocusedElement is System.Windows.Controls.TextBox)) return;
            var data = ThemeColors.Parse(account);
            if (upload && data != initial) throw new InvalidOperationException();
            if (!LoadTheme(account, !silent))
            {
                if (!silent) Notify(T("Tài khoản chưa có bảng màu.", "No saved colors on this account."));
                return;
            }
            if (!App.Test && initial != Palette()) Navigate(tab, keyword, pageNo, Page.VerticalOffset);
            if (!silent) Notify(upload ? T("Đã đồng bộ màu với tài khoản", "Colors synced to your account") : T("Đã áp dụng màu tài khoản", "Account colors applied"));
        }
        catch
        {
            if (!silent && Current()) Notify(T("Chưa xác nhận được đồng bộ. Màu trên máy vẫn được giữ.", "Sync unconfirmed. Local colors retained."));
        }
        finally { syncingTheme = false; }
    }
    int themeRevision;
    bool syncingTheme;
    DateTime checkThemeAt;
    void RefreshTheme()
    {
        if (!IsActive || Catalog.Token == null || prefs.LocalTheme || checkThemeAt > DateTime.UtcNow || App.Test) return;
        checkThemeAt = DateTime.UtcNow.AddSeconds(45);
        _ = SyncTheme(false, true);
    }
}
