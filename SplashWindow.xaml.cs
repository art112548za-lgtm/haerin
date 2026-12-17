using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace XoneUncrownedKings;

public partial class SplashWindow : Window
{
    const double TrackWidth = 476;   // inner width of the progress pill

    public static readonly DependencyProperty ProgressProperty =
        DependencyProperty.Register(nameof(Progress), typeof(double), typeof(SplashWindow), new PropertyMetadata(0.0, OnProgress));

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    static void OnProgress(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var w = (SplashWindow)d;
        double v = Math.Clamp((double)e.NewValue, 0, 1);
        w.Fill.Width = Math.Max(0, (TrackWidth - 4) * v);
        w.MarkerMove.X = (TrackWidth - 24) * v;
        w.Pct.Text = $"{(int)Math.Round(v * 100)}%";
        w.Waves.Target = v;
    }

    readonly List<FrameworkElement> _letters = new();

    public SplashWindow()
    {
        InitializeComponent();
        BuildHeart();
        BuildTitle();
        BuildDecor();
        BuildMarker();
        Loaded += (_, _) => PlayIntro();
    }

    static TimeSpan Ms(double ms) => TimeSpan.FromMilliseconds(ms);

    // ---------------- building the pieces ----------------

    void BuildHeart()
    {
        var geo = Geometry.Parse(Decor.HeartData);
        ImageSource? img = null;
        var files = PhotoStore.Files();
        if (files.Count > 0) img = PhotoStore.Load(files[new Random().Next(files.Count)], 360);

        // outer green rim, then white rim + photo
        HeartHost.Children.Add(new System.Windows.Shapes.Path
        {
            Data = geo, Stretch = Stretch.Fill, Width = 150, Height = 132,
            Stroke = Decor.B("#FF5BC236"), StrokeThickness = 13, StrokeLineJoin = PenLineJoin.Round
        });
        Brush fill = img != null ? PhotoStore.MakeBrush(img) : (Brush)FindResource("AccentGradient");
        HeartHost.Children.Add(new System.Windows.Shapes.Path
        {
            Data = geo, Stretch = Stretch.Fill, Width = 150, Height = 132,
            Fill = fill, Stroke = Brushes.White, StrokeThickness = 7, StrokeLineJoin = PenLineJoin.Round
        });
        if (img == null)
        {
            HeartHost.Children.Add(new CatFace
            {
                Width = 84, Height = 84,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 4, 0, 0)
            });
        }
    }

    FrameworkElement MakeLetter(string ch)
    {
        var tf = new Typeface(new FontFamily("Segoe UI Black"), FontStyles.Normal, FontWeights.Black, FontStretches.Normal);
        var ft = new FormattedText(ch, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 60, Brushes.Black,
            VisualTreeHelper.GetDpi(this).PixelsPerDip);
        var geo = ft.BuildGeometry(new Point(0, 0));
        var g = new Grid { Width = ft.Width + 16, Height = ft.Height + 10, Margin = new Thickness(1, 0, 1, 0) };
        var offset = new Thickness(8, 5, 0, 0);
        g.Children.Add(new System.Windows.Shapes.Path
        {
            Data = geo, Fill = Brushes.White, Stroke = Brushes.White, StrokeThickness = 13, StrokeLineJoin = PenLineJoin.Round,
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = offset
        });
        g.Children.Add(new System.Windows.Shapes.Path
        {
            Data = geo, Fill = (Brush)FindResource("AccentGradient"), Stroke = Decor.B("#FF2E8B3A"), StrokeThickness = 3.5,
            StrokeLineJoin = PenLineJoin.Round,
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = offset
        });
        g.Effect = new DropShadowEffect { Color = Color.FromRgb(0x4A, 0x9A, 0x40), BlurRadius = 8, ShadowDepth = 3, Opacity = 0.45 };
        return g;
    }

    void BuildTitle()
    {
        foreach (var c in new[] { "H", "A", "E", "R", "I", "N" })
        {
            var el = MakeLetter(c);
            el.Opacity = 0;
            _letters.Add(el);
            TitleHost.Children.Add(el);
        }
    }

    void BuildMarker()
    {
        var h = Decor.Heart(18, "#FFFF9DBB", "#FFD66087");
        h.HorizontalAlignment = HorizontalAlignment.Center;
        h.VerticalAlignment = VerticalAlignment.Center;
        Marker.Children.Add(h);
    }

    void BuildDecor()
    {
        var rnd = new Random(12);
        double W = 596, H = 356;
        for (int i = 0; i < 18; i++)
        {
            FrameworkElement el;
            double size;
            switch (i % 4)
            {
                case 0: size = rnd.Next(34, 52); el = Decor.Daisy(size); break;
                case 1:
                    size = rnd.Next(22, 32);
                    el = i % 8 == 1 ? Decor.Heart(size, "#FF7DDA58") : Decor.Heart(size, "#FFFF9DBB", "#FFD66087");
                    break;
                case 2: size = rnd.Next(18, 26); el = Decor.Star(size); break;
                default: size = rnd.Next(14, 20); el = Decor.Sparkle(size); break;
            }

            double x, y;
            int tries = 0;
            do
            {
                x = rnd.NextDouble() * (W - size);
                y = rnd.NextDouble() * (H - size);
                tries++;
            } while (tries < 25 && x > 160 && x < 410 && y < 255);

            Canvas.SetLeft(el, x);
            Canvas.SetTop(el, y);
            el.RenderTransformOrigin = new Point(0.5, 0.5);
            var scale = new ScaleTransform(0, 0);
            var rot = new RotateTransform();
            var bob = new TranslateTransform();
            var tg = new TransformGroup();
            tg.Children.Add(scale); tg.Children.Add(rot); tg.Children.Add(bob);
            el.RenderTransform = tg;
            DecorLayer.Children.Add(el);

            var begin = Ms(250 + i * 70);
            var back = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.8 };
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0, 1, Ms(520)) { BeginTime = begin, EasingFunction = back });
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0, 1, Ms(520)) { BeginTime = begin, EasingFunction = back });
            bob.BeginAnimation(TranslateTransform.YProperty,
                new DoubleAnimation(-7, 7, Ms(1500 + rnd.Next(1200)))
                {
                    BeginTime = begin, AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever,
                    EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
                });
            if (i % 4 == 0 || i % 4 == 2)
                rot.BeginAnimation(RotateTransform.AngleProperty,
                    new DoubleAnimation(0, i % 8 < 4 ? 360 : -360, Ms(14000 + rnd.Next(8000))) { RepeatBehavior = RepeatBehavior.Forever });
        }
    }

    // ---------------- animation ----------------

    void PlayIntro()
    {
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var spring = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.7 };

        Sfx.Play("startup");
        Opacity = 0;
        BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, Ms(350)));
        CardScale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.92, 1, Ms(560)) { EasingFunction = spring });
        CardScale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.92, 1, Ms(560)) { EasingFunction = spring });

        // heart pops in, then keeps a gentle heartbeat
        HeartScale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.2, 1, Ms(700)) { BeginTime = Ms(200), EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 1.1 } });
        HeartScale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.2, 1, Ms(700)) { BeginTime = Ms(200), EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 1.1 } });
        var beat = new DoubleAnimation(1, 1.06, Ms(650))
        {
            BeginTime = Ms(1100), AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };
        HeartScale.BeginAnimation(ScaleTransform.ScaleXProperty, beat, HandoffBehavior.Compose);
        HeartScale.BeginAnimation(ScaleTransform.ScaleYProperty, beat, HandoffBehavior.Compose);

        // letters bounce in one after another, then ripple like a wave
        for (int i = 0; i < _letters.Count; i++)
        {
            var intro = new TranslateTransform(0, 26);
            var bob = new TranslateTransform();
            var group = new TransformGroup();
            group.Children.Add(intro);
            group.Children.Add(bob);
            _letters[i].RenderTransform = group;

            var begin = Ms(700 + i * 120);
            _letters[i].BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, Ms(300)) { BeginTime = begin });
            intro.BeginAnimation(TranslateTransform.YProperty,
                new DoubleAnimation(26, 0, Ms(650)) { BeginTime = begin, EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 1.0 } });
            bob.BeginAnimation(TranslateTransform.YProperty,
                new DoubleAnimation(0, -7, Ms(900))
                {
                    BeginTime = Ms(1800 + i * 150), AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever,
                    EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
                });
        }

        SubPill.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, Ms(500)) { BeginTime = Ms(1300) });
    }

    /// <summary>Smoothly moves the bar and waves to <paramref name="fraction"/> (0..1) and shows a status line.</summary>
    public void SetProgress(double fraction, string status)
    {
        BeginAnimation(ProgressProperty,
            new DoubleAnimation(Math.Clamp(fraction, 0, 1), Ms(420)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });

        var fadeOut = new DoubleAnimation(0, Ms(120));
        fadeOut.Completed += (_, _) =>
        {
            Status.Text = status;
            Status.BeginAnimation(OpacityProperty, new DoubleAnimation(1, Ms(220)));
        };
        Status.BeginAnimation(OpacityProperty, fadeOut);
    }

    /// <summary>Fades the splash out with a soft zoom, then closes it.</summary>
    public Task CloseAsync()
    {
        var tcs = new TaskCompletionSource();
        var ease = new CubicEase { EasingMode = EasingMode.EaseIn };
        CardScale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, 1.07, Ms(380)) { EasingFunction = ease });
        CardScale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, 1.07, Ms(380)) { EasingFunction = ease });
        var fade = new DoubleAnimation(1, 0, Ms(380)) { EasingFunction = ease };
        fade.Completed += (_, _) =>
        {
            Close();
            tcs.TrySetResult();
        };
        BeginAnimation(OpacityProperty, fade);
        return tcs.Task;
    }
}
