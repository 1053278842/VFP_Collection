using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class SpaceLauncher : Form
{
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);

    const uint MOD_ALT = 1, MOD_CONTROL = 2;
    const int WM_HOTKEY = 0x0312;
    const string TargetDir = @"D:\新建文件夹";

    Process game;
    NotifyIcon tray;
    System.Windows.Forms.Timer poll;

    public SpaceLauncher()
    {
        ShowInTaskbar = false;
        WindowState = FormWindowState.Minimized;
        Opacity = 0;
        CreateHandle();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try { Run(); }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "太空射击");
            Close();
        }
    }

    void Run()
    {
        string src = Application.StartupPath;
        string exe = Path.Combine(src, "game.exe");
        if (!File.Exists(exe)) throw new Exception("找不到 game.exe，请把启动器和游戏文件放在同一目录。");

        Directory.CreateDirectory(TargetDir);
        foreach (string file in Directory.GetFiles(src))
        {
            string name = Path.GetFileName(file);
            if (name.Equals(Path.GetFileName(Application.ExecutablePath), StringComparison.OrdinalIgnoreCase)) continue;
            File.Copy(file, Path.Combine(TargetDir, name), true);
        }
        foreach (string dir in Directory.GetDirectories(src))
        {
            string name = Path.GetFileName(dir);
            string dest = Path.Combine(TargetDir, name);
            if (!Directory.Exists(dest)) Directory.CreateDirectory(dest);
            foreach (string file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
            {
                string rel = file.Substring(dir.Length + 1);
                string target = Path.Combine(dest, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(file, target, true);
            }
        }

        game = Process.Start(new ProcessStartInfo(Path.Combine(TargetDir, "game.exe"))
        {
            WorkingDirectory = TargetDir,
            UseShellExecute = true
        });
        RegisterHotKey(Handle, 1, MOD_CONTROL | MOD_ALT, (uint)Keys.Q);

        tray = new NotifyIcon();
        tray.Icon = SystemIcons.Application;
        tray.Text = "太空射击";
        tray.Visible = true;
        var menu = new ContextMenuStrip();
        menu.Items.Add("退出游戏 (Ctrl+Alt+Q)", null, (s, a) => Quit());
        tray.ContextMenuStrip = menu;

        poll = new System.Windows.Forms.Timer { Interval = 500 };
        poll.Tick += (s, a) =>
        {
            if (game != null && game.HasExited) Quit();
        };
        poll.Start();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == 1) Quit();
        base.WndProc(ref m);
    }

    void Quit()
    {
        if (poll != null) poll.Stop();
        if (tray != null) tray.Visible = false;
        UnregisterHotKey(Handle, 1);
        try { if (game != null && !game.HasExited) game.Kill(); } catch { }
        Application.Exit();
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new SpaceLauncher());
    }
}