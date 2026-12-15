// Die Show: Szenen, Bildeffekte, Gesicht und Ton.
// Alles hier wird nur gemalt oder abgespielt. Es werden keine Dateien verändert.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Einstellungen für die Bildstörung einer Szene
class Fx
{
    public double Wave, Tear, Melt, Blocks, Fry = 1;
    public int Shift, Noise;
    public bool Invert;
}

class HorrorShow
{
    // Zeitplan in Sekunden
    public const double Flood = 1.5, Files = 12, Popups = 21, Hang = 29, Melt = 31, Crash = 43,
                        Terminal = 46, Dark = 57, Scare = 60.5, Reveal = 64, End = 84;
    const int MaxPopups = 22, H = 540, Cell = 36;

    static readonly string[] PopupTexts =
    {
        "Virus gefunden: 1", "Virus gefunden: 666", "Wer hat das angeklickt?",
        "Antivirus ist weggelaufen", "Ich sehe dich.", "Zu spät.",
        "Systemfehler 0x00BUH", "Nicht umdrehen."
    };

    static readonly string[] FakeFiles =
    {
        "C:\\Wichtig\\hausaufgaben_final_FINAL.docx", "C:\\Spiele\\alle_spielstaende.sav",
        "C:\\Bilder\\peinliches_selfie.png", "C:\\Videos\\naechstes_video.mp4",
        "C:\\System\\maus.exe", "C:\\System\\tastatur.exe", "C:\\System\\hoffnung.dll",
        "C:\\YouTube\\abonnenten.db", "C:\\Geheim\\suchverlauf.txt", "C:\\System\\windows.exe"
    };

    readonly AppFlood flood;
    readonly Bitmap smallDesktop, small, face;
    bool smallReady;
    readonly int W;
    readonly int[] src, dst;
    uint noise = 2463534242;

    public HorrorShow(Bitmap desktop)
    {
        flood = new AppFlood(desktop);
        // Die Störungen laufen in halber Auflösung: schnell genug und sieht nach alter Videokassette aus.
        W = Math.Max(Cell, H * desktop.Width / desktop.Height);
        src = new int[W * H];
        dst = new int[W * H];
        small = new Bitmap(W, H, PixelFormat.Format32bppRgb);
        smallDesktop = new Bitmap(W, H, PixelFormat.Format32bppRgb);
        face = LoadOwnMonster() ?? Monster.Create(540);
    }

    // Wer ein eigenes Bild will, legt es als monster.png neben die EXE.
    static Bitmap LoadOwnMonster()
    {
        string path = Path.Combine(Application.StartupPath, "monster.png");
        if (!File.Exists(path)) return null;
        try
        {
            using (Image img = Image.FromFile(path)) return new Bitmap(img);
        }
        catch (Exception) { return null; } // kaputtes Bild: eingebautes Gesicht nehmen
    }

    public static int PopupCount(double t)
    {
        if (t < Popups) return 0;
        double x = (t - Popups) / (Hang - Popups);
        return Math.Min(MaxPopups, 1 + (int)(x * x * MaxPopups));
    }

    public void Draw(Graphics g, int w, int h, double t)
    {
        float s = h / 1080f;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        flood.Update(t);
        if (t < Melt)
        {
            g.DrawImageUnscaled(flood.Canvas, 0, 0);
            if (t >= Files && t < Popups) flood.DrawFiles(g, w, h, t);
            DrawPopups(g, w, h, s, t);
            if (t >= Hang) DrawHang(g, w, h, s);
            return;
        }
        if (t >= Reveal) { DrawReveal(g, w, h, s); return; }
        if (!smallReady)
        {
            using (Graphics sg = Graphics.FromImage(smallDesktop)) sg.DrawImage(flood.Canvas, 0, 0, W, H);
            smallReady = true;
        }

        Fx fx;
        using (Graphics sg = Graphics.FromImage(small))
        {
            sg.SmoothingMode = SmoothingMode.AntiAlias;
            sg.InterpolationMode = InterpolationMode.NearestNeighbor; // schnell, sonst ruckelt es
            if (t < Crash) fx = SceneMelt(sg, t);
            else if (t < Terminal) fx = SceneCrash(sg, t - Crash);
            else if (t < Dark) fx = SceneTerminal(sg, t - Terminal);
            else if (t < Scare) fx = SceneDark(sg, t - Dark);
            else fx = SceneScare(sg, t - Scare);
        }
        Distort(t, fx);

        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.CompositingMode = CompositingMode.SourceCopy;
        g.DrawImage(small, new Rectangle(0, 0, w, h), new Rectangle(0, 0, W, H), GraphicsUnit.Pixel);
    }

