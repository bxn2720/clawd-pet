// Clawd's window, his menu, his speech bubble and his line to Claude.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using Microsoft.Win32;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

static class Native
{
    [StructLayout(LayoutKind.Sequential)] public struct LastInput { public uint Size; public uint Time; }
    [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LastInput i);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int c);
    [DllImport("shell32.dll")] static extern int SHQueryUserNotificationState(out int s);

    public static double InputIdle()
    {
        var i = new LastInput { Size = 8 };
        return GetLastInputInfo(ref i) ? unchecked((uint)Environment.TickCount - i.Time) : 0;
    }

    /// Off the taskbar and Alt+Tab, and a click never takes the keyboard from you.
    public static void Quiet(Window w)
    {
        var h = new WindowInteropHelper(w).Handle;
        SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x80 | 0x08000000);
    }

    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);

    [DllImport("user32.dll")] static extern void keybd_event(byte key, byte scan, uint flags, IntPtr extra);

    /// The voice typing of Windows, which writes where the cursor stands: Windows key and H.
    public static void VoiceTyping()
    {
        keybd_event(0x5B, 0, 1, IntPtr.Zero); keybd_event(0x48, 0, 0, IntPtr.Zero);
        keybd_event(0x48, 0, 2, IntPtr.Zero); keybd_event(0x5B, 0, 3, IntPtr.Zero);
    }

    public static Func<int> State = () => { int s; return SHQueryUserNotificationState(out s) == 0 ? s : 0; };

    /// A game, a film or a presentation has the whole screen.
    public static bool FullScreen() { int s = State(); return s >= 2 && s <= 4; }

    /// Games and films (2) he keeps you company in. Only where a program owns the screen
    /// alone and a window above it would throw it out (3), and while you present (4), he goes.
    public static bool Hides(int state) { return state == 3 || state == 4; }

    delegate bool Each(IntPtr h, IntPtr l);
    [StructLayout(LayoutKind.Sequential)] struct Box { public int L, T, R, B; }
    [DllImport("user32.dll")] static extern bool EnumWindows(Each e, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Box r);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int size);

    /// Whether a game or a film fills this screen. The topmost large window on it decides,
    /// so that he knows it also while you click on something on another screen.
    public static Func<System.Windows.Forms.Screen, bool> Covered = screen => {
        var b = screen.Bounds;
        bool full = false;
        EnumWindows((h, l) => {
            Box r;
            int cloaked;
            if (!IsWindowVisible(h) || IsIconic(h) || !GetWindowRect(h, out r)) return true;
            if (DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0) return true;
            // Overlays that clicks pass through are nobody's screen.
            if ((GetWindowLong(h, -20) & (0x20 | 0x80)) != 0) return true;
            double w = Math.Min(r.R, b.Right) - Math.Max(r.L, b.Left), t = Math.Min(r.B, b.Bottom) - Math.Max(r.T, b.Top);
            if (w <= 0 || t <= 0 || w * t < 0.9 * b.Width * b.Height) return true;
            var name = new StringBuilder(64);
            GetClassName(h, name, 64);
            bool desktop = name.ToString() == "Progman" || name.ToString() == "WorkerW";
            // A maximized window with its title bar is a window, even where the taskbar hides itself.
            bool window = IsZoomed(h) && (GetWindowLong(h, -16) & 0xC00000) == 0xC00000;
            full = !desktop && !window && r.L <= b.Left && r.T <= b.Top && r.R >= b.Right && r.B >= b.Bottom;
            return false;
        }, IntPtr.Zero);
        return full;
    };

    /// Above a full screen that came after him.
    public static void OnTop(Window w) { SetWindowPos(new WindowInteropHelper(w).Handle, new IntPtr(-1), 0, 0, 0, 0, 0x1 | 0x2 | 0x10 | 0x200); }

    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
    public static Func<IntPtr> InFront = GetForegroundWindow;

    /// Minecraft for Java, up to 1.12 and after it: in full screen it gets the screen for itself
    /// without having asked for that, and unlike other such games it shares it without harm.
    public static bool Shares(string windowClass) { return windowClass == "LWJGL" || windowClass == "GLFW30"; }

    static IntPtr Alone()
    {
        if (State() != 3) return IntPtr.Zero;
        var h = InFront();
        var name = new StringBuilder(64);
        return h != IntPtr.Zero && GetClassName(h, name, 64) > 0 && Shares(name.ToString()) ? h : IntPtr.Zero;
    }

    static IntPtr asked;
    static int times;
    static DateTime askedAt;

    /// Has such a game share this screen: one pixel higher than it, below the edge where nobody
    /// sees it, Windows shows other windows above it again. A game that undoes it is let be.
    public static void Share(System.Windows.Forms.Screen screen)
    {
        var h = Alone();
        Box r;
        if (h == IntPtr.Zero || !GetWindowRect(h, out r)) return;
        var b = screen.Bounds;
        if (r.L > b.Left || r.T > b.Top || r.R < b.Right || r.B != b.Bottom) return;
        if (h != asked || (DateTime.UtcNow - askedAt).TotalSeconds > 20) times = 0;
        if (times >= 3) return;
        asked = h; askedAt = DateTime.UtcNow; times++;
        // In true pixels, whatever the screens are enlarged to.
        var was = IntPtr.Zero;
        try { was = SetThreadDpiAwarenessContext(new IntPtr(-4)); } catch (EntryPointNotFoundException) { }
        if (GetWindowRect(h, out r)) SetWindowPos(h, IntPtr.Zero, 0, 0, r.R - r.L, r.B - r.T + 1, 0x2 | 0x4 | 0x10 | 0x4000);
        if (was != IntPtr.Zero) SetThreadDpiAwarenessContext(was);
    }

    /// Whether he should be out of the way now.
    public static Func<bool> InTheWay = () => Hides(State()) && Alone() == IntPtr.Zero;

    public static void ShowClaude()
    {
        foreach (var p in Process.GetProcessesByName("claude"))
        {
            var h = p.MainWindowHandle;
            if (h == IntPtr.Zero) continue;
            if (IsIconic(h)) ShowWindow(h, 9);
            SetForegroundWindow(h);
            return;
        }
    }
}

class Question { public string Text, Header; public bool Multi; public List<string[]> Options = new List<string[]>(); }
class Ask { public string Id; public List<Question> Questions = new List<Question>(); }
/// A question an answer of Claude ended with; it is answered in the chat.
class Wait { public string Id, Text; public double At; }

