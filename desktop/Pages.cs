// The pages of his window beside the sessions: what he can do, how he looks, what is fun,
// and his settings. Each of the five tabs has tabs of its own below it.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

partial class Panel
{
    static readonly string[][] Tree = {
        new[] { "tabchats", "sessions projects" },
        new[] { "emotes", "show onoff" },
        new[] { "tablook", "clothes companions colors parachute" },
        new[] { "tabfun", "facts birthdays ownwindow" },
        new[] { "tabset", "behaviour general" } };
    readonly Dictionary<string, string> under = Tree.ToDictionary(t => t[0], t => t[1].Split(' ')[0]);
    string tab = "tabchats";

    /// He shows this emote; he falls with his parachute; his own window opens.
    public Action<string> Perform = delegate { };
    public Action Fall = delegate { };
    public Action OwnWindow = delegate { };
    public Func<int> Shown = () => 60; // pictures a second his screen can show

    /// That page, as its two tabs are called.
    public void Go(string first, string second) { wrong = false; tab = first; if (second != "") under[first] = second; ShowList(); }

    /// The page he is on, drawn anew where it was scrolled to.
    void Again() { double at = scroll.VerticalOffset; ShowList(); scroll.UpdateLayout(); scroll.ScrollToVerticalOffset(at); }

    void Tabs()
    {
        var row = new WrapPanel { Margin = new Thickness(0, 0, 0, 2) };
        foreach (var one in Tree)
        {
            string id = one[0];
            bool on = id == tab;
            var b = Ui.Press(L.T(id), delegate { Go(id, ""); }, on ? Ui.On : Ui.Ink, new Thickness(10, 5, 10, 5));
            ((TextBlock)b.Child).FontWeight = on ? FontWeights.SemiBold : FontWeights.Normal;
            row.Children.Add(new Border { Tag = "tab " + id, Background = on ? Ui.Accent : Ui.Lift, BorderThickness = new Thickness(on && Ui.Mark != Brushes.Transparent ? 1.5 : 0), BorderBrush = Ui.Mark, CornerRadius = new CornerRadius(8), Margin = new Thickness(0, 0, 5, 5), Child = b });
        }
        top.Children.Add(row);
        var small = new WrapPanel { Margin = new Thickness(0, 2, 0, 4) };
        foreach (var one in Tree.First(t => t[0] == tab)[1].Split(' ').Where(u => !Loose || u != "ownwindow"))
        {
            string id = one;
            bool on = id == under[tab];
            var b = Ui.Press(L.T(id), delegate { Go(tab, id); }, on ? Ui.Title : Ui.Dim, new Thickness(2, 3, 2, 4));
            ((TextBlock)b.Child).FontWeight = on ? FontWeights.SemiBold : FontWeights.Normal;
            small.Children.Add(new Border { Tag = "tab " + id, BorderThickness = new Thickness(0, 0, 0, 2), BorderBrush = on ? Ui.Title : Brushes.Transparent, Margin = new Thickness(4, 0, 12, 0), Child = b });
        }
        top.Children.Add(small);
    }

    void Page()
    {
        switch (under[tab])
        {
            case "show": Showing(); break;
            case "onoff": Toggles(); break;
            case "clothes": Clothing(); break;
            case "companions": Company(); break;
            case "colors": Colors(); break;
            case "parachute": Parachute(); break;
            case "facts": Knowledge(); break;
            case "birthdays": Days(); break;
            case "ownwindow": Window_(); break;
            case "behaviour": Behaviour(); break;
            case "general": Places(); Switches(); Updates(); Size(); break;
        }
    }

    void Hint(string text, double over = 2) { var t = Ui.Label(text, Ui.Dim, 12.5, false); t.Margin = new Thickness(0, over, 6, 0); list.Children.Add(t); }
    void Title_(string text) { var t = Ui.Label(text, Ui.Dim, 12.5, true); t.Margin = new Thickness(0, 12, 0, 6); list.Children.Add(t); }

    // ---- what he can do

    static readonly Random Chance = new Random();

    void Showing()
    {
        Hint(L.T("showhint"));
        var first = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
        var all = Muted.Groups.Where(g => g[0] != "work" && g[0] != "move").SelectMany(g => g[1].Split(' ')).ToArray();
        first.Children.Add(Chip(L.T("surprise"), true, delegate { Perform(all[Chance.Next(all.Length)]); }));
        list.Children.Add(first);
        foreach (var g in Muted.Groups)
        {
            Title_(L.T(g[0]));
            var row = new WrapPanel();
            foreach (var one in g[1].Split(' ').Where(e => Loose || !Muted.Is(e))) { string id = one; row.Children.Add(Chip(L.T(id), false, delegate { Perform(id); })); }
            list.Children.Add(row);
        }
    }