    // ---------- Szenen ----------

    static void DrawHang(Graphics g, int w, int h, float s)
    {
        using (SolidBrush pale = new SolidBrush(Color.FromArgb(125, 255, 255, 255)))
            g.FillRectangle(pale, 0, 0, w, h);
        using (Font f = Px("Segoe UI", 40 * s, FontStyle.Regular))
        using (StringFormat mid = Centered())
        {
            RectangleF box = new RectangleF(w / 2f - 380 * s, h / 2f - 60 * s, 760 * s, 120 * s);
            g.FillRectangle(Brushes.White, box);
            g.DrawString("Dein PC (Keine Rückmeldung)", f, Brushes.Black, box, mid);
        }
    }

    Fx SceneMelt(Graphics g, double t)
    {
        double p = (t - Melt) / (Crash - Melt);
        g.DrawImageUnscaled(smallDesktop, 0, 0);
        DrawPopups(g, W, H, 0.5f, t);

        // Fehler-Symbole ziehen Spuren über den Bildschirm
        int trail = 8 + (int)(p * 34);
        for (int k = 0; k < 3; k++)
            for (int i = trail; i >= 0; i--)
            {
                double a = t * (1.1 + k * 0.23) - i * 0.045 + k * 2.1;
                DrawErrorIcon(g, (float)(W * (0.5 + 0.44 * Math.Sin(a * 1.3))),
                                 (float)(H * (0.5 + 0.42 * Math.Sin(a * 1.9 + k))), 30);
            }

        // Bildschirm im Bildschirm im Bildschirm
        if (p > 0.45)
        {
            float f = 1;
            for (int i = 1; i <= 8; i++)
            {
                f *= 0.8f;
                float ox = (float)Math.Sin(t * 1.7 + i * 0.5) * 9 * i, oy = (float)Math.Cos(t * 1.4 + i * 0.5) * 6 * i;
                g.DrawImage(smallDesktop, W * (1 - f) / 2 + ox, H * (1 - f) / 2 + oy, W * f, H * f);
            }
        }

        Fx fx = new Fx();
        fx.Wave = 4 + p * 46;
        fx.Tear = 0.15 + p * 0.3;
        fx.Melt = p * p * 260;
        fx.Blocks = p * 0.2;
        fx.Shift = 3 + (int)(p * 13);
        fx.Noise = 15 + (int)(p * 70);
        fx.Fry = 1 + p * 1.1;
        fx.Invert = Slow(t, 0.8);
        return fx;
    }

    Fx SceneCrash(Graphics g, double t)
    {
        g.Clear(Color.FromArgb(0, 70, 170));
        using (Font big = Px("Segoe UI", 110, FontStyle.Regular))
        using (Font mid = Px("Segoe UI", 25, FontStyle.Regular))
        {
            g.DrawString(":(", big, Brushes.White, 70, 50);
            g.DrawString("Dein PC ist jetzt leider Matsch.\nWir kratzen nur noch die Reste zusammen.\n\n" +
                         Math.Min(666, (int)(t * 240)) + " % zerstört", mid, Brushes.White, 85, 235);
        }
        Fx fx = new Fx();
        fx.Wave = 3; fx.Tear = 0.08 + t * 0.08; fx.Blocks = t * 0.05; fx.Shift = 5; fx.Noise = 45; fx.Fry = 1.3;
        return fx;
    }