/// Reads what the Claude mod writes: one small file for each session.
class Link
{
    static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 4000000 };
    public readonly string Dir;
    readonly Dictionary<string, int> nonces = new Dictionary<string, int>();
    readonly HashSet<string> done = new HashSet<string>();
    public bool Working, Permission;
    public string Work = "think";
    public double CodeSince; // the longest at it counts
    public Ask Ask;
    public Wait Wait;
    const double WaitsFor = 600000; // ten minutes, then he lets it be
    public Action<string> OnEmote = delegate { };

    public Link(string dir)
    {
        Dir = dir;
        Directory.CreateDirectory(Path.Combine(dir, "sessions"));
        Directory.CreateDirectory(Path.Combine(dir, "answers"));
    }

    static object Get(Dictionary<string, object> d, string k) { object v; return d.TryGetValue(k, out v) ? v : null; }
    static string Str(Dictionary<string, object> d, string k) { return Get(d, k) as string ?? ""; }

    public void Read()
    {
        bool working = false, permission = false;
        string work = "think";
        double since = 0;
        Ask ask = null;
        Wait wait = null;
        double now = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
        foreach (var file in Directory.GetFiles(Path.Combine(Dir, "sessions"), "*.json"))
        {
            try
            {
                string text;
                using (var f = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var r = new StreamReader(f, Encoding.UTF8)) text = r.ReadToEnd();
                var d = Json.DeserializeObject(text) as Dictionary<string, object>;
                if (d == null) continue;
                // A session that ended without a word stops counting after a while.
                bool fresh = now - Convert.ToDouble(Get(d, "at")) < 90000;
                int nonce = Convert.ToInt32(Get(d, "nonce")), seen;
                if (nonces.TryGetValue(file, out seen) ? nonce != seen : fresh && nonce > 0)
                    if (fresh) OnEmote(Str(d, "emote"));
                nonces[file] = nonce;
                if (!fresh) continue;
                if (true.Equals(Get(d, "working"))) 
                {
                    working = true; work = Str(d, "work");
                    double began = Convert.ToDouble(Get(d, "codeSince") ?? 0);
                    if (began > 0 && (since == 0 || began < since)) since = began;
                }
                if (true.Equals(Get(d, "permission"))) permission = true;
                if (ask == null) { ask = Parse(Get(d, "ask") as Dictionary<string, object>); if (ask != null && done.Contains(ask.Id)) ask = null; }
                var left = Get(d, "wait") as Dictionary<string, object>;
                if (left != null)
                {
                    var one = new Wait { Text = Str(left, "text"), At = Convert.ToDouble(Get(left, "at") ?? 0) };
                    one.Id = "wait-" + one.At.ToString("0", CultureInfo.InvariantCulture);
                    // Of several the newest counts.
                    if (one.Text != "" && now - one.At < WaitsFor && !done.Contains(one.Id) && (wait == null || one.At > wait.At)) wait = one;
                }
            }
            catch (Exception) { } // half written: the next look has it whole
        }
        Working = working; Permission = permission; Work = work; Ask = ask; Wait = wait; CodeSince = since;
    }

    public static Ask Parse(Dictionary<string, object> d)
    {
        if (d == null) return null;
        var a = new Ask { Id = Str(d, "id") };
        if (!Regex.IsMatch(a.Id, "^[A-Za-z0-9_-]{1,120}$")) return null;
        foreach (var o in (object[])Get(d, "questions"))
        {
            var q = (Dictionary<string, object>)o;
            var one = new Question { Text = Str(q, "question"), Header = Str(q, "header"), Multi = true.Equals(Get(q, "multiSelect")) };
            foreach (var p in (Get(q, "options") as object[]) ?? new object[0])
            {
                var c = (Dictionary<string, object>)p;
                one.Options.Add(new[] { Str(c, "label"), Str(c, "description"), Str(c, "preview") });
            }
            a.Questions.Add(one);
        }
        return a.Questions.Count == 0 ? null : a;
    }

    /// Hides the question here; it stays open in Claude.
    public void Dismiss(string id) { done.Add(id); if (Wait != null && Wait.Id == id) Wait = null; else Ask = null; }

    public void Answer(string id, Dictionary<string, string> answers)
    {
        string to = Path.Combine(Dir, "answers", id + ".json"), tmp = to + ".tmp";
        File.WriteAllText(tmp, Json.Serialize(new Dictionary<string, object> { { "id", id }, { "answers", answers } }), new UTF8Encoding(false));
        if (File.Exists(to)) File.Delete(to);
        File.Move(tmp, to);
        Dismiss(id);
    }
}

/// The answers given so far. They stay as long as the question does: so one can go back to an
/// earlier question, and go on in the bubble or in the small chat where the other one stopped.
class Reply
{
    static readonly Dictionary<string, Reply> all = new Dictionary<string, Reply>();
    readonly Ask ask;
    readonly List<string>[] picked;
    readonly string[] own;
    int step;

    Reply(Ask a) { ask = a; picked = a.Questions.Select(q => new List<string>()).ToArray(); own = a.Questions.Select(q => "").ToArray(); }

    public static Reply To(Ask a)
    {
        Reply r;
        if (!all.TryGetValue(a.Id, out r)) all[a.Id] = r = new Reply(a);
        return r;
    }

    public string Title { get { return L.T("question") + (own.Length > 1 ? "  (" + L.T("of", step + 1, own.Length) + ")" : ""); } }
    public bool First { get { return step == 0; } }
    public void Back() { if (step > 0) step--; }

    string Value(int i)
    {
        var said = ask.Questions[i].Options.Select(o => o[0]).Where(picked[i].Contains).ToList();
        if (own[i].Trim() != "") said.Add(own[i].Trim());
        return string.Join(", ", said);
    }

    /// Puts the question he is at into `to`. `again` draws the next one, `end` takes all the answers.
    public void Draw(StackPanel to, Action again, Action<Dictionary<string, string>> end)
    {
        int now = step;
        var q = ask.Questions[now];
        Action next = delegate {
            if (Value(now) == "") return;
            if (now + 1 < own.Length) { step = now + 1; again(); return; }
            all.Remove(ask.Id);
            var answers = new Dictionary<string, string>();
            for (int i = 0; i < own.Length; i++) answers[ask.Questions[i].Text] = Value(i);
            end(answers);
        };
        to.Children.Add(Ui.Label(q.Text, Ui.Ink, 15, true));
        foreach (var option in q.Options)
        {
            string label = option[0];
            var words = new StackPanel();
            words.Children.Add(Ui.Label(label, Ui.Ink, 14, true));
            if (option[1] != "") words.Children.Add(Ui.Label(option[1], Ui.Dim, 12.5, false));
            Border row = null;
            row = Ui.Row(words, delegate {
                if (!q.Multi) { picked[now].Clear(); picked[now].Add(label); own[now] = ""; next(); return; }
                if (!picked[now].Remove(label)) picked[now].Add(label);
                row.BorderBrush = picked[now].Contains(label) ? Ui.Title : Ui.Line;
            });
            // Back at a question, what was chosen is still marked.
            if (picked[now].Contains(label)) row.BorderBrush = Ui.Title;
            row.Margin = new Thickness(0, 8, 0, 0);
            if (option[2] != "") row.ToolTip = new TextBlock { Text = option[2], FontFamily = new FontFamily("Consolas"), MaxWidth = 600 };
            to.Children.Add(row);
        }
        var or = Ui.Label(L.T("orown"), Ui.Dim, 12.5, false); or.Margin = new Thickness(0, 12, 0, -4);
        to.Children.Add(or);
        var line = new DockPanel { Margin = new Thickness(0, 10, 0, 0) };
        var box = new TextBox { Text = own[now], Background = Ui.Well, Foreground = Ui.Ink, CaretBrush = Ui.Ink, BorderBrush = Ui.Line, Padding = new Thickness(8, 6, 8, 6), FontSize = 14, ToolTip = L.T("own") };
        box.TextChanged += delegate { own[now] = box.Text; };
        // Of several answers one's own is one more; else it takes the place of the chosen one.
        Action send = delegate { if (!q.Multi && box.Text.Trim() != "") picked[now].Clear(); next(); };
        box.KeyDown += (s, e) => { if (e.Key == Key.Enter) { e.Handled = true; send(); } };
        var go = new Border { Background = Ui.Accent, CornerRadius = new CornerRadius(8), Margin = new Thickness(8, 0, 0, 0), Child = Ui.Press(q.Multi ? L.T("done") : L.T("send"), send, Ui.On, new Thickness(12, 6, 12, 6)) };
        DockPanel.SetDock(go, Dock.Right);
        line.Children.Add(go);
        line.Children.Add(box);
        to.Children.Add(line);
    }
}

/// The speech bubble: a question with its answers, or a word that Claude waits.
class Bubble : Window
{
    readonly StackPanel body = new StackPanel { Margin = new Thickness(18, 14, 18, 16) };
    public string Key = "";
    public Action<Dictionary<string, string>> OnAnswer = delegate { };
    public Action OnDismiss = delegate { };

