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
    public Action<string, Dictionary<string, string>> OnAnswer = delegate { };
    readonly HashSet<string> answered = new HashSet<string>();
    public Action Dictate = Native.VoiceTyping;
    public Action<string> AppDictate = AppDictation.Start;
    public Func<IEar> Ear = () => new WindowsEar();
    public Func<IMouth> Mouth = () => new WindowsMouth();
    Talk talk;
    bool typing; // the dictation of Windows was started on this page
    /// Told before a dictation or a talk takes the microphone.
    public Action Speaking = delegate { };
    public bool Speaks { get { return typing || talk != null && talk.On; } }
    /// Something is written here that has not been sent.
    public bool Written { get { return Boxes(this).Any(b => b.Text.Trim() != ""); } }
    static IEnumerable<TextBox> Boxes(DependencyObject o) { return LogicalTreeHelper.GetChildren(o).OfType<DependencyObject>().SelectMany(c => c is TextBox ? new[] { (TextBox)c } : Boxes(c)); }
    List<Session> recent = new List<Session>();
    bool byProject;
    int view; // counts the views, so that what loads late for an old one is dropped

    public Panel(Sessions sessions)
    {
        this.sessions = sessions;
        WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
        Topmost = true; ShowInTaskbar = false; ResizeMode = ResizeMode.NoResize;
        SizeToContent = SizeToContent.Height; Width = Usual; Title = "Clawd";
        FontFamily = new FontFamily("Segoe UI"); FontSize = 14;
        scroll.Content = list;
        var body = new StackPanel { Margin = new Thickness(18, 14, 18, 16) };
        body.Children.Add(top); body.Children.Add(scroll); body.Children.Add(foot);
        body.LayoutTransform = scale;
        page.Content = body;
        var all = new Grid();
        var frame = new Border { BorderThickness = new Thickness(1.5), CornerRadius = new CornerRadius(14), Child = page };
        all.Children.Add(frame);
        Ui.Dress(this, frame);
        Ui.Changed += delegate { Ui.Dress(this, frame); };
        // Edges first, the corners over them.
        foreach (int x in new[] { -1, 0, 1 }) foreach (int y in new[] { -1, 0, 1 }) if (x == 0 != (y == 0)) all.Children.Add(Edge(x, y));
        foreach (int x in new[] { -1, 1 }) foreach (int y in new[] { -1, 1 }) all.Children.Add(Edge(x, y));
        Content = all;
        top.SizeChanged += delegate { Stretch(); }; foot.SizeChanged += delegate { Stretch(); }; SizeChanged += delegate { Stretch(); };
        IsVisibleChanged += delegate { if (!IsVisible) Hush(); };
        PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape) { Hide(); e.Handled = true; } };
    }

    public void Open()
    {
        Fit();
        Show();
        Activate();
        ShowList();
    }

    /// He was called by his name: which chat is it for? It does not take the keyboard from
    /// what the person is typing in, and goes by itself where he only misheard.
    public void OpenCalled()
    {
        Fit();
        ShowActivated = false;
        Show();
        ShowActivated = true;
        ShowCalled();
        int mine = view;
        var wait = new DispatcherTimer { Interval = Unanswered };
        wait.Tick += delegate {
            if (mine != view || !IsVisible) { wait.Stop(); return; }
            if (!IsMouseOver) { wait.Stop(); Hide(); }
        };
        wait.Start();
    }

    public TimeSpan Unanswered = TimeSpan.FromSeconds(20);

    void ShowCalled()
    {
        Clear();
        Head(L.T("whichchat"), null);
        if (recent.Count == 0) list.Children.Add(Ui.Label(L.T("moment"), Ui.Dim, 13, false)); else Rows(true);
        Later(() => sessions.Recent(15), found => { recent = found ?? new List<Session>(); Rows(true); });
    }

    // ---- his window as large as the person wants it: `fenster.txt` holds the width, the
    // height (0 as high as what is in it) and the zoom; the first two as they are at 100 %.

    const double Usual = 460, Narrow = 340, Low = 240;
    readonly ScaleTransform scale = new ScaleTransform(1, 1);
    readonly ScrollViewer page = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Focusable = false };
    string sizeFile;
    double wide = Usual, tall, zoom = 1, most = 400; // `most` is as high as a list gets by itself
    public Func<Rect> Room = () => SystemParameters.WorkArea; // of the screen he is on
    public Action Moved = delegate { };

    public void Remember(string dir)
    {
        sizeFile = System.IO.Path.Combine(dir, "fenster.txt");
        try
        {
            var n = System.IO.File.ReadAllText(sizeFile).Split(' ').Select(t => double.Parse(t, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            if (n.Length != 3 || n.Any(v => double.IsNaN(v) || double.IsInfinity(v))) return;
            wide = Math.Max(Narrow, Math.Min(4000, n[0])); tall = n[1] <= 0 ? 0 : Math.Max(Low, Math.Min(4000, n[1])); zoom = Math.Max(0.7, Math.Min(1.8, n[2]));
        }
        catch (Exception) { } // none yet, or not readable: as usual
    }

    void Keep()
    {
        if (sizeFile != null) System.IO.File.WriteAllText(sizeFile, string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0} {1:0} {2:0.0}", wide, tall, zoom));
    }

    /// Gives the window its size, never more than his screen has.
    void Fit()
    {
        var room = Room();
        scale.ScaleX = scale.ScaleY = zoom;
        Width = Math.Min(wide * zoom, room.Width - 16);
        MaxHeight = room.Height - 16;
        if (tall == 0)
        {
            scroll.Height = double.NaN;
            Height = double.NaN; SizeToContent = SizeToContent.Height;
        }
        else
        {
            scroll.MaxHeight = double.PositiveInfinity;
            SizeToContent = SizeToContent.Manual;
            Height = Math.Min(tall * zoom, MaxHeight);
        }
        Stretch();
    }

    /// The list takes what the rest of the page leaves: of the person's own height, or else of
    /// the screen, where he stands below it and it is never higher than `most`. In a very low one the
    /// whole page scrolls.
    void Stretch()
    {
        double left = ((tall == 0 ? Room().Height - 120 : Height) - 3) / zoom - 31 - top.ActualHeight - foot.ActualHeight;
        if (tall == 0) { scroll.MaxHeight = Math.Max(160, Math.Min(most, left)); return; }
        left = Math.Max(90, left);
        if (double.IsNaN(scroll.Height) || Math.Abs(scroll.Height - left) > 0.5) scroll.Height = left;
    }

    void Zoom(double by)
    {
        if (by == 0) { zoom = 1; wide = Usual; tall = 0; } else zoom = Math.Max(0.7, Math.Min(1.8, Math.Round(zoom + by, 1)));
        Keep(); Fit(); ShowList();
    }

    /// An edge or a corner to pull at: `x` and `y` say which way it lies.
    Border Edge(int x, int y)
    {
        double thick = x != 0 && y != 0 ? 14 : 6;
        var e = new Border { Background = Brushes.Transparent, Tag = "edge" + x + y,
            Cursor = y == 0 ? Cursors.SizeWE : x == 0 ? Cursors.SizeNS : x == y ? Cursors.SizeNWSE : Cursors.SizeNESW,
            HorizontalAlignment = x < 0 ? HorizontalAlignment.Left : x > 0 ? HorizontalAlignment.Right : HorizontalAlignment.Stretch,
            VerticalAlignment = y < 0 ? VerticalAlignment.Top : y > 0 ? VerticalAlignment.Bottom : VerticalAlignment.Stretch };
        if (x != 0) e.Width = thick;
        if (y != 0) e.Height = thick;
        Point from = new Point(); double w = 0, h = 0, both = 1;
        e.MouseLeftButtonDown += (s, m) => {
            from = OnScreen(m); w = ActualWidth; h = ActualHeight;
            // Where he stands in its middle both sides move, at the edge of the screen one.
            var room = Room();
            both = Left > room.Left + 9 && Left + ActualWidth < room.Right - 9 ? 2 : 1;
            e.CaptureMouse(); m.Handled = true;
        };
        e.MouseMove += (s, m) => { if (e.IsMouseCaptured) { var d = OnScreen(m) - from; Pull(x == 0 ? 0 : w + x * d.X * both, y == 0 ? 0 : h + y * d.Y); } };
        e.MouseLeftButtonUp += delegate { if (e.IsMouseCaptured) { e.ReleaseMouseCapture(); Keep(); } };
        return e;
    }

    Point OnScreen(MouseEventArgs m)
    {
        var from = PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice;
        return from.Transform(PointToScreen(m.GetPosition(this)));
    }

    /// Pulled to this width and height; 0 leaves one as it is.
    void Pull(double w, double h)
    {
        var room = Room();
        if (w > 0) wide = Math.Max(Narrow, Math.Min(w, room.Width - 16) / zoom);
        if (h > 0) tall = Math.Max(Low, Math.Min(h, room.Height - 16) / zoom);
        Fit(); UpdateLayout(); Moved();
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

    void Clear(double high = 400) { most = high; Hush(); view++; top.Children.Clear(); list.Children.Clear(); foot.Children.Clear(); scroll.ScrollToTop(); Stretch(); }

    void Head(string title, Action back)
    {
        var line = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
        var x = Ui.Press("\u2715", Hide); DockPanel.SetDock(x, Dock.Right); line.Children.Add(x);
        if (back != null) { var b = Ui.Press("\u2039  " + L.T("back"), back); b.Padding = new Thickness(0, 0, 14, 0); DockPanel.SetDock(b, Dock.Left); line.Children.Add(b); }
        line.Children.Add(Ui.Label(title, Ui.Title, 12.5, true));
        top.Children.Add(line);
    }

    public void ShowList()
    {
        Clear();
        Head(L.T("last"), null);
        Tabs();
        Places();
        Colors();
        Pages();
        Switches();
        Size();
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

    /// What has a page of its own: his clothes, which emotes he may do, and the colours of this window.
    void Pages()
    {
        var row = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
        int off = Muted.Off.Count;
        Action<string, Action> page = (text, go) => row.Children.Add(Chip(text + "  \u203A", false, go));
        page(L.T("clothes"), ShowClothes);
        page(L.T("emotes") + (off == 0 ? "" : " (" + L.T("somemuted", off) + ")"), ShowEmotes);
        page(L.T("menucolors"), ShowInks);
        foot.Children.Add(row);
    }

    /// Everything he can put on, each on a small picture of him.
    void ShowClothes()
    {
        Clear(600);
        Head(L.T("clothes"), ShowList);
        foreach (var k in Wear.Kinds)
        {
            var name = Ui.Label(L.T(k[0]), Ui.Dim, 12.5, true); name.Margin = new Thickness(0, 8, 0, 6);
            list.Children.Add(name);
            var row = new WrapPanel();
            foreach (var one in k[1].Split(' ')) row.Children.Add(Piece(one));
            list.Children.Add(row);
        }
        if (Wear.Now.Length > 0) foot.Children.Add(new Border { Child = Chip(L.T("undress"), false, delegate { Wear.Clear(); ShowClothes(); }), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 10, 0, 0) });
    }

    class Picture : FrameworkElement
    {
        public string Id;
        protected override void OnRender(DrawingContext dc)
        {
            var him = Sprite.Draw(new Pose(), new[] { Id }).Select(r => new Px(r.X - Sprite.Mid, r.Y - Sprite.Ground, r.W, r.H, r.Color)).ToList();
            // What is as dark as the ground (a top hat, say) gets an edge to be seen by.
            const double e = 1 / 3.0;
            var edge = him.Where(r => Ui.Contrast(r.Color, Ui.Ground) < 1.5).Select(r => new Px(r.X - e, r.Y - e, r.W + 2 * e, r.H + 2 * e, Ui.Hint));
            new PetView { Scale = 3, Frame = edge.Concat(him).ToList() }.Paint(dc, Width / 2, Height);
        }
    }

    Border Piece(string id)
    {
        bool on = Wear.Is(id);
        var inside = new StackPanel();
        // Without a hat there is no need for so much room over his head.
        var him = new Picture { Id = id, Width = 58, Height = Wear.Kinds[0][1].Split(' ').Contains(id) ? 47 : 29 };
        RenderOptions.SetEdgeMode(him, EdgeMode.Aliased);
        inside.Children.Add(him);
        var name = Ui.Label(L.T(id), on ? Ui.Ink : Ui.Dim, 10.5, on); name.TextAlignment = TextAlignment.Center; name.Margin = new Thickness(0, 3, 0, 0);
        inside.Children.Add(name);
        var tile = new Border { Child = inside, Tag = id, Width = 63, Padding = new Thickness(0, 4, 0, 4), Margin = new Thickness(0, 0, 5, 5), CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1.5), Background = on ? Ui.Lift : Brushes.Transparent, BorderBrush = on ? Ui.Title : Ui.Lift, Cursor = Cursors.Hand };
        tile.MouseEnter += delegate { tile.Background = Ui.Lift; };
        tile.MouseLeave += delegate { if (!on) tile.Background = Brushes.Transparent; };
        tile.MouseLeftButtonUp += delegate { double at = scroll.VerticalOffset; Wear.Set(id); ShowClothes(); scroll.ScrollToVerticalOffset(at); };
        return tile;
    }

    /// The colours of his windows; this one shows at once how they look.
    void ShowInks()
    {
        Clear();
        Head(L.T("menucolors"), ShowList);
        Inks(L.T("buttons"), Ui.Buttons, () => Ui.Button, c => Ui.Set(c, Ui.Ground));
        Inks(L.T("ground"), Ui.Grounds, () => Ui.Ground, c => Ui.Set(Ui.Button, c));
        if (Ui.Button != Ui.Orange || Ui.Ground != Ui.Night) foot.Children.Add(new Border { Child = Chip(L.T("usual"), false, delegate { Ui.Set(Ui.Orange, Ui.Night); ShowInks(); }), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 12, 0, 0) });
    }

    void Inks(string title, string[] all, Func<string> now, Action<string> set)
    {
        var name = Ui.Label(title, Ui.Dim, 12.5, true); name.Margin = new Thickness(0, 8, 0, 6);
        list.Children.Add(name);
        list.Children.Add(Dots(all, now, set, ShowInks));
    }

    /// Ten colours to press, and the last for any other.
    StackPanel Dots(string[] all, Func<string> worn, Action<string> set, Action show)
    {
        string now = worn();
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (string one in all) { string c = one; row.Children.Add(Dot(c, "", now == c, delegate { set(c); show(); })); }
        bool own = !all.Contains(now);
        var plus = Dot(own ? now : Ui.Lifted, "+", own, delegate {
            Hide();
            string c = PickColor(this, worn());
            if (c != null) set(c);
            Open();
            show();
        });
        plus.ToolTip = L.T("owncolor");
        row.Children.Add(plus);
        return row;
    }

    void ShowEmotes()
    {
        Clear();
        Head(L.T("emotes"), ShowList);
        list.Children.Add(Ui.Label(L.T("mutehint"), Ui.Dim, 12.5, false));
        foreach (var g in Muted.Groups)
        {
            var name = Ui.Label(L.T(g[0]), Ui.Dim, 12.5, true); name.Margin = new Thickness(0, 12, 0, 6);
            list.Children.Add(name);
            var row = new WrapPanel();
            // To sleep he goes with a yawn: one switch for both.
            foreach (var one in g[1].Split(' ').Where(n => n != "sleep")) row.Children.Add(Emote(one));
            list.Children.Add(row);
        }
        if (Muted.Off.Count > 0) foot.Children.Add(new Border { Child = Chip(L.T("allon"), false, delegate { Muted.Clear(); ShowEmotes(); }), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 10, 0, 0) });
    }

    Border Emote(string id)
    {
        bool off = Muted.Is(id);
        var chip = Chip(L.T(id), !off, delegate { double at = scroll.VerticalOffset; Muted.Set(id, !off); ShowEmotes(); scroll.ScrollToVerticalOffset(at); });
        if (off)
        {
            var text = (TextBlock)((Border)chip.Child).Child;
            text.TextDecorations = TextDecorations.Strikethrough; text.Foreground = Ui.Dim;
        }
        return chip;
    }

    void Colors()
    {
        var line = new DockPanel { Margin = new Thickness(0, 12, 0, 2) };
        var row = Dots(Skin.All, () => Skin.Now, Skin.Set, ShowList);
        DockPanel.SetDock(row, Dock.Right);
        line.Children.Add(row);
        var name = Ui.Label(L.T("color"), Ui.Dim, 12.5, false); name.VerticalAlignment = VerticalAlignment.Center;
        line.Children.Add(name);
        foot.Children.Add(line);
    }

    static Border Dot(string color, string text, bool on, Action press)
    {
        var fill = (Brush)new BrushConverter().ConvertFromString(color);
        var sign = Ui.Label(text, Ui.Contrast(color, "#F0EBE1") >= 2.5 ? Ui.B("#F0EBE1") : Ui.B("#1F1E1B"), 14, true); sign.HorizontalAlignment = HorizontalAlignment.Center; sign.VerticalAlignment = VerticalAlignment.Center; sign.Margin = new Thickness(0, -3, 0, 0);
        var dot = new Border { Width = 20, Height = 20, CornerRadius = new CornerRadius(6), Background = fill, BorderBrush = Ui.Line, BorderThickness = new Thickness(Ui.Contrast(color, Ui.Ground) < 1.3 ? 1 : 0), Child = sign };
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
        Switch(L.T("instep"), L.T("on"), L.T("off"), InStep.On, InStep.Set);
        Switch(L.T("call"), L.T("on"), L.T("off"), Call.On, on => { Call.Set(on); Fit(); });
        if (Call.On) Switch(L.T("calldictate"), L.T("on"), L.T("off"), Call.Dictates, Call.SetDictates);
        if (Call.On && Call.Why != "") foot.Children.Add(Ui.Label(Call.Why == "mic" ? L.T("needmic") : L.T("needpack"), Ui.Title, 12, false));
        Updates();
    }

    /// How often he looks for a newer version of himself.
    void Updates()
    {
        int now = Update.On ? Update.Hours : -1;
        var name = Ui.Label(L.T("autoupdate") + "  (" + Update.Mine.ToString(3) + ")" + (now > 0 ? "  \u00b7  " + L.T("alsoasleep") : ""), Ui.Dim, 12.5, false); name.Margin = new Thickness(0, 10, 0, 4);
        foot.Children.Add(name);
        var row = new WrapPanel();
        foreach (int one in new[] { 1, 6, 24, 0, -1 })
        {
            int h = one;
            row.Children.Add(Chip(h > 0 ? L.T("hours", h) : L.T(h == 0 ? "onlyasleep" : "off"), h == now, delegate { Update.Set(h); ShowList(); }));
        }
        foot.Children.Add(row);
    }

    /// All of it larger or smaller; the number brings back the usual size.
    void Size()
    {
        var line = new DockPanel { Margin = new Thickness(0, 10, 0, 0) };
        var row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(Chip("\u2212", false, delegate { Zoom(-0.1); }));
        row.Children.Add(Chip((zoom * 100).ToString("0") + " %", zoom == 1 && wide == Usual && tall == 0, delegate { Zoom(0); }));
        row.Children.Add(Chip("+", false, delegate { Zoom(0.1); }));
        DockPanel.SetDock(row, Dock.Right);
        line.Children.Add(row);
        var name = Ui.Label(L.T("winsize"), Ui.Dim, 12.5, false); name.VerticalAlignment = VerticalAlignment.Center; name.Margin = new Thickness(0, 0, 10, 6);
        line.Children.Add(name);
        foot.Children.Add(line);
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
        return new Border { Background = on ? Ui.Accent : Ui.Lift, CornerRadius = new CornerRadius(8), Margin = new Thickness(0, 0, 6, 6), BorderThickness = new Thickness(on && Ui.Mark != Brushes.Transparent ? 1.5 : 0), BorderBrush = Ui.Mark, Child = Ui.Press(text, press, on ? Ui.On : Ui.Ink, new Thickness(10, 5, 10, 5)) };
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
        Rows(false);
    }

    /// The chat opens in the Claude app, and the dictation there begins, if the person wants it.
    void InApp(Session s) { Launch(Sessions.LinkTo(s)); Hide(); if (Call.Dictates) { Speaking(); AppDictate(s.Title); } }

    void Rows(bool speak)
    {
        list.Children.Clear();
        foreach (var one in recent)
        {
            var s = one;
            list.Children.Add(Ui.Row(Ui.Two(s.Title, (s.Project == "" ? L.T("nofolder") : s.Project) + "  \u00b7  " + s.When + (s.Live ? "  \u00b7  " + L.T("linked") : "")), delegate { if (speak) InApp(s); else ShowSession(s); }));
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
        var talked = new StackPanel(); var asked = new Border(); var doing = new Border(); var write = new StackPanel();
        talked.Children.Add(Ui.Label(L.T("moment"), Ui.Dim, 13, false));
        list.Children.Add(talked); list.Children.Add(asked);
        foot.Children.Add(doing); foot.Children.Add(write);
        Watch(s, talked, asked, doing, write);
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
        }, s, write);
        foot.Children.Add(open);
    }

    /// Looks at the session each second while its page is open: what was said, what Claude asks,
    /// and how far he is with his list. Only what changed is drawn anew.
    void Watch(Session s, StackPanel talked, Border asked, Border doing, StackPanel write)
    {
        var look = sessions.Follow(s, 8);
        int mine = view;
        bool busy = false;
        string said = null, steps = null, ask = null;
        Action<News> show = n => {
            busy = false;
            if (n == null) return;
            string now = string.Join("\n\n", n.Said.Select(m => (m.You ? "> " : "") + m.Text));
            if (now != said) { bool first = said == null; said = now; Talked(talked, n.Said, first); }
            now = n.Works + " " + n.Permission + " " + (n.Ask != null) + string.Join("\n", n.Steps.Select(i => i.State + i.Text));
            if (now != steps) { steps = now; doing.Child = Progress(n); }
            var one = n.Ask != null && !answered.Contains(n.Ask.Id) ? n.Ask : null;
            now = one == null ? "" : one.Id;
            if (now != ask) { ask = now; if (one == null) asked.Child = null; else Asked(asked, one); }
            // The question has a box of its own; what stood in the other one waits there.
            write.Visibility = one != null && (talk == null || !talk.On) ? Visibility.Collapsed : Visibility.Visible;
        };
        Action go = delegate { if (busy) return; busy = true; Later(look, show); };
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += delegate { if (mine != view || !IsVisible) timer.Stop(); else go(); };
        timer.Start();
        go();
    }

    void Talked(StackPanel to, List<Said> said, bool first)
    {
        // Who scrolled up to read stays there.
        bool below = first || scroll.VerticalOffset >= scroll.ScrollableHeight - 8;
        to.Children.Clear();
        foreach (var m in said)
        {
            to.Children.Add(new Border {
                Background = m.You ? Ui.Lift : Brushes.Transparent, CornerRadius = new CornerRadius(10), Padding = new Thickness(m.You ? 11 : 2, 7, 11, 7),
                Margin = new Thickness(m.You ? 50 : 0, 6, 6, 0), HorizontalAlignment = m.You ? HorizontalAlignment.Right : HorizontalAlignment.Left, Child = Ui.Label(m.Text, Ui.Ink, 13, false),
            });
        }
        if (to.Children.Count == 0) to.Children.Add(Ui.Label(L.T("empty"), Ui.Dim, 13, false));
        if (below) { scroll.UpdateLayout(); scroll.ScrollToEnd(); }
    }

    /// The question of this session, below what was said; the same answers count as in the bubble.
    void Asked(Border to, Ask a)
    {
        var reply = Reply.To(a);
        var body = new StackPanel();
        var top = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        if (!reply.First)
        {
            var back = Ui.Press("\u2039  " + L.T("back"), delegate { reply.Back(); Asked(to, a); }); back.Padding = new Thickness(0, 0, 14, 0);
            DockPanel.SetDock(back, Dock.Left); top.Children.Add(back);
        }
        top.Children.Add(Ui.Label(reply.Title, Ui.Title, 12.5, true));
        body.Children.Add(top);
        reply.Draw(body, delegate { Asked(to, a); }, answers => { answered.Add(a.Id); to.Child = null; OnAnswer(a.Id, answers); });
        to.Child = new Border { Child = body, BorderBrush = Ui.Title, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 10, 12, 12), Margin = new Thickness(0, 12, 6, 0) };
        // A long one is read from its beginning.
        scroll.UpdateLayout();
        scroll.ScrollToVerticalOffset(to.TranslatePoint(new Point(0, 0), list).Y);
    }

    /// How far Claude is: his list with what is done, what he is at and what is still to come.
    static UIElement Progress(News n)
    {
        string state = n.Ask != null ? L.T("waiting") : n.Permission ? L.T("permission") : n.Works ? L.T("claudeworks") : "";
        if (state == "" && n.Steps.Count == 0) return null;
        var card = new StackPanel();
        var top = new DockPanel();
        int done = n.Steps.Count(i => i.State == "completed");
        if (n.Steps.Count > 0)
        {
            var count = Ui.Label(L.T("stepsdone", done, n.Steps.Count), Ui.Dim, 12.5, false); count.Margin = new Thickness(10, 0, 0, 0);
            DockPanel.SetDock(count, Dock.Right); top.Children.Add(count);
        }
        top.Children.Add(Ui.Label(state == "" ? L.T("steps") : state, state == "" ? Ui.Ink : Ui.Title, 12.5, true));
        card.Children.Add(top);
        if (n.Steps.Count > 0)
        {
            var bar = new Grid { Height = 4, Margin = new Thickness(0, 7, 0, 5) };
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(done, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(n.Steps.Count - done, GridUnitType.Star) });
            var all = new Border { Background = Ui.Lift, CornerRadius = new CornerRadius(2) }; Grid.SetColumnSpan(all, 2);
            bar.Children.Add(all); bar.Children.Add(new Border { Background = Ui.Title, CornerRadius = new CornerRadius(2) });
            card.Children.Add(bar);
            var rows = new StackPanel();
            FrameworkElement at = null;
            foreach (var i in n.Steps)
            {
                bool now = i.State == "in_progress", over = i.State == "completed";
                var row = new DockPanel { Margin = new Thickness(0, 3, 6, 0) };
                var sign = Ui.Label(over ? "\u2713" : now ? "\u25CF" : "\u25CB", over || now ? Ui.Title : Ui.Dim, 12.5, true); sign.Width = 19;
                DockPanel.SetDock(sign, Dock.Left); row.Children.Add(sign);
                row.Children.Add(Ui.Label(i.Text, now ? Ui.Ink : Ui.Dim, 12.5, now));
                rows.Children.Add(row);
                if (now) at = row;
            }
            var room = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 136, Content = rows, Focusable = false };
            // In a long list the step he is at stands in the middle.
            room.Loaded += delegate { if (at != null) room.ScrollToVerticalOffset(at.TranslatePoint(new Point(0, 0), rows).Y - 55); };
            card.Children.Add(room);
        }
        return new Border { Child = card, Background = Ui.Well, CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 8, 8, 10), Margin = new Thickness(0, 12, 0, 0) };
    }

    /// For a session the mod does not run in: it opens, the prompt waits in the clipboard.
    void Paste(Session s, string text) { Clipboard.SetText(text); Launch(Sessions.LinkTo(s)); Hide(); }

    /// Nobody listens or speaks behind a page that is left or a window that is closed.
    void Hush() { typing = false; var t = talk; talk = null; if (t != null) t.Stop(); }

    /// The talk of this page: `box` shows the words, `note` what happens, `help` a way out.
    Talk Speak(Session s, TextBox box, TextBlock note, Border help, Action<bool> lit)
    {
        var t = new Talk(Ear(), Mouth()) {
            Show = words => { box.Text = words; box.CaretIndex = words.Length; },
            Note = words => { note.Text = words; },
            Doing = () => sessions.Doing(s), Answer = words => sessions.AnswerTo(s, words),
            Send = words => sessions.Send(s, words), Fetched = () => sessions.Fetched(s), TakeBack = () => sessions.TakeBack(s),
        };
        t.Over = why => {
            lit(false);
            note.Text = L.T(why == "" ? "talkend" : why == "live" ? "needlive" : why == "setting" ? "needspeech" : why == "mic" ? "needmic" : "nospeech");
            if (why == "setting" || why == "mic") help.Child = Chip(L.T("opensetting"), false, delegate { Launch(why == "mic" ? "ms-settings:privacy-microphone" : "ms-settings:privacy-speech"); });
        };
        return t;
    }

    /// A button in the box, drawn as in the Claude app.
    static Border Tool(string id, string tip, string shape, Action press)
    {
        var drawn = new System.Windows.Shapes.Path { Data = Geometry.Parse(shape), Stroke = Ui.Ink, StrokeThickness = 1.6, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Width = 18, Height = 18 };
        var b = new Border { Tag = id, ToolTip = tip, Child = drawn, Width = 30, Height = 30, CornerRadius = new CornerRadius(8), Background = Brushes.Transparent, Cursor = Cursors.Hand };
        b.MouseEnter += delegate { if (b.Background != Ui.Accent) b.Background = Ui.Lift; };
        b.MouseLeave += delegate { if (b.Background != Ui.Accent) b.Background = Brushes.Transparent; };
        b.MouseLeftButtonUp += (s, e) => { e.Handled = true; press(); };
        return b;
    }

    void Box(string title, string button, Action<string, Action<string>> send, Session with = null, StackPanel to = null)
    {
        to = to ?? foot;
        var name = Ui.Label(title, Ui.Dim, 12.5, false); name.Margin = new Thickness(0, 12, 0, 4);
        to.Children.Add(name);
        var box = new TextBox { Background = Ui.Well, Foreground = Ui.Ink, CaretBrush = Ui.Ink, BorderBrush = Ui.Line, Padding = new Thickness(8, 6, 8, 6), FontSize = 14, TextWrapping = TextWrapping.Wrap, AcceptsReturn = true, MinHeight = 58, MaxHeight = 140, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var note = Ui.Label("", Ui.Dim, 12.5, false);
        var help = new Border { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 6, 0, 0) };
        Action go = delegate {
            string text = box.Text.Trim();
            if (text == "") return;
            if (talk != null && talk.On) { talk.Submit(text); return; }
            typing = false;
            try { send(text, t => { note.Text = t; box.Clear(); }); } catch (Exception e) { note.Text = L.T("failed", e.Message); }
        };
        // Enter sends, Shift+Enter starts a new line.
        box.PreviewKeyDown += (s, e) => { if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Shift) == 0) { e.Handled = true; go(); } };
        var field = new Grid();
        field.Children.Add(box);
        var icons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 20, 6) };
        if (with != null)
        {
            Border wave = null;
            wave = Tool("talk", L.T("talk"), "M1,8 L1,10 M5,5 L5,13 M9,1.5 L9,16.5 M13,5 L13,13 M17,8 L17,10", delegate {
                help.Child = null;
                if (talk != null && talk.On) { talk.Stop(); return; }
                if (!sessions.IsLive(with)) { note.Text = L.T("needlive"); return; }
                wave.Background = Ui.Accent;
                Speaking();
                talk = Speak(with, box, note, help, on => { wave.Background = on ? Ui.Accent : Brushes.Transparent; });
                talk.Start(box.Text);
            });
            icons.Children.Add(wave);
        }
        icons.Children.Add(Tool("mic", L.T("dictate"), "M9,1 A3,3 0 0 1 12,4 L12,8 A3,3 0 0 1 6,8 L6,4 A3,3 0 0 1 9,1 Z M3,8 A6,6 0 0 0 15,8 M9,14 L9,17 M6,17 L12,17", delegate {
            // Two at one microphone get in each other's way.
            if (talk != null && talk.On) talk.Stop();
            typing = true; Speaking();
            Activate(); box.Focus(); Keyboard.Focus(box);
            Dispatcher.BeginInvoke(new Action(delegate { Dictate(); }), DispatcherPriority.Input);
        }));
        box.Padding = new Thickness(8, 6, with != null ? 72 : 42, 6);
        field.Children.Add(icons);
        to.Children.Add(field);
        var line = new DockPanel { Margin = new Thickness(0, 8, 0, 0) };
        var press = new Border { Background = Ui.Accent, CornerRadius = new CornerRadius(8), Child = Ui.Press(button, go, Ui.On, new Thickness(14, 6, 14, 6)) };
        DockPanel.SetDock(press, Dock.Right);
        line.Children.Add(press); line.Children.Add(note);
        to.Children.Add(line);
        to.Children.Add(help);
        Dispatcher.BeginInvoke(new Action(delegate { box.Focus(); }), DispatcherPriority.Input);
    }

    protected override void OnClosing(CancelEventArgs e) { if (!App.Quitting) { e.Cancel = true; Hide(); } }
}