    Fx SceneTerminal(Graphics g, double t)
    {
        double length = Dark - Terminal, p = Math.Min(1, t / (length - 1.5));
        g.Clear(Color.Black);

        // Das Gesicht blitzt genau einmal kurz auf
        bool peek = t > 6.8 && t < 7.0;
        if (peek) DrawFace(g, W / 2f, H / 2f, H * 1.1f, H * 1.1f, 0.6f);

        using (Font big = Px("Consolas", 27, FontStyle.Bold))
        using (Font font = Px("Consolas", 14, FontStyle.Bold))
        {
            g.DrawString("DEIN PC GEHÖRT JETZT MIR", big, Brushes.Red, 35, 25);
            int lines = (int)(t * (6 + t * 2)), visible = 20;
            for (int i = Math.Max(0, lines - visible), row = 0; i < lines; i++, row++)
                g.DrawString("> lösche " + FakeFiles[i % FakeFiles.Length] + " ... OK",
                             font, Brushes.LimeGreen, 35, 78 + row * 18);
            g.FillRectangle(Brushes.DarkRed, 35, H - 65, (float)((W - 70) * p), 24);
            g.DrawRectangle(Pens.Red, 35, H - 65, W - 70, 24);
            g.DrawString((int)(p * 100) + " % gelöscht", font, Brushes.White, 42, H - 61);
        }
        Fx fx = new Fx();
        fx.Wave = 1 + p * 5; fx.Tear = 0.05 + p * 0.3; fx.Blocks = p * 0.1;
        fx.Shift = 2 + (int)(p * 6); fx.Noise = 40;
        return fx;
    }

    Fx SceneDark(Graphics g, double t)
    {
        g.Clear(Color.Black);
        // Das Gesicht kommt ganz langsam aus dem Rauschen
        if (t > 1.2)
        {
            float a = (float)((t - 1.2) / (Scare - Dark - 1.2));
            DrawFace(g, W / 2f, H * 0.46f, H * (0.3f + 0.1f * a), H * (0.3f + 0.1f * a), 0.55f * a);
        }
        using (Font f = Px("Consolas", 19, FontStyle.Regular))
        using (StringFormat mid = Centered())
            if (t > 0.6)
                g.DrawString(t < 2.2 ? "bist du noch da?" : "ich sehe dich.", f, Brushes.Gray,
                             new RectangleF(0, H * 0.75f, W, 60), mid);
        Fx fx = new Fx();
        fx.Wave = 1; fx.Tear = 0.04; fx.Shift = 2; fx.Noise = 50;
        return fx;
    }

    Fx SceneScare(Graphics g, double t)
    {
        g.Clear(Color.Black);
        Random r = new Random((int)(t * 24));
        double jump = Math.Min(1, t / 0.12);
        float size = (float)(H * (0.4 + 0.65 * jump + 0.09 * t));
        // Das Gesicht zuckt und zieht sich unnatürlich in die Länge
        float stretchX = 1 + (float)(r.NextDouble() - 0.4) * 0.28f;
        float stretchY = 1 + (float)(r.NextDouble() - 0.5) * 0.1f;
        DrawFace(g, W / 2f + (float)(r.NextDouble() - 0.5) * 50, H * 0.5f + (float)(r.NextDouble() - 0.5) * 24,
                 size * stretchX, size * stretchY, 1);
        Fx fx = new Fx();
        fx.Wave = 2 + t * 3; fx.Tear = 0.08 + t * 0.06; fx.Shift = 5; fx.Noise = 65; fx.Fry = 1.5;
        fx.Invert = t > 1.5 && t < 2.2;
        return fx;
    }

    static void DrawReveal(Graphics g, int w, int h, float s)
    {
        g.Clear(Color.FromArgb(20, 110, 70));
        using (Font big = Px("Segoe UI", 92 * s, FontStyle.Bold))
        using (Font body = Px("Segoe UI", 36 * s, FontStyle.Regular))
        using (StringFormat mid = Centered())
        {
            g.DrawString("Reingelegt!", big, Brushes.White, new RectangleF(0, h * 0.28f, w, h * 0.2f), mid);
            g.DrawString("Das war nur ein Fake-Virus. Es wurde nichts gelöscht und nichts verändert.\n" +
                         "Drück irgendeine Taste zum Schließen.",
                         body, Brushes.White, new RectangleF(0, h * 0.5f, w, h * 0.2f), mid);
        }
    }

    // ---------- Bausteine ----------