    public Bubble()
    {
        WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
        Topmost = true; ShowInTaskbar = false; ShowActivated = false; ResizeMode = ResizeMode.NoResize;
        SizeToContent = SizeToContent.Height; Width = 400; Title = "Clawd";
        FontFamily = new FontFamily("Segoe UI"); FontSize = 14;
        var frame = new Border {
            BorderThickness = new Thickness(1.5), CornerRadius = new CornerRadius(14),
            Child = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 560, Content = body },
        };
        Content = frame;
        Ui.Dress(this, frame);
        Ui.Changed += delegate { Ui.Dress(this, frame); };
    }

    static Border Row(UIElement inside, Action press) { var r = Ui.Row(inside, press); r.Margin = new Thickness(0, 8, 0, 0); return r; }

    void Head(string title, Action back = null)
    {
        body.Children.Clear();
        var top = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        var x = new Border { Background = Brushes.Transparent, Cursor = Cursors.Hand, Padding = new Thickness(8, 0, 0, 0), Child = Ui.Label("\u2715", Ui.Dim, 13, false), ToolTip = L.T("hide") };
        x.MouseLeftButtonUp += delegate { OnDismiss(); };
        DockPanel.SetDock(x, Dock.Right);
        top.Children.Add(x);
        if (back != null) { var b = Ui.Press("\u2039  " + L.T("back"), back); b.Padding = new Thickness(0, 0, 14, 0); DockPanel.SetDock(b, Dock.Left); top.Children.Add(b); }
        top.Children.Add(Ui.Label(title, Ui.Title, 12.5, true));
        body.Children.Add(top);
    }

    public void ShowAsk(Ask a)
    {
        var reply = Reply.To(a);
        Key = a.Id;
        Head(reply.Title, reply.First ? (Action)null : delegate { reply.Back(); ShowAsk(a); });
        reply.Draw(body, delegate { ShowAsk(a); }, OnAnswer);
    }

    public void ShowPermission()
    {
        Key = "permission";
        Head(L.T("waiting"));
        body.Children.Add(Ui.Label(L.T("permission"), Ui.Ink, 15, true));
        body.Children.Add(Row(Ui.Label(L.T("switch"), Ui.Ink, 14, true), Native.ShowClaude));
    }

    /// Something he tells by himself, and a button below it if there is more.
    public void ShowCard(string key, string title, string text, string button, Action press)
    {
        Key = key;
        Head(title);
        body.Children.Add(Ui.Label(text, Ui.Ink, 15, true));
        if (button != "") body.Children.Add(Row(Ui.Label(button, Ui.Ink, 14, true), press));
    }

    /// The question at the end of an answer; once you go there he has done his part.
    public void ShowWait(Wait w)
    {
        Key = w.Id;
        Head(L.T("question"));
        body.Children.Add(Ui.Label(w.Text, Ui.Ink, 15, true));
        body.Children.Add(Row(Ui.Label(L.T("switch"), Ui.Ink, 14, true), delegate { Native.ShowClaude(); OnDismiss(); }));
    }

    protected override void OnClosing(CancelEventArgs e) { if (!App.Quitting) { e.Cancel = true; OnDismiss(); } }
}

/// Where he shows himself. The mod reads and writes the same file.
static class Whereabouts
{
    static string file;
    public static string Now = "both";

    public static void Load(string dir) { file = Path.Combine(dir, "ort.txt"); Look(); }

    public static void Look()
    {
        try
        {
            string was = File.Exists(file) ? File.ReadAllText(file).Trim() : "both";
            if (was == "both" || was == "app" || was == "desktop") Now = was;
        }
        catch (Exception) { }
    }

    public static void Set(string to) { Now = to; File.WriteAllText(file, to); }
}