    // ---- who comes along

    class Portrait : FrameworkElement
    {
        public List<Px> Of; public double Scale = 3, Under = 2;
        protected override void OnRender(DrawingContext dc)
        {
            const double e = 1 / 3.0;
            var edge = Of.Where(r => Ui.Contrast(r.Color, Ui.Ground) < 1.5).Select(r => new Px(r.X - e, r.Y - e, r.W + 2 * e, r.H + 2 * e, Ui.Hint));
            new PetView { Scale = Scale, Frame = edge.Concat(Of).ToList() }.Paint(dc, Width / 2, Height - Under);
        }
    }

    void Company()
    {
        Hint(L.T("companionhint"));
        var row = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
        foreach (var one in Companions.All.Where(c => c != "skin"))
        {
            string id = one;
            bool on = Companions.Is(id);
            var inside = new StackPanel();
            var him = new Portrait { Of = Pet.Portrait(id), Scale = 6, Width = 66, Height = 36 };
            RenderOptions.SetEdgeMode(him, EdgeMode.Aliased);
            inside.Children.Add(him);
            var name = Ui.Label(L.T(id), on ? Ui.Ink : Ui.Dim, 11, on); name.TextAlignment = TextAlignment.Center; name.Margin = new Thickness(0, 4, 0, 0);
            inside.Children.Add(name);
            row.Children.Add(Tile(id, inside, 77, on, delegate { Companions.Set(id); Again(); }));
        }
        list.Children.Add(row);
        Figure();
        if (Companions.Now.Length > 0) Under(Chip(L.T("nocompanion"), false, delegate { Companions.Clear(); Again(); }));
    }

