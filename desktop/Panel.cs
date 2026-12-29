// What a press on the mouse wheel opens: your last sessions and projects, a
// look into each, and a box to write to it.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

class Panel : Window
{
    readonly Sessions sessions;
    readonly StackPanel top = new StackPanel(), list = new StackPanel(), foot = new StackPanel();
    readonly ScrollViewer scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 400 };
    public Action<string> Launch = link => Process.Start(link);
    public Action OnSent = delegate { };
    List<Session> recent = new List<Session>();
    bool byProject;
    int view; // counts the views, so that what loads late for an old one is dropped

    public Panel(Sessions sessions)
    {
        this.sessions = sessions;
        WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
        Topmost = true; ShowInTaskbar = false; ResizeMode = ResizeMode.NoResize;
        SizeToContent = SizeToContent.Height; Width = 460; Title = "Clawd";
        FontFamily = new FontFamily("Segoe UI"); FontSize = 14; Foreground = Ui.Ink;
        scroll.Content = list;
        var body = new StackPanel { Margin = new Thickness(18, 14, 18, 16) };
        body.Children.Add(top); body.Children.Add(scroll); body.Children.Add(foot);
        Content = new Border { Background = Ui.Card, BorderBrush = Ui.Accent, BorderThickness = new Thickness(1.5), CornerRadius = new CornerRadius(14), Child = body };
        PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape) { Hide(); e.Handled = true; } };
    }

    public void Open()
    {
        // Small screens keep room for the switches below the list.
        scroll.MaxHeight = Math.Max(160, Math.Min(400, SystemParameters.WorkArea.Height - 440));
        Show();
        Activate();
        ShowList();
    }

    /// Runs `find` off the window's thread and hands what it found to `show`.
    void Later<T>(Func<T> find, Action<T> show)
    {
        int mine = view;
        ThreadPool.QueueUserWorkItem(delegate {
            T found = default(T);
            try { found = find(); } catch (Exception) { }
            Dispatcher.BeginInvoke(new Action(delegate { if (mine == view) show(found); }));
        });
    }

    void Clear() { view++; top.Children.Clear(); list.Children.Clear(); foot.Children.Clear(); scroll.ScrollToTop(); }

    void Head(string title, Action back)
    {
        var line = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
        var x = Ui.Press("\u2715", Hide); DockPanel.SetDock(x, Dock.Right); line.Children.Add(x);
        if (back != null) { var b = Ui.Press("\u2039  " + L.T("back"), back); b.Padding = new Thickness(0, 0, 14, 0); DockPanel.SetDock(b, Dock.Left); line.Children.Add(b); }
        line.Children.Add(Ui.Label(title, Ui.Accent, 12.5, true));
        top.Children.Add(line);
    }

    public void ShowList()
    {
        Clear();
        Head(L.T("last"), null);
        Tabs();
        Places();
        Colors();
        Switches();
        if (recent.Count == 0) list.Children.Add(Ui.Label(L.T("moment"), Ui.Dim, 13, false)); else Fill();
        Later(() => sessions.Recent(15), found => { recent = found ?? new List<Session>(); Fill(); });
    }

    void Tabs()
    {
        var tabs = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
        foreach (bool projects in new[] { false, true })
        {
            bool p = projects;
            tabs.Children.Add(new Border { Background = p == byProject ? Ui.Lift : Brushes.Transparent, CornerRadius = new CornerRadius(8), Margin = new Thickness(0, 0, 6, 0), Child = Ui.Press(L.T(p ? "projects" : "sessions"), delegate { byProject = p; ShowList(); }, p == byProject ? Ui.Ink : Ui.Dim, new Thickness(12, 5, 12, 5)) });
        }
        top.Children.Add(tabs);
    }

    /// Where he shows himself: in the app, on the desktop, or both.
    void Places()
    {
        var name = Ui.Label(L.T("place"), Ui.Dim, 12.5, false); name.Margin = new Thickness(0, 14, 0, 4);
        foot.Children.Add(name);
        var row = new WrapPanel();
        Action<string, string> place = (text, to) => row.Children.Add(Chip(text, Whereabouts.Now == to, delegate { Whereabouts.Set(to); ShowList(); }));
        place(L.T("both"), "both"); place(L.T("apponly"), "app"); place(L.T("deskonly"), "desktop");
        foot.Children.Add(row);
        foot.Children.Add(Ui.Label(L.T("comeback"), Ui.Dim, 12, false));
    }

    /// Ten colours to press, and the last for any other.
    void Colors()
    {
        var line = new DockPanel { Margin = new Thickness(0, 12, 0, 2) };
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (string one in Skin.All) { string c = one; row.Children.Add(Dot(c, "", Skin.Now == c, delegate { Skin.Set(c); ShowList(); })); }
        bool own = !Skin.All.Contains(Skin.Now);
        var plus = Dot(own ? Skin.Now : "#45433F", "+", own, delegate {
            Hide();
            string c = PickColor(this, Skin.Now);
            if (c != null) Skin.Set(c);
            Open();
        });
        plus.ToolTip = L.T("owncolor");
        row.Children.Add(plus);
        DockPanel.SetDock(row, Dock.Right);
        line.Children.Add(row);
        var name = Ui.Label(L.T("color"), Ui.Dim, 12.5, false); name.VerticalAlignment = VerticalAlignment.Center;
        line.Children.Add(name);
        foot.Children.Add(line);
    }

    static Border Dot(string color, string text, bool on, Action press)
    {
        var fill = (Brush)new BrushConverter().ConvertFromString(color);
        var sign = Ui.Label(text, Ui.Ink, 14, true); sign.HorizontalAlignment = HorizontalAlignment.Center; sign.VerticalAlignment = VerticalAlignment.Center; sign.Margin = new Thickness(0, -3, 0, 0);
        var dot = new Border { Width = 20, Height = 20, CornerRadius = new CornerRadius(6), Background = fill, BorderBrush = Ui.Line, BorderThickness = new Thickness(color == "#3A3A3D" ? 1 : 0), Child = sign };
        // The ring marks the one he wears.
        var ring = new Border { Child = dot, Padding = new Thickness(2), Margin = new Thickness(2, 0, 0, 0), BorderThickness = new Thickness(2), BorderBrush = on ? Ui.Ink : Brushes.Transparent, CornerRadius = new CornerRadius(9), Background = Brushes.Transparent, Cursor = Cursors.Hand, Tag = color };
        ring.MouseLeftButtonUp += delegate { press(); };
        return ring;
    }

    class Handle : System.Windows.Forms.IWin32Window { IntPtr h; public Handle(IntPtr h) { this.h = h; } IntPtr System.Windows.Forms.IWin32Window.Handle { get { return h; } } }

    /// The colour dialog of Windows; null where nothing was chosen.
    public static Func<Window, string, string> PickColor = (over, now) => {
        using (var d = new System.Windows.Forms.ColorDialog { FullOpen = true, Color = System.Drawing.ColorTranslator.FromHtml(now) })
        {
            if (d.ShowDialog(new Handle(new System.Windows.Interop.WindowInteropHelper(over).Handle)) != System.Windows.Forms.DialogResult.OK) return null;
            return string.Format("#{0:X2}{1:X2}{2:X2}", d.Color.R, d.Color.G, d.Color.B);
        }
    };

    /// In front of games and films or behind them, forward for questions or not, and
    /// whether he comes by himself when the PC starts.
    void Switches()
    {
        Switch(L.T("fullscreen"), L.T("front"), L.T("behind"), InFull.Front, on => InFull.Set(on, InFull.Asks));
        Switch(L.T("askfull"), L.T("yes"), L.T("no"), InFull.Asks, on => InFull.Set(InFull.Front, on));
        Switch(L.T("autostart"), L.T("on"), L.T("off"), Autostart.On, Autostart.Set);
        Switch(L.T("autoupdate") + "  (" + Update.Mine.ToString(3) + ")", L.T("on"), L.T("off"), Update.On, Update.Set);
    }

    void Switch(string title, string yes, string no, bool now, Action<bool> set)
    {
        var line = new DockPanel { Margin = new Thickness(0, 10, 0, 0) };
        var row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        foreach (bool one in new[] { true, false })
        {
            bool on = one;
            row.Children.Add(Chip(on ? yes : no, now == on, delegate { set(on); ShowList(); }));
        }
        DockPanel.SetDock(row, Dock.Right);
        line.Children.Add(row);
        var name = Ui.Label(title, Ui.Dim, 12.5, false); name.VerticalAlignment = VerticalAlignment.Center; name.Margin = new Thickness(0, 0, 10, 6);
        line.Children.Add(name);
        foot.Children.Add(line);
    }

    static Border Chip(string text, bool on, Action press)
    {
        return new Border { Background = on ? Ui.Accent : Ui.Lift, CornerRadius = new CornerRadius(8), Margin = new Thickness(0, 0, 6, 6), Child = Ui.Press(text, press, on ? Brushes.White : Ui.Ink, new Thickness(10, 5, 10, 5)) };
    }

    void Fill()
    {
        list.Children.Clear();
        if (byProject)
        {
            foreach (var g in recent.Where(s => s.Project != "").GroupBy(s => s.Folder.ToLowerInvariant()))
            {
                var newest = g.First();
                list.Children.Add(Ui.Row(Ui.Two(newest.Project, newest.Folder + "  \u00b7  " + newest.When), delegate { ShowProject(newest, g.ToList()); }));
            }
            list.Children.Add(Ui.Row(Ui.Two(L.T("nofolder"), L.T("newfree")), delegate { ShowProject(new Session(), recent.Where(s => s.Project == "").ToList()); }));
            return;
        }
        foreach (var one in recent)
        {
            var s = one;
            list.Children.Add(Ui.Row(Ui.Two(s.Title, (s.Project == "" ? L.T("nofolder") : s.Project) + "  \u00b7  " + s.When + (s.Live ? "  \u00b7  " + L.T("linked") : "")), delegate { ShowSession(s); }));
        }
        if (recent.Count == 0) list.Children.Add(Ui.Label(L.T("nosessions"), Ui.Dim, 13, false));
    }

    public void ShowProject(Session project, List<Session> its)
    {
        Clear();
        Head(project.Project == "" ? L.T("nofolder") : project.Project, ShowList);
        foreach (var one in its) { var s = one; list.Children.Add(Ui.Row(Ui.Two(s.Title, s.When), delegate { ShowSession(s); })); }
        string folder = project.Project == "" ? "" : project.Folder;
        Box(L.T("startnew"), L.T("open"), (text, say) => {
            string link = Sessions.LinkToNew(folder, text);
            if (link == null) { Clipboard.SetText(text); link = Sessions.LinkToNew(folder, "").Replace("&q=", "").Replace("?q=", ""); }
            Launch(link);
            Hide();
        });
    }

    public void ShowSession(Session s)
    {
        Clear();
        Head(s.Title, ShowList);
        list.Children.Add(Ui.Label(L.T("moment"), Ui.Dim, 13, false));
        Later(() => sessions.Last(s, 8), said => {
            list.Children.Clear();
            foreach (var m in said ?? new List<Said>())
            {
                list.Children.Add(new Border {
                    Background = m.You ? Ui.Lift : Brushes.Transparent, CornerRadius = new CornerRadius(10), Padding = new Thickness(m.You ? 11 : 2, 7, 11, 7),
                    Margin = new Thickness(m.You ? 50 : 0, 6, 6, 0), HorizontalAlignment = m.You ? HorizontalAlignment.Right : HorizontalAlignment.Left, Child = Ui.Label(m.Text, Ui.Ink, 13, false),
                });
            }
            if (list.Children.Count == 0) list.Children.Add(Ui.Label(L.T("empty"), Ui.Dim, 13, false));
            scroll.UpdateLayout(); scroll.ScrollToEnd();
        });
        var open = Ui.Press(L.T("open"), delegate { Launch(Sessions.LinkTo(s)); Hide(); });
        open.HorizontalAlignment = HorizontalAlignment.Left; open.Padding = new Thickness(0, 10, 0, 0);
        Box(L.T(s.Live ? "prompt" : "promptcopy"), L.T(s.Live ? "send" : "copyopen"), (text, say) => {
            if (!sessions.IsLive(s)) { Paste(s, text); return; }
            sessions.Send(s, text);
            say(L.T("sending"));
            int tries = 0, mine = view;
            var wait = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
            wait.Tick += delegate {
                if (sessions.Fetched(s))
                {
                    wait.Stop();
                    if (mine == view) { say(L.T("sent")); OnSent(); }
                }
                else if (++tries > 20) { wait.Stop(); sessions.TakeBack(s); if (mine == view && IsVisible) Paste(s, text); }
            };
            wait.Start();
        });
        foot.Children.Add(open);
    }

    /// For a session the mod does not run in: it opens, the prompt waits in the clipboard.
    void Paste(Session s, string text) { Clipboard.SetText(text); Launch(Sessions.LinkTo(s)); Hide(); }

    void Box(string title, string button, Action<string, Action<string>> send)
    {
        var name = Ui.Label(title, Ui.Dim, 12.5, false); name.Margin = new Thickness(0, 12, 0, 4);
        foot.Children.Add(name);
        var box = new TextBox { Background = Ui.Well, Foreground = Ui.Ink, CaretBrush = Ui.Ink, BorderBrush = Ui.Line, Padding = new Thickness(8, 6, 8, 6), FontSize = 14, TextWrapping = TextWrapping.Wrap, AcceptsReturn = true, MinHeight = 58, MaxHeight = 140, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var note = Ui.Label("", Ui.Dim, 12.5, false);
        Action go = delegate {
            string text = box.Text.Trim();
            if (text == "") return;
            try { send(text, t => { note.Text = t; box.Clear(); }); } catch (Exception e) { note.Text = L.T("failed", e.Message); }
        };
        // Enter sends, Shift+Enter starts a new line.
        box.PreviewKeyDown += (s, e) => { if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Shift) == 0) { e.Handled = true; go(); } };
        foot.Children.Add(box);
        var line = new DockPanel { Margin = new Thickness(0, 8, 0, 0) };
        var press = new Border { Background = Ui.Accent, CornerRadius = new CornerRadius(8), Child = Ui.Press(button, go, Brushes.White, new Thickness(14, 6, 14, 6)) };
        DockPanel.SetDock(press, Dock.Right);
        line.Children.Add(press); line.Children.Add(note);
        foot.Children.Add(line);
        Dispatcher.BeginInvoke(new Action(delegate { box.Focus(); }), DispatcherPriority.Input);
    }

    protected override void OnClosing(CancelEventArgs e) { if (!App.Quitting) { e.Cancel = true; Hide(); } }
}

