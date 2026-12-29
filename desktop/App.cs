// Clawd's window, his menu, his speech bubble and his line to Claude.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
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

    /// A game, a film or a presentation has the whole screen.
    public static bool FullScreen()
    {
        int s;
        return SHQueryUserNotificationState(out s) == 0 && s >= 2 && s <= 4;
    }

    delegate bool Each(IntPtr h, IntPtr l);
    [StructLayout(LayoutKind.Sequential)] struct Box { public int L, T, R, B; }
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("user32.dll")] static extern bool EnumWindows(Each e, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Box r);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int size);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);

    static string Owner(IntPtr h)
    {
        try
        {
            uint id;
            GetWindowThreadProcessId(h, out id);
            using (var p = Process.GetProcessById((int)id)) return p.ProcessName;
        }
        catch (Exception) { return ""; }
    }

    static bool Covers(IntPtr h)
    {
        Box r;
        int cloaked;
        if (h == IntPtr.Zero || !IsWindowVisible(h) || IsIconic(h) || !GetWindowRect(h, out r)) return false;
        if (DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0) return false;
        // Overlays that clicks pass through, and the desktop itself, are nobody's full screen.
        if ((GetWindowLong(h, -20) & (0x20 | 0x80)) != 0) return false;
        var name = new StringBuilder(64);
        GetClassName(h, name, 64);
        if (name.ToString() == "Progman" || name.ToString() == "WorkerW") return false;
        foreach (var s in System.Windows.Forms.Screen.AllScreens)
            if (r.L <= s.Bounds.Left && r.T <= s.Bounds.Top && r.R >= s.Bounds.Right && r.B >= s.Bounds.Bottom) return true;
        return false;
    }

    /// The program that has the full screen. Not always the one in front: a click on
    /// something else leaves the film where it is.
    public static string FullOwner()
    {
        var h = GetForegroundWindow();
        if (!Covers(h))
        {
            h = IntPtr.Zero;
            EnumWindows((w, l) => { if (!Covers(w)) return true; h = w; return false; }, IntPtr.Zero);
        }
        return h == IntPtr.Zero ? "" : Owner(h);
    }

    /// The full screen is a film: that he watches along, where a game wants him gone.
    static bool FilmInFront()
    {
        string who = FullOwner();
        return who == "" ? Music.Video : Music.IsPlayer(who, Music.Loaded);
    }

    /// Above a full screen that came after him.
    public static void OnTop(Window w) { SetWindowPos(new WindowInteropHelper(w).Handle, new IntPtr(-1), 0, 0, 0, 0, 0x1 | 0x2 | 0x10 | 0x200); }

    /// Whether he should be out of the way now.
    public static Func<bool> InTheWay = () => FullScreen() && !FilmInFront();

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

/// Reads what the Claude mod writes: one small file for each session.
class Link
{
    static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 4000000 };
    public readonly string Dir;
    readonly Dictionary<string, int> nonces = new Dictionary<string, int>();
    readonly HashSet<string> done = new HashSet<string>();
    public bool Working, Permission;
    public string Work = "think";
    public Ask Ask;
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
        Ask ask = null;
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
                if (true.Equals(Get(d, "working"))) { working = true; work = Str(d, "work"); }
                if (true.Equals(Get(d, "permission"))) permission = true;
                if (ask == null) ask = Parse(Get(d, "ask") as Dictionary<string, object>);
            }
            catch (Exception) { } // half written: the next look has it whole
        }
        Working = working; Permission = permission; Work = work; Ask = ask;
    }

    Ask Parse(Dictionary<string, object> d)
    {
        if (d == null) return null;
        var a = new Ask { Id = Str(d, "id") };
        if (!Regex.IsMatch(a.Id, "^[A-Za-z0-9_-]{1,120}$") || done.Contains(a.Id)) return null;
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
    public void Dismiss(string id) { done.Add(id); Ask = null; }

    public void Answer(string id, Dictionary<string, string> answers)
    {
        string to = Path.Combine(Dir, "answers", id + ".json"), tmp = to + ".tmp";
        File.WriteAllText(tmp, Json.Serialize(new Dictionary<string, object> { { "id", id }, { "answers", answers } }), new UTF8Encoding(false));
        if (File.Exists(to)) File.Delete(to);
        File.Move(tmp, to);
        Dismiss(id);
    }
}

