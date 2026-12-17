using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace XoneUncrownedKings;

/// <summary>One polaroid-style frame that cross-fades between photos.</summary>
public sealed class PhotoFrame : Border
{
    readonly Border _back = new() { CornerRadius = new CornerRadius(10) };
    readonly Border _front = new() { CornerRadius = new CornerRadius(10), Opacity = 0 };

    public PhotoFrame(double w, double h, double angle)
    {
        Width = w; Height = h;
        Background = Brushes.White;
        CornerRadius = new CornerRadius(14);
        Padding = new Thickness(5);
        BorderBrush = Decor.B("#FFCBE6BF");
        BorderThickness = new Thickness(1.5);
        RenderTransformOrigin = new Point(0.5, 0.5);
        var tg = new TransformGroup();
        tg.Children.Add(new RotateTransform(angle));
        tg.Children.Add(Bob);
        RenderTransform = tg;
        Effect = new DropShadowEffect { Color = Color.FromRgb(0x4A, 0x7A, 0x45), BlurRadius = 14, ShadowDepth = 3, Opacity = 0.30 };
        var g = new Grid();
        g.Children.Add(_back);
        g.Children.Add(_front);
        Child = g;
    }

    public TranslateTransform Bob { get; } = new();

    public void Show(ImageSource src)
    {
        _back.Background = PhotoStore.MakeBrush(src);
        _front.BeginAnimation(OpacityProperty, null);
        _front.Opacity = 0;
    }

    public void Fade(ImageSource src)
    {
        _front.Background = PhotoStore.MakeBrush(src);
        var a = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(700));
        a.Completed += (_, _) =>
        {
            _back.Background = _front.Background;
            _front.BeginAnimation(OpacityProperty, null);
            _front.Opacity = 0;
        };
        _front.BeginAnimation(OpacityProperty, a);
    }
}

/// <summary>Two floating photo frames with tape and stickers, shown on the Dashboard banner.</summary>
public sealed class PhotoFrames : Grid
{
    readonly PhotoFrame _main = new(114, 136, -5);
    readonly PhotoFrame _second = new(80, 96, 8);
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(4.5) };
    List<ImageSource> _imgs = new();
    int _i;
    bool _animated;

    public PhotoFrames()
    {
        IsHitTestVisible = false;
        Width = 300; Height = 156;
        HorizontalAlignment = HorizontalAlignment.Right;
        Visibility = Visibility.Collapsed;

        _second.HorizontalAlignment = HorizontalAlignment.Right;
        _second.VerticalAlignment = VerticalAlignment.Bottom;
        _second.Margin = new Thickness(0, 0, 132, 10);
        Children.Add(_second);

        _main.HorizontalAlignment = HorizontalAlignment.Right;
        _main.VerticalAlignment = VerticalAlignment.Center;
        _main.Margin = new Thickness(0, 0, 26, 0);
        Children.Add(_main);

        var tape = new Border
        {
            Width = 44, Height = 14, Background = Decor.B("#B0FFC4D8"),
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 4, 62, 0), RenderTransform = new RotateTransform(-9), CornerRadius = new CornerRadius(3)
        };
        Children.Add(tape);

        var heart = Decor.Heart(26, "#FFFF9DBB", "#FFD66087");
        heart.HorizontalAlignment = HorizontalAlignment.Right; heart.VerticalAlignment = VerticalAlignment.Bottom;
        heart.Margin = new Thickness(0, 0, 8, 6);
        Children.Add(heart);
        var star = Decor.Star(24);
        star.HorizontalAlignment = HorizontalAlignment.Right; star.VerticalAlignment = VerticalAlignment.Top;
        star.Margin = new Thickness(0, 2, 6, 0);
        Children.Add(star);

        _timer.Tick += (_, _) => Next();
        PhotoStore.Changed += Reload;
        Loaded += (_, _) => Reload();
    }

    public void Reload()
    {
        _imgs = PhotoStore.Files()
            .Select(f => PhotoStore.Load(f, 420))
            .Where(i => i != null)
            .Cast<ImageSource>()
            .ToList();
        _i = 0;
        Visibility = _imgs.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        if (_imgs.Count == 0) return;

        _main.Show(_imgs[0]);
        _second.Visibility = _imgs.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        if (_imgs.Count > 1) _second.Show(_imgs[1]);

        if (!_animated)
        {
            _animated = true;
            var sine = new SineEase { EasingMode = EasingMode.EaseInOut };
            _main.Bob.BeginAnimation(TranslateTransform.YProperty,
                new DoubleAnimation(-4, 4, TimeSpan.FromSeconds(2.2)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = sine });
            _second.Bob.BeginAnimation(TranslateTransform.YProperty,
                new DoubleAnimation(3, -3, TimeSpan.FromSeconds(1.8)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = sine });
        }
    }

    void Next()
    {
        if (_imgs.Count < 2) return;
        _i = (_i + 1) % _imgs.Count;
        _main.Fade(_imgs[_i]);
        _second.Fade(_imgs[(_i + 1) % _imgs.Count]);
    }

    public void SetPlaying(bool play)
    {
        if (play && _imgs.Count > 1) _timer.Start(); else _timer.Stop();
    }
}
