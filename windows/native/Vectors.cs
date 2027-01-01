using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Data;
using Path = System.Windows.Shapes.Path;

namespace ManiFlix;

public partial class Shell
{
    // Original 24-unit path data. Inherit the button color, including light mode.
    static FrameworkElement Glyph(string name, double edge = 21, Brush? color = null)
    {
        string data = name switch
        {
            "clock" => "M3 12 A9 9 0 1 1 21 12 A9 9 0 1 1 3 12 M12 7 V12 L16 14",
            "link" => "M9 9 L6 9 A5 5 0 0 0 6 19 H10 Q14 19 14 15 M15 15 H18 A5 5 0 0 0 18 5 H14 Q10 5 10 9 M8 12 H16",
            "admin" => "M12 2 L21 6 V11 Q21 18 12 22 Q3 18 3 11 V6 Z M8 12 L11 15 16 9",
            "heart" => "M12 21 C10 19 2 14 2 8 A5 5 0 0 1 12 7 A5 5 0 0 1 22 8 C22 14 14 19 12 21 Z",
            "up" => "M5 15 L12 8 19 15",
            "translate" => "M2 5 H14 M8 2 V5 M12 5 C11 11 8 14 3 17 M5 9 Q7 13 11 15 M12 21 L17 9 22 21 M14 17 H20",
            "down" => "M5 9 L12 16 19 9",
            "art" => "M3 4 H21 V20 H3 Z M3 16 L8 11 12 15 16 11 21 16 M15 8 A1 1 0 1 1 17 8 A1 1 0 1 1 15 8",
            "home" => "M3 10 L12 2.8 21 10 V20 Q21 21 20 21 H15 V14 H9 V21 H4 Q3 21 3 20 Z",
            "music" => "M9 17 V6 L21 3 V14 M9 10 L21 7 M9 17 A3.5 2.9 0 1 1 2 18 A3.5 2.9 0 1 1 9 17 M21 14 A3.5 2.9 0 1 1 14 15 A3.5 2.9 0 1 1 21 14",
            "library" => "M5 21 V5 Q5 3 7 3 H17 Q19 3 19 5 V21 L12 16 Z",
            "search" => "M17 10 A7 7 0 1 1 3 10 A7 7 0 1 1 17 10 M15.2 15.2 L21 21",
            "settings" => "M3 6 H6 M11 6 H21 M3 18 H6 M11 18 H21 M3 12 H13 M18 12 H21 M11 6 A2.5 2.5 0 1 1 6 6 A2.5 2.5 0 1 1 11 6 M11 18 A2.5 2.5 0 1 1 6 18 A2.5 2.5 0 1 1 11 18 M18 12 A2.5 2.5 0 1 1 13 12 A2.5 2.5 0 1 1 18 12",
            "close" => "M5 5 L19 19 M5 19 L19 5",
            "more" => "M3 12 A2 2 0 1 1 7 12 A2 2 0 1 1 3 12 M10 12 A2 2 0 1 1 14 12 A2 2 0 1 1 10 12 M17 12 A2 2 0 1 1 21 12 A2 2 0 1 1 17 12",
            "add" => "M4 12 H20 M12 4 V20",
            "saved" => "M4 12 L10 18 21 6",
            "back" => "M20 12 H4 M11 5 L4 12 11 19",
            "left" => "M15 5 L8 12 15 19",
            "right" => "M9 5 L16 12 9 19",
            "rewind" => "M8 3 L3 8 8 12 M4 8 H14 A6 6 0 0 1 14 20 H8",
            "forward" => "M16 3 L21 8 16 12 M20 8 H10 A6 6 0 0 0 10 20 H16",
            "play" => "M6 4 Q6 2 8 3 L21 11 Q22.5 12 21 13 L8 21 Q6 22 6 20 Z",
            "pause" => "M5 4 Q5 3 6 3 H9 Q10 3 10 4 V20 Q10 21 9 21 H6 Q5 21 5 20 Z M14 4 Q14 3 15 3 H18 Q19 3 19 4 V20 Q19 21 18 21 H15 Q14 21 14 20 Z",
            "previous" => "M3 5 H6 V19 H3 Z M20 5 Q20 3 18 4 L7 11 Q5 12 7 13 L18 20 Q20 21 20 19 Z",
            "next" => "M18 5 H21 V19 H18 Z M4 5 Q4 3 6 4 L17 11 Q19 12 17 13 L6 20 Q4 21 4 19 Z",
            "lyrics" => "M6 3 H18 Q21 3 21 6 V15 Q21 18 18 18 H12 L7 22 V18 H6 Q3 18 3 15 V6 Q3 3 6 3 Z M7 8 H17 M7 13 H13",
            "queue" => "M3 5 H21 M3 11 H12 M3 17 H12 M16 11 L22 15 16 19 Z",
            "shuffle" => "M3 6 C11 6 11 18 20 18 M3 18 Q7 18 10 14 M14 9 Q16 6 20 6 M18 3 L21 6 18 9 M18 15 L21 18 18 21",
            "repeat" => "M3 11 Q3 6 8 6 H20 M17 3 L20 6 17 9 M21 13 Q21 18 16 18 H4 M7 15 L4 18 7 21",
            "restore" => "M8 3 V8 H3 M16 3 V8 H21 M3 16 H8 V21 M16 21 V16 H21",
            "expandText" => "M14 4 H20 V10 M20 4 L14 10 M10 20 H4 V14 M4 20 L10 14",
            "shrinkText" => "M20 10 H14 V4 M14 10 L20 4 M4 14 H10 V20 M10 14 L4 20",
            "full" => "M3 9 V4 H9 M15 4 H21 V9 M21 15 V20 H15 M9 20 H3 V15",
            "quiet" => "M3 9 H7 L12 5 V19 L7 15 H3 Z M16 8 Q20 12 16 16",
            "grip" => "M5 8 H19 M5 12 H19 M5 16 H19",
            "volume" => "M3 9 H7 L12 5 V19 L7 15 H3 Z M16 8 Q20 12 16 16 M19 5 Q26 12 19 19",
            "mute" => "M3 9 H7 L12 5 V19 L7 15 H3 Z M16 9 L22 15 M16 15 L22 9",
            "person" => "M16 7 A4 4 0 1 1 8 7 A4 4 0 1 1 16 7 M4 21 Q4 14 12 14 Q20 14 20 21 Z",
            "keys" => "M2 5 H22 V19 H2 Z M6 9 H6.1 M10 9 H10.1 M14 9 H14.1 M18 9 H18.1 M8 14 H16",
            _ => throw new ArgumentException(name)
        };
        var filled = name is "play" or "pause" or "previous" or "next" or "more";
        var path = new Path
        {
            Data = Geometry.Parse(data),
            StrokeThickness = 1.85,
            StrokeLineJoin = PenLineJoin.Round,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            Width = 24,
            Height = 24
        };
        var property = filled ? Path.FillProperty : Path.StrokeProperty;
        if (color != null) path.SetValue(property, color);
        else path.SetBinding(property, new Binding("Foreground") { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Button), 1) });
        return new Viewbox { Child = path, Width = edge, Height = edge, VerticalAlignment = VerticalAlignment.Center };
    }
    static StackPanel Labelled(string icon, string text, Brush color, int size = 15)
    {
        var row = Row();
        row.Children.Add(Glyph(icon, size + 4, color));
        var label = Text(text, size, color, true); label.Margin = new(8, 0, 0, 0); row.Children.Add(label);
        return row;
    }
}