    static void DrawPopups(Graphics g, int w, int h, float s, double t)
    {
        Random r = new Random(7);
        int count = PopupCount(t);
        float pw = 430 * s, ph = 165 * s;
        using (Font title = Px("Segoe UI", 17 * s, FontStyle.Regular))
        using (Font body = Px("Segoe UI", 22 * s, FontStyle.Regular))
        using (StringFormat mid = Centered())
            for (int i = 0; i < count; i++)
            {
                float x = (float)r.NextDouble() * (w - pw), y = (float)r.NextDouble() * (h - ph);
                double phase = r.NextDouble() * 6.28;
                if (t > Melt)
                {
                    x += (float)Math.Sin(t * 4 + phase) * 90 * s;
                    y += (float)Math.Cos(t * 3.3 + phase) * 70 * s;
                }
                g.FillRectangle(Brushes.White, x, y, pw, ph);
                g.FillRectangle(Brushes.Firebrick, x, y, pw, 32 * s);
                g.DrawRectangle(Pens.DimGray, x, y, pw, ph);
                g.DrawString("WARNUNG", title, Brushes.White, x + 8 * s, y + 4 * s);
                DrawErrorIcon(g, x + 52 * s, y + 96 * s, 60 * s);
                g.DrawString(PopupTexts[i % PopupTexts.Length], body, Brushes.Black,
                             new RectangleF(x + 92 * s, y + 38 * s, pw - 100 * s, ph - 44 * s), mid);
            }
    }

    static void DrawErrorIcon(Graphics g, float cx, float cy, float size)
    {
        float a = size * 0.2f;
        g.FillEllipse(Brushes.Firebrick, cx - size / 2, cy - size / 2, size, size);
        using (Pen p = new Pen(Color.White, size * 0.13f))
        {
            g.DrawLine(p, cx - a, cy - a, cx + a, cy + a);
            g.DrawLine(p, cx - a, cy + a, cx + a, cy - a);
        }
    }

    void DrawFace(Graphics g, float cx, float cy, float w, float h, float alpha)
    {
        using (ImageAttributes ia = new ImageAttributes())
        {
            ColorMatrix m = new ColorMatrix();
            m.Matrix33 = alpha;
            ia.SetColorMatrix(m);
            Rectangle to = new Rectangle((int)(cx - w / 2), (int)(cy - h / 2), (int)w, (int)h);
            g.DrawImage(face, to, 0, 0, face.Width, face.Height, GraphicsUnit.Pixel, ia);
        }
    }

    // Wechselt höchstens alle "seconds" Sekunden, damit nichts schnell blitzt.
    static bool Slow(double t, double seconds)
    {
        return ((int)(t / seconds) & 1) == 1;
    }

    // Verbiegt das fertige kleine Bild Pixel für Pixel.
    void Distort(double t, Fx fx)
    {
        Rectangle all = new Rectangle(0, 0, W, H);
        BitmapData d = small.LockBits(all, ImageLockMode.ReadWrite, PixelFormat.Format32bppRgb);
        Marshal.Copy(d.Scan0, src, 0, src.Length);

        Random fast = new Random((int)(t * 14)), slow = new Random((int)(t / 0.6) + 99), still = new Random(5);

        int[] row = new int[H];
        for (int y = 0; y < H; y++)
            row[y] = (int)(fx.Wave * (Math.Sin(y * 0.021 + t * 4) + 0.5 * Math.Sin(y * 0.067 - t * 7)));
        int tears = (int)(fx.Tear * 26);
        for (int i = 0; i < tears; i++)
        {
            int y0 = fast.Next(H), len = fast.Next(3, 34), dx = fast.Next(-W / 4, W / 4);
            for (int y = y0; y < Math.Min(H, y0 + len); y++) row[y] += dx;
        }

        int[] drip = new int[W];
        double level = 0.5;
        for (int x = 0; x < W; x++)
        {
            if (x % 4 == 0) level = Math.Max(0, Math.Min(1, level + (still.NextDouble() - 0.5) * 0.16));
            drip[x] = (int)(level * fx.Melt);
        }

        int cols = W / Cell + 1, rows = H / Cell + 1;
        int[] bx = new int[cols * rows], by = new int[cols * rows];
        bool[] inv = new bool[cols * rows];
        for (int i = 0; i < bx.Length; i++)
            if (slow.NextDouble() < fx.Blocks)
            {
                bx[i] = slow.Next(-160, 160);
                by[i] = slow.Next(-120, 120);
                inv[i] = slow.Next(3) == 0;
            }

        int fry = (int)(fx.Fry * 256);
        for (int y = 0; y < H; y++)
        {
            int blockRow = y / Cell * cols, dark = (y & 1) == 0 ? 256 : 190;
            for (int x = 0; x < W; x++)
            {
                int b = blockRow + x / Cell;
                int sy = y + by[b] - drip[x];
                if (sy < 0) sy = 0; else if (sy >= H) sy = H - 1;
                int line = sy * W, sx = x + row[y] + bx[b];
                int cr = (src[line + Wrap(sx + fx.Shift)] >> 16) & 255;
                int cg = (src[line + Wrap(sx)] >> 8) & 255;
                int cb = src[line + Wrap(sx - fx.Shift)] & 255;

                noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5;
                int n = ((int)(noise & 255) - 128) * fx.Noise >> 8;
                cr = ((cr - 128) * fry >> 8) + 128 + n;
                cg = ((cg - 128) * fry >> 8) + 128 + n;
                cb = ((cb - 128) * fry >> 8) + 128 + n;
                if (inv[b] != fx.Invert) { cr = 255 - cr; cg = 255 - cg; cb = 255 - cb; }
                dst[y * W + x] = Byte(cr * dark >> 8) << 16 | Byte(cg * dark >> 8) << 8 | Byte(cb * dark >> 8);
            }
        }
        Marshal.Copy(dst, 0, d.Scan0, dst.Length);
        small.UnlockBits(d);
    }