/// The speech bubble: a question with its answers, or a word that Claude waits.
class Bubble : Window
{
    static Brush B(string c) { return (Brush)new BrushConverter().ConvertFromString(c); }
    static readonly Brush Ink = B("#F0EBE1"), Dim = B("#A8A297"), Card = B("#30302E"), Line = B("#55534E"), Accent = B("#D97757"), Lift = B("#45433F");
    readonly StackPanel body = new StackPanel { Margin = new Thickness(18, 14, 18, 16) };
    public string Key = "";
    public Action<Dictionary<string, string>> OnAnswer = delegate { };
    public Action OnDismiss = delegate { };
    Ask ask;
    int step;
    Dictionary<string, string> answers;

    public Bubble()
    {
        WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
        Topmost = true; ShowInTaskbar = false; ShowActivated = false; ResizeMode = ResizeMode.NoResize;
        SizeToContent = SizeToContent.Height; Width = 400; Title = "Clawd";
        FontFamily = new FontFamily("Segoe UI"); FontSize = 14; Foreground = Ink;
        Content = new Border {
            Background = Card, BorderBrush = Accent, BorderThickness = new Thickness(1.5), CornerRadius = new CornerRadius(14),
            Child = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 560, Content = body },
        };
    }

    static TextBlock Label(string t, Brush b, double size, bool bold)
    {
        return new TextBlock { Text = t, Foreground = b, FontSize = size, FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal, TextWrapping = TextWrapping.Wrap };
    }

    static Border Row(UIElement inside, Action press)
    {
        var r = new Border { Child = inside, Background = Card, BorderBrush = Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 8, 0, 0), Cursor = Cursors.Hand };
        r.MouseEnter += delegate { r.Background = Lift; };
        r.MouseLeave += delegate { r.Background = Card; };
        r.MouseLeftButtonUp += delegate { press(); };
        return r;
    }

    void Head(string title)
    {
        body.Children.Clear();
        var top = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        var x = new Border { Background = Brushes.Transparent, Cursor = Cursors.Hand, Padding = new Thickness(8, 0, 0, 0), Child = Label("\u2715", Dim, 13, false), ToolTip = L.T("hide") };
        x.MouseLeftButtonUp += delegate { OnDismiss(); };
        DockPanel.SetDock(x, Dock.Right);
        top.Children.Add(x);
        top.Children.Add(Label(title, Accent, 12.5, true));
        body.Children.Add(top);
    }

    public void ShowAsk(Ask a)
    {
        ask = a; Key = a.Id; step = 0; answers = new Dictionary<string, string>();
        Render();
    }

    public void ShowPermission()
    {
        Key = "permission";
        Head(L.T("waiting"));
        body.Children.Add(Label(L.T("permission"), Ink, 15, true));
        body.Children.Add(Row(Label(L.T("switch"), Ink, 14, true), Native.ShowClaude));
    }

    void Take(string value)
    {
        if (value.Trim() == "") return;
        answers[ask.Questions[step].Text] = value.Trim();
        if (++step < ask.Questions.Count) Render(); else OnAnswer(answers);
    }

    void Render()
    {
        var q = ask.Questions[step];
        string count = ask.Questions.Count > 1 ? "  (" + L.T("of", step + 1, ask.Questions.Count) + ")" : "";
        Head(L.T("question") + count);
        body.Children.Add(Label(q.Text, Ink, 15, true));
        var picked = new List<string>();
        foreach (var option in q.Options)
        {
            string label = option[0];
            var words = new StackPanel();
            words.Children.Add(Label(label, Ink, 14, true));
            if (option[1] != "") words.Children.Add(Label(option[1], Dim, 12.5, false));
            Border row = null;
            row = Row(words, delegate {
                if (!q.Multi) { Take(label); return; }
                if (!picked.Remove(label)) picked.Add(label);
                row.BorderBrush = picked.Contains(label) ? Accent : Line;
            });
            if (option[2] != "") row.ToolTip = new TextBlock { Text = option[2], FontFamily = new FontFamily("Consolas"), MaxWidth = 600 };
            body.Children.Add(row);
        }
        var line = new DockPanel { Margin = new Thickness(0, 10, 0, 0) };
        var box = new TextBox { Background = B("#262624"), Foreground = Ink, CaretBrush = Ink, BorderBrush = Line, Padding = new Thickness(8, 6, 8, 6), FontSize = 14, ToolTip = L.T("own") };
        Action send = delegate {
            var all = q.Options.Select(o => o[0]).Where(picked.Contains).ToList();
            if (box.Text.Trim() != "") all.Add(box.Text.Trim());
            Take(string.Join(", ", all));
        };
        var go = new Border { Background = Accent, CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(8, 0, 0, 0), Cursor = Cursors.Hand, Child = Label(q.Multi ? L.T("done") : L.T("send"), Brushes.White, 14, true) };
        go.MouseLeftButtonUp += delegate { send(); };
        box.KeyDown += (s, e) => { if (e.Key == Key_.Enter) send(); };
        DockPanel.SetDock(go, Dock.Right);
        line.Children.Add(go);
        line.Children.Add(box);
        body.Children.Add(Label(L.T("orown"), Dim, 12.5, false));
        ((TextBlock)body.Children[body.Children.Count - 1]).Margin = new Thickness(0, 12, 0, -4);
        body.Children.Add(line);
    }

    static class Key_ { public const Key Enter = System.Windows.Input.Key.Enter; }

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

