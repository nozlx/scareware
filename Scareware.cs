// Scareware: nur ein Fake-Virus, kein richtiger. Eine harmlose Schreck-Show.
// Das Programm malt nur ein Fenster und spielt Ton ab. Es ändert oder löscht keine Dateien,
// geht nicht ins Internet, und trägt sich nirgends ein.
// Sofort beenden: einmal Esc  oder  Umschalt + W

using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;

static class Program
{
    [DllImport("user32.dll")]
    static extern bool SetProcessDPIAware();

    [STAThread]
    static void Main()
    {
        SetProcessDPIAware();
        Application.EnableVisualStyles();

        DialogResult answer = MessageBox.Show(
            "Das ist nur ein FAKE-Virus, kein richtiger. Er macht nichts kaputt, er erschreckt nur.\n\n" +
            "Sofort beenden:\n" +
            "    einmal Esc\n" +
            "    oder Umschalt + W\n\n" +
            "Nach etwa eineinhalb Minuten hört er von selbst auf.\n" +
            "Achtung: Jumpscare, SEHR lauter Schrei und flackernde Bilder!\n" +
            "Mit Kopfhörern vorher leiser drehen.\n\n" +
            "Starten?",
            "Scareware", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (answer == DialogResult.OK)
            Application.Run(new ShowForm(true));
    }
}

class ShowForm : Form
{
    [DllImport("user32.dll")]
    static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint key);
    [DllImport("user32.dll")]
    static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    const int WM_HOTKEY = 0x0312;
    const uint MOD_SHIFT = 4, MOD_NOREPEAT = 0x4000;
    const int HOTKEY_ESC = 1, HOTKEY_SHIFT_W = 2;

    readonly Stopwatch clock = new Stopwatch();
    readonly Timer timer = new Timer();
    readonly Bitmap desktop;
    readonly bool sound;
    readonly SoundPlayer track;
    readonly HorrorShow show;
    int popupsHeard;
    bool trackStarted;

    public ShowForm(bool withSound)
    {
        sound = withSound;
        Rectangle screen = Screen.PrimaryScreen.Bounds;

        // Bildschirmfoto bleibt nur im Arbeitsspeicher und wird nie gespeichert.
        desktop = new Bitmap(screen.Width, screen.Height, PixelFormat.Format32bppPArgb);
        using (Graphics g = Graphics.FromImage(desktop))
            g.CopyFromScreen(screen.Location, Point.Empty, screen.Size);

        show = new HorrorShow(desktop);
        track = new SoundPlayer(Sounds.Track());
        track.Load();

        Text = "Scareware";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = screen;
        TopMost = true;
        ShowInTaskbar = true;
        DoubleBuffered = true;
        KeyPreview = true;

        timer.Interval = 33;
        timer.Tick += delegate { Step(); };
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // Ohne funktionierenden Not-Aus startet die Show nicht.
        if (!RegisterHotKey(Handle, HOTKEY_ESC, MOD_NOREPEAT, (uint)Keys.Escape) ||
            !RegisterHotKey(Handle, HOTKEY_SHIFT_W, MOD_SHIFT | MOD_NOREPEAT, (uint)Keys.W))
        {
            MessageBox.Show("Esc oder Umschalt + W wird schon von einem anderen Programm benutzt.\n" +
                            "Der Fake-Virus startet deshalb nicht.", "Scareware");
            Close();
            return;
        }

        Cursor.Hide();
        clock.Start();
        timer.Start();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Activate();
    }

    void Step()
    {
        double t = clock.Elapsed.TotalSeconds;
        if (t >= HorrorShow.End) { Close(); return; }

        if (sound)
        {
            int popups = HorrorShow.PopupCount(t);
            if (popups > popupsHeard) { popupsHeard = popups; SystemSounds.Hand.Play(); }
            if (!trackStarted && t >= HorrorShow.Flood) { trackStarted = true; track.Play(); }
        }
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        show.Draw(e.Graphics, ClientSize.Width, ClientSize.Height, clock.Elapsed.TotalSeconds);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (clock.Elapsed.TotalSeconds >= HorrorShow.Reveal) Close();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_HOTKEY) { Close(); return; }
        base.WndProc(ref m);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer.Stop();
        track.Stop();
        UnregisterHotKey(Handle, HOTKEY_SHIFT_W);
        UnregisterHotKey(Handle, HOTKEY_ESC);
        Cursor.Show();
        base.OnFormClosed(e);
    }
}
