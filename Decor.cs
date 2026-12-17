using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace XoneUncrownedKings;

/// <summary>Cute sticker shapes (hearts, stars, daisies, sparkles) drawn in code. All original artwork.</summary>
public static class Decor
{
    public const string HeartData =
        "M 50,88 C 14,62 0,40 0,24 C 0,8 12,0 26,0 C 38,0 47,7 50,16 C 53,7 62,0 74,0 C 88,0 100,8 100,24 C 100,40 86,62 50,88 Z";

    public static Brush B(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;

    public static FrameworkElement Heart(double size, string fill, string stroke = "#FF2E8B3A") =>
        new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse(HeartData), Stretch = Stretch.Fill,
            Width = size, Height = size * 0.88,
            Fill = B(fill), Stroke = B(stroke), StrokeThickness = Math.Max(1.5, size / 14),
            StrokeLineJoin = PenLineJoin.Round
        };

    static PointCollection StarPoints(double size, int tips, double inner)
    {
        var pts = new PointCollection();
        for (int i = 0; i < tips * 2; i++)
        {
            double r = (i % 2 == 0 ? 1.0 : inner) * size / 2;
            double a = i * Math.PI / tips - Math.PI / 2;
            pts.Add(new Point(size / 2 + Math.Cos(a) * r, size / 2 + Math.Sin(a) * r));
        }
        return pts;
    }

    public static FrameworkElement Star(double size, string fill = "#FFFFD84D", string stroke = "#FFEBB428") =>
        new System.Windows.Shapes.Polygon
        {
            Points = StarPoints(size, 5, 0.45), Width = size, Height = size,
            Fill = B(fill), Stroke = B(stroke), StrokeThickness = 1.6, StrokeLineJoin = PenLineJoin.Round
        };

    public static FrameworkElement Sparkle(double size) =>
        new System.Windows.Shapes.Polygon
        {
            Points = StarPoints(size, 4, 0.28), Width = size, Height = size,
            Fill = B("#FFFFFFFF"), Stroke = B("#FF96D782"), StrokeThickness = 1.2, StrokeLineJoin = PenLineJoin.Round
        };

    public static FrameworkElement Daisy(double size)
    {
        var g = new Grid { Width = size, Height = size };
        for (int i = 0; i < 8; i++)
        {
            g.Children.Add(new System.Windows.Shapes.Ellipse
            {
                Width = size * 0.34, Height = size * 0.5,
                VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Center,
                Fill = Brushes.White, Stroke = B("#FFBEE1B4"), StrokeThickness = 1.2,
                RenderTransformOrigin = new Point(0.5, 1.0),
                RenderTransform = new RotateTransform(i * 45)
            });
        }
        g.Children.Add(new System.Windows.Shapes.Ellipse
        {
            Width = size * 0.3, Height = size * 0.3,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            Fill = B("#FFFFD84D"), Stroke = B("#FFEBB428"), StrokeThickness = 1.2
        });
        return g;
    }
}
