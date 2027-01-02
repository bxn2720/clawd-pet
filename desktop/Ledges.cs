// The windows on the screen as something to stand on: where their upper edges are and how
// they move. And the clock that wakes him often enough for more than 60 pictures a second.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

class Ledge { public IntPtr Window; public Rect At; }

static class Ledges
{
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int L, T, R, B; }
    delegate bool Each(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(Each f, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int n);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out RECT v, int n);

    static readonly uint Me = (uint)Process.GetCurrentProcess().Id;
    /// A test has windows of its own process to stand on.
    public static bool Own = false;

    /// What of a window is to be seen, without the shadow Windows counts in; in its pixels.
    static bool Rect_(IntPtr h, out RECT r) { return DwmGetWindowAttribute(h, 9, out r, Marshal.SizeOf(typeof(RECT))) == 0 || GetWindowRect(h, out r); }

    static bool Real(IntPtr h)
    {
        int hidden; uint pid;
        if (!IsWindowVisible(h) || IsIconic(h)) return false;
        if (DwmGetWindowAttribute(h, 14, out hidden, 4) == 0 && hidden != 0) return false;
        GetWindowThreadProcessId(h, out pid);
        return pid != Me || Own;
    }

    /// The desktop itself, the taskbar, and what lets clicks through or belongs to others.
    static bool Window_(IntPtr h)
    {
        int style = GetWindowLong(h, -16), more = GetWindowLong(h, -20);
        // What is drawn over all the rest, see-through and without a title, is no ground to stand on.
        if ((more & 0x80000) != 0 && (style & 0xC00000) != 0xC00000) return false;
        if ((more & 0x20) != 0 || (more & 0x80) != 0 && (style & 0xC00000) != 0xC00000) return false;
        var name = new StringBuilder(64);
        GetClassName(h, name, 64);
        string n = name.ToString();
        return n != "Progman" && n != "WorkerW" && !n.StartsWith("Shell_") && n != "Windows.UI.Core.CoreWindow" && n != "XamlExplorerHostIslandWindow";
    }

    /// The visible windows from the front to the back, in units of his own.
    public static List<Ledge> Look(double dpi)
    {
        var all = new List<Ledge>();
        EnumWindows((h, l) => {
            RECT r;
            if (Real(h) && Window_(h) && Rect_(h, out r) && r.R - r.L > 1 && r.B - r.T > 1) all.Add(new Ledge { Window = h, At = new Rect(r.L / dpi, r.T / dpi, (r.R - r.L) / dpi, (r.B - r.T) / dpi) });
            return true;
        }, IntPtr.Zero);
        return all;
    }

    /// Whether he can stand on it at `x`: wide enough, with room over it, and nothing before it there.
    public static bool Holds(List<Ledge> all, Ledge one, double x, Rect area)
    {
        var r = one.At;
        if (r.Width < 160 || r.Height < 60 || IsZoomed(one.Window) || r.Top < area.Top + 40 || r.Top > area.Bottom - 80 || x < r.Left + 14 || x > r.Right - 14) return false;
        return !all.TakeWhile(o => o != one).Any(o => o.At.Contains(x, r.Top + 3));
    }

    /// The edge he meets on his way down from `from` to `to`.
    public static Ledge Under(List<Ledge> all, double x, double from, double to, Rect area)
    {
        return all.Where(o => o.At.Top >= from - 1 && o.At.Top <= to && Holds(all, o, x, area)).OrderBy(o => o.At.Top).FirstOrDefault();
    }

    /// The one to climb: that of the person, if it can be climbed, or else another.
    public static Ledge Pick(List<Ledge> all, double x, double foot, Rect area, out double where)
    {
        var front = GetForegroundWindow();
        foreach (var o in all.OrderBy(o => o.Window == front ? 0 : 1))
        {
            if (!area.Contains(new Point(Math.Max(area.Left, Math.Min(area.Right - 1, o.At.Left + o.At.Width / 2)), Math.Max(area.Top, Math.Min(area.Bottom - 1, o.At.Top + 5)))) || Math.Abs(o.At.Top - foot) < 20) continue;
            double near = Math.Max(Math.Max(o.At.Left, area.Left) + 40, Math.Min(Math.Min(o.At.Right, area.Right) - 40, x));
            foreach (double at in new[] { near, o.At.Left + 60, o.At.Right - 60, o.At.Left + o.At.Width / 2 })
                if (at > area.Left + 30 && at < area.Right - 30 && Holds(all, o, at, area)) { where = at; return o; }
        }
        where = 0;
        return null;
    }

    /// Made as large as the screen, and not shut or put away.
    public static bool Filled(Ledge one) { return Real(one.Window) && IsZoomed(one.Window); }

    /// Where it is by now, or null when it is gone, shut away or as large as the screen.
    public static Ledge Again(Ledge one, double dpi)
    {
        RECT r;
        if (!Real(one.Window) || IsZoomed(one.Window) || !Rect_(one.Window, out r) || r.R - r.L < 2) return null;
        return new Ledge { Window = one.Window, At = new Rect(r.L / dpi, r.T / dpi, (r.R - r.L) / dpi, Math.Max(1, r.B - r.T) / dpi) };
    }
}