    int Wrap(int x)
    {
        x %= W;
        return x < 0 ? x + W : x;
    }

    static int Byte(int v) { return v < 0 ? 0 : v > 255 ? 255 : v; }

    public static Font Px(string name, float size, FontStyle style)
    {
        return new Font(name, Math.Max(1, size), style, GraphicsUnit.Pixel);
    }

    public static StringFormat Centered()
    {
        StringFormat f = new StringFormat();
        f.Alignment = StringAlignment.Center;
        f.LineAlignment = StringAlignment.Center;
        return f;
    }
}

// Das Gesicht wird komplett berechnet, es steckt kein fremdes Bild drin.
static class Monster
{
    public static Bitmap Create(int size)
    {
        int[] px = new int[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                double v = Shade(x * 2.0 / size - 1, y * 2.0 / size - 1);
                v = Math.Max(0, Math.Min(1, v));
                px[y * size + x] = 255 << 24 | (int)(v * 238) << 16 | (int)(v * 232) << 8 | (int)(v * 205);
            }
        Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        BitmapData d = bmp.LockBits(new Rectangle(0, 0, size, size), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(px, 0, d.Scan0, px.Length);
        bmp.UnlockBits(d);
        return bmp;
    }

    static double Shade(double u, double v)
    {
        // Leicht schief und verzogen wirkt es unheimlicher
        u += 0.05 * (Noise(u * 2 + 3, v * 2) - 0.5) + 0.035 * Math.Sin(v * 2.4);
        v += 0.05 * (Noise(u * 2, v * 2 + 9) - 0.5);

        // Kopf: lang, oben breit, unten schmal
        double half = v < -0.25 ? 0.56 * Math.Sqrt(Math.Max(0, 1 - Sq((v + 0.25) / 0.68)))
                                : 0.56 - 0.2 * Sq((v + 0.25) / 1.1) - 0.36 * Math.Pow(Math.Max(0, (v + 0.25) / 1.2), 7);
        if (half <= 0.01) return 0;
        double edge = Math.Abs(u) / half;
        if (edge >= 1) return 0;
        double c = Math.Pow(1 - edge * edge, 0.7) * 0.92;

        // Haut: Flecken und senkrechte Falten
        c *= 0.62 + 0.5 * Fractal(u * 5, v * 4);
        c *= 0.82 + 0.3 * Noise(u * 34, v * 5);
        c -= 0.5 * Blob(u, v, 0.4, 0.2, 0.13, 0.26) + 0.5 * Blob(u, v, -0.4, 0.2, 0.13, 0.26);
        c += 0.22 * Blob(u, v, 0, 0.02, 0.05, 0.22);
        c *= 1 - Smooth(-0.5, -0.95, v) * 0.9;

        // Augenhöhlen, ungleich groß, mit schwarzen Schlieren nach unten
        c *= Eye(u, v, -0.235, -0.2, 0.175, 0.215);
        c *= Eye(u, v, 0.235, -0.17, 0.145, 0.18);

        // Nasenlöcher
        c *= 1 - 0.95 * Blob(u, v, -0.045, 0.175, 0.024, 0.045);
        c *= 1 - 0.95 * Blob(u, v, 0.05, 0.18, 0.024, 0.04);

        // Viel zu breites Grinsen
        const double mw = 0.43;
        if (Math.Abs(u) < mw + 0.04)
        {
            double open = 0.2 * Math.Sqrt(Math.Max(0, 1 - Sq(u / mw)));
            double mid = 0.55 - 1.15 * u * u;
            double dist = Math.Abs(v - mid) - open;
            if (dist < 0)
            {
                double cell = (u + 1) / 0.062 + 0.25 * Math.Sin(u * 21);
                double k = Math.Floor(cell), f = cell - k;
                double gum = Math.Min(1, Math.Sin(f * Math.PI) * 1.9);
                double longUp = open * (0.62 + 0.4 * Hash((int)k, 1)) * Math.Pow(Math.Sin(f * Math.PI), 0.35);
                double longDown = open * (0.45 + 0.4 * Hash((int)k, 2)) * Math.Pow(Math.Sin(f * Math.PI), 0.35);
                double fromTop = v - (mid - open), fromBottom = mid + open - v;
                double tooth = 0;
                if (fromTop < longUp) tooth = 0.85 - 0.45 * (1 - fromTop / longUp);
                else if (fromBottom < longDown) tooth = 0.6 - 0.35 * (1 - fromBottom / longDown);
                c = tooth * gum * (0.6 + 0.5 * Noise(u * 40, v * 22)) * (1 - 0.6 * Math.Abs(u) / mw);
            }
            else c *= Math.Min(1, 0.15 + dist / 0.06);
        }

        // Winzige leuchtende Pupillen
        c += 1.3 * Blob(u, v, -0.225, -0.18, 0.017, 0.017) + 0.3 * Blob(u, v, -0.225, -0.18, 0.045, 0.045);
        c += 1.3 * Blob(u, v, 0.23, -0.16, 0.014, 0.014) + 0.3 * Blob(u, v, 0.23, -0.16, 0.04, 0.04);
        return c;
    }

    static double Eye(double u, double v, double x, double y, double rx, double ry)
    {
        double d = Math.Sqrt(Sq((u - x) / rx) + Sq((v - y) / ry)) + 0.25 * (Noise(u * 14, v * 14) - 0.5);
        double hole = Smooth(0.78, 1.25, d);
        if (v > y)
        {
            double streak = Smooth(0.5, 0.75, Noise(u * 30, 4)) * Smooth(1.0, 0.5, Math.Abs(u - x) / rx)
                          * Smooth(0.75, 0.1, v - y);
            hole *= 1 - 0.85 * streak;
        }
        return hole;
    }

    static double Sq(double x) { return x * x; }

    static double Blob(double u, double v, double x, double y, double rx, double ry)
    {
        return Math.Exp(-Sq((u - x) / rx) - Sq((v - y) / ry));
    }

    static double Smooth(double a, double b, double x)
    {
        double k = Math.Max(0, Math.Min(1, (x - a) / (b - a)));
        return k * k * (3 - 2 * k);
    }

    static double Hash(int x, int y)
    {
        unchecked
        {
            uint n = (uint)(x * 374761393 + y * 668265263);
            n = (n ^ (n >> 13)) * 1274126177;
            return ((n ^ (n >> 16)) & 0xFFFF) / 65535.0;
        }
    }

    static double Noise(double x, double y)
    {
        int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
        double fx = Smooth(0, 1, x - ix), fy = Smooth(0, 1, y - iy);
        double a = Hash(ix, iy) * (1 - fx) + Hash(ix + 1, iy) * fx;
        double b = Hash(ix, iy + 1) * (1 - fx) + Hash(ix + 1, iy + 1) * fx;
        return a * (1 - fy) + b * fy;
    }

    static double Fractal(double x, double y)
    {
        return 0.5 * Noise(x, y) + 0.3 * Noise(x * 2.3, y * 2.3) + 0.2 * Noise(x * 5.1, y * 5.1);
    }
}

static class Sounds
{
    public const int Rate = 44100;

