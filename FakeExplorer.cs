// Ein gemaltes Fenster, das wie der Windows-Explorer aussieht.
// Alle Dateien darin sind erfunden. Windows wird nur nach den passenden Symbolen gefragt.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

class FakeExplorer
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct FileInfoW
    {
        public IntPtr Icon;
        public int Index;
        public uint Attributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string Name;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string Type;
    }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr SHGetFileInfo(string path, uint attributes, ref FileInfoW info, uint size, uint flags);
    [DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr icon);

    const uint GetIcon = 0x100, ByTypeOnly = 0x10, NormalFile = 0x80, DirectoryFlag = 0x10;

    // Name ({0} = laufende Nummer, {1} = Zufallszahl) | Endung | Typ
    static readonly string[] NormalFiles =
    {
        "IMG_{1}|.jpg|JPG-Datei", "Bildschirmfoto 2026-11-03 {1}|.png|PNG-Datei",
        "Bildschirmaufnahme 2026-12-01 {1}|.mp4|MP4-Datei", "Dokument ({0})|.txt|Textdokument",
        "Neuer Ordner ({0})||Dateiordner", "Setup ({0})|.exe|Anwendung",
        "Notizen ({0})|.txt|Textdokument", "VID_{1}|.mp4|MP4-Datei"
    };
    static readonly string[] CreepyFiles =
    {
        "ich sehe dich ({0})|.jpg|JPG-Datei", "hinter dir ({0})|.png|PNG-Datei",
        "dein Zimmer 03_33 Uhr ({0})|.mp4|MP4-Datei", "nicht löschen ({0})|.exe|Anwendung",
        "wer ist da ({0})|.txt|Textdokument", "dreh dich um ({0})|.mp4|MP4-Datei",
        "es ist schon hier ({0})||Dateiordner", "HILFE ({0})|.txt|Textdokument"
    };
    static readonly string[] Folders = { "Desktop", "Downloads", "Dokumente", "Bilder", "Musik", "Videos" };
    static readonly int[] OpenOrder = { 2, 3, 1, 5, 4, 0, 3, 2 };

    static readonly Color Title = Color.FromArgb(32, 32, 32), Bar = Color.FromArgb(44, 44, 44),
                          Field = Color.FromArgb(56, 56, 56), Body = Color.FromArgb(25, 25, 25),
                          Line = Color.FromArgb(62, 62, 62), Selected = Color.FromArgb(60, 60, 60);

    readonly Dictionary<string, Bitmap> icons = new Dictionary<string, Bitmap>();
    readonly CultureInfo german = new CultureInfo("de-DE");
    readonly string now = DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
    readonly float s;

    public FakeExplorer(int screenHeight)
    {
        s = screenHeight / 1080f;
        foreach (string type in new string[] { ".jpg", ".png", ".mp4", ".txt", ".exe" })
            icons[type] = LoadIcon("x" + type, NormalFile, GetIcon | ByTypeOnly);
        icons[""] = LoadIcon("x", DirectoryFlag, GetIcon | ByTypeOnly);

        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] real =
        {
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Path.Combine(home, "Downloads"),
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos)
        };
        for (int i = 0; i < Folders.Length; i++) icons[Folders[i]] = LoadIcon(real[i], 0, GetIcon);
        icons["drive"] = LoadIcon("C:\\", 0, GetIcon);
    }

    // Holt das Symbol, das Windows selbst für diesen Dateityp zeigt, gleich in passender Größe.
    Bitmap LoadIcon(string path, uint attributes, uint flags)
    {
        int size = Math.Max(1, (int)(20 * s));
        Bitmap result = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        FileInfoW info = new FileInfoW();
        IntPtr ok = SHGetFileInfo(path, attributes, ref info, (uint)Marshal.SizeOf(typeof(FileInfoW)), flags);
        if (ok == IntPtr.Zero || info.Icon == IntPtr.Zero) return result;
        using (Icon icon = Icon.FromHandle(info.Icon))
        using (Bitmap full = icon.ToBitmap())
        using (Graphics g = Graphics.FromImage(result))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(full, 0, 0, size, size);
        }
        DestroyIcon(info.Icon);
        return result;
    }

    // p läuft von 0 bis 1: mehr Fenster, schnelleres Rasen, gruseligere Dateien
    public void Draw(Graphics g, int w, int h, double p)
    {
        int windows = 1 + (int)(p * p * 7);
        using (Font text = HorrorShow.Px("Segoe UI", 14 * s, FontStyle.Regular))
        using (Font glyph = HorrorShow.Px("Segoe MDL2 Assets", 16 * s, FontStyle.Regular))
        using (Font small = HorrorShow.Px("Segoe MDL2 Assets", 11 * s, FontStyle.Regular))
            for (int i = 0; i < windows; i++)
            {
                GraphicsState state = g.Save();
                g.TranslateTransform((int)(w * 0.11f + i * 58 * s), (int)(h * 0.06f + i * 44 * s));
                DrawWindow(g, text, glyph, small, i, p);
                g.Restore(state);
            }
    }

    void DrawWindow(Graphics g, Font text, Font glyph, Font small, int index, double p)
    {
        const float W = 1120, H = 640, Side = 190;
        string folder = Folders[OpenOrder[index % OpenOrder.Length]];
        Brush white = Brushes.White, gray = Brushes.Silver;

        Fill(g, Color.FromArgb(70, 0, 0, 0), -5, -2, W + 10, H + 12);
        Fill(g, Body, 0, 0, W, H);

        // Tab-Zeile
        Fill(g, Title, 0, 0, W, 40);
        Fill(g, Bar, 8, 7, 240, 33);
        Put(g, icons[folder], 18, 13);
        Text(g, folder, text, white, 46, 14);
        Text(g, "\uE8BB", small, white, 224, 18);
        Text(g, "\uE710", small, white, 262, 18);
        Text(g, "\uE921", small, white, W - 124, 16);
        Text(g, "\uE922", small, white, W - 78, 16);
        Text(g, "\uE8BB", small, white, W - 32, 16);

        // Adresszeile
        Fill(g, Bar, 0, 40, W, 50);
        Text(g, "\uE72B", glyph, white, 18, 56);
        Text(g, "\uE72A", glyph, Brushes.DimGray, 66, 56);
        Text(g, "\uE74A", glyph, white, 114, 56);
        Text(g, "\uE72C", glyph, white, 162, 56);
        Fill(g, Field, 204, 48, W - 204 - 270, 33);
        Text(g, "\uE7F4", glyph, white, 216, 56);
        Text(g, "\uE76C", small, gray, 250, 59);
        Text(g, "Dieser PC", text, white, 272, 55);
        Text(g, "\uE76C", small, gray, 350, 59);
        Text(g, folder, text, white, 372, 55);
        Fill(g, Field, W - 258, 48, 246, 33);
        Text(g, folder + " durchsuchen", text, gray, W - 248, 55);
        Text(g, "\uE721", glyph, white, W - 38, 56);

        // Befehlsleiste
        Fill(g, Title, 0, 90, W, 48);
        Fill(g, Line, 0, 90, W, 1);
        Text(g, "\uE710", glyph, Brushes.DeepSkyBlue, 18, 106);
        Text(g, "Neu", text, white, 44, 104);
        Text(g, "\uE70D", small, gray, 76, 109);
        string[] tools = { "\uE8C6", "\uE8C8", "\uE77F", "\uE8AC", "\uE72D", "\uE74D" };
        for (int i = 0; i < tools.Length; i++)
            Text(g, tools[i], glyph, i == 2 ? Brushes.DimGray : white, 118 + i * 48, 106);
        Text(g, "\uE8CB", glyph, white, 412, 106);
        Text(g, "Sortieren", text, white, 438, 104);
        Text(g, "\uE70D", small, gray, 504, 109);
        Text(g, "\uE8FD", glyph, white, 532, 106);
        Text(g, "Anzeigen", text, white, 558, 104);
        Text(g, "\uE70D", small, gray, 622, 109);
        Text(g, "\uE712", glyph, white, 656, 106);
        Fill(g, Line, 0, 138, W, 1);

        // Seitenleiste
        for (int i = 0; i < Folders.Length; i++)
        {
            float y = 150 + i * 32;
            if (Folders[i] == folder) Fill(g, Selected, 6, y - 5, Side - 14, 30);
            Put(g, icons[Folders[i]], 34, y);
            Text(g, Folders[i], text, white, 62, y);
            Text(g, "\uE718", small, gray, Side - 30, y + 5);
        }
        Fill(g, Line, 14, 350, Side - 28, 1);
        Text(g, "\uE70D", small, gray, 12, 368);
        Text(g, "\uE7F4", glyph, Brushes.DeepSkyBlue, 34, 364);
        Text(g, "Dieser PC", text, white, 62, 363);
        Text(g, "\uE76C", small, gray, 28, 400);
        Put(g, icons["drive"], 50, 395);
        Text(g, "Windows (C:)", text, white, 78, 395);
        Fill(g, Line, Side, 138, 1, H - 138 - 28);

        // Spalten
        float name = Side + 22, date = 590, type = 750, size = 1080;
        Text(g, "Name", text, white, name + 10, 149);
        Text(g, "Änderungsdatum", text, white, date, 149);
        Text(g, "Typ", text, white, type, 149);
        Text(g, "Größe", text, white, size - 110, 149);
        Fill(g, Line, date - 10, 142, 1, 30);
        Fill(g, Line, type - 10, 142, 1, 30);
        Fill(g, Line, size - 120, 142, 1, 30);

        int first = (int)(Math.Pow(p, 3) * 900) + index * 37;
        int rows = Math.Min(15, 3 + (int)(p * 60));
        for (int r = 0; r < rows; r++)
        {
            int id = first + r;
            float y = 180 + r * 28;
            Random pick = new Random(id * 31 + 7);
            bool creepy = pick.NextDouble() < p * 1.1 - 0.15;
            string[] list = creepy ? CreepyFiles : NormalFiles;
            string[] file = list[pick.Next(list.Length)].Split('|');
            string title = string.Format(file[0], id + 2, pick.Next(100000, 235959));

            if (r == 1) Fill(g, Selected, Side + 14, y - 4, size - Side - 4, 27);
            Put(g, icons[file[1]], name, y);
            Text(g, title, text, white, name + 28, y);
            Text(g, now, text, white, date, y);
            Text(g, file[2], text, white, type, y);
            if (file[1] != "")
            {
                string kb = (creepy ? 666 : pick.Next(12, 90000)).ToString("#,0", german) + " KB";
                Text(g, kb, text, white, size - g.MeasureString(kb, text).Width / s, y);
            }
        }

        // Statusleiste
        long total = (long)Math.Pow(10, 0.7 + p * 7.1) + index * 666;
        Fill(g, Title, 0, H - 28, W, 28);
        Text(g, total.ToString("#,0", german) + " Elemente", text, white, 12, H - 24);
        Fill(g, Line, 170, H - 21, 1, 14);
        Text(g, "1 Element ausgewählt", text, white, 182, H - 24);
        using (Pen edge = new Pen(Color.FromArgb(80, 80, 80)))
            g.DrawRectangle(edge, 0, 0, W * s, H * s);
    }

    void Fill(Graphics g, Color color, float x, float y, float w, float h)
    {
        using (SolidBrush b = new SolidBrush(color))
            g.FillRectangle(b, x * s, y * s, Math.Max(1, w * s), Math.Max(1, h * s));
    }

    void Text(Graphics g, string value, Font font, Brush brush, float x, float y)
    {
        g.DrawString(value, font, brush, x * s, y * s);
    }

    void Put(Graphics g, Bitmap icon, float x, float y)
    {
        g.DrawImageUnscaled(icon, (int)(x * s), (int)(y * s));
    }
}