/// Calls `tick` every so many ms, and not at all at 0. The timer of the window system does no more than 64 a
/// second; what shall be quicker comes from a finer clock of Windows.
class Ticker
{
    [DllImport("kernel32.dll")] static extern IntPtr CreateWaitableTimerEx(IntPtr a, IntPtr name, uint flags, uint access);
    [DllImport("kernel32.dll")] static extern bool SetWaitableTimer(IntPtr h, ref long due, int period, IntPtr f, IntPtr a, bool resume);
    [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr h, uint ms);

    readonly Action tick;
    readonly DispatcherTimer slow;
    readonly Dispatcher home;
    double every; // read by the quick thread, which needs it only about right
    Thread quick;
    volatile int pending;
    readonly AutoResetEvent needed = new AutoResetEvent(false); // the quick one sleeps until then

    public Ticker(double ms, Action tick)
    {
        this.tick = tick; home = Dispatcher.CurrentDispatcher;
        slow = new DispatcherTimer(DispatcherPriority.Render);
        slow.Tick += delegate { tick(); };
        Every = ms;
    }

    public double Every
    {
        get { return every; }
        set
        {
            if (every == value) return;
            every = value;
            if (value <= 0) { slow.Stop(); return; }
            if (value >= 15) { slow.Interval = TimeSpan.FromMilliseconds(value); if (!slow.IsEnabled) slow.Start(); return; }
            slow.Stop();
            needed.Set();
            if (quick != null) return;
            quick = new Thread(Run) { IsBackground = true, Priority = ThreadPriority.AboveNormal };
            quick.Start();
        }
    }

    void Run()
    {
        // The fine timer of Windows 10 and later; where there is none the plain one has to do.
        IntPtr timer = CreateWaitableTimerEx(IntPtr.Zero, IntPtr.Zero, 2, 0x1F0003);
        if (timer == IntPtr.Zero) timer = CreateWaitableTimerEx(IntPtr.Zero, IntPtr.Zero, 0, 0x1F0003);
        var clock = Stopwatch.StartNew();
        double next = 0;
        while (!home.HasShutdownStarted)
        {
            double ms = every;
            if (ms <= 0 || ms >= 15) { needed.WaitOne(2000); next = clock.Elapsed.TotalMilliseconds; continue; }
            next = Math.Max(next + ms, clock.Elapsed.TotalMilliseconds);
            long due = -(long)(Math.Max(0.1, next - clock.Elapsed.TotalMilliseconds) * 10000);
            if (timer == IntPtr.Zero || !SetWaitableTimer(timer, ref due, 0, IntPtr.Zero, IntPtr.Zero, false)) Thread.Sleep(1); else WaitForSingleObject(timer, 50);
            // One at a time: while the last is not drawn yet there is no next.
            if (pending > 0) continue;
            pending = 1;
            home.BeginInvoke(DispatcherPriority.Render, new Action(delegate { pending = 0; if (every > 0 && every < 15) tick(); }));
        }
    }
}
