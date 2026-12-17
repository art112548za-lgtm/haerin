using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Shapes = System.Windows.Shapes;

namespace XoneUncrownedKings;

/// <summary>A cute cat-face sticker drawn in code (original doodle). Scales to any size.</summary>
public sealed class CatFace : Viewbox
{
    static Shapes.Polygon Poly(string pts, Brush fill, Brush? stroke) => new()
    {
        Points = PointCollection.Parse(pts), Fill = fill, Stroke = stroke,
        StrokeThickness = stroke == null ? 0 : 3, StrokeLineJoin = PenLineJoin.Round
    };

    static Shapes.Ellipse Dot(double x, double y, double w, double h, Brush fill, Brush? stroke = null, double t = 0)
    {
        var e = new Shapes.Ellipse { Width = w, Height = h, Fill = fill, Stroke = stroke, StrokeThickness = t };
        Canvas.SetLeft(e, x); Canvas.SetTop(e, y);
        return e;
    }

    static Shapes.Line Whisker(double x1, double y1, double x2, double y2, Brush stroke) => new()
    {
        X1 = x1, Y1 = y1, X2 = x2, Y2 = y2, Stroke = stroke, StrokeThickness = 1.6, Opacity = 0.7,
        StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
    };

    public CatFace()
    {
        Stretch = Stretch.Uniform;
        Brush white = Brushes.White;
        Brush deep = Decor.B("#FF2E8B3A");
        Brush pink = Decor.B("#FFFF9DBB");
        Brush ink = Decor.B("#FF28462E");

        var c = new Canvas { Width = 100, Height = 100 };
        c.Children.Add(Poly("14,42 20,6 48,26", white, deep));
        c.Children.Add(Poly("86,42 80,6 52,26", white, deep));
        c.Children.Add(Poly("22,34 24,16 38,26", pink, null));
        c.Children.Add(Poly("78,34 76,16 62,26", pink, null));
        c.Children.Add(Dot(7, 22, 86, 68, white, deep, 3));                       // head
        c.Children.Add(Dot(28, 50, 9, 12, ink));                                   // eyes
        c.Children.Add(Dot(63, 50, 9, 12, ink));
        c.Children.Add(Dot(31, 52, 3.4, 3.4, white));                              // eye shine
        c.Children.Add(Dot(66, 52, 3.4, 3.4, white));
        c.Children.Add(Dot(46.5, 62, 7, 5, pink));                                 // nose
        c.Children.Add(new Shapes.Path
        {
            Data = Geometry.Parse("M 50,67 Q 44,76 37,70 M 50,67 Q 56,76 63,70"),
            Stroke = deep, StrokeThickness = 2.2,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
        });
        c.Children.Add(Dot(15, 63, 13, 8, Decor.B("#80FFB3C7")));                  // cheeks
        c.Children.Add(Dot(72, 63, 13, 8, Decor.B("#80FFB3C7")));
        c.Children.Add(Whisker(16, 66, 2, 62, deep)); c.Children.Add(Whisker(16, 72, 2, 76, deep));
        c.Children.Add(Whisker(84, 66, 98, 62, deep)); c.Children.Add(Whisker(84, 72, 98, 76, deep));
        c.Children.Add(Poly("70,16 83,8 83,24", pink, Decor.B("#FFD66087")));      // bow
        c.Children.Add(Poly("70,16 57,8 57,24", pink, Decor.B("#FFD66087")));
        c.Children.Add(Dot(66, 12, 8, 8, Decor.B("#FFF07BA3")));
        Child = c;
    }
}