/// The look his windows share.
static class Ui
{
    static Brush B(string c) { var b = (Brush)new BrushConverter().ConvertFromString(c); b.Freeze(); return b; }
    public static readonly Brush Ink = B("#F0EBE1"), Dim = B("#A8A297"), Card = B("#30302E"), Line = B("#55534E"), Accent = B("#D97757"), Lift = B("#45433F"), Well = B("#262624");

    public static TextBlock Label(string t, Brush b, double size, bool bold)
    {
        return new TextBlock { Text = t, Foreground = b, FontSize = size, FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal, TextWrapping = TextWrapping.Wrap };
    }

    public static StackPanel Two(string title, string under)
    {
        var p = new StackPanel();
        var a = Label(title, Ink, 14, true); a.TextWrapping = TextWrapping.NoWrap; a.TextTrimming = TextTrimming.CharacterEllipsis;
        var b = Label(under, Dim, 12, false); b.TextWrapping = TextWrapping.NoWrap; b.TextTrimming = TextTrimming.CharacterEllipsis;
        p.Children.Add(a); p.Children.Add(b);
        return p;
    }

    public static Border Row(UIElement inside, Action press)
    {
        var r = new Border { Child = inside, Background = Card, BorderBrush = Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 8, 6, 0), Cursor = Cursors.Hand };
        r.MouseEnter += delegate { r.Background = Lift; };
        r.MouseLeave += delegate { r.Background = Card; };
        r.MouseLeftButtonUp += delegate { press(); };
        return r;
    }

    public static Border Press(string text, Action press, Brush color = null, Thickness? pad = null)
    {
        var r = new Border { Background = Brushes.Transparent, Cursor = Cursors.Hand, Padding = pad ?? new Thickness(8, 0, 0, 0), Child = Label(text, color ?? Dim, 13, false) };
        r.MouseLeftButtonUp += delegate { press(); };
        return r;
    }
}