    // Eine durchgehende Tonspur von "Flood" bis "Reveal", komplett berechnet.
    public static short[] Samples()
    {
        short[] data = new short[(int)(Rate * (HorrorShow.Reveal - HorrorShow.Flood))];
        Random r = new Random(1);
        double phase = 0, hold = 0, tone = 200, age = 1;
        int icons = 0;
        double[] scream = new double[5];
        double[] pitch = { 620, 905, 1310, 1985, 2870 };
        for (int i = 0; i < data.Length; i++)
        {
            double t = HorrorShow.Flood + i / (double)Rate, v, white = r.NextDouble() * 2 - 1;
            if (t < HorrorShow.Hang) // App-Flut: ein Plopp pro Symbol, darunter schwillt ein Dröhnen an
            {
                double p = (t - HorrorShow.Flood) / (HorrorShow.Hang - HorrorShow.Flood);
                if (i % 64 == 0)
                {
                    int count = AppFlood.IconCount(t);
                    if (count > icons) { icons = count; age = 0; tone = 350 + r.NextDouble() * 900; }
                }
                age += 1.0 / Rate;
                phase += tone / Rate;
                v = 0.4 * Math.Sin(phase * 2 * Math.PI) * Math.Exp(-age * 28);
                v += (0.05 + 0.3 * p) * (Math.Sin(t * 2 * Math.PI * 49) + Math.Sin(t * 2 * Math.PI * 52.5)) * 0.6;
                if (t >= HorrorShow.Files && t < HorrorShow.Popups && t * 18 % 1 < 0.12) v += 0.25 * white;
            }
            else if (t < HorrorShow.Melt) // hängengebliebener Ton
            {
                phase += 118.0 / Rate;
                v = 0.4 * Math.Sign(Math.Sin(phase * 2 * Math.PI)) * (t * 22 % 1 < 0.6 ? 1 : 0.2);
            }
            else if (t < HorrorShow.Crash) // Datenmüll, wird immer lauter
            {
                double p = (t - HorrorShow.Melt) / (HorrorShow.Crash - HorrorShow.Melt);
                if (i % (Rate / 14) == 0) tone = 60 + r.NextDouble() * r.NextDouble() * 2600;
                if (i % 9 == 0) hold = white;
                phase += tone / Rate;
                v = (0.3 + 0.4 * p) * (0.65 * Math.Sign(Math.Sin(phase * 2 * Math.PI)) + 0.5 * hold * p);
            }
            else if (t < HorrorShow.Terminal) // Absturz-Brummen
            {
                phase += 74.0 / Rate;
                v = 0.6 * Math.Sign(Math.Sin(phase * 2 * Math.PI)) * (t * 31 % 1 < 0.5 ? 1 : 0.35);
            }
            else if (t < HorrorShow.Dark) // tiefes Dröhnen mit Piepen
            {
                v = 0.22 * Math.Sin(t * 2 * Math.PI * 55) + 0.22 * Math.Sin(t * 2 * Math.PI * 58.5);
                if (t * 9 % 1 < 0.25) v += 0.13 * Math.Sign(Math.Sin(t * 2 * Math.PI * 1150));
            }
            else if (t < HorrorShow.Scare) // fast still, damit der Schrei härter kommt
                v = 0.03 * white + 0.06 * Math.Sin(t * 2 * Math.PI * 41);
            else // der Schrei: volle Aussteuerung
            {
                double q = t - HorrorShow.Scare;
                double bend = 1 + 0.16 * Math.Sin(q * 47) + 0.07 * Math.Sin(q * 131) - 0.07 * q;
                v = 0.8 * white + 0.6 * Math.Sin(q * 2 * Math.PI * 62);
                for (int k = 0; k < scream.Length; k++)
                {
                    scream[k] = (scream[k] + pitch[k] * bend / Rate) % 1;
                    v += 0.75 * (scream[k] * 2 - 1);
                }
                v = Math.Tanh(v * 3) * Math.Min(1, (HorrorShow.Reveal - t) / 0.35);
            }
            data[i] = (short)(Math.Max(-1, Math.Min(1, v)) * 32500);
        }
        return data;
    }

    public static MemoryStream Track()
    {
        short[] data = Samples();
        MemoryStream ms = new MemoryStream();
        BinaryWriter b = new BinaryWriter(ms);
        b.Write("RIFF".ToCharArray()); b.Write(36 + data.Length * 2); b.Write("WAVEfmt ".ToCharArray());
        b.Write(16); b.Write((short)1); b.Write((short)1); b.Write(Rate); b.Write(Rate * 2);
        b.Write((short)2); b.Write((short)16); b.Write("data".ToCharArray()); b.Write(data.Length * 2);
        foreach (short v in data) b.Write(v);
        b.Flush();
        ms.Position = 0;
        return ms;
    }
}