/// The look his windows share. `menue.txt`: the colours the person chose for them, that of
/// the buttons and that of the ground, as "#D97757 #30302E"; all the others follow from these.
static class Ui
{
    public static Brush B(string c) { var b = (Brush)new BrushConverter().ConvertFromString(c); b.Freeze(); return b; }

    public const string Orange = "#D97757", Night = "#30302E";
    public static readonly string[] Buttons = Skin.All;
    public static readonly string[] Grounds = { Night, "#17171A", "#1E2A44", "#1F3A33", "#3B2444", "#4A2A26", "#F4EFE6", "#FFFFFF", "#D9E7F6", "#F8DEE8" };
    static string file;
    public static string Button = Orange, Ground = Night, Lifted, Hint;
    /// `On` is for writing on a button, `Title` for what stands out on the ground, `Mark` is the
    /// edge of a button that could not be told from the others.
    public static Brush Ink, Dim, Card, Line, Accent, Lift, Well, On, Title, Mark;
    public static Action Changed = delegate { };
    static Ui() { Dye(); }

    public static void Load(string dir)
    {
        file = System.IO.Path.Combine(dir, "menue.txt");
        string was = "";
        try { was = System.IO.File.ReadAllText(file).Trim().ToUpperInvariant(); } catch (Exception) { }
        bool good = System.Text.RegularExpressions.Regex.IsMatch(was, "^#[0-9A-F]{6} #[0-9A-F]{6}$");
        Button = good ? was.Substring(0, 7) : Orange; Ground = good ? was.Substring(8) : Night;
        Dye();
    }