class PetWindow : Window
{
    readonly Pet pet = new Pet();
    readonly PetView view = new PetView();
    readonly Bubble bubble = new Bubble();
    readonly Panel panel;
    readonly Link link;
    readonly World world = new World();
    readonly string sizeFile;
    readonly Stopwatch clock = Stopwatch.StartNew();
    double last, footY = double.NaN, fall, dpi = 1, lookAt, loveAt = -1e9;
    bool pressed, held, hidden, permissionSeen, wasSent;
    int inTheWay;
    double goneAt;
    Point grip;

    public PetWindow(string dir)
    {
        link = new Link(dir);
        link.OnEmote = pet.Play;
        sizeFile = Path.Combine(dir, "groesse.txt");
        double size;
        if (File.Exists(sizeFile) && double.TryParse(File.ReadAllText(sizeFile), out size) && size >= 3 && size <= 12) view.Scale = size;
        Title = "Clawd"; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
        Topmost = true; ShowInTaskbar = false; ShowActivated = false; ResizeMode = ResizeMode.NoResize;
        Opacity = 0; // until the first look around says that he may be seen
        RenderOptions.SetEdgeMode(view, EdgeMode.Aliased);
        Content = view;
        ContextMenu = Menu();
        Resize(view.Scale);

        panel = new Panel(Sessions.OfThisPc(dir));
        panel.OnSent = delegate { pet.Play("happy"); };

        bubble.OnAnswer = a => { link.Answer(bubble.Key, a); HideBubble(); pet.Play("happy"); };
        bubble.OnDismiss = delegate { if (bubble.Key == "permission") permissionSeen = true; else link.Dismiss(bubble.Key); HideBubble(); };

        SourceInitialized += delegate {
            Native.Quiet(this);
            dpi = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M11;
            var area = Area(Forms.Screen.PrimaryScreen);
            footY = area.Bottom;
            pet.X = (area.Right - 200) / view.Scale;
            Place();
        };
        MouseEnter += delegate {
            if (pet.Asleep) pet.Wake();
            else if (pet.Act == "" && !Busy && !held && clock.ElapsedMilliseconds - loveAt > 60000) { loveAt = clock.ElapsedMilliseconds; pet.Play("love"); }
        };
        MouseLeftButtonDown += (s, e) => { pressed = true; grip = Mouse_(); CaptureMouse(); };
        // The wheel, pressed: your sessions; pressed again: away with them.
        MouseDown += (s, e) => {
            if (e.ChangedButton != MouseButton.Middle) return;
            e.Handled = true;
            if (panel.IsVisible) panel.Hide(); else { panel.Open(); PlaceAbove(panel); }
        };
        MouseMove += delegate { if (pressed && !held && (Mouse_() - grip).Length > 6) held = true; };
        MouseLeftButtonUp += delegate {
            if (pressed && !held) { if (pet.Asleep) pet.Wake(); else pet.Play("flip"); }
            pressed = false; ReleaseMouseCapture();
        };
        LostMouseCapture += delegate { if (held) { held = false; fall = 0; world.Falling = true; } pressed = false; };
        ContextMenuOpening += delegate { Native.SetForegroundWindow(new WindowInteropHelper(this).Handle); };

        var tick = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(40) };
        tick.Tick += delegate {
            Tick();
            // Quick while he moves, unhurried while he only breathes or types.
            var pace = TimeSpan.FromMilliseconds(held || world.Falling || pet.Act != "" && pet.Act != "watch" ? 40 : pet.Asleep ? 120 : 80);
            if (tick.Interval != pace) tick.Interval = pace;
        };
        tick.Start();
        var look = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        look.Tick += delegate { Look(); };
        look.Start();
    }

    bool Busy { get { return world.Working || world.Permission || world.Asking; } }

    Point Mouse_() { var p = Forms.Cursor.Position; return new Point(p.X / dpi, p.Y / dpi); }
    Rect Area(Forms.Screen s) { var a = s.WorkingArea; return new Rect(a.X / dpi, a.Y / dpi, a.Width / dpi, a.Height / dpi); }

    /// The screen he is on, asked a little above his feet.
    Rect Here() { return Area(Forms.Screen.FromPoint(new System.Drawing.Point((int)(pet.X * view.Scale * dpi), (int)((footY - 20) * dpi)))); }

    void Resize(double scale)
    {
        pet.X = pet.X * view.Scale / scale;
        view.Scale = scale;
        Width = PetView.W * scale; Height = PetView.H * scale;
        view.InvalidateVisual();
    }

    void Place()
    {
        Left = Math.Round(pet.X * view.Scale - Width / 2);
        Top = Math.Round(footY - Height);
    }

    void Tick()
    {
        double now = clock.Elapsed.TotalMilliseconds, ms = Math.Min(100, now - last);
        last = now;
        double s = view.Scale;
        var mouse = Mouse_();
        if (held) { pet.X = mouse.X / s; footY = mouse.Y + 4 * s; }
        var area = Here();
        world.Held = held;
        if (held) { world.MinX = -1e6; world.MaxX = 1e6; }
        else
        {
            world.MinX = area.Left / s + 7; world.MaxX = area.Right / s - 7;
            if (footY < area.Bottom - 0.5)
            {
                world.Falling = true;
                fall += 2600 * ms / 1000;
                footY = Math.Min(area.Bottom, footY + fall * ms / 1000);
            }
            else footY = area.Bottom;
            if (world.Falling && footY >= area.Bottom) { world.Falling = false; if (fall > 300) pet.Play("land"); fall = 0; }
        }
        world.InputIdle = Native.InputIdle();
        world.Music = Music.Playing;
        world.Video = Music.Video;
        world.Stay = panel.IsVisible;
        world.Menu = ContextMenu.IsOpen; // he does not walk away from under it
        // He watches the mouse, until it has been lying still for a bit.
        lookAt = world.InputIdle < 3000 ? 1 : 0;
        world.LookX = lookAt * Math.Max(-1, Math.Min(1, (mouse.X - pet.X * s) / 250));
        world.LookY = lookAt * Math.Max(-1, Math.Min(1, (mouse.Y - footY + 6 * s) / 250));
        pet.Step(ms, world);
        Place();
        if (hidden) return;
        var frame = pet.Frame();
        if (!frame.SequenceEqual(view.Frame)) { view.Frame = frame; view.InvalidateVisual(); }
        if (bubble.IsVisible) PlaceAbove(bubble);
        if (panel.IsVisible) PlaceAbove(panel);
    }

    void Look()
    {
        link.Read();
        world.Working = link.Working; world.Work = link.Work;
        world.Asking = link.Ask != null;
        world.Permission = link.Permission && !world.Asking;
        if (!link.Permission) permissionSeen = false;

        Whereabouts.Look();
        bool away = Whereabouts.Now == "app" || Native.InTheWay();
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
            else if (!Busy && !world.Video && (wasSent || now - goneAt > 60000)) pet.Play("wave");
            Visibility = away ? Visibility.Hidden : Visibility.Visible;
        }
        if (!hidden && !ContextMenu.IsOpen && Native.FullScreen()) Native.OnTop(this);
        // The first time you see him he says hello.
        if (!hidden && Opacity == 0) { Opacity = 1; pet.Play("hello"); }
        // While you look through your sessions, the question waits; he shows its mark.
        string want = hidden || held || panel.IsVisible ? "" : link.Ask != null ? link.Ask.Id : world.Permission && !permissionSeen ? "permission" : "";
        if (want == "") { if (bubble.IsVisible) HideBubble(); return; }
        if (bubble.IsVisible && bubble.Key == want) return;
        if (link.Ask != null) bubble.ShowAsk(link.Ask); else bubble.ShowPermission();
        bubble.Show();
        PlaceAbove(bubble);
    }

    /// "" follows Windows. What is open is drawn anew; the question comes back by itself.
    void Speak(string code)
    {
        L.Set(code);
        ContextMenu = Menu();
        if (panel.IsVisible) panel.ShowList();
        HideBubble();
    }

    void HideBubble() { bubble.Hide(); bubble.Key = ""; }

    void PlaceAbove(Window w)
    {
        var area = Here();
        double left = pet.X * view.Scale - w.ActualWidth / 2;
        w.Left = Math.Max(area.Left + 8, Math.Min(area.Right - w.ActualWidth - 8, left));
        w.Top = Math.Max(area.Top + 8, footY - 18 * view.Scale - w.ActualHeight);
    }

    ContextMenu Menu()
    {
        var m = new ContextMenu();
        // Always above him, never on him, wherever on him the click was.
        m.Placement = PlacementMode.Custom;
        m.CustomPopupPlacementCallback = (menu, him, offset) => new[] {
            new CustomPopupPlacement(new Point((him.Width - menu.Width) / 2, him.Height * (1 - 15.0 / PetView.H) - menu.Height), PopupPrimaryAxis.Horizontal) };
        Action<ItemsControl, string, Action> add = (to, name, run) => {
            var i = new MenuItem { Header = name };
            i.Click += delegate { run(); };
            to.Items.Add(i);
        };
        Action<string, string> group = (name, ids) => {
            var list = ids.Split(' ');
            var g = new MenuItem { Header = L.T(name) };
            foreach (var one in list) { string id = one; add(g, L.T(id), delegate { pet.Play(id); }); }
            m.Items.Add(g);
        };
        group("emotes", "flip party wave dance hula happy love train watch hat cocoa sad startle");
        group("move", "walk crab stretch look yawn sleep");
        group("work", "code pc think search cook carry");
        m.Items.Add(new Separator());
        add(m, L.T("menusessions"), delegate { panel.Open(); PlaceAbove(panel); });
        var sizes = new MenuItem { Header = L.T("size") };
        string[] names = { L.T("small"), L.T("normal"), L.T("big") };
        double[] scales = { 4, 6, 9 };
        for (int i = 0; i < 3; i++) { double v = scales[i]; add(sizes, names[i], delegate { Resize(v); File.WriteAllText(sizeFile, ((int)v).ToString()); }); }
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
        string dir = args.Length == 2 && args[0] == "--dir" ? args[1] : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude", "clawd");
        Directory.CreateDirectory(dir);
        // Whoever starts him wants to see him, also while he runs unseen.
        Whereabouts.Load(dir);
        if (Whereabouts.Now == "app") Whereabouts.Set("both");
        bool first;
        using (new Mutex(true, args.Length == 2 ? "ClawdTest" : "ClawdDesktop", out first))
        {
            if (!first) return;
            Music.Watch();
            var app = new App { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            L.Load(dir);
            new PetWindow(dir).Show();
            app.Run();
        }
    }
}
