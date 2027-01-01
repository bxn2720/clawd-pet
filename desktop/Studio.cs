// The stage in his own window: there he stands large, does what he is asked to, and can be
// taken and thrown from wall to wall.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

class Studio : FrameworkElement
{
    readonly Pet pet = new Pet { X = 50 };
    readonly World world = new World();
    readonly PetView view = new PetView { Scale = 4 };
    readonly Ticker ticker;
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly Queue<KeyValuePair<double, Point>> swung = new Queue<KeyValuePair<double, Point>>();
    double last, foot; // the latter how high he is over the floor, in his pixels
    Vector speed;      // in his pixels a second
    bool pressed, held, flying; int hits;
    Point grip;
    string next = "";

    public Studio()
    {
        Height = 236; ClipToBounds = true; Cursor = Cursors.Hand;
        RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);
        world.Off = new HashSet<string>(); // whoever asks for one here wants to see it
        ticker = new Ticker(0, Tick);
        IsVisibleChanged += delegate { last = clock.Elapsed.TotalMilliseconds; ticker.Every = IsVisible ? Pace : 0; };
        MouseLeftButtonDown += (s, e) => { grip = e.GetPosition(this); pressed = Near(grip); swung.Clear(); if (pressed) CaptureMouse(); e.Handled = true; };
        MouseMove += (s, e) => { if (pressed && !held && (e.GetPosition(this) - grip).Length > 5) held = true; };
        MouseLeftButtonUp += delegate { if (pressed && !held) { if (pet.Asleep) pet.Wake(); else pet.Play("flip"); } pressed = false; ReleaseMouseCapture(); };
        LostMouseCapture += delegate { if (held) { held = false; Let(Swing()); } pressed = false; };
    }

    double Pace { get { return Smooth.Now <= 60 ? 15 : 1000.0 / Smooth.Now; } }
    double Floor { get { return ActualHeight - 16; } }
    double Most { get { return Math.Max(20, ActualWidth / view.Scale - 7); } }

    bool Near(Point p) { return Math.Abs(p.X - pet.X * view.Scale) < 11 * view.Scale && p.Y > Floor - (foot + 14 + Pet.Above) * view.Scale && p.Y < Floor - (foot - 2) * view.Scale; }

    /// From the middle, where there is room on both sides; he walks there, the big things need it.
    public void Play(string id) { if (held || flying) { next = id; return; } pet.X = Math.Abs(pet.X - Most / 2) > 12 ? pet.X + Math.Sign(Most / 2 - pet.X) * 0.01 : pet.X; pet.Play(id); }

    /// Let fall from the top, with his parachute.
    public void LetFall() { foot = ActualHeight / view.Scale - 24; world.Chute = true; speed = new Vector(0, 0); flying = true; hits = 99; }

    Vector Swing()
    {
        double now = clock.Elapsed.TotalMilliseconds;
        while (swung.Count > 0 && now - swung.Peek().Key > 110) swung.Dequeue();
        if (swung.Count < 2 || now - swung.Peek().Key < 8) return new Vector();
        var v = (swung.Last().Value - swung.First().Value) * (1000 / (now - swung.Peek().Key)) / view.Scale;
        return v.Length > 700 ? v * (700 / v.Length) : v;
    }

    void Let(Vector v) { speed = v; flying = true; hits = 0; world.Tumble = 0; if (v.Length > 110) Facts.Throw(); }

    void Tick()
    {
        double now = clock.Elapsed.TotalMilliseconds, ms = Math.Min(100, now - last), dt = ms / 1000, s = view.Scale;
        last = now;
        if (ActualWidth < 50) return;
        ticker.Every = Pace;
        view.Scale = Math.Max(3, Math.Floor(Math.Min(ActualWidth / 88, (ActualHeight - 16) / 46)));
        world.Held = held;
        world.MinX = 7; world.MaxX = Most;
        if (held)
        {
            var p = Mouse.GetPosition(this);
            pet.X = Math.Max(7, Math.Min(Most, p.X / s)); foot = Math.Max(0, (Floor - p.Y) / s - 4);
            swung.Enqueue(new KeyValuePair<double, Point>(now, p));
            while (now - swung.Peek().Key > 110) swung.Dequeue();
            flying = world.Chute = false;
        }
        if (flying)
        {
            if (world.Chute) speed = new Vector(0, 26); else speed.Y += 430 * dt;
            pet.X += speed.X * dt; foot -= speed.Y * dt;
            world.Tumble += speed.X * dt * 2.4;
            if (pet.X < 7 || pet.X > Most) { speed.X = (pet.X < 7 ? 1 : -1) * Math.Abs(speed.X) * 0.75; hits++; }
            double top = ActualHeight / s - 16;
            if (foot > top && speed.Y < 0) { foot = top; speed.Y *= -0.5; hits++; }
            if (foot <= 0)
            {
                foot = 0;
                if (speed.Y > 100) { speed.Y *= -0.5; speed.X *= 0.75; hits++; }
                else { flying = false; string does = world.Chute ? "touch" : hits > 1 ? "dizzy" : "land"; world.Falling = world.Flung = world.Chute = false; pet.Play(does); }
            }
        }
        world.Falling = flying; world.Flung = flying && !world.Chute && speed.Length + hits > 60;
        world.RestFrom = Lively.From * 1000.0; world.RestTo = Lively.To * 1000.0;
        world.Friends = Companions.Now; world.Birthday = Wear.Party;
        world.Now = (DateTime.Now - DateTime.Today).TotalMilliseconds; world.InputIdle = 0;
        var m = Mouse.GetPosition(this);
        world.LookX = Math.Max(-1, Math.Min(1, (m.X / s - pet.X) / 30)); world.LookY = Math.Max(-1, Math.Min(1, (m.Y - Floor + 6 * s) / s / 30));
        if (next != "" && !held && !flying && pet.Act == "") { string id = next; next = ""; pet.Play(id); }
        pet.Step(ms, world);
        view.Frame = pet.Frame();
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        dc.DrawRoundedRectangle(Ui.Well, null, new Rect(0, 0, ActualWidth, ActualHeight), 10, 10);
        dc.DrawRectangle(Ui.Line, null, new Rect(0, Math.Round(Floor), ActualWidth, 2));
        view.Paint(dc, Math.Round(pet.X * view.Scale), Math.Round(Floor - foot * view.Scale));
    }
}

/// How often a second a screen shows a new picture.
static class Hertz
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct Mode
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name; public short Spec, Driver, Size, Extra; public int Fields, X, Y, Turned, Fixed; public short Color, Duplex, YRes, TT, Collate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Form; public short LogPixels; public int Bits, Width, Height, Flags, Often, A, B, C, D, E, F, G, H;
    }
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplaySettings(string device, int n, ref Mode m);

    public static int Of(string device)
    {
        var m = new Mode { Size = (short)Marshal.SizeOf(typeof(Mode)) };
        // Windows says 239 or 59 where it means the round number.
        return EnumDisplaySettings(device, -1, ref m) && m.Often > 1 ? (m.Often % 10 == 9 ? m.Often + 1 : m.Often) : 60;
    }
}
