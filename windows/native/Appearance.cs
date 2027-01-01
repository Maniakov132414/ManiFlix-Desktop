using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace ManiFlix;

public partial class Shell
{
    bool light;
    bool IsLight()
    {
        if (prefs.Theme != "system") return prefs.Theme == "light";
        try { return Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 0) is 1; }
        catch { return false; }
    }
    internal static readonly FontFamily Reading = new("Segoe UI");
    void ApplyTheme()
    {
        light = IsLight();
        FontFamily = Reading;
        Brush Pick(string dark, string day) => ColorOf(light ? day : dark);
        var colors = Palette();
        Background = ColorOf(colors.Bg);
        Ink = Contrast(colors.Bg) == Brushes.Black ? ColorOf("#16161A") : ColorOf("#FAFAFC");
        Accent = ColorOf(colors.Accent);
        AccentInk = Contrast(colors.Accent);
        AccentAlt = ColorOf(colors.Accent2);
        PanelBg = ColorOf(colors.Surface);
        // Some user palettes have a bright surface on a dark background or vice versa.
        // Keep the stored values intact and soften only the rendered panel in that case.
        if (Contrast(colors.Surface) != Contrast(colors.Bg)) PanelBg = Blend(Background, PanelBg, .22);
        Muted = Blend(Background, Ink, .68);
        Active = Blend(PanelBg, Ink, .105);
        Resources["Accent"] = Accent; Resources["AccentInk"] = AccentInk; Resources["AccentAlt"] = AccentAlt;
        Resources["Ink"] = Ink; Resources["Tile"] = PanelBg;
        Resources["Rail"] = Pick("#55FFFFFF", "#32000000");
        Resources["Hover"] = Pick("#16FFFFFF", "#11000000");
        SearchBox.Background = Bar.Background = PanelBg;
        Bar.BorderBrush = Active;
        Artist.Foreground = Hint.Foreground = Muted;
        if (current != null) Controls();
    }
}
