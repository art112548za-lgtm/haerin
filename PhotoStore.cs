using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace XoneUncrownedKings;

/// <summary>The user's own photos. They are copied to this PC only (%AppData%) and never uploaded.</summary>
public static class PhotoStore
{
    public const int Max = 12;
    static readonly string[] Exts = { ".jpg", ".jpeg", ".png", ".bmp" };

    public static event Action? Changed;
    public static string Dir => Path.Combine(Logger.DataDir, "photos");

    public static List<string> Files()
    {
        try
        {
            if (!Directory.Exists(Dir)) return new List<string>();
            return Directory.GetFiles(Dir)
                .Where(f => Exts.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f).ToList();
        }
        catch { return new List<string>(); }
    }

    public static BitmapImage? Load(string path, int decodeWidth)
    {
        try
        {
            var bi = new BitmapImage();
            bi.BeginInit();
            bi.CacheOption = BitmapCacheOption.OnLoad;
            bi.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
            bi.DecodePixelWidth = decodeWidth;
            bi.UriSource = new Uri(path);
            bi.EndInit();
            bi.Freeze();
            return bi;
        }
        catch { return null; }
    }

    public static (int Added, int Skipped) Add(IEnumerable<string> sources)
    {
        int added = 0, skipped = 0;
        Directory.CreateDirectory(Dir);
        int existing = Files().Count;
        foreach (var src in sources)
        {
            try
            {
                var ext = Path.GetExtension(src).ToLowerInvariant();
                if (existing + added >= Max || !Exts.Contains(ext) || new FileInfo(src).Length > (25L << 20) || Load(src, 64) == null)
                {
                    skipped++;
                    continue;
                }
                File.Copy(src, Path.Combine(Dir, $"photo_{DateTime.Now.Ticks}_{added}{ext}"), true);
                added++;
            }
            catch { skipped++; }
        }
        if (added > 0) Changed?.Invoke();
        return (added, skipped);
    }

    public static void Clear()
    {
        try
        {
            if (Directory.Exists(Dir))
                foreach (var f in Directory.GetFiles(Dir)) { try { File.Delete(f); } catch { } }
        }
        catch { }
        Changed?.Invoke();
    }

    public static void NotifyChanged() => Changed?.Invoke();

    public static AlignmentY Focus => AppState.Current.PhotoFocus == "center" ? AlignmentY.Center : AlignmentY.Top;

    public static ImageBrush MakeBrush(ImageSource src) => new(src)
    {
        Stretch = Stretch.UniformToFill,
        AlignmentX = AlignmentX.Center,
        AlignmentY = Focus
    };
}