    static Border Tile(string id, UIElement inside, double wide, bool on, Action press)
    {
        var tile = new Border { Child = inside, Tag = id, Width = wide, Padding = new Thickness(0, 4, 0, 4), Margin = new Thickness(0, 0, 5, 5), CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1.5), Background = on ? Ui.Lift : Brushes.Transparent, BorderBrush = on ? Ui.Title : Ui.Lift, Cursor = Cursors.Hand };
        tile.MouseEnter += delegate { tile.Background = Ui.Lift; };
        tile.MouseLeave += delegate { if (!on) tile.Background = Brushes.Transparent; };
        tile.MouseLeftButtonUp += delegate { press(); };
        return tile;
    }

    // ---- the person's own Minecraft figure

    bool wrong; // the last picture was none

    /// The file the person chose, or null.
    public static Func<Window, string> PickPng = over => {
        using (var d = new System.Windows.Forms.OpenFileDialog { Filter = "PNG|*.png", Title = L.T("skinpick") })
            return d.ShowDialog(new Handle(new System.Windows.Interop.WindowInteropHelper(over).Handle)) == System.Windows.Forms.DialogResult.OK ? d.FileName : null;
    };

    /// A PNG that was chosen, dropped or pasted: he comes along, or it says why not.
    public void TakeSkin(byte[] png)
    {
        bool none = !Steve.Take(png);
        if (!IsVisible) Open();
        if (tab != "tablook" || under[tab] != "companions") Go("tablook", "companions");
        wrong = none;
        Again();
    }

    /// Pictures can be dropped on this window.
    public static void Receive(Window on, Action<byte[]> take)
    {
        on.AllowDrop = true;
        on.DragOver += (s, e) => {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) || e.Data.GetDataPresent("PNG") || e.Data.GetDataPresent(DataFormats.Bitmap) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        };
        on.Drop += (s, e) => { e.Handled = true; take(Steve.From(e.Data)); };
    }

    void Figure()
    {
        Title_(L.T("skintitle"));
        var row = new DockPanel();
        Action pick = delegate { var file = PickPng(this); if (file != null) TakeSkin(Steve.Load(file)); };
        bool on = Steve.Has && Companions.Is("skin");
        var inside = new StackPanel();
        if (Steve.Has)
        {
            var him = new Portrait { Of = Pet.Portrait("skin"), Scale = 4, Width = 66, Height = 36 };
            RenderOptions.SetEdgeMode(him, EdgeMode.Aliased);
            inside.Children.Add(him);
        }
        else inside.Children.Add(new TextBlock { Text = "+", FontSize = 24, Foreground = Ui.Dim, Height = 36, TextAlignment = TextAlignment.Center });
        var name = Ui.Label(L.T("skin"), on ? Ui.Ink : Ui.Dim, 11, on); name.TextAlignment = TextAlignment.Center; name.Margin = new Thickness(0, 4, 0, 0);
        inside.Children.Add(name);
        var tile = Tile("skin", inside, 77, on, delegate { if (Steve.Has) { Companions.Set("skin"); Again(); } else pick(); });
        tile.VerticalAlignment = VerticalAlignment.Top;
        DockPanel.SetDock(tile, Dock.Left);
        row.Children.Add(tile);
        var beside = new StackPanel { Margin = new Thickness(7, 0, 0, 0) };
        var hint = Ui.Label(L.T("skinhint"), Ui.Dim, 12.5, false); hint.Margin = new Thickness(0, 0, 6, 6);
        beside.Children.Add(hint);
        if (wrong) { var no = Ui.Label(L.T("noskin"), Ui.Title, 12.5, true); no.Margin = new Thickness(0, 0, 6, 6); beside.Children.Add(no); }
        var chips = new WrapPanel();
        chips.Children.Add(Chip(L.T(Steve.Has ? "skinother" : "skinpick"), !Steve.Has, pick));
        if (Steve.Has) chips.Children.Add(Chip(L.T("skinforget"), false, delegate { Steve.Forget(); wrong = false; Again(); }));
        beside.Children.Add(chips);
        row.Children.Add(beside);
        list.Children.Add(row);
    }

    void Under(UIElement what) { foot.Children.Add(new Border { Child = what, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 10, 0, 0) }); }

    // ---- his colours and those of his parachute

    void Colors()
    {
        Inks(L.T("color"), Skin.All, () => Skin.Now, Skin.Set);
        Title_(L.T("menucolors"));
        Inks(L.T("buttons"), Ui.Buttons, () => Ui.Button, c => Ui.Set(c, Ui.Ground));
        Inks(L.T("ground"), Ui.Grounds, () => Ui.Ground, c => Ui.Set(Ui.Button, c));
        if (Ui.Button != Ui.Orange || Ui.Ground != Ui.Night) Under(Chip(L.T("usual"), false, delegate { Ui.Set(Ui.Orange, Ui.Night); Again(); }));
    }

    void Parachute()
    {
        Hint(L.T("chutehint"));
        var him = new Portrait { Of = Pet.Hanging(), Scale = 4, Under = 6, Width = 120, Height = 122, Margin = new Thickness(0, 8, 0, 0), HorizontalAlignment = HorizontalAlignment.Center };
        RenderOptions.SetEdgeMode(him, EdgeMode.Aliased);
        list.Children.Add(him);
        Inks(L.T("firstcolor"), Chutes.All, () => Chutes.Now[0], c => Chutes.Set(0, c));
        Inks(L.T("secondcolor"), Chutes.All, () => Chutes.Now[1], c => Chutes.Set(1, c));
        var row = new WrapPanel();
        row.Children.Add(Chip(L.T("show"), true, delegate { Fall(); }));
        if (!Chutes.Now.SequenceEqual(Chutes.Usual)) row.Children.Add(Chip(L.T("usual"), false, delegate { Chutes.Note.Set(string.Join(" ", Chutes.Usual)); Again(); }));
        Under(row);
    }

    // ---- useless knowledge

    void Knowledge()
    {
        Facts.Count(2, delegate { Dispatcher.BeginInvoke(new Action(delegate { if (IsVisible && tab == "tabfun" && under[tab] == "facts" && inPage) Again(); })); });
        string one = Facts.One();
        if (one == "") { Hint(L.T(Facts.Known ? "factnone" : "factwait"), 10); Hint(L.T("factlocal"), 12); return; }
        var said = new DockPanel();
        var him = new Portrait { Of = Sprite.Draw(new Pose { Eyes = "happy" }).Select(r => new Px(r.X - Sprite.Mid, r.Y - Sprite.Ground, r.W, r.H, r.Color)).ToList(), Width = 64, Height = 56, Margin = new Thickness(0, 0, 14, 0), VerticalAlignment = VerticalAlignment.Bottom };
        RenderOptions.SetEdgeMode(him, EdgeMode.Aliased);
        DockPanel.SetDock(him, Dock.Left);
        said.Children.Add(him);
        var text = Ui.Label(one, Ui.Ink, 16, true); text.VerticalAlignment = VerticalAlignment.Center;
        said.Children.Add(text);
        list.Children.Add(new Border { Tag = "fact", Child = said, MinHeight = 96, Background = Ui.Well, CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 8, 0, 10) });
        var row = new WrapPanel();
        row.Children.Add(Chip(L.T("another"), true, ShowList));
        list.Children.Add(row);
        Hint(L.T("factlocal"), 8);
    }

    // ---- birthdays

    void Days()
    {
        Hint(L.T("bdhint"));
        Day("you", "", L.T("bdyou"));
        Day("clawd", "", L.T("bdclawd"));
        foreach (var d in Birthdays.All.Where(d => d.Who == "name").OrderBy(Birthdays.Until)) Day("name", d.Name, d.Name);
        list.Children.Add(Ui.Row(Ui.Label("+  " + L.T("bdother"), Ui.Ink, 14, true), NewDay));
    }

    void Day(string who, string name, string title)
    {
        var d = Birthdays.Of(who, name);
        string text = L.T("bdnone");
        if (d != null) { int n = Birthdays.Until(d); text = Birthdays.Write(d) + "  \u00b7  " + (n == 0 ? L.T("bdtoday") : n == 1 ? L.T("bdtomorrow") : L.T("bdin", n)); }
        var line = new DockPanel();
        var press = Ui.Label(L.T(d == null ? "bdenter" : "bdchange"), Ui.Title, 12.5, true); press.VerticalAlignment = VerticalAlignment.Center; press.Margin = new Thickness(10, 0, 0, 0);
        DockPanel.SetDock(press, Dock.Right);
        line.Children.Add(press); line.Children.Add(Ui.Two(title, text));
        list.Children.Add(Ui.Row(line, delegate { Month(who, name, title); }));
    }

    void Sub(string title, Action back) { Clear(560); inPage = false; Head(title, back); }

    /// The name of somebody else, and then their day.
    void NewDay()
    {
        Sub(L.T("bdother"), ShowList);
        Title_(L.T("bdname"));
        var box = new TextBox { Background = Ui.Well, Foreground = Ui.Ink, CaretBrush = Ui.Ink, BorderBrush = Ui.Line, Padding = new Thickness(8, 6, 8, 6), FontSize = 14, MaxLength = 40 };
        Action go = delegate { string n = box.Text.Trim(); if (n != "") Month("name", n, n); };
        box.PreviewKeyDown += (s, e) => { if (e.Key == Key.Enter) { e.Handled = true; go(); } };
        list.Children.Add(box);
        var row = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
        row.Children.Add(Chip(L.T("bdenter"), true, go));
        list.Children.Add(row);
        Dispatcher.BeginInvoke(new Action(delegate { box.Focus(); }), System.Windows.Threading.DispatcherPriority.Input);
    }

    void Month(string who, string name, string title)
    {
        Sub(title, ShowList);
        var had = Birthdays.Of(who, name);
        Title_(L.T("bdmonth"));
        var row = new WrapPanel();
        for (int i = 1; i <= 12; i++) { int m = i; row.Children.Add(Chip(new DateTime(2024, m, 1).ToString("MMMM", L.Culture), had != null && had.Month == m, delegate { Date(who, name, title, m); })); }
        list.Children.Add(row);
        if (had != null) Under(Chip(L.T("bdremove"), false, delegate { Birthdays.Set(who, name, 0, 0); ShowList(); }));
    }

    void Date(string who, string name, string title, int month)
    {
        Sub(title, delegate { Month(who, name, title); });
        var had = Birthdays.Of(who, name);
        Title_(L.T("bdday") + "  (" + new DateTime(2024, month, 1).ToString("MMMM", L.Culture) + ")");
        var row = new WrapPanel { Width = 7 * 48, HorizontalAlignment = HorizontalAlignment.Left };
        for (int i = 1; i <= DateTime.DaysInMonth(2024, month); i++)
        {
            int d = i;
            var c = Chip(d.ToString(), had != null && had.Month == month && had.Date == d, delegate { Birthdays.Set(who, name, month, d); ShowList(); });
            c.Width = 42; ((TextBlock)((Border)c.Child).Child).TextAlignment = TextAlignment.Center;
            row.Children.Add(c);
        }
        list.Children.Add(row);
    }

    // ---- his own window

    void Window_()
    {
        Hint(L.T("windowhint"));
        var row = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
        row.Children.Add(Chip(L.T("openwindow"), true, delegate { OwnWindow(); }));
        list.Children.Add(row);
    }

    // ---- how he behaves

    static string Span(int s) { return s < 120 && s % 60 != 0 ? L.T("seconds", s) : L.T("mins", s / 60); }

    void Behaviour()
    {
        Title_(L.T("howlively"));
        var row = new WrapPanel();
        foreach (var w in Lively.Ways) { string to = w[1]; row.Children.Add(Chip(L.T(w[0]), Lively.Text == to, delegate { Lively.Note.Set(to); Again(); })); }
        list.Children.Add(row);
        Hint(Lively.To == 0 ? L.T("neverso") : L.T("everyso", Span(Lively.From), Span(Lively.To)));
        if (Lively.To > 0)
        {
            Steps(L.T("earliest"), Span(Lively.From), by => Lively.Nudge(true, by));
            Steps(L.T("latest"), Span(Lively.To), by => Lively.Nudge(false, by));
        }
        Title_(L.T("fps"));
        row = new WrapPanel();
        foreach (int one in Smooth.All) { int n = one; row.Children.Add(Chip(n.ToString(), Smooth.Now == n, delegate { Smooth.Set(n); Again(); })); }
        list.Children.Add(row);
        Hint(L.T("fpshint", Shown()), 0);
        Switch(L.T("hops"), L.T("on"), L.T("off"), Hops.On, Hops.Set);
        Switch(L.T("sits"), L.T("on"), L.T("off"), Sits.On, Sits.Set);
        Switch(L.T("instep"), L.T("on"), L.T("off"), InStep.On, InStep.Set);
        Switch(L.T("fullscreen"), L.T("front"), L.T("behind"), InFull.Front, on => InFull.Set(on, InFull.Asks));
        Switch(L.T("askfull"), L.T("yes"), L.T("no"), InFull.Asks, on => InFull.Set(InFull.Front, on));
    }

    /// Less, how much it is now, and more.
    void Steps(string title, string now, Action<int> by)
    {
        var line = new DockPanel { Margin = new Thickness(0, 8, 0, 0) };
        var row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(Chip("\u2212", false, delegate { by(-1); Again(); }));
        var n = Ui.Label(now, Ui.Ink, 13, true); n.Width = 64; n.TextAlignment = TextAlignment.Center; n.Margin = new Thickness(0, 5, 6, 0);
        row.Children.Add(n);
        row.Children.Add(Chip("+", false, delegate { by(1); Again(); }));
        DockPanel.SetDock(row, Dock.Right);
        line.Children.Add(row);
        var name = Ui.Label(title, Ui.Dim, 12.5, false); name.VerticalAlignment = VerticalAlignment.Center; name.Margin = new Thickness(0, 0, 10, 6);
        line.Children.Add(name);
        list.Children.Add(line);
    }

    // ---- a window of its own: the same pages below a stage where he can be thrown about

    public Studio Stage;
    public bool Loose { get { return Stage != null; } }

    /// Nothing to click is there. Moving the window swallows the click, so the cross must not begin it.
    static bool Bare(DependencyObject at)
    {
        for (; at != null && !(at is Window); at = System.Windows.Media.VisualTreeHelper.GetParent(at)) { var e = at as FrameworkElement; if (e != null && e.Cursor != null) return false; }
        return true;
    }

    /// To be called once, before it is shown.
    public void Free()
    {
        Stage = new Studio { Margin = new Thickness(0, 0, 0, 12) };
        Title = L.T("ownwindow"); ShowInTaskbar = true; Topmost = false; ResizeMode = ResizeMode.CanMinimize; tab = "emotes";
        body.Children.Insert(1, Stage);
        Perform = Stage.Play; Fall = Stage.LetFall;
        // Taken by its free places it moves.
        MouseLeftButtonDown += (s, e) => { if (e.ButtonState == MouseButtonState.Pressed && Bare(e.OriginalSource as DependencyObject) && e.GetPosition(this).Y < 46) DragMove(); };
        Loaded += delegate { var r = Room(); Left = r.Left + (r.Width - ActualWidth) / 2; Top = r.Top + Math.Max(8, (r.Height - ActualHeight) / 3); };
    }
}