/// Where his program lies, so that he is found again after he was quit: `/clawd both`
/// starts what `programm.txt` names, and the search of Windows what is in the Start menu.
static class Home
{
    public static string Me { get { return Process.GetCurrentProcess().MainModule.FileName; } }
    static string Entry { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Clawd.lnk"); } }

    /// In the folder Claude keeps its plugins in: nobody finds him there, and the next
    /// version of the mod gets a folder of its own and leaves him behind.
    public static bool Hidden(string path) { return path.Replace('/', '\\').IndexOf(@"\.claude\plugins\", StringComparison.OrdinalIgnoreCase) >= 0; }

    /// Out of there into the folder he shares with the mod; true when the one there takes over.
    public static bool Move(string dir, string me, bool auto)
    {
        if (!Hidden(me)) return false;
        string home = Path.Combine(dir, "Clawd.exe"), fresh = home + ".neu";
        try
        {
            if (!File.Exists(home) || Age(me) > Age(home))
            {
                File.Copy(me, fresh, true);
                File.Delete(home);
                File.Move(fresh, home);
            }
        }
        catch (Exception) { try { File.Delete(fresh); } catch (Exception) { } } // that one runs just now
        if (!File.Exists(home)) return false;
        try { Process.Start(new ProcessStartInfo(home, auto ? "--auto" : "") { UseShellExecute = false, WorkingDirectory = dir }); return true; }
        catch (Exception) { return false; }
    }

    static Version Age(string file)
    {
        try { return System.Reflection.AssemblyName.GetAssemblyName(file).Version; } catch (Exception) { return new Version(0, 0); }
    }

    /// Whether an entry that leads there is to lead here instead: nothing is there any more,
    /// or an older one, which would come back each time the PC starts.
    public static bool Outdated(string path) { return !File.Exists(path) || Hidden(path) || Age(path) < Update.Mine; }

    /// Started by hand while an older one from another folder runs: that one makes room.
    public static bool Relieve(Mutex one)
    {
        bool gone = false;
        int me = Process.GetCurrentProcess().Id, here = Process.GetCurrentProcess().SessionId;
        foreach (var p in Process.GetProcesses())
        {
            try
            {
                // A second download is called "Clawd (1).exe".
                if (p.Id == me || p.SessionId != here || !p.ProcessName.StartsWith("Clawd", StringComparison.OrdinalIgnoreCase)) continue;
                var name = System.Reflection.AssemblyName.GetAssemblyName(p.MainModule.FileName);
                if (name.Name != "Clawd" || name.Version >= Update.Mine) continue;
                p.Kill(); p.WaitForExit(5000); gone = true;
            }
            catch (Exception) { } // another program, or gone already
        }
        if (!gone) return false;
        try { return one.WaitOne(5000); } catch (AbandonedMutexException) { return true; }
    }

    public static void Settle(string dir, string me)
    {
        try { File.WriteAllText(Path.Combine(dir, "programm.txt"), me); } catch (Exception) { }
        try
        {
            var shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            var link = Do(shell, "CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, Entry);
            // One that leads to a program still there, and no older one, stays as it is.
            if (File.Exists(Entry))
            {
                string to = Do(link, "TargetPath", System.Reflection.BindingFlags.GetProperty) as string ?? "";
                if (!Outdated(to)) return;
            }
            Do(link, "TargetPath", System.Reflection.BindingFlags.SetProperty, me);
            Do(link, "WorkingDirectory", System.Reflection.BindingFlags.SetProperty, Path.GetDirectoryName(me));
            Do(link, "Save", System.Reflection.BindingFlags.InvokeMethod);
        }
        catch (Exception) { } // no Start menu on this PC, or none that may be written
    }

    static object Do(object on, string what, System.Reflection.BindingFlags how, params object[] with) { return on.GetType().InvokeMember(what, how, null, on, with); }
}

/// Whether Windows starts him when you sign in: the entry other programs use too, so
/// Task Manager and the Windows settings list him, and a "disabled" there counts here.
static class Autostart
{
    public static string Root = @"Software\Microsoft\Windows\CurrentVersion\";
    const string Name = "Clawd", Runs = "Run", Allowed = @"Explorer\StartupApproved\Run";

    static string Me { get { return Process.GetCurrentProcess().MainModule.FileName; } }
    static string Command { get { return "\"" + Me + "\" --auto"; } }

    static object Read(string key)
    {
        using (var k = Registry.CurrentUser.OpenSubKey(Root + key)) return k == null ? null : k.GetValue(Name);
    }

    public static bool On
    {
        get
        {
            try
            {
                var off = Read(Allowed) as byte[];
                return Read(Runs) is string && (off == null || off.Length == 0 || off[0] % 2 == 0);
            }
            catch (Exception) { return false; }
        }
    }

    public static void Set(bool on)
    {
        try
        {
            using (var k = Registry.CurrentUser.CreateSubKey(Root + Runs))
                if (on) k.SetValue(Name, Command); else k.DeleteValue(Name, false);
            using (var k = Registry.CurrentUser.OpenSubKey(Root + Allowed, true))
                if (k != null) k.DeleteValue(Name, false);
        }
        catch (Exception) { } // not allowed on this PC: the switch stays where it was
    }

    /// He was moved to another folder, or the entry leads to an older one: it comes along.
    public static void Follow()
    {
        try
        {
            string was = Read(Runs) as string;
            string from = was == null ? "" : was.Split('"').ElementAtOrDefault(1) ?? "";
            if (was == null || was == Command || !Home.Outdated(from)) return;
            using (var k = Registry.CurrentUser.OpenSubKey(Root + Runs, true)) k.SetValue(Name, Command);
        }
        catch (Exception) { }
    }
}

/// `vollbild.txt`: whether he stands before a game or film in full screen or behind it,
/// and whether a question brings him forward there.
static class InFull
{
    static string file;
    public static bool Front = true, Asks = true;

    public static void Load(string dir)
    {
        file = Path.Combine(dir, "vollbild.txt");
        Front = Asks = true;
        try
        {
            var words = File.Exists(file) ? File.ReadAllText(file).Split(' ', '\r', '\n') : new string[0];
            Front = !words.Contains("behind");
            Asks = !words.Contains("quiet");
        }
        catch (Exception) { }
    }

    public static void Set(bool front, bool asks)
    {
        Front = front; Asks = asks;
        File.WriteAllText(file, (front ? "front" : "behind") + " " + (asks ? "asks" : "quiet"));
    }
}

/// `gleich.txt`: "off" where he and the one in the app shall not do the same while coding.
static class InStep
{
    static string file;
    public static bool On = true;

    public static void Load(string dir)
    {
        file = Path.Combine(dir, "gleich.txt");
        try { On = !(File.Exists(file) && File.ReadAllText(file).Trim() == "off"); } catch (Exception) { On = true; }
    }

    public static void Set(bool on) { On = on; File.WriteAllText(file, on ? "on" : "off"); }
}

/// `farbe.txt`: his colour, as "#D97757"; the app's Clawd and `/clawd blue` share it.
static class Skin
{
    public static readonly string[] All = { "#D97757", "#D64545", "#E87FB0", "#9B7BE0", "#5B8DEF", "#3FB8AF", "#6BB35A", "#E9B93F", "#9A9A98", "#3A3A3D" };
    static string file;
    public static string Now = All[0];

    public static void Load(string dir) { file = Path.Combine(dir, "farbe.txt"); Dye(All[0]); Look(); }

    public static void Look()
    {
        try
        {
            string was = File.Exists(file) ? File.ReadAllText(file).Trim() : All[0];
            if (was != Now && Regex.IsMatch(was, "^#[0-9A-Fa-f]{6}$")) Dye(was);
        }
        catch (Exception) { }
    }

    public static void Set(string to) { Dye(to); File.WriteAllText(file, to); }

    static void Dye(string to) { Now = to.ToUpperInvariant(); Sprite.Dye(Now); }
}

/// `aus.txt`: the emotes the person does not want to see, here and in the app.
static class Muted
{
    public static readonly string[][] Groups = {
        new[] { "emotes", "flip party wave dance breakdance hula happy love sad startle" },
        new[] { "hobby", "guitar skate jetpack magic juggle paint gum pizza cocoa train watch game hat" },
        new[] { "music", "sing drums dj piano conga robot sax disco charmer" },
        new[] { "sport", "soccer basket boxing rope hoop trampoline surf yoga swing fish race bowling golf ski archer unicycle pogo" },
        new[] { "adventure", "coaster firework rocket moon ufo balloon cannon hero treasure ninja saber tornado mine carpet submarine portal dino" },
        new[] { "cosy", "campfire rain snowman garden kite bubbles selfie gift cake icecream read stars bath hammock sandcastle popcorn" },
        new[] { "silly", "stack twins ghost giant laugh sneeze dizzy banana pie melt" },
        new[] { "move", "walk crab stretch look yawn sleep" },
        new[] { "work", "type code pc matrix think search cook carry" } };
    static string file, was = "";
    public static readonly HashSet<string> Off = new HashSet<string>();
    /// Told each time the list is another.
    public static Action Changed = delegate { };

    public static bool Is(string id) { return Off.Contains(id == "sleep" ? "yawn" : id); }

    public static void Load(string dir) { file = Path.Combine(dir, "aus.txt"); was = ""; Off.Clear(); Look(); }

    public static void Look()
    {
        try
        {
            string now = File.Exists(file) ? File.ReadAllText(file).Trim() : "";
            if (now == was) return;
            was = now;
            var known = Groups.SelectMany(g => g[1].Split(' '));
            Off.Clear();
            Off.UnionWith(now.Split(' ').Where(known.Contains));
            Changed();
        }
        catch (Exception) { }
    }

    public static void Set(string id, bool off)
    {
        if (off) Off.Add(id); else Off.Remove(id);
        Save();
    }

    public static void Clear() { Off.Clear(); Save(); }

    static void Save()
    {
        was = string.Join(" ", Off.OrderBy(o => o, StringComparer.Ordinal));
        File.WriteAllText(file, was);
        Changed();
    }
}

class PetWindow : Window
{
    readonly Pet pet = new Pet();
    readonly PetView view = new PetView();
    readonly Bubble bubble = new Bubble();
    readonly Panel panel;
    readonly Link link;
    readonly World world = new World();
    readonly string sizeFile;
    double chosen = 6; // his size as it is on a Full HD screen
    readonly Stopwatch clock = Stopwatch.StartNew();
    Ticker ticker;
    double last, footY = double.NaN, fall, dpi = 1, lookAt, loveAt = -1e9;
    bool pressed, held, hidden, permissionSeen, wasSent;
    int inTheWay;
    bool high; // let go of from high up
    double air; // ms since
    Vector speed;           // how he flies, in units a second
    bool flung; int bounces; double hardest;
    readonly Queue<KeyValuePair<double, Point>> swung = new Queue<KeyValuePair<double, Point>>(); // where the mouse was while it held him
    List<Ledge> ledges = new List<Ledge>(); double ledgesAt = -1e9;
    Ledge perch;            // the window he is on
    int lost;               // looks since something lies before it
    bool leaping; double leapAt, leapLong, leapHigh; Point leapFrom, leapTo; Ledge leapOn;
    double goneAt;
    Point grip;
    Point? stand;

    // Windows wakes a timer every 15.6 ms: with 15 he moves at 62 frames a second, with 20
    // at 31 and with 40 at 21.
    const double Swift = 15;

    public PetWindow(string dir)
    {
        link = new Link(dir);
        InFull.Load(dir); InStep.Load(dir); Call.Load(dir);
        Skin.Load(dir); Wear.Load(dir); Ui.Load(dir); Wishes.Load(dir);
        Facts.Load(dir, Path.Combine(Path.GetDirectoryName(Path.GetFullPath(dir).TrimEnd('\\')) ?? dir, "projects"));
        greeted = Path.Combine(dir, "gratuliert.txt");
        Muted.Load(dir);
        world.Off = Muted.Off;
        Muted.Changed = Wear.Changed = Companions.Changed = delegate { ContextMenu = Menu(); };
        pet.Climbs = delegate { if (Hops.On) Climb(); };
        link.OnEmote = pet.Play;
        sizeFile = Path.Combine(dir, "groesse.txt");
        double size;
        if (File.Exists(sizeFile) && double.TryParse(File.ReadAllText(sizeFile), out size) && size >= 3 && size <= 12) view.Scale = chosen = size;
        Title = "Clawd"; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
        Topmost = true; ShowInTaskbar = false; ShowActivated = false; ResizeMode = ResizeMode.NoResize;
        Opacity = 0; // until the first look around says that he may be seen
        RenderOptions.SetEdgeMode(view, EdgeMode.Aliased);
        Content = view;
        ContextMenu = Menu();
        Resize(view.Scale);

        panel = new Panel(Sessions.OfThisPc(dir));
        panel.Remember(dir);
        panel.Room = Here;
        panel.Moved = delegate { PlaceAbove(panel); };
        panel.OnSent = delegate { pet.Play("happy"); };
        panel.OnAnswer = (id, a) => { link.Answer(id, a); pet.Play("happy"); };
        panel.Shown = () => Hertz.Of(HisScreen().DeviceName);
        Panel.Receive(this, png => { if (!Steve.Take(png)) panel.TakeSkin(null); });
        panel.Perform = Perform; panel.Fall = LetFall;
        panel.OwnWindow = delegate { OpenOwn(dir); };
        panel.IsVisibleChanged += delegate { aside = false; };

        // Called with his window open: away with it, as with the wheel. But not with what is
        // written in it, unless he is told goodbye.
        caller.Called = delegate {
            double now = clock.ElapsedMilliseconds;
            if (hidden || held || AppTalk.On || now - calledAt < 1500 || (panel.IsVisible ? panel.Written : behind)) return;
            calledAt = now;
            if (panel.IsVisible) { panel.Hide(); return; }
            if (pet.Asleep) pet.Wake(); else if (!Busy) pet.Play("wave");
            panel.OpenCalled(); PlaceAbove(panel);
        };
        caller.Parted = delegate { if (panel.IsVisible) { calledAt = clock.ElapsedMilliseconds; panel.Hide(); } };
        panel.Speaking = delegate { caller.Stop(); listening = false; };

        bubble.OnAnswer = a => { link.Answer(bubble.Key, a); HideBubble(); pet.Play("happy"); };
        bubble.OnDismiss = delegate { if (bubble.Key == "permission") permissionSeen = true; else if (card != null && bubble.Key == card.Key) card = null; else link.Dismiss(bubble.Key); HideBubble(); };

        SourceInitialized += delegate {
            Native.Quiet(this);
            dpi = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M11;
            var area = Area(Forms.Screen.PrimaryScreen);
            footY = area.Bottom;
            pet.X = (area.Right - 200) / view.Scale;
            // Not onto a screen that is gone.
            if (stand != null && Forms.Screen.AllScreens.Any(s => Area(s).Contains(stand.Value.X, stand.Value.Y - 20))) { footY = stand.Value.Y; pet.X = stand.Value.X / view.Scale; }
            Suit();
            Place();
        };
        MouseEnter += delegate {
            if (pet.Asleep) pet.Wake();
            else if (pet.Act == "" && !Busy && !held && clock.ElapsedMilliseconds - loveAt > 60000) { loveAt = clock.ElapsedMilliseconds; pet.Play("love"); }
        };
        MouseLeftButtonDown += (s, e) => { pressed = true; grip = Mouse_(); swung.Clear(); CaptureMouse(); };
        // The wheel, pressed: your sessions; pressed again: away with them.
        MouseDown += (s, e) => {
            if (e.ChangedButton != MouseButton.Middle) return;
            e.Handled = true;
            if (panel.IsVisible) panel.Hide(); else { panel.Open(); PlaceAbove(panel); }
        };
        MouseMove += delegate { if (pressed && !held && (Mouse_() - grip).Length > 6) held = true; };
        MouseLeftButtonUp += delegate {
            if (pressed && !held) { if (pet.Asleep) pet.Wake(); else pet.Play(Muted.Is("flip") ? "happy" : "flip"); }
            pressed = false; ReleaseMouseCapture();
        };
        LostMouseCapture += delegate { if (held) { held = false; LetGo(); } pressed = false; };
        ContextMenuOpening += delegate { Native.SetForegroundWindow(new WindowInteropHelper(this).Handle); };

        ticker = new Ticker(Swift, delegate {
            Tick();
            // (A timer of 20 ms comes 31 times a second, one of 33 only 21 times.) Quick while he moves, unhurried while he only breathes or types, and beside a game
            // or a film, which need the computer more than he does.
            bool moves = held || world.Falling || pet.Act != "" && pet.Act != "watch" && pet.Act != "game";
            ticker.Every = moves ? Smooth.Now == 60 ? Swift : Smooth.Now == 30 ? 20 : 1000.0 / Smooth.Now : pet.Asleep ? 40 : 20;
        });
        var look = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        look.Tick += delegate { Look(); };
        look.Start();
    }

    // ---- what he is asked to show out of his window

    bool aside;       // he stands beside the window and not below it
    double panelFoot; // where its lower edge stays meanwhile
    string after = ""; // what he shows once he has landed there

    /// Beside his window, where nothing of what he shows is hidden behind it.
    double Beside()
    {
        var area = Here();
        double half = PetView.W / 2 * view.Scale, x = pet.X * view.Scale;
        if (aside || !panel.IsVisible) return x;
        double left = panel.Left - half, right = panel.Left + panel.ActualWidth + half;
        bool l = left - half * 0.7 > area.Left, r = right + half * 0.7 < area.Right;
        if (!l && !r) return x;
        aside = true; panelFoot = panel.Top + panel.ActualHeight;
        return l && (!r || Math.Abs(left - x) < Math.Abs(right - x)) ? left : right;
    }

    void Perform(string id)
    {
        if (held || world.Falling) { after = id; return; }
        double x = Beside();
        if (Math.Abs(x - pet.X * view.Scale) < 4) { pet.Play(id); return; }
        after = id;
        LeapTo(new Point(x, Here().Bottom), null);
    }

    /// From the top of the screen, for the look of his parachute.
    void LetFall()
    {
        if (held) return;
        pet.X = Beside() / view.Scale;
        footY = Here().Top + 30 * view.Scale;
        LetGo();
        flung = false; speed = new Vector(); high = true;
    }

    Panel own;

    void OpenOwn(string dir)
    {
        if (own == null)
        {
            own = new Panel(Sessions.OfThisPc(dir));
            own.Free();
            own.Remember(dir);
            own.Room = Here; own.Shown = panel.Shown;
            own.OnSent = panel.OnSent; own.OnAnswer = panel.OnAnswer; own.Speaking = panel.Speaking;
        }
        panel.Hide();
        if (own.WindowState == WindowState.Minimized) own.WindowState = WindowState.Normal;
        own.Open();
    }

    // ---- what he has to say by himself: a birthday, or something useless

    class Card { public string Key = "", Title = "", Text = "", Button = ""; public Action Press; }
    Card card;
    int cards;
    string greeted;

    void Say(string title, string text, string button, Action press) { card = new Card { Key = "card" + ++cards, Title = title, Text = text, Button = button, Press = press }; }

    void TellFact()
    {
        Facts.Count(30, delegate { Dispatcher.BeginInvoke(new Action(delegate { if (card != null && card.Title == L.T("facts") && card.Button == "") TellFact(); })); });
        string one = Facts.One();
        if (one == "") Say(L.T("facts"), L.T(Facts.Known ? "factnone" : "factwait"), "", null); else Say(L.T("facts"), one, L.T("another"), TellFact);
        Look();
    }

    /// Each birthday of today once, and those of other people also the day before.
    void Congratulate()
    {
        var all = Birthdays.Today;
        world.Birthday = Wear.Party = all.Any(d => d.Who != "name");
        if (card != null || Birthdays.All.Count == 0) return;
        string day = Birthdays.Clock().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        string[] told;
        try { told = File.Exists(greeted) ? File.ReadAllLines(greeted) : new string[0]; } catch (Exception) { return; }
        if (told.Length == 0 || told[0] != day) told = new[] { day };
        var soon = Birthdays.All.Where(d => d.Who == "name" && Birthdays.Until(d) == 1);
        var next = all.Select(d => new { Day = d, Id = d.Who + " " + d.Name }).Concat(soon.Select(d => new { Day = d, Id = "soon " + d.Name })).FirstOrDefault(d => !told.Contains(d.Id));
        if (next == null) return;
        try { File.WriteAllLines(greeted, told.Concat(new[] { next.Id })); } catch (Exception) { return; }
        bool early = next.Id.StartsWith("soon ");
        string who = next.Day.Who, name = next.Day.Name;
        if (who == "you") Say(L.T("bdhappy"), L.T("bdyoutext"), L.T("thanks"), null);
        else if (who == "clawd") Say(L.T("bdclawd"), L.T("bdclawdtext"), L.T("bdhappy"), null);
        else Say(L.T("birthdays"), L.T(early ? "bdsoon" : "bdnametext", name), "", null);
        pet.Play(early ? "wave" : "cake");
    }

    // ---- his name, called out loud

    ICaller caller = new WindowsCaller();
    bool listening;
    string tongue;
    double listenAt, calledAt = -9999; // the latter so that "Claude, Claude!" does not open and close
    bool behind; // a game or a film fills his screen

    /// Not while the person dictates or talks, in his window or in the Claude app (its voice
    /// mode calls it by the same name): there the microphone belongs to that. And not during
    /// games and films in full screen, which a window opening by itself would disturb; one
    /// that is open can still be sent away.
    void Listen(bool covered)
    {
        behind = covered;
        bool want = Call.On && !hidden && (!covered || panel.IsVisible) && !panel.Speaks && !AppDictation.Busy && !AppTalk.On;
        double now = clock.ElapsedMilliseconds;
        if (!want) { if (listening) { caller.Stop(); listening = false; } return; }
        // Without a microphone he tries again now and then.
        if (listening && tongue == L.Code && (Call.Why == "" || now - listenAt < 30000)) return;
        listening = true; tongue = L.Code; listenAt = now;
        caller.Start(tongue);
    }

    bool Busy { get { return world.Working || world.Permission || world.Asking; } }

    Point Mouse_() { var p = Forms.Cursor.Position; return new Point(p.X / dpi, p.Y / dpi); }
    Rect Area(Forms.Screen s) { var a = s.WorkingArea; return new Rect(a.X / dpi, a.Y / dpi, a.Width / dpi, a.Height / dpi); }

    /// The screen he is on, asked a little above his feet.
    Forms.Screen HisScreen() { return Forms.Screen.FromPoint(new System.Drawing.Point((int)(pet.X * view.Scale * dpi), (int)((footY - 20) * dpi))); }
    Rect Here() { return Area(HisScreen()); }

    /// How long the shorter side of a screen is, in its pixels: so an upright one counts like
    /// one that lies, and what Windows enlarges by itself is not enlarged twice.
    public static Func<Forms.Screen, double> ShortSide = s => Math.Min(s.Bounds.Width, s.Bounds.Height);

    /// The chosen size on such a screen; whole, so that his pixels stay even.
    static double Fitting(double chosen, double side) { return Math.Max(2, Math.Min(30, Math.Round(chosen * side / 1080))); }

    /// As large as his screen asks for: after a move to another one, or a new resolution.
    void Suit()
    {
        double fit = Fitting(chosen, ShortSide(HisScreen()) / dpi);
        if (fit != view.Scale) Resize(fit);
    }

    void Resize(double scale)
    {
        pet.X = pet.X * view.Scale / scale;
        view.Scale = scale;
        Width = PetView.W * scale; Height = (PetView.H + PetView.Low) * scale;
        view.InvalidateVisual();
    }

    void Place()
    {
        Left = Math.Round(pet.X * view.Scale - Width / 2);
        Top = Math.Round(footY - PetView.H * view.Scale);
    }

    /// Let go of: from more than half the height of the screen he takes his parachute, and
    /// out of a swinging hand he flies.
    void LetGo()
    {
        var area = Here();
        fall = air = hardest = 0;
        bounces = 0;
        world.Falling = true;
        world.Chute = world.Leap = false;
        world.Tumble = 0;
        perch = null;
        high = area.Bottom - footY > area.Height / 2;
        speed = Swing();
        flung = Hops.On && speed.Length > 500;
        if (!flung) speed = new Vector();
        if (flung) Facts.Throw();
    }

    /// How fast the hand that held him moved in its last tenth of a second.
    Vector Swing()
    {
        double now = clock.Elapsed.TotalMilliseconds;
        while (swung.Count > 0 && now - swung.Peek().Key > 110) swung.Dequeue();
        if (swung.Count < 2) return new Vector();
        var a = swung.First(); var b = swung.Last();
        if (b.Key - a.Key < 8) return new Vector();
        var v = (b.Value - a.Value) * (1000 / (now - a.Key));
        return v.Length > 5200 ? v * (5200 / v.Length) : v;
    }

    /// Up onto a window, or down from the one he is on: in one leap.
    public void Climb()
    {
        if (held || world.Falling || hidden) return;
        var area = Here();
        double s = view.Scale, x = pet.X * s;
        Point to;
        Ledge on = null;
        if (perch != null)
        {
            // Beside the window if there is room, so that he does not fall past his own legs.
            to = new Point(Math.Max(area.Left + 8 * s, Math.Min(area.Right - 8 * s, x + (x > area.Left + area.Width / 2 ? -1 : 1) * 14 * s)), area.Bottom);
        }
        else
        {
            double where;
            on = Ledges.Pick(ledges = Ledges.Look(dpi), x, footY, area, out where);
            if (on == null) return;
            to = new Point(where, on.At.Top);
        }
        LeapTo(to, on);
    }

    void LeapTo(Point to, Ledge on)
    {
        var area = Here();
        double s = view.Scale;
        leapFrom = new Point(pet.X * s, footY); leapTo = to; leapOn = on; leapAt = clock.Elapsed.TotalMilliseconds;
        double far = (to - leapFrom).Length;
        leapLong = 480 + Math.Min(900, far * 0.75);
        leapHigh = Math.Min(Math.Max(20, Math.Min(footY, to.Y) - area.Top - 14 * s), 60 + far * 0.18);
        perch = null;
        leaping = world.Falling = world.Leap = true;
        world.Flung = flung = high = false;
    }

    /// The leap goes on: up, over, and there he is.
    void Leap(double now)
    {
        double k = Math.Min(1, (now - leapAt) / leapLong);
        // The window may have moved meanwhile.
        if (leapOn != null) { var is_ = Ledges.Again(leapOn, dpi); if (is_ != null) { leapTo.Offset(is_.At.Left - leapOn.At.Left, is_.At.Top - leapOn.At.Top); leapOn = is_; } else leapOn = null; }
        pet.X = (leapFrom.X + (leapTo.X - leapFrom.X) * k) / view.Scale;
        footY = leapFrom.Y + (leapTo.Y - leapFrom.Y) * k - 4 * leapHigh * k * (1 - k);
        if (k < 1) return;
        leaping = world.Leap = false;
        fall = 0; speed = new Vector(); air = 0;
        if (leapOn != null) { Sit(leapOn); pet.Play("land"); return; }
        if (footY < Here().Bottom - 0.5) return; // the window is gone: he falls
        world.Falling = false;
        pet.Play("land");
    }

    void Sit(Ledge on)
    {
        perch = on; lost = 0;
        footY = on.At.Top;
        world.Falling = world.Flung = world.Chute = flung = high = false;
        fall = 0; speed = new Vector();
    }

    /// On his window: he goes where it goes, and falls when it is gone.
    void Ride(Rect area)
    {
        var now = Sits.On ? Ledges.Again(perch, dpi) : null;
        if (now == null || now.At.Top < area.Top + 12 || now.At.Top > area.Bottom - 30 || now.At.Width < 120)
        {
            // Made larger until there is no room left on top of it: down he goes by parachute, if it is worth it.
            bool grown = Sits.On && (now == null ? Ledges.Filled(perch) : now.At.Top < area.Top + 12);
            perch = null;
            high = grown && area.Bottom - footY > 150;
            fall = air = ledgesAt = 0;
            return;
        }
        double by = now.At.Left - perch.At.Left;
        // Made smaller from the left it only pushes him.
        if (Math.Abs(now.At.Width - perch.At.Width) < 1) pet.X += by / view.Scale;
        perch = now;
        footY = now.At.Top;
    }

    void Fly(double ms, Rect area)
    {
        double s = view.Scale, dt = ms / 1000;
        speed.Y += 2600 * dt;
        speed.X *= 1 - 0.3 * dt;
        double x = pet.X * s + speed.X * dt;
        footY += speed.Y * dt;
        world.Tumble += speed.X * dt * 0.55;
        double left = area.Left + 6 * s, right = area.Right - 6 * s;
        if (x < left && !Open(area.Left - 4)) { x = left; speed.X = Math.Abs(speed.X) * 0.72; Bump(); }
        else if (x > right && !Open(area.Right + 4)) { x = right; speed.X = -Math.Abs(speed.X) * 0.72; Bump(); }
        if (footY < area.Top + 9 * s && speed.Y < 0 && !Forms.Screen.AllScreens.Any(o => Area(o).Contains(x, area.Top - 4))) { footY = area.Top + 9 * s; speed.Y = Math.Abs(speed.Y) * 0.5; Bump(); }
        pet.X = x / s;
    }

    void Bump() { bounces++; hardest = Math.Max(hardest, speed.Length); }

    /// Whether another screen goes on there.
    bool Open(double x) { return Forms.Screen.AllScreens.Any(o => Area(o).Contains(x, footY - 10)); }

    void Tick()
    {
        double now = clock.Elapsed.TotalMilliseconds, ms = Math.Min(100, now - last);
        last = now;
        if (!held) Suit(); // not in the hand: at the edge of two screens he would flicker
        double s = view.Scale;
        var mouse = Mouse_();
        if (held)
        {
            pet.X = mouse.X / s; footY = mouse.Y + 4 * s;
            swung.Enqueue(new KeyValuePair<double, Point>(now, mouse));
            while (now - swung.Peek().Key > 110) swung.Dequeue();
            perch = null; leaping = world.Leap = flung = aside = false; after = "";
        }
        var area = Here();
        world.Held = held;
        world.MinX = -1e6; world.MaxX = 1e6;
        if (held) world.Chute = false;
        else if (leaping) Leap(now);
        else
        {
            if (perch != null) Ride(area);
            if (perch != null)
            {
                world.MinX = Math.Max(perch.At.Left, area.Left) / s + 7; world.MaxX = Math.Min(perch.At.Right, area.Right) / s - 7;
            }
            else
            {
                if (!flung) { world.MinX = area.Left / s + 7; world.MaxX = area.Right / s - 7; }
                // Also where he is down already: let go at the taskbar, or come over to a screen that ends higher up, he has to land.
                if (footY < area.Bottom - 0.5 || flung || world.Falling)
                {
                    world.Falling = true;
                    air += ms;
                    double from = footY;
                    // A short fright first, then it opens and brakes him; no screen takes him longer than some seconds.
                    if (high && !flung && air > 250) world.Chute = true;
                    // Thrown high, he takes it on his way down, unless he has hit something.
                    if (flung && bounces == 0 && speed.Y > 250 && air > 800 && area.Bottom - footY > area.Height / 2) { flung = false; fall = speed.Y; world.Chute = true; }
                    if (flung) Fly(ms, area);
                    else
                    {
                        if (world.Chute) fall += (Math.Max(160, area.Height / 4.5) - fall) * Math.Min(1, ms / 130);
                        else fall += 2600 * ms / 1000;
                        footY = Math.Min(area.Bottom, footY + fall * ms / 1000);
                    }
                    area = Here();
                    Meet(from, area, now);
                }
                else footY = area.Bottom;
            }
        }
        world.Flung = flung;
        world.Perch = perch != null;
        if (after != "" && !held && !world.Falling && pet.Act == "") { string id = after; after = ""; pet.Play(id); }
        world.InputIdle = Native.InputIdle();
        world.Music = Music.Playing;
        world.Video = Music.Video;
        world.Game = Games.Playing;
        world.Stay = panel.IsVisible && !aside;
        world.Menu = ContextMenu.IsOpen; // he does not walk away from under it
        // He watches the mouse, until it has been lying still for a bit.
        lookAt = world.InputIdle < 3000 ? 1 : 0;
        world.LookX = lookAt * Math.Max(-1, Math.Min(1, (mouse.X - pet.X * s) / 250));
        world.LookY = lookAt * Math.Max(-1, Math.Min(1, (mouse.Y - footY + 6 * s) / 250));
        world.Now = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
        pet.Step(ms, world);
        Place();
        if (hidden) return;
        view.Show(pet.Frame());
        if (bubble.IsVisible) PlaceAbove(bubble);
        if (panel.IsVisible) { if (aside) panel.Top = Math.Max(area.Top + 8, Math.Min(area.Bottom - 8, panelFoot) - panel.ActualHeight); else PlaceAbove(panel); }
    }

    /// What he comes down on between `from` and where he is now: a window, or the ground.
    void Meet(double from, Rect area, double now)
    {
        double x = pet.X * view.Scale, down = flung ? speed.Y : fall;
        Ledge on = null;
        if (Sits.On && down > 0 && footY < area.Bottom - 1)
        {
            if (now - ledgesAt > 180) { ledges = Ledges.Look(dpi); ledgesAt = now; }
            on = Ledges.Under(ledges, x, from, footY, area);
            if (on != null) footY = on.At.Top;
        }
        if (on == null && footY < area.Bottom) return;
        if (on == null) footY = area.Bottom;
        if (flung && speed.Y > 620)
        {
            // Up again, lower each time.
            speed.Y *= -0.48; speed.X *= 0.74; footY -= 1;
            Bump();
            return;
        }
        bool hard = flung && (bounces > 1 || hardest > 1800), soft = world.Chute;
        world.Falling = flung = false;
        if (on != null) Sit(on);
        if (hard) pet.Play("dizzy"); else if (soft) pet.Play("touch"); else if (down > 300 || on != null) pet.Play("land");
        fall = 0; speed = new Vector(); high = world.Chute = false; world.Tumble = 0;
    }

    void Look()
    {
        link.Read();
        Wishes.Look();
        world.RestFrom = Lively.From * 1000.0; world.RestTo = Lively.To * 1000.0;
        world.Friends = Companions.Now;
        world.Ledge = false;
        if (Sits.On && !hidden && !held && !world.Falling)
        {
            ledges = Ledges.Look(dpi); ledgesAt = clock.Elapsed.TotalMilliseconds;
            double where;
            world.Ledge = perch == null && Ledges.Pick(ledges, pet.X * view.Scale, footY, Here(), out where) != null;
            // Another window came before his: after a moment he goes, he would stand on nothing.
            if (perch != null)
            {
                var mine = ledges.FirstOrDefault(o => o.Window == perch.Window);
                lost = mine == null || !Ledges.Holds(ledges, mine, pet.X * view.Scale, Here()) ? lost + 1 : 0;
                if (lost > 2) perch = null;
            }
        }
        world.Working = link.Working; world.Work = link.Work; world.CodeSince = link.CodeSince; world.Own = !InStep.On;
        Update.Rest(!Busy && (pet.Asleep || world.InputIdle > Pet.SleepAfterInput));
        world.Permission = link.Permission && link.Ask == null;
        world.Asking = link.Ask != null || link.Wait != null && !(world.Permission && !permissionSeen);
        if (world.Asking) world.Permission = false;
        if (!link.Permission) permissionSeen = false;

        Whereabouts.Look();
        Skin.Look(); Wear.Look();
        Muted.Look();
        bool covered = Native.Covered(HisScreen());
        bool calls = world.Asking || world.Permission && !permissionSeen;
        bool away = Whereabouts.Now == "app" || Native.InTheWay() || covered && !InFull.Front && !(InFull.Asks && calls);
        if (!away && covered) Native.Share(HisScreen());
        // Going into the full screen and out of it takes a moment: he does not jump at that.
        bool sent = Whereabouts.Now == "app";
        inTheWay = away ? inTheWay + 1 : 0;
        if (away && !hidden && !sent && Opacity > 0 && inTheWay < 3) away = false;
        if (away != hidden)
        {
            hidden = away;
            double now = clock.ElapsedMilliseconds;
            // Back after a while he greets; not from a blink away, and never in the middle of a film.
            if (away) { panel.Hide(); goneAt = now; wasSent = sent; }
            else if (!Busy && !world.Video && !world.Game && (wasSent || now - goneAt > 60000)) pet.Play("wave");
            Visibility = away ? Visibility.Hidden : Visibility.Visible;
        }
        if (!hidden && !ContextMenu.IsOpen && (covered || Native.FullScreen())) Native.OnTop(this);
        Listen(covered);
        if (!covered && clock.ElapsedMilliseconds > 180000) Facts.Count(360, delegate { });
        if (!hidden && !covered && !Busy && !held && !world.Falling && Opacity > 0 && pet.Act == "" && world.InputIdle < 60000) Congratulate();
        // The first time you see him he says hello.
        if (!hidden && Opacity == 0) { Opacity = 1; pet.Play("hello"); }
        // A newer Clawd takes over where this one stands, once nobody needs him.
        if (Update.Ready && !Busy && !held && !world.Falling && !pressed && !covered && !panel.IsVisible && (own == null || !own.IsVisible) && !bubble.IsVisible && !ContextMenu.IsOpen
            && Update.Swap(string.Format(CultureInfo.InvariantCulture, "{0:0} {1:0}", pet.X * view.Scale, footY))) { App.Quit(); return; }
        // While you look through your sessions, the question waits; he shows its mark.
        string want = hidden || held || panel.IsVisible || covered && !InFull.Asks ? "" : link.Ask != null ? link.Ask.Id : world.Permission && !permissionSeen ? "permission" : link.Wait != null ? link.Wait.Id : "";
        if (want == "" && card != null && !hidden && !held && !panel.IsVisible && !covered) want = card.Key;
        if (want == "") { if (bubble.IsVisible) HideBubble(); return; }
        if (!bubble.IsVisible || bubble.Key != want)
        {
            if (card != null && want == card.Key) { var c = card; bubble.ShowCard(c.Key, c.Title, c.Text, c.Button, delegate { card = null; if (c.Press != null) c.Press(); else { HideBubble(); pet.Play("happy"); } }); }
            else if (link.Ask != null) bubble.ShowAsk(link.Ask); else if (want == "permission") bubble.ShowPermission(); else bubble.ShowWait(link.Wait);
            bubble.Show();
            PlaceAbove(bubble);
        }
        // Again at each look: a film that comes to the front would bury it.
        if (!ContextMenu.IsOpen) Native.OnTop(bubble);
    }

    /// Where the one before him stood when he was updated.
    public void Stand(string x, string foot)
    {
        double a, b;
        if (!double.TryParse(x, NumberStyles.Float, CultureInfo.InvariantCulture, out a) || !double.TryParse(foot, NumberStyles.Float, CultureInfo.InvariantCulture, out b) || double.IsNaN(b)) return;
        stand = new Point(a, b);
    }

    /// "" follows Windows. What is open is drawn anew; the question comes back by itself.
    void Speak(string code)
    {
        L.Set(code);
        ContextMenu = Menu();
        if (panel.IsVisible) panel.ShowList();
        if (own != null && own.IsVisible) own.ShowList();
        HideBubble();
    }

    void HideBubble() { bubble.Hide(); bubble.Key = ""; }

    void PlaceAbove(Window w)
    {
        var area = Here();
        double left = pet.X * view.Scale - w.ActualWidth / 2;
        w.Left = Math.Max(area.Left + 8, Math.Min(area.Right - w.ActualWidth - 8, left));
        w.Top = Math.Max(area.Top + 8, footY - (18 + Pet.Above) * view.Scale - w.ActualHeight);
    }

    ContextMenu Menu()
    {
        var m = new ContextMenu();
        // Its background is always light, but the writing followed the design of Windows:
        // with white system text nobody could read it. So both are said here.
        Brush ink = Ui.B("#212121"), paper = Ui.B("#F0F0F0");
        m.Foreground = ink; m.Background = paper;
        foreach (var key in new object[] { SystemColors.MenuTextBrushKey, SystemColors.ControlTextBrushKey, SystemColors.WindowTextBrushKey, SystemColors.HighlightTextBrushKey }) m.Resources[key] = ink;
        foreach (var key in new object[] { SystemColors.MenuBrushKey, SystemColors.ControlBrushKey, SystemColors.WindowBrushKey }) m.Resources[key] = paper;
        m.Resources[SystemColors.HighlightBrushKey] = Ui.B("#CFE4F7");
        // Always above him, never on him, wherever on him the click was.
        m.Placement = PlacementMode.Custom;
        m.CustomPopupPlacementCallback = (menu, him, offset) => new[] {
            new CustomPopupPlacement(new Point((him.Width - menu.Width) / 2, him.Height * (PetView.H - 15 - Pet.Above) / (PetView.H + PetView.Low) - menu.Height), PopupPrimaryAxis.Horizontal) };
        Action<ItemsControl, string, Action> add = (to, name, run) => {
            var i = new MenuItem { Header = name };
            i.Click += delegate { run(); };
            to.Items.Add(i);
        };
        Action<string, string> group = (name, ids) => {
            var list = ids.Split(' ').Where(id => !Muted.Is(id)).ToArray();
            if (list.Length == 0) return;
            var g = new MenuItem { Header = L.T(name) };
            foreach (var one in list) { string id = one; add(g, L.T(id), delegate { pet.Play(id); }); }
            m.Items.Add(g);
        };
        foreach (var one in Muted.Groups) group(one[0], one[1]);
        var clothes = new MenuItem { Header = L.T("clothes") };
        foreach (var k in Wear.Kinds)
        {
            if (clothes.Items.Count > 0) clothes.Items.Add(new Separator());
            foreach (var one in k[1].Split(' '))
            {
                string id = one;
                add(clothes, L.T(id), delegate { Wear.Set(id); });
                ((MenuItem)clothes.Items[clothes.Items.Count - 1]).IsChecked = Wear.Is(id);
            }
        }
        m.Items.Add(clothes);
        var friends = new MenuItem { Header = L.T("companions") };
        foreach (var one in Companions.All.Where(c => c != "skin" || Steve.Has))
        {
            string id = one;
            add(friends, L.T(id), delegate { Companions.Set(id); });
            ((MenuItem)friends.Items[friends.Items.Count - 1]).IsChecked = Companions.Is(id);
        }
        m.Items.Add(friends);
        m.Items.Add(new Separator());
        add(m, L.T("climb"), Climb);
        add(m, L.T("facts"), TellFact);
        add(m, L.T("ownwindow"), delegate { panel.OwnWindow(); });
        m.Items.Add(new Separator());
        add(m, L.T("menusessions"), delegate { panel.Open(); PlaceAbove(panel); });
        var sizes = new MenuItem { Header = L.T("size") };
        string[] names = { L.T("small"), L.T("normal"), L.T("big") };
        double[] scales = { 4, 6, 9 };
        for (int i = 0; i < 3; i++) { double v = scales[i]; add(sizes, names[i], delegate { chosen = v; Suit(); File.WriteAllText(sizeFile, ((int)v).ToString()); }); }
        m.Items.Add(sizes);
        // With the English word beside it, so that a wrong pick is found again.
        var tongues = new MenuItem { Header = L.T("language") + (L.Code == "en" ? "" : " (Language)") };
        Action<string, string, bool> tongue = (name, code, on) => {
            add(tongues, name, delegate { Speak(code); });
            ((MenuItem)tongues.Items[tongues.Items.Count - 1]).IsChecked = on;
        };
        tongue(L.T("auto"), "", L.Auto);
        for (int i = 0; i < L.Codes.Length; i++) tongue(L.Names[i], L.Codes[i], !L.Auto && L.Code == L.Codes[i]);
        m.Items.Add(tongues);
        add(m, L.T("quit"), App.Quit);
        return m;
    }
}

class App : Application
{
    public static bool Quitting;
    public static void Quit() { Quitting = true; Current.Shutdown(); }

    static void Save(DrawingVisual v, int w, int h, string file)
    {
        var b = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
        b.Render(v);
        var e = new PngBitmapEncoder();
        e.Frames.Add(BitmapFrame.Create(b));
        using (var f = File.Create(file)) e.Save(f);
    }

    static List<Px> After(Action<Pet, World> begin, double ms)
    {
        var p = new Pet { X = 100 };
        var w = new World();
        p.Step(40, w);
        begin(p, w);
        for (double t = 0; t < ms; t += 40) p.Step(40, w);
        return p.Frame();
    }

    /// `--sheet file.png`: every pose on one picture, to look at.
    static void Sheet(string file)
    {
        var shots = new List<List<Px>>();
        foreach (var e in new[] { "stretch", "hula", "cocoa", "hat", "cook", "pc", "crab", "carry", "think", "code", "search", "walk" })
        {
            string name = e;
            shots.Add(After((p, w) => p.Play(name), name == "flip" ? 560 : name == "party" ? 2200 : 1100));
        }
        shots.Add(After((p, w) => p.Play("cocoa"), 2400));
        shots.Add(After((p, w) => { w.MaxX = 105; p.Step(40, w); p.Play("pc"); }, 2000));
        shots.Add(After((p, w) => { w.MaxX = 105; w.Working = true; w.Work = "code"; }, 95000));
        shots.Add(After((p, w) => p.Play("sleep"), 4400));
        var v = new DrawingVisual();
        RenderOptions.SetEdgeMode(v, EdgeMode.Aliased);
        using (var dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(45, 60, 70)), null, new Rect(0, 0, 1040, 800));
            for (int i = 0; i < shots.Count; i++) new PetView { Frame = shots[i], Scale = 5 }.Paint(dc, 130 + i % 4 * 260, 190 + i / 4 * 200);
        }
        Save(v, 1040, 800, file);
    }

    static void Icon(string file)
    {
        var v = new DrawingVisual();
        RenderOptions.SetEdgeMode(v, EdgeMode.Aliased);
        using (var dc = v.RenderOpen()) new PetView { Frame = Sprite.Draw(new Pose()).Select(r => new Px(r.X - Sprite.Mid, r.Y - Sprite.Ground, r.W, r.H, r.Color)).ToList(), Scale = 20 }.Paint(dc, 128, 208);
        Save(v, 256, 256, file);
    }

    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--sheet") { Sheet(args[1]); return; }
        if (args.Length == 2 && args[0] == "--icon") { Icon(args[1]); return; }
        if (args.Length == 2 && args[0] == "--music") { Music.Report(args[1]); return; }
        if (args.Length == 2 && args[0] == "--games") { Games.Report(args[1]); return; }
        bool test = args.Length >= 2 && args[0] == "--dir";
        string dir = test ? args[1] : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude", "clawd");
        Directory.CreateDirectory(dir);
        if (!test && Home.Move(dir, Home.Me, args.Contains("--auto"))) return;
        // Whoever starts him wants to see him, also while he runs unseen. Windows does not.
        Whereabouts.Load(dir);
        if (Whereabouts.Now == "app" && !args.Contains("--auto")) Whereabouts.Set("both");
        bool first;
        int updated = Array.IndexOf(args, "--updated");
        using (var one = new Mutex(true, test ? "ClawdTest" : "ClawdDesktop", out first))
        {
            // The one he takes over from is still leaving.
            if (!first && updated >= 0) try { first = one.WaitOne(15000); } catch (AbandonedMutexException) { first = true; }
            if (!first && !test && updated < 0 && !args.Contains("--auto")) first = Home.Relieve(one);
            if (!first) return;
            if (!test) { Autostart.Follow(); Home.Settle(dir, Home.Me); }
            Update.Load(dir);
            if (!test) Update.Watch();
            Music.Watch();
            AppTalk.Watch();
            if (!test) Games.Watch();
            var app = new App { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            L.Load(dir);
            var clawd = new PetWindow(dir);
            if (updated >= 0 && updated + 2 < args.Length) clawd.Stand(args[updated + 1], args[updated + 2]);
            clawd.Show();
            app.Run();
        }
    }
}
