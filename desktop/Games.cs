// Whether a game is running: he gets his controller out and plays along.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Win32;

static class Games
{
    static volatile bool playing;
    public static bool Playing { get { return playing; } }

    // Where the shops put their games.
    static readonly string[] Shelves = { @"\steamapps\common\", @"\epic games\", @"\riot games\", @"\xboxgames\", @"\gog games\", @"\gog galaxy\games\", @"\ubisoft game launcher\games\",
        @"\ea games\", @"\origin games\", @"\rockstar games\", @"\roblox\versions\", @"\.minecraft\", @"\windowsapps\microsoft.minecraft", @"\windowsapps\robloxcorporation." };

    // What lies there, or passes for a game with Windows, and is none: shops, tools, and company for the desktop.
    static readonly string[] Others = { "launcher", "riot client", @"\epic games\ue_", "unrealeditor", "robloxstudio", "crashhandler", "crashreport", "setup.exe", "installer", "redist", "anticheat", "easyanticheat",
        @"\blender\", "godot engine", "godot.windows", "unity.exe", "gamemaker", "rpg maker", "aseprite", "krita", "wallpaper_engine", "bongocat", "bongo cat", "desktop mate", "vpet", "soundpad", "steamvr", "obs-studio", "obs studio",
        "voicemod", "lossless scaling", "displayfusion", "fpsvr", "3dmark", "cheat engine", "sharex", @"\clawd" };

    /// By the path of the program and the title of its window; `known`: what Windows
    /// itself took for a game on this PC, or was told is one in its Game Bar.
    public static bool Is(string path, string title, ICollection<string> known)
    {
        if (string.IsNullOrEmpty(path)) return false;
        string p = path.Replace('/', '\\').ToLowerInvariant();
        if (Others.Any(p.Contains)) return false;
        // Minecraft runs in Java, wherever that lies.
        if (p.EndsWith(@"\javaw.exe") && (title ?? "").StartsWith("Minecraft", StringComparison.OrdinalIgnoreCase)) return true;
        return Shelves.Any(p.Contains) || known.Contains(p);
    }

    static HashSet<string> Known()
    {
        var all = new HashSet<string>();
        try
        {
            using (var k = Registry.CurrentUser.OpenSubKey(@"System\GameConfigStore\Children"))
                if (k != null) foreach (var name in k.GetSubKeyNames())
                    using (var one = k.OpenSubKey(name))
                    {
                        var path = one == null ? null : one.GetValue("MatchedExeFullPath") as string;
                        if (!string.IsNullOrEmpty(path)) all.Add(path.Replace('/', '\\').ToLowerInvariant());
                    }
        }
        catch (Exception) { }
        return all;
    }

    delegate bool Each(IntPtr h, IntPtr l);
    [StructLayout(LayoutKind.Sequential)] struct Box { public int L, T, R, B; }
    [DllImport("user32.dll")] static extern bool EnumWindows(Each e, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Box r);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr h, out int id);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int size);
    [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(int access, bool inherit, int id);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr h, int how, StringBuilder s, ref int n);

    /// Only the name is asked for, nothing of the game is touched.
    public static string PathOf(int id)
    {
        var h = OpenProcess(0x1000, false, id);
        if (h == IntPtr.Zero) return "";
        try { int n = 1024; var s = new StringBuilder(n); return QueryFullProcessImageName(h, 0, s, ref n) ? s.ToString() : ""; }
        finally { CloseHandle(h); }
    }

    /// A game with a window one can see; minimized it does not count.
    static bool Look(ICollection<string> known, StringBuilder log)
    {
        bool any = false;
        EnumWindows((h, l) => {
            Box r;
            int cloaked, id;
            if (!IsWindowVisible(h) || IsIconic(h) || !GetWindowRect(h, out r) || r.R - r.L < 480 || r.B - r.T < 320) return true;
            if (DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0) return true;
            if ((GetWindowLong(h, -20) & (0x20 | 0x80)) != 0) return true; // overlays
            GetWindowThreadProcessId(h, out id);
            var title = new StringBuilder(128);
            GetWindowText(h, title, 128);
            string path = PathOf(id);
            bool game = Is(path, title.ToString(), known);
            if (log != null) log.AppendLine(Path.GetFileName(path) + " | Spiel: " + game);
            any |= game;
            return !any || log != null;
        }, IntPtr.Zero);
        return any;
    }

    /// Looks every other second, off the thread that draws him.
    public static void Watch()
    {
        var t = new Thread(delegate () {
            var known = new HashSet<string>();
            for (int i = 0, seen = 0; ; i++)
            {
                try
                {
                    if (i % 30 == 0) known = Known();
                    // Twice in a row, so that a loading picture is not enough; and he keeps
                    // his controller while the game changes its window.
                    seen = Look(known, null) ? Math.Min(4, seen + 2) : Math.Max(0, seen - 1);
                    if (seen >= 4) playing = true; else if (seen == 0) playing = false;
                }
                catch (Exception) { }
                Thread.Sleep(2000);
            }
        });
        t.IsBackground = true;
        t.Start();
    }

    /// `--games file.txt`: which open windows he takes for a game right now.
    public static void Report(string file)
    {
        var log = new StringBuilder();
        try { log.AppendLine("Spiel laeuft: " + Look(Known(), log)); } catch (Exception e) { log.AppendLine("Fehler: " + e); }
        File.WriteAllText(file, log.ToString());
    }
}
