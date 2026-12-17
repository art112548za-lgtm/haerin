using System.Media;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace XoneUncrownedKings;

public enum SfxWave { Square, Triangle, Sine, Bell }

public readonly record struct SfxStep(double F0, double F1, int Ms, SfxWave Wave, double Amp, double Decay, double Duty, int Crush);

/// <summary>Small synthesizer: builds cute / 8-bit sound effects in memory (no sound files needed).</summary>
public static class Sfx
{
    const int Rate = 22050;
    static readonly double[] Master = { 0.28, 0.5, 0.85 };      // quiet / normal / loud
    static readonly Dictionary<string, byte[]> Cache = new();
    static SoundPlayer? _player;

    public static void Play(string? name)
    {
        if (name == null) return;
        var st = AppState.Current;
        if (st.SoundStyle == "off") return;
        try
        {
            string key = $"{st.SoundStyle}|{st.SoundVolume}|{name}";
            if (!Cache.TryGetValue(key, out var wav))
            {
                wav = Build(st.SoundStyle, name, st.SoundVolume);
                if (wav.Length == 0) return;
                Cache[key] = wav;
            }
            var player = new SoundPlayer(new MemoryStream(wav));
            _player = player;       // keep a reference while it plays
            player.Play();
        }
        catch { }
    }

    /// <summary>Class-wide handler: every Button / CheckBox / RadioButton in the app makes a sound.</summary>
    public static void OnButtonClick(object sender, RoutedEventArgs e)
    {
        switch (sender)
        {
            case CheckBox cb:
                Play(cb.IsChecked == true ? "on" : "off");
                break;
            case RadioButton:
                Play("nav");
                break;
            case Button b when ReferenceEquals(b.Style, Application.Current?.TryFindResource("PrimaryButton")):
                Play("confirm");
                break;
            default:
                Play("click");
                break;
        }
    }

    static byte[] Build(string style, string name, int volume)
    {
        var table = style == "8bit" ? SfxData.EightBit : SfxData.Cute;
        if (!table.TryGetValue(name, out var steps)) return Array.Empty<byte>();

        double master = Master[Math.Clamp(volume, 0, Master.Length - 1)];
        var samples = new List<short>();

        foreach (var st in steps)
        {
            int n = Rate * st.Ms / 1000;
            if (st.F0 <= 0)                      // rest
            {
                for (int i = 0; i < n; i++) samples.Add(0);
                continue;
            }

            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / n;
                double f = st.F0 + (st.F1 - st.F0) * t;
                phase += f / Rate;
                phase -= Math.Floor(phase);
                double p = phase;

                double v = st.Wave switch
                {
                    SfxWave.Square => p < st.Duty ? 1.0 : -1.0,
                    SfxWave.Triangle => 4 * Math.Abs(p - 0.5) - 1,
                    SfxWave.Sine => Math.Sin(2 * Math.PI * p),
                    _ => (Math.Sin(2 * Math.PI * p) + 0.35 * Math.Sin(4 * Math.PI * p) + 0.15 * Math.Sin(6 * Math.PI * p)) / 1.3,
                };
                if (st.Crush > 0) v = Math.Round(v * st.Crush) / st.Crush;     // lo-fi "8-bit" steps

                double env = Math.Min(1.0, i / (Rate * 0.002)) * Math.Min(1.0, (n - i) / (Rate * 0.010));
                if (st.Decay > 0) env *= Math.Exp(-st.Decay * t);

                double x = Math.Clamp(v * env * st.Amp * master, -1.0, 1.0);
                samples.Add((short)(x * 32767));
            }
        }

        int dataLen = samples.Count * 2;
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        w.Write(Encoding.ASCII.GetBytes("RIFF"));
        w.Write(36 + dataLen);
        w.Write(Encoding.ASCII.GetBytes("WAVE"));
        w.Write(Encoding.ASCII.GetBytes("fmt "));
        w.Write(16);
        w.Write((short)1);            // PCM
        w.Write((short)1);            // mono
        w.Write(Rate);
        w.Write(Rate * 2);
        w.Write((short)2);
        w.Write((short)16);
        w.Write(Encoding.ASCII.GetBytes("data"));
        w.Write(dataLen);
        foreach (var s in samples) w.Write(s);
        w.Flush();
        return ms.ToArray();
    }
}