    public static void Set(string button, string ground)
    {
        Button = button.ToUpperInvariant(); Ground = ground.ToUpperInvariant();
        Dye();
        if (file != null) System.IO.File.WriteAllText(file, Button + " " + Ground);
    }

    static double Part(string c, int i) { return Convert.ToInt32(c.Substring(1 + 2 * i, 2), 16); }

    static string Mix(string a, string b, double k)
    {
        return "#" + string.Concat(Enumerable.Range(0, 3).Select(i => ((int)(Part(a, i) + (Part(b, i) - Part(a, i)) * k + 0.5)).ToString("X2")));
    }

    static double Light(string c)
    {
        var v = Enumerable.Range(0, 3).Select(i => Part(c, i) / 255).Select(x => x <= 0.04045 ? x / 12.92 : Math.Pow((x + 0.055) / 1.055, 2.4)).ToArray();
        return 0.2126 * v[0] + 0.7152 * v[1] + 0.0722 * v[2];
    }

    /// How well one is seen on the other: 1 not at all, 21 best.
    public static double Contrast(string a, string b)
    {
        double x = Light(a) + 0.05, y = Light(b) + 0.05;
        return Math.Max(x, y) / Math.Min(x, y);
    }

    static void Dye()
    {
        const string Cream = "#F0EBE1", Black = "#1F1E1B";
        bool dark = Contrast(Ground, Cream) >= Contrast(Ground, Black);
        string ink = dark ? Cream : Black;
        // On a colour in the middle only the purest can be read.
        if (Contrast(Ground, ink) < 4.5) { dark = Contrast(Ground, "#FFFFFF") >= Contrast(Ground, "#000000"); ink = dark ? "#FFFFFF" : "#000000"; }
        double k = 0.625;
        while (k < 1 && Contrast(Mix(Ground, ink, k), Ground) < 4.5) k += 0.025;
        Lifted = Mix(Ground, ink, 0.11); Hint = Mix(Ground, ink, 0.45);
        Ink = B(ink); Dim = B(Mix(Ground, ink, Math.Min(1, k))); Card = B(Ground); Lift = B(Lifted); Line = B(Mix(Ground, ink, 0.19));
        Well = B(dark ? Mix(Ground, "#000000", 0.21) : Mix(Ground, "#FFFFFF", 0.55));
        Accent = B(Button); On = Contrast(Button, "#FFFFFF") >= 2.5 ? Brushes.White : B(Black);
        Title = Contrast(Button, Ground) >= 2.5 ? Accent : Ink;
        Mark = Contrast(Button, Lifted) < 1.35 ? Ink : Brushes.Transparent;
        Changed();
    }

