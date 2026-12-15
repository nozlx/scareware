// Die App-Flut: Programme und Dateien scheinen sich endlos zu verdoppeln.
// Alles ist nur gemalt. Von den echten Verknüpfungen wird nur das Symbol gezeigt,
// nicht der Name. Es wird keine einzige Datei kopiert, angelegt oder verändert.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class AppFlood
{
    const int MaxIcons = 700;

    // Der Desktop mit allen bisher gemalten Symbolen (nur im Arbeitsspeicher)
    public readonly Bitmap Canvas;
    readonly List<Bitmap> icons = new List<Bitmap>();
    readonly List<string> names = new List<string>(); // nur gegen doppelte Symbole
    readonly Random random = new Random(13);
    readonly FakeExplorer explorer;
    int drawn;
    bool filesStamped;

    public AppFlood(Bitmap desktop)
    {
        Canvas = new Bitmap(desktop.Width, desktop.Height, PixelFormat.Format32bppPArgb);
        using (Graphics g = Graphics.FromImage(Canvas)) g.DrawImageUnscaled(desktop, 0, 0);

        explorer = new FakeExplorer(desktop.Height);
        LoadShortcuts(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
        LoadShortcuts(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory));
        LoadShortcuts(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                      "Microsoft\\Internet Explorer\\Quick Launch\\User Pinned\\TaskBar"));
        if (icons.Count == 0)
        {
            icons.Add(SystemIcons.Application.ToBitmap());
            icons.Add(SystemIcons.Shield.ToBitmap());
            icons.Add(SystemIcons.Error.ToBitmap());
        }
    }

    // Nur Verknüpfungen zu Programmen, keine privaten Dateien
    void LoadShortcuts(string folder)
    {
        string[] files;
        try { files = Directory.GetFiles(folder, "*.lnk"); }
        catch (Exception) { return; } // Ordner fehlt oder ist gesperrt: dann eben ohne
        foreach (string file in files)
        {
            string name = Path.GetFileNameWithoutExtension(file);
            if (icons.Count >= 40 || names.Contains(name)) continue;
            try
            {
                using (Icon icon = Icon.ExtractAssociatedIcon(file)) icons.Add(icon.ToBitmap());
                names.Add(name);
            }
            catch (Exception) { } // Symbol nicht lesbar: überspringen
        }
    }

    // Verdoppelt sich immer schneller: 1, 2, 4, 8 ...
    public static int IconCount(double t)
    {
        if (t < HorrorShow.Flood) return 0;
        double p = Math.Min(1, (t - HorrorShow.Flood) / (HorrorShow.Files - HorrorShow.Flood - 0.8));
        return (int)Math.Pow(MaxIcons, p);
    }

    public void Update(double t)
    {
        int count = IconCount(t);
        bool stamp = t >= HorrorShow.Popups && !filesStamped;
        if (count <= drawn && !stamp) return;

        int w = Canvas.Width, h = Canvas.Height;
        float s = h / 1080f;
        using (Graphics g = Graphics.FromImage(Canvas))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Font font = HorrorShow.Px("Segoe UI", 15 * s, FontStyle.Regular))
            using (StringFormat mid = HorrorShow.Centered())
            {
                mid.LineAlignment = StringAlignment.Near;
                mid.Trimming = StringTrimming.EllipsisCharacter;
                for (; drawn < count; drawn++) DrawIcon(g, w, h, s, font, mid);
            }
            if (stamp)
            {
                DrawFiles(g, w, h, HorrorShow.Popups);
                filesStamped = true;
            }
        }
    }

    void DrawIcon(Graphics g, int w, int h, float s, Font font, StringFormat mid)
    {
        // Wie auf dem Desktop im Raster, später liegt alles wild übereinander
        float cw = 100 * s, ch = 104 * s;
        float x = random.Next((int)(w / cw)) * cw, y = random.Next((int)(h / ch)) * ch;
        if (drawn > 200)
        {
            x += (float)(random.NextDouble() - 0.5) * cw;
            y += (float)(random.NextDouble() - 0.5) * ch;
        }
        // Am Anfang vermehrt sich erst eine App, dann machen alle mit
        int app = drawn < 8 ? 0 : random.Next(icons.Count);
        string label = "Kopie (" + (drawn + 1) + ")";

        g.DrawImage(icons[app], x + 26 * s, y + 6 * s, 48 * s, 48 * s);
        RectangleF box = new RectangleF(x + 2 * s, y + 57 * s, cw - 4 * s, 42 * s);
        RectangleF shadow = box;
        shadow.Offset(1.5f * s, 1.5f * s);
        g.DrawString(label, font, Brushes.Black, shadow, mid);
        g.DrawString(label, font, Brushes.White, box, mid);
    }

    public void DrawFiles(Graphics g, int w, int h, double t)
    {
        explorer.Draw(g, w, h, Math.Min(1, (t - HorrorShow.Files) / (HorrorShow.Popups - HorrorShow.Files)));
    }
}
