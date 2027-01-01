using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
namespace ManiFlix;

public partial class Shell
{
    readonly Canvas ornaments = new() { IsHitTestVisible = false, ClipToBounds = true };
    List<Entry> festiveFilms = [];
    string season = "";
    async Task LoadSeason()
    {
        if (App.Test) return;
        try
        {
            var data = await Catalog.Request("theme/seasonal?limit=36", default);
            if (!IsLoaded) return;
            season = data.S("activeSeason");
            festiveFilms = data.Rows("movies").Select(Catalog.Film).Where(e => !e.Restricted && e.Id != "").DistinctBy(e => e.Id).Take(36).ToList();
            SeasonalEffects();
            if (tab == Tab.Home && feed is { Personal: false, Query: "", Filter: "" } && Page.VerticalOffset == 0 && festiveFilms.Count > 0 && prefs.Seasonal)
                Navigate(Tab.Home);
        }
        catch {/* An unavailable seasonal calendar should not block browsing. */}
    }
    string Celebration() => season switch
    {
        "christmas" => T("Giáng sinh", "Christmas"),
        "newyear" => T("Năm mới", "New Year"),
        "tet" => T("Tết nguyên đán", "Lunar New Year"),
        "valentine" => T("Valentine", "Valentine’s Day"),
        "midautumn" => T("Trung thu", "Mid-Autumn Festival"),
        "nationalday" => T("Quốc khánh", "National Day"),
        "hungkings" => T("Giỗ Tổ Hùng Vương", "Hùng Kings Festival"),
        "reunification" => T("Ngày thống nhất", "Reunification Day"),
        "halloween" => "Halloween",
        _ => ""
    };
    void NewYearLights()
    {
        // All paths, including the rocket's starting point, stay inside the
        // client area. WPF discards the layer on a resize or theme change.
        double width = Math.Max(0, ActualWidth - 50), height = Math.Max(0, ActualHeight - 75);
        if (width < 220 || height < 190) return;
        Brush[] colors = [ColorOf("#FFDFA0"), ColorOf("#FFAD84"), ColorOf("#E2F6FF")];
        int count = Motion.LightLoad ? 10 : 19, groups = Motion.LightLoad ? 2 : 3;
        var random = new Random(72);
        for (int g = 0; g < groups; g++)
        {
            double x = width * (g == 0 ? .26 : g == 1 ? .74 : .49), y = height * (.15 + .23 * random.NextDouble());
            var cycle = TimeSpan.FromSeconds(groups * (Motion.LightLoad ? 2.8 : 1.9));
            var delay = TimeSpan.FromSeconds(g * cycle.TotalSeconds / groups);
            for (int k = -1; k < count; k++)
            {
                bool rocket = k < 0;
                double angle = k * Math.Tau / count, radius = Math.Min(height * .14, 126) * (.44 + .56 * random.NextDouble());
                double start = rocket ? 0 : .78, end = rocket ? .81 : 1.62 + random.NextDouble() * .35;
                var drift = new TranslateTransform();
                var spark = new Ellipse { Width = rocket ? 2 : 3, Height = rocket ? 7 : 3, Fill = colors[(g + k + 1) % colors.Length], Opacity = 0, RenderTransform = drift };
                Canvas.SetLeft(spark, x); Canvas.SetTop(spark, y);
                ornaments.Children.Add(spark);
                void Run(System.Windows.Media.Animation.Animatable target, DependencyProperty dp, params (double At, double Value)[] keys)
                {
                    var anim = new DoubleAnimationUsingKeyFrames { BeginTime = delay, Duration = cycle, RepeatBehavior = RepeatBehavior.Forever };
                    foreach (var (at, value) in keys)
                        anim.KeyFrames.Add(new LinearDoubleKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(at))));
                    System.Windows.Media.Animation.Timeline.SetDesiredFrameRate(anim, Motion.LightLoad ? 20 : 30);
                    target.BeginAnimation(dp, anim);
                }
                if (!rocket) Run(drift, TranslateTransform.XProperty, (start, 0), (1.1, radius * Math.Cos(angle) * .65), (end, radius * Math.Cos(angle)));
                double dy = radius * Math.Sin(angle);
                if (rocket) Run(drift, TranslateTransform.YProperty, (0, height - y), (.45, (height - y) * .26), (end, 0));
                else Run(drift, TranslateTransform.YProperty, (start, 0), (1.1, dy * .65), (end, dy + 28));
                var fade = new DoubleAnimationUsingKeyFrames { BeginTime = delay, Duration = cycle, RepeatBehavior = RepeatBehavior.Forever };
                fade.KeyFrames.Add(new LinearDoubleKeyFrame(0, TimeSpan.FromSeconds(start)));
                fade.KeyFrames.Add(new LinearDoubleKeyFrame(.78, TimeSpan.FromSeconds(start + .09)));
                fade.KeyFrames.Add(new LinearDoubleKeyFrame(0, TimeSpan.FromSeconds(end)));
                System.Windows.Media.Animation.Timeline.SetDesiredFrameRate(fade, Motion.LightLoad ? 20 : 30);
                spark.BeginAnimation(OpacityProperty, fade);
            }
        }
    }
    void SeasonalEffects()
    {
        ornaments.Children.Clear();
        if (!prefs.Seasonal || Celebration() == "" || !SystemParameters.ClientAreaAnimation || !IsActive ||
            WindowState == WindowState.Minimized || Movie.IsVisible || tab is not (Tab.Music or Tab.Home or Tab.Library)) return;
        if (season == "newyear") { NewYearLights(); return; }
        var snow = season == "christmas";
        var color = season switch
        {
            "christmas" => light ? Brushes.SteelBlue : Brushes.White,
            "valentine" => Brushes.HotPink,
            "halloween" => Brushes.Orange,
            "tet" => Brushes.Coral,
            _ => Brushes.Gold
        };
        var random = new Random(94);
        for (int i = 0; i < (snow ? 48 : 24) / (Motion.LightLoad ? 4 : 1); i++)
        {
            double size = 2 + random.NextDouble() * 4;
            var drift = new TranslateTransform();
            var spark = new Ellipse { Width = size, Height = size, Opacity = .18 + .47 * random.NextDouble(), Fill = color, RenderTransform = drift };
            var speed = TimeSpan.FromSeconds(11 + random.NextDouble() * 19);
            Canvas.SetLeft(spark, random.NextDouble() * ActualWidth);
            ornaments.Children.Add(spark);
            drift.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(-12, ActualHeight + 12, speed)
            {
                RepeatBehavior = RepeatBehavior.Forever,
                BeginTime = -TimeSpan.FromSeconds(random.NextDouble() * speed.TotalSeconds)
            });
            drift.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(-14, 24, TimeSpan.FromSeconds(1.5 + random.NextDouble() * 3))
            {
                RepeatBehavior = RepeatBehavior.Forever,
                AutoReverse = true,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            });
        }
    }
}