    /// Dresses a window: its frame, its writing and its scroll bars.
    public static void Dress(Window w, Border frame)
    {
        frame.Background = Card; frame.BorderBrush = Title; w.Foreground = Ink;
        w.Resources[typeof(System.Windows.Controls.Primitives.ScrollBar)] = Bar();
    }

    static Style Bar()
    {
        string thumb = Line.ToString(), over = Dim.ToString();
        return (Style)System.Windows.Markup.XamlReader.Parse(@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ScrollBar'>
<Setter Property='Width' Value='10'/><Setter Property='MinWidth' Value='10'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ScrollBar'><Grid Background='Transparent'>
<Track x:Name='PART_Track' IsDirectionReversed='True'>
<Track.DecreaseRepeatButton><RepeatButton Command='ScrollBar.PageUpCommand' Opacity='0' Focusable='False'/></Track.DecreaseRepeatButton>
<Track.IncreaseRepeatButton><RepeatButton Command='ScrollBar.PageDownCommand' Opacity='0' Focusable='False'/></Track.IncreaseRepeatButton>
<Track.Thumb><Thumb MinHeight='28'><Thumb.Template><ControlTemplate TargetType='Thumb'><Border x:Name='b' Background='" + thumb + @"' CornerRadius='3' Margin='3,1,1,1'/>
<ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Background' Value='" + over + @"'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
</Track></Grid></ControlTemplate></Setter.Value></Setter></Style>");
    }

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
