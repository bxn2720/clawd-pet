// Clawd himself: his pixels, his poses and what he does when. No window here.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

class Arm { public int Dy; public bool Up; public Arm(int dy, bool up) { Dy = dy; Up = up; } }

class Pose
{
    public string Eyes = "open", Prop = "";
    public double LookX, LookY, Angle, Mouth, GlassX;
    public int Turn, Sink, Wink, Tap; // Wink: which eye, -1 or 1
    public bool Lean; // seen from the side, bent over his work, his hands at `Tap`
    public bool Cap;
    public string Without = "";     // what of his clothes he takes off for it, one or a whole kind
    public int Tip;                 // how far he lifts his hat
    public bool Split, Floor;       // legs spread; turned, his lowest point touches the ground
    public int Kick;                // the side to which he throws a leg
    public double? Spin;            // degrees round about his own length, legs to all sides
    public Arm Left = new Arm(0, false), Right = new Arm(0, false);
    public int[] Legs = { 0, 0, 0, 0 };
}

struct Px
{
    public double X, Y, W, H; public string Color;
    public Px(double x, double y, double w, double h, string c) { X = x; Y = y; W = w; H = h; Color = c; }
}

class Part
{
    public string Kind, Color;
    public double X, Y, Vx, Vy, G, Drag, Life = 1600, Age, Scale = 0.6, Grow, Spin, W = 1;
}

/// What the world tells him at each step.
class World
{
    public double InputIdle;            // ms since mouse or keyboard were last used
    public double MinX = -1e6, MaxX = 1e6; // how far he may walk, in pixels
    public double LookX, LookY;         // where the mouse is from him, -1..1
    public bool Working, Permission, Asking, Held, Falling, Music, Video, Game, Stay, Menu;
    public bool Chute;                  // he falls from high up, and his parachute is open
    public bool Flung, Leap;            // thrown through the air; on his way up to a window or down from it
    public double Tumble;               // how far he has turned over in that flight, in degrees
    public bool Ledge, Perch;           // there is a window he could sit on; he is on one
    public double RestFrom = 60000, RestTo = 292600; // how long he does nothing of his own, in ms; 0 is for good
    public string Work = "think";
    public double Now;                  // the time of day in ms, the same for him in the app
    public string[] Friends = { };      // who comes along with him
    public bool Birthday;               // today is his or the person's
    public bool Own;                    // he shall not do the same as the one in the app
    public double CodeSince;            // when Claude began to code in this turn, or 0
    public HashSet<string> Off = new HashSet<string>(); // emotes the person does not want to see
}

static class Sprite
{
    public const int GW = 30, GH = 36, Ground = 28, BL = 11, Mid = 15;
    public static string Body, Shade, Near, Eye, Mouth;
    static Sprite() { Dye("#D97757"); }

    /// Colours him; the darker sides follow, and on a dark Clawd the eyes are light.
    /// The mod's `skin` in register.tsx does the same.
    public static void Dye(string color)
    {
        int c = Convert.ToInt32(color.Substring(1), 16);
        double r = c >> 16, g = c >> 8 & 255, b = c & 255;
        Func<double, double, double, string> mix = (x, y, z) => string.Format("#{0:X2}{1:X2}{2:X2}", (int)(r * x + 0.5), (int)(g * y + 0.5), (int)(b * z + 0.5));
        bool dark = 0.299 * r + 0.587 * g + 0.114 * b < 80;
        Body = mix(1, 1, 1); Shade = mix(0.84, 0.8, 0.77); Near = mix(0.94, 0.9, 0.87);
        Eye = dark ? "#F5F1E8" : "#17130F";
        Mouth = dark ? "#B0655A" : mix(0.507, 0.395, 0.39);
    }

    static readonly Dictionary<string, string[]> Patterns = new Dictionary<string, string[]> {
        { "z", new[] { "1111", "0010", "0100", "1111" } },
        { "heart", new[] { "01010", "11111", "11111", "01110", "00100" } },
        { "note", new[] { "0011", "0010", "0010", "1110", "1110" } },
        { "bang", new[] { "11", "11", "11", "00", "11" } },
        { "quest", new[] { "1110", "0011", "0110", "0000", "0110" } },
    };

    public static void Fill(string[] g, int x, int y, int w, int h, string c)
    {
        for (int j = Math.Max(0, y); j < Math.Min(GH, y + h); j++)
            for (int i = Math.Max(0, x); i < Math.Min(GW, x + w); i++) g[j * GW + i] = c;
    }

    static void DrawArm(string[] g, int side, Arm a, int top)
    {
        int x = side < 0 ? BL - 2 : BL + 8;
        if (a.Up)
        {
            Fill(g, x, top - 1 + a.Dy, 2, 2, Body);
            Fill(g, side < 0 ? BL - 1 : BL + 8, top + 1 + a.Dy, 1, 1, Body);
        }
        else Fill(g, x, top + 2 + a.Dy, 2, 2, Body);
    }

    static void DrawLean(string[] g, List<Px> extras, Pose p, int top)
    {
        bool right = p.Turn > 0;
        Fill(g, BL, top, 8, 6, Body);
        Fill(g, right ? BL : BL + 6, top, 2, 6, Shade);
        int[] at = { 0, 2, 5, 7 };
        for (int i = 0; i < 4; i++)
        {
            // Feet braced backwards.
            string c = i == (right ? 0 : 3) ? Near : Body;
            Fill(g, BL + at[i], top + 6, 1, 1, c);
            extras.Add(new Px(BL + at[i] + (right ? -0.5 : 0.5), top + 7, 1, 1, c));
        }
        double tall = p.Eyes == "tall" ? 1.6 : 1;
        foreach (int x in right ? new[] { 3, 7 } : new[] { 0, 4 }) extras.Add(new Px(BL + x, top + 1.5, 1, tall, Eye));
        double front = right ? BL + 8 : BL - 2;
        if (p.Tap == 0) extras.Add(new Px(right ? front : front + 0.1, top + 3, 1.9, 2.4, Body));
        else if (p.Tap == 1)
        {
            extras.Add(new Px(right ? front : front + 0.5, top + 2.6, 1.5, 2.2, Body));
            extras.Add(new Px(front, top + 5, 2, 1.8, Near));
        }
        else
        {
            extras.Add(new Px(right ? front : front + 0.1, top + 2.6, 1.9, 2.7, Near));
            extras.Add(new Px(right ? front : front + 0.5, top + 4.6, 1.5, 2.1, Body));
        }
    }

    static void SpinArm(string[] g, int side, double c, double s)
    {
        Fill(g, Mid - 1 + side * (int)Math.Floor(5 * c + 0.5), Ground - 7, 2, 2, side * s > 0 ? Near : Body);
    }

    /// Whirling about his own length. Of a box that turns one sees the front or the back,
    /// and one flank beside it.
    static void DrawSpin(string[] g, double degrees, string[] worn)
    {
        double a = degrees * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
        int top = Ground - 8, face = (int)Math.Floor(8 * Math.Abs(c) + 0.5), flank = (int)Math.Floor(6 * Math.Abs(s) + 0.5);
        int x = Mid - (int)Math.Floor((face + flank) / 2.0 + 0.5);
        bool first = c * s > 0; // the flank is on the left
        SpinArm(g, s > 0 ? -1 : 1, c, s);
        Fill(g, first ? x + flank : x, top, face, 6, Body);
        Fill(g, first ? x : x + face, top, flank, 6, Shade);
        SpinArm(g, s > 0 ? 1 : -1, c, s);
        foreach (double way in new[] { c, -c, s, -s })
            for (int k = 0; k < 3; k++) Fill(g, Mid - 1 + (int)Math.Floor((3 + k) * way + 0.5), top + 6 + k, 2, 1, Body);
        int at = first ? x + flank : x;
        if (c >= 0.3) Look(g, at, c);
        Clothes.Spinning(g, worn, top, x, face + flank, at, c);
    }

    static void Look(string[] g, int at, double c)
    {
        int top = Ground - 8;
        Fill(g, at + (int)Math.Floor(c + 0.5), top + 1, 1, 1, Eye);
        Fill(g, at + (int)Math.Floor(6 * c + 0.5), top + 1, 1, 1, Eye);
    }

    /// The pose as rectangles in sprite pixels.
    public static List<Px> Draw(Pose p) { return Draw(p, Wear.Worn); }

    public static List<Px> Draw(Pose p, string[] worn)
    {
        var g = new string[GW * GH];
        var extras = new List<Px>();
        int top = Ground - 8 + p.Sink;
        worn = Wear.But(worn, p.Without);
        if (p.Lean)
        {
            DrawLean(g, extras, p, top);
            Clothes.Head(g, worn, top, false); Clothes.Head(g, worn, top, true);
            Clothes.Front(extras, worn, Sprite.BL + (p.Turn > 0 ? 3 : 0), Sprite.BL + (p.Turn > 0 ? 7 : 4), top + 1.5, top);
            var bent = Merge(g, 1); bent.AddRange(extras); return bent;
        }
        if (p.Spin != null) { DrawSpin(g, p.Spin.Value, worn); return Merge(Turned(g, p.Angle, true), 2); }
        if (!p.Cap) Clothes.Head(g, worn, top - p.Tip, false);
        if (p.Turn <= 0) DrawArm(g, -1, p.Left, top);
        if (p.Turn >= 0) DrawArm(g, 1, p.Right, top);
        Fill(g, BL, top, 8, 6, Body);
        int[] at = { 0, 2, 5, 7 };
        for (int i = 0; i < 4; i++) Fill(g, BL + at[i], top + 6, 1, Math.Max(0, 2 - p.Sink - p.Legs[i]), Body);

        if (p.Split)
            for (int k = 0; k < 3; k++)
            {
                Fill(g, BL - k, top + 6 + k, 2, 1, Body);
                Fill(g, BL + 6 + k, top + 6 + k, 2, 1, Body);
            }
        if (p.Kick != 0) Fill(g, p.Kick < 0 ? BL - 3 : BL + 7, top + 6, 4, 1, Body);

        if (p.Turn != 0)
        {
            int c = p.Turn > 0 ? 0 : 7;
            Fill(g, BL + c, top, 1, 6, Shade);
            Fill(g, BL + c, top + 6, 1, Math.Max(0, 2 - p.Sink - p.Legs[c == 0 ? 0 : 3]), Shade);
            Fill(g, p.Turn > 0 ? BL - 1 : BL + 6, top + 2 + p.Left.Dy, 3, 2, Near);
        }
        if (p.Cap)
        {
            int b = top - 1;
            Fill(g, BL, b, 8, 1, "#F4EFE6");
            Fill(g, BL + 1, b - 1, 7, 1, "#4F6FBF");
            Fill(g, BL + 2, b - 2, 7, 1, "#4F6FBF");
            Fill(g, BL + 4, b - 3, 5, 1, "#4F6FBF");
            Fill(g, BL + 8, b - 1, 2, 1, "#3E5AA3");
            Fill(g, BL + 9, b, 1, 1, "#3E5AA3");
            Fill(g, BL + 9, b + 1, 2, 2, "#F4EFE6");
        }
        else Clothes.Head(g, worn, top - p.Tip, true);
        if (p.Angle != 0) Clothes.Turning(g, worn, top);

        int ey = top + 1;
        double lx = p.LookX * 0.6, ly = p.LookY * 0.5;
        for (int i = 0; i < 2; i++)
        {
            int x = BL + (i == 0 ? 1 : 6) + p.Turn;
            if (p.Wink == (i == 0 ? -1 : 1)) { extras.Add(new Px(x - 0.25, ey + 0.4, 1.5, 0.5, Eye)); continue; }
            if (p.Angle != 0) { Fill(g, x, ey, 1, 1, Eye); continue; }
            switch (p.Eyes)
            {
                case "closed": extras.Add(new Px(x - 0.1, ey + 0.65, 1.2, 0.35, Eye)); break;
                case "half": extras.Add(new Px(x + lx, ey + 0.5, 1, 0.6, Eye)); break;
                case "wide": extras.Add(new Px(x - 0.15, ey - 0.3, 1.3, 1.5, Eye)); break;
                case "happy":
                    extras.Add(new Px(x - 0.35, ey + 0.45, 0.6, 0.6, Eye));
                    extras.Add(new Px(x + 0.1, ey, 0.8, 0.6, Eye));
                    extras.Add(new Px(x + 0.75, ey + 0.45, 0.6, 0.6, Eye));
                    break;
                case "sad":
                    extras.Add(new Px(x, ey + 0.4, 1, 0.9, Eye));
                    extras.Add(new Px(x + (i == 0 ? -0.4 : 0.2), ey - 0.3, 1.2, 0.35, Shade));
                    break;
                default: extras.Add(new Px(x + lx, ey + ly, 1, 1, Eye)); break;
            }
        }
        if (p.Angle == 0) Clothes.Front(extras, worn, BL + 1 + p.Turn, BL + 6 + p.Turn, ey, top);
        if (p.Mouth > 0) extras.Add(new Px(Mid - p.Mouth / 2, top + 2.6, p.Mouth, p.Mouth, Mouth));
        if (p.Prop == "laptop")
        {
            Fill(g, BL + 1, Ground - 4, 6, 4, "#C5CAD1");
            Fill(g, BL, Ground - 1, 8, 1, "#8C939D");
            extras.Add(new Px(Mid - 0.5, Ground - 3, 1, 1, "#FFFFFF"));
        }
        if (p.Prop == "glass")
        {
            int gx = BL + 8 + (int)Math.Round(p.GlassX), gy = top + 1;
            Fill(g, gx, gy - 3, 3, 3, "#BFE3F5");
            Fill(g, gx, gy - 4, 3, 1, "#E3E6EA");
            Fill(g, gx, gy, 3, 1, "#E3E6EA");
            Fill(g, gx - 1, gy - 3, 1, 3, "#E3E6EA");
            Fill(g, gx + 3, gy - 3, 1, 3, "#E3E6EA");
            Fill(g, gx + 1, gy + 1, 1, 2, "#8A5A3C");
        }
        var list = p.Angle != 0 ? Merge(Turned(g, p.Angle, p.Floor), 2) : Merge(g, 1);
        list.AddRange(extras);
        return list;
    }

    static string[] Turned(string[] g, double degrees, bool floor)
    {
        var o = new string[GW * GH * 4];
        double a = degrees * Math.PI / 180, cos = Math.Cos(a), sin = Math.Sin(a), cy = Ground - 4;
        for (int y = 0; y < GH * 2; y++)
            for (int x = 0; x < GW * 2; x++)
            {
                double dx = (x + 0.5) / 2 - Mid, dy = (y + 0.5) / 2 - cy;
                int sx = (int)Math.Floor(Mid + dx * cos + dy * sin), sy = (int)Math.Floor(cy - dx * sin + dy * cos);
                if (sx >= 0 && sx < GW && sy >= 0 && sy < GH) o[y * GW * 2 + x] = g[sy * GW + sx];
            }
        if (!floor) return o;
        int low = (Array.FindLastIndex(o, c => c != null) / (GW * 2) + 1 - Ground * 2) * GW * 2;
        return o.Select((c, i) => i + low >= 0 && i + low < o.Length ? o[i + low] : null).ToArray();
    }

    static List<Px> Merge(string[] g, int fine)
    {
        int W = GW * fine, H = GH * fine;
        var used = new bool[g.Length];
        var list = new List<Px>();
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                string c = g[y * W + x];
                if (c == null || used[y * W + x]) continue;
                int w = 1, h = 1;
                while (x + w < W && g[y * W + x + w] == c && !used[y * W + x + w]) w++;
                while (y + h < H)
                {
                    bool fits = true;
                    for (int i = x; i < x + w && fits; i++) fits = g[(y + h) * W + i] == c && !used[(y + h) * W + i];
                    if (!fits) break;
                    h++;
                }
                for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) used[j * W + i] = true;
                list.Add(new Px((double)x / fine, (double)y / fine, (double)w / fine, (double)h / fine, c));
            }
        return list;
    }

    public static void Glyph(List<Px> list, string name, double x, double y, double s, string color)
    {
        var rows = Patterns[name];
        for (int j = 0; j < rows.Length; j++)
            for (int i = 0; i < rows[j].Length; i++)
                if (rows[j][i] == '1') list.Add(new Px(x + i * s, y + j * s, s, s, color));
    }
}

/// What he does while he codes follows from the time of day alone: so this Clawd and the
/// one in the app (hooks/beat.js, the same sums) are always in step.
static class Beat
{
    public const double Long = 10 * 60000; // coding for so long, and the green code runs behind him
    public static readonly string[] Desks = { "pc", "code", "type" };

    /// A number that looks like chance and is the same for the same two numbers.
    public static uint Hash(long a, long b)
    {
        unchecked
        {
            uint x = (uint)a * 0x9E3779B1u ^ (uint)b * 0x85EBCA6Bu;
            x ^= x >> 15; x *= 0x2C1B3C6Du; x ^= x >> 12; x *= 0x297A2D39u;
            return x ^ x >> 15;
        }
    }

    static double Begins(long n) { return n * 100000.0 + Hash(n, 1) % 40001; }

    /// The stretch of one to two and a half minutes that `now` lies in: its number and its end.
    public static long StretchAt(double now, out double till)
    {
        long n = (long)Math.Floor(now / 100000);
        if (now < Begins(n)) n--;
        till = Begins(n + 1);
        return n;
    }

    /// What he codes at in stretch `n`, of what he `can`: never the same twice running.
    public static string DeskAt(long n, string[] can)
    {
        if (can.Length < 3) return can.Length == 0 ? "" : can[Math.Abs(n % can.Length)];
        Func<long, int> free = k => (int)(Hash(k, 2) % 3);
        if (n % 2 == 0) return can[free(n)];
        var others = new[] { 0, 1, 2 }.Where(i => i != free(n - 1) && i != free(n + 1)).ToArray();
        return can[others[Hash(n, 2) % others.Length]];
    }

    /// Digits and a sign, each as rectangles in half pixels, three wide and five high.
    static readonly int[][][] Glyphs = {
        new[] { new[] { 0, 0, 1, 5 }, new[] { 2, 0, 1, 5 }, new[] { 1, 0, 1, 1 }, new[] { 1, 4, 1, 1 } },
        new[] { new[] { 1, 0, 1, 5 }, new[] { 0, 1, 1, 1 } },
        new[] { new[] { 0, 0, 1, 3 }, new[] { 2, 0, 1, 5 }, new[] { 1, 2, 1, 1 } },
        new[] { new[] { 0, 0, 3, 1 }, new[] { 2, 1, 1, 4 } },
        new[] { new[] { 0, 1, 3, 1 }, new[] { 0, 3, 3, 1 } },
    };
    static readonly int[] Picks = { 0, 1, 0, 1, 0, 1, 2, 3, 4 };
    public static readonly string[] Greens = { "#B6FFCB", "#4BE37F", "#2BB45E", "#1C8345", "#125730" };

    /// The green code at `now`, running since `since`: x from his middle, y from the ground.
    public static void Rain(List<Px> to, double now, double since)
    {
        for (int i = 0; i < 9; i++)
        {
            double round = 1800 + Hash(i, 6) % 900, off = Hash(i, 7) % (uint)round;
            long n = (long)Math.Floor((now + off) / round);
            double from = n * round - off;
            if (from < since) continue;
            int head = (int)Math.Floor((now - from) / (90 + Hash(n, 8 + i) % 70));
            for (int t = 0; t < Greens.Length; t++)
            {
                int row = head - t;
                if (row < 0 || row >= 7) continue;
                foreach (var g in Glyphs[Picks[Hash(n, 100 + i * 10 + row) % Picks.Length]])
                    to.Add(new Px(-13.5 + i * 3 + g[0] / 2.0, -21 + row * 3 + g[1] / 2.0, g[2] / 2.0, g[3] / 2.0, Greens[t]));
            }
        }
    }
}

partial class Pet
{
    public const double SleepAfterInput = 2 * 60000;   // mouse and keyboard still
    public const double SleepAfterClaude = 10 * 60000; // nothing going on in Claude
    static readonly string[] Confetti = { "#F2C14E", "#5BC0EB", "#9BC53D", "#E55381", "#B388EB", "#FFFFFF" };
    static readonly Dictionary<string, double> Length = new Dictionary<string, double> {
        { "flip", 1250 }, { "party", 4200 }, { "happy", 1500 }, { "wave", 2000 }, { "dance", 3800 }, { "breakdance", 7400 }, { "sad", 4200 },
        { "startle", 900 }, { "yawn", 2200 }, { "love", 1500 }, { "look", 2200 }, { "land", 320 },
        { "stretch", 2000 }, { "hula", 4600 }, { "cocoa", 5200 }, { "cook", 6000 }, { "hat", 2600 },
        { "think", 4500 }, { "code", 4500 }, { "pc", 5000 }, { "search", 4500 },
        { "train", 7400 }, { "watch", 7000 }, { "game", 9000 }, { "hello", 3400 }, { "type", 5800 }, { "touch", 480 }, { "matrix", 8000 },
        { "guitar", 6000 }, { "skate", 5600 }, { "pizza", 5600 }, { "juggle", 6200 }, { "magic", 6200 }, { "gum", 5400 }, { "jetpack", 6600 }, { "paint", 7000 },
    };
    readonly Random rnd = new Random();

    /// How long an emote lasts, or 0 for none of this name.
    public static double Lasts(string name)
    {
        double ms; Show show;
        return Length.TryGetValue(name, out ms) ? ms : Shows.TryGetValue(name, out show) ? show.Long : 0;
    }

    public double T, X;               // his clock in ms, his middle in pixels
    public bool Asleep;
    public string Act = "";
    double actAt, walkTo, active, blinkAt = 1500, idleAt = 180000, zAt;
    long bit;
    double began; // the time of day when his emote did
    bool byInput, twice, wasBusy;
    int mark, beatMark = -1, side = 1;
    double busyAt, steamAt, danceAt, cheerAt;
    bool toMusic, hadMusic, toFilm, hadFilm, toGame, hadGame;
    string desk = ""; // what he codes at this time
    double chuteAt = -1;
    double typeAt, typedAt = -1e9;
    // What he holds or stands beside this frame: x from his middle, y from the ground.
    readonly List<Px> props = new List<Px>();
    readonly List<Px> behind = new List<Px>(); // the same, but at his back
    readonly List<Part> parts = new List<Part>();
    Pose pose = new Pose();
    double lift, sx = 1, sy = 1;
    World world = new World();

    /// The time of day, which he shares with the one in the app; apart from him he
    /// lives by a clock of his own.
    double Now { get { return world.Now > 0 ? world.Now + (world.Own ? shift : 0) : T; } }
    double shift;

    /// Another time for a new task, at which it is another desk's turn than the last.
    void Shift()
    {
        double till;
        string was = desk;
        for (int i = 0; i < 9; i++)
        {
            shift = -Rand(1e8, 1e10);
            if (Beat.DeskAt(Beat.StretchAt(Now, out till), Beat.Desks) != was) break;
        }
    }

    /// Since when the green code runs, or below 0 while it does not.
    double WetSince()
    {
        if (Off("matrix") || world.Held || world.Falling) return -1;
        if (Act == "matrix") return began;
        return world.Working && world.CodeSince > 0 && world.Now - world.CodeSince >= Beat.Long ? world.CodeSince + Beat.Long + (world.Own ? shift : 0) : -1;
    }

    double Rand(double a, double b) { return a + rnd.NextDouble() * (b - a); }
    string Pick(string[] l) { return l[rnd.Next(l.Length)]; }

    /// Whether the person switched this emote off. The hello is a wave, too.
    bool Off(string name) { return world.Off.Contains(name == "hello" ? "wave" : name == "sleep" ? "yawn" : name); }
    string Wanted(params string[] l) { l = l.Where(n => !Off(n)).ToArray(); return l.Length == 0 ? "" : Pick(l); }

    public void Play(string name)
    {
        active = T;
        Rest();
        if (Off(name)) return;
        if (name == "sleep") { Act = ""; Asleep = true; byInput = false; return; }
        if (name == "walk" || name == "crab" || name == "carry")
        {
            // Towards the side with more room.
            Asleep = false;
            Go(name, X + (world.MaxX - X > X - world.MinX ? 1 : -1) * Rand(40, 80));
            return;
        }
        if (Lasts(name) == 0) return;
        Asleep = false;
        toMusic = toFilm = toGame = false;
        Begin(name);
    }

    /// Left alone he does something of his own now and then: after a minute, or after
    /// five at most, unless it is set otherwise, and never at a beat one could foresee.
    void Rest() { restTo = world.RestTo; idleAt = restTo > 0 ? T + Rand(world.RestFrom, restTo) : double.MaxValue; }
    double restTo = 292600;

    /// He wants up onto a window, or down from it.
    public Action Climbs = delegate { };

    void Begin(string name) { Act = name; actAt = T; began = Now; mark = 0; beatMark = -1; }

    bool Going { get { return Act == "walk" || Act == "crab" || Act == "carry"; } }

    void Go(string name, double to)
    {
        walkTo = Math.Min(world.MaxX, Math.Max(world.MinX, to));
        if (Math.Abs(walkTo - X) > 6) Begin(name);
    }

    public void Wake()
    {
        active = T;
        if (!Asleep) return;
        Asleep = false;
        Rest();
        if (!Off("startle")) Begin("startle");
    }

    void Emit(string kind, double x, double y, double vx, double vy, double life, double scale, string color)
    {
        parts.Add(new Part { Kind = kind, X = x, Y = y, Vx = vx, Vy = vy, Life = life, Scale = scale, Color = color });
    }

    void Burst(int n)
    {
        for (int i = 0; i < n; i++)
        {
            int side = i % 2 == 0 ? -1 : 1;
            parts.Add(new Part { Kind = "confetti", X = X + side * 5, Y = 6, Vx = side * Rand(-6, 30), Vy = Rand(26, 58),
                G = 52, Drag = 1.1, Life = Rand(1800, 3200), Spin = Rand(0, 6), Color = Pick(Confetti) });
        }
    }

    /// True once, when the emote passes `ms`; `n` is the mark's place in order.
    bool Once(int n, double ms) { if (mark >= n || T - actAt < ms) return false; mark = n; return true; }

    public void Step(double ms, World w)
    {
        world = w;
        T += ms;
        double dt = ms / 1000;
        X = Math.Min(Math.Max(X, w.MinX), Math.Max(w.MinX, w.MaxX));
        if (restTo != w.RestTo) Rest();
        bool busy = w.Working || w.Permission || w.Asking;

        if (Act != "" && Off(Act)) Act = "";
        if (Asleep && Off("yawn")) { Asleep = false; active = T; }
        // What he may not dance or sit down to is as if it were not there.
        bool music = w.Music && !(Off("dance") && Off("hula") && Off("breakdance"));

        if (w.Held || w.Falling) { Asleep = false; active = T; if (Act != "") Act = ""; }
        if (busy) Wake();
        if (wasBusy && !busy) { active = T; Rest(); }
        if (busy && !wasBusy) { busyAt = T; Shift(); desk = ""; }
        wasBusy = busy;
        // The mouse moves again: that wakes him if its rest had put him to sleep.
        if (Asleep && byInput && w.InputIdle < 1500) Wake();

        // Music starts: he gets up for it, unless it is your rest he shares.
        if (music && !hadMusic && Asleep && !byInput) Wake();
        if (!music && hadMusic)
        {
            active = T;
            Rest();
            if (toMusic && (Act == "dance" || Act == "hula" || Act == "breakdance")) Act = "";
        }
        hadMusic = music;

        // A film starts: he sits down to it, also where your still mouse had sent him to sleep.
        bool film = w.Video && !w.Music && !Off("watch");
        if (film && !hadFilm) Wake();
        if (!film && hadFilm) { active = T; Rest(); }
        hadFilm = film;
        if (toFilm && Act == "watch" && (!film || busy || w.Stay)) Act = "";

        // A game runs and nothing else goes on: he plays along until it is over.
        bool game = w.Game && !w.Video && !music && !Off("game");
        if (game && !hadGame) Wake();
        if (!game && hadGame) { active = T; Rest(); }
        hadGame = game;
        if (toGame && Act == "game" && (!game || busy || w.Stay)) Act = "";
        bool seated = toFilm && Act == "watch" || toGame && Act == "game"; // for as long as it lasts

        if (w.Stay) { Wake(); if (Going) Act = ""; }
        bool free = !busy && !w.Held && !w.Falling && !w.Stay;
        bool still = w.InputIdle > SleepAfterInput;
        // Nobody moves the mouse during a film, or with a controller in hand, so that is no reason to sleep.
        if (free && !film && !game && !Asleep && !Off("yawn") && Act != "yawn" && (Act == "" || Going) && T - active > 8000 && (still || (T - active > SleepAfterClaude * (restTo > 0 && restTo <= 120000 ? 6 : 1) && !music)))
        {
            byInput = still;
            Begin("yawn");
        }
        if (Act != "" && !seated && Lasts(Act) > 0 && T - actAt >= Lasts(Act))
        {
            if (Act == "yawn") Asleep = true;
            Act = "";
        }
        if ((w.Asking || w.Permission || w.Menu) && Going) Act = "";
        // He dances to music and never without, but for you asking him to.
        if (free && music && !still && Act == "" && !Asleep && T > danceAt)
        {
            Begin(Wanted("hula", "breakdance", "dance", "dance", "dance"));
            toMusic = true;
            danceAt = T + Lasts(Act) + (rnd.Next(3) == 0 ? Rand(2000, 5000) : 0);
        }
        if (free && film && Act == "" && !Asleep) { Begin("watch"); toFilm = true; }
        if (free && game && Act == "" && !Asleep) { Begin("game"); toGame = true; }
        if (free && !w.Menu && !music && Act == "" && !Asleep && T > idleAt)
        {
            Rest();
            // No laptop and no computer: those he keeps for when Claude works.
            string next = Wanted("cook", "cook", "cook", "train", "train", "train", "cocoa", "cocoa", "stretch", "hat", "look", "walk", "crab", "wave", "flip",
                "guitar", "guitar", "skate", "skate", "pizza", "pizza", "juggle", "juggle", "magic", "magic", "gum", "gum", "jetpack", "jetpack", "paint", "paint", "*");
            // As often as all of those together one of the many others.
            if ((w.Ledge || w.Perch) && rnd.Next(14) == 0) { Climbs(); next = ""; }
            else if (w.Birthday && rnd.Next(3) == 0) next = Wanted("cake", "gift", "party");
            else if (next == "*" || rnd.Next(2) == 0) next = Wanted(Shows.Keys.Where(n => n != "sad").ToArray());
            if (next == null || next == "") { }
            else if (next == "walk" || next == "crab" || next == "carry") Go(next, X + (rnd.Next(2) == 0 ? -1 : 1) * Rand(15, 90));
            else Begin(next);
        }

        Animate(ms);
        Together(ms);

        foreach (var q in parts)
        {
            q.Age += ms;
            q.Vy -= q.G * dt;
            q.Vx *= 1 - q.Drag * dt;
            if (q.Kind == "confetti") q.Vy = Math.Max(q.Vy, -13);
            q.X += q.Vx * dt;
            q.Y += q.Vy * dt;
        }
        parts.RemoveAll(q => q.Age >= q.Life || q.Y <= 0);
    }

    void Hop(double ms, double height)
    {
        double up = Math.Sin(Math.PI * (ms % 420) / 420);
        lift = up * height;
        sy = 1 + (up > 0.35 ? 0.06 : -0.14 * (1 - up / 0.35));
        sx = 2 - sy;
    }

    void Flip(double ms)
    {
        if (ms < 200) { sy = 1 - 0.28 * Math.Sin(ms / 200 * Math.PI / 2); sx = 1.14; }
        else if (ms < 980)
        {
            double k = (ms - 200) / 780;
            lift = 4 * 18 * k * (1 - k);
            pose.Angle = -Math.Round(360 * k / 15) * 15;
            if (pose.Angle == 0) pose.Angle = -1;
        }
        else
        {
            double k = Math.Min(1, (ms - 980) / 270);
            sy = 0.76 + 0.24 * k; sx = 1.16 - 0.16 * k;
            pose.Eyes = "happy";
        }
    }

    /// Steps, a leg swept round on the floor, windmills, a spin on his head, and he freezes.
    /// The one in the app does the same (hooks/clawd.js).
    void Breakdance(double ms, double step)
    {
        var up = new Arm(0, true);
        int beat = (int)(ms / 200), to = beat % 2 == 1 ? 1 : -1;
        pose.Eyes = "happy"; pose.Without = "hats";
        if (ms < 1400)
        {
            pose.Kick = to;
            pose.Legs = to < 0 ? new[] { 2, 0, 0, 0 } : new[] { 0, 0, 0, 2 };
            pose.Left = to < 0 ? new Arm(1, false) : up;
            pose.Right = to < 0 ? up : new Arm(1, false);
            lift = Math.Sin(Math.PI * (ms % 200) / 200) * 1.2;
            X += to * 0.0053 * step;
        }
        else if (ms < 2650)
        {
            double round = (ms - 1400) / 500 * 2 * Math.PI, x = 7 * Math.Cos(round);
            pose.Sink = 1; pose.Legs = new[] { 1, 1, 1, 1 };
            lift = 0.2;
            pose.Left = x > 0 ? new Arm(2, false) : new Arm(1, true);
            pose.Right = x > 0 ? new Arm(1, true) : new Arm(2, false);
            props.Add(new Px(Math.Min(x, 0) - 1, -1.2, Math.Abs(x) + 2, 1.2, Math.Sin(round) > 0 ? Sprite.Near : Sprite.Body));
            props.Add(new Px(x > 0 ? -6 : 4, -1.3, 2, 1.3, Sprite.Body));
        }
        else if (ms < 4600)
        {
            pose.Floor = pose.Split = true;
            pose.Angle = Math.Max(15, Math.Round(1260 * (ms - 2650) / 1950 / 15) * 15);
        }
        else if (ms < 6100)
        {
            pose.Angle = 180;
            pose.Spin = 720 * (1 - Math.Pow(1 - (ms - 4600) / 1500, 1.3));
        }
        else if (ms < 7150)
        {
            double k = Math.Max(0, (ms - 6750) / 400);
            pose.Floor = true;
            pose.Angle = ms < 6170 ? 195 : 210 + Math.Round(150 * k / 15) * 15;
            pose.Legs = new[] { -1, 0, 1, 2 };
            pose.Kick = 1;
            pose.Left = up;
            lift = 4 * 6 * k * (1 - k);
        }
        else
        {
            double k = (ms - 7150) / 250;
            sy = 0.78 + 0.22 * k; sx = 1.16 - 0.16 * k;
            pose.Left = up; pose.Right = up;
        }
        if (beat % 4 == 0 && beatMark != beat)
        {
            beatMark = beat;
            int way = beat % 8 == 0 ? -1 : 1;
            Emit("note", X + way * 9, 9, way * 2, 6, 1600, 0.6, Pick(Confetti));
        }
    }

    void Animate(double step)
    {
        var up = new Arm(0, true);
        pose = new Pose { LookX = world.LookX, LookY = world.LookY };
        lift = 0; sx = 1; sy = 1; slide = 0; vanished = false;
        props.Clear();
        behind.Clear();
        Fore();
        // Big things stand on the side where the screen has room for them.
        if (X > world.MaxX - 12) side = -1; else if (X < world.MinX + 12) side = 1;
        double breath = Math.Sin(T / 520), ms = T - actAt;

        if (T > blinkAt)
        {
            if (T > blinkAt + 130)
            {
                twice = !twice && rnd.NextDouble() < 0.25;
                blinkAt = T + (twice ? 140 : Rand(2200, 5200));
            }
            else pose.Eyes = "closed";
        }

        if (!world.Chute || world.Held) chuteAt = -1;
        else if (world.Falling)
        {
            if (chuteAt < 0) chuteAt = T;
            double open = Math.Min(1, (T - chuteAt) / 280), swing = Math.Sin((T - chuteAt) / 620);
            pose.Left = up; pose.Right = up;
            pose.Eyes = T - chuteAt < 450 ? "wide" : T - chuteAt < 1500 ? "happy" : pose.Eyes;
            pose.Legs = swing > 0.3 ? new[] { 1, 0, 0, 0 } : swing < -0.3 ? new[] { 0, 0, 0, 1 } : new[] { 0, 0, 0, 0 };
            X += Math.Cos((T - chuteAt) / 620) * 0.004 * step;
            double lean = swing * 1.6;
            // Cords from his hands to the edge.
            foreach (int hand in new[] { -1, 1 })
                for (int i = 0; i <= 12; i++)
                {
                    double k = i / 12.0;
                    props.Add(new Px(hand * (5 + 4 * k * open) + lean * k - 0.25, -9.4 - 6.4 * k, 0.5, 0.7, "#D8D2C6"));
                    if (i > 0) props.Add(new Px(hand * (5 - 2.5 * k) + lean * k - 0.25, -9.4 - 6.4 * k, 0.5, 0.7, "#D8D2C6"));
                }
            Canopy(props, lean, -16, 0.25 + 0.75 * open, 0.35 + 0.65 * open);
            return;
        }

        if (world.Leap)
        {
            pose.Eyes = "happy"; pose.Left = up; pose.Right = up; pose.Legs = new[] { 1, 0, 0, 1 }; sy = 1.06;
            return;
        }

        if (world.Held || world.Falling)
        {
            if (world.Flung) Tilt(world.Tumble);
            int kick = (int)(T / 110) % 2;
            pose.Eyes = "wide";
            pose.Left = new Arm(-kick, true);
            pose.Right = new Arm(kick - 1, true);
            pose.Legs = kick == 0 ? new[] { 1, 0, 1, 0 } : new[] { 0, 1, 0, 1 };
            sy = 1.05;
            return;
        }

        switch (Act)
        {
            case "flip": Flip(ms); return;
            case "party":
                if (Once(1, 60)) Burst(36);
                if (Once(2, 1500)) Burst(28);
                if (ms < 1250 && !Off("flip")) { Flip(ms); return; }
                Hop(Math.Abs(ms - 1250), 4.5);
                int wag = (int)(ms / 140) % 2;
                pose.Eyes = "happy"; pose.Left = new Arm(-wag, true); pose.Right = new Arm(wag - 1, true);
                return;
            case "happy": Hop(ms, 3.5); pose.Eyes = "happy"; pose.Left = up; pose.Right = up; return;
            case "wave":
                pose.Right = new Arm((int)(ms / 170) % 2 == 1 ? -1 : 0, true);
                if (ms > 300 && ms < 1700) pose.Eyes = "happy";
                return;
            case "hello":
                // First a little hop, then a long wave.
                if (ms < 420) { Hop(ms, 3); return; }
                pose.Right = new Arm((int)(ms / 170) % 2 == 1 ? -1 : 0, true);
                if (ms < 3000) pose.Eyes = "happy";
                return;
            case "train": Train(ms); return;
            case "watch": Watch(ms); return;
            case "game": Game(ms); return;
            case "dance":
                int beat = (int)(ms / 240), swing = beat % 2 == 1 ? 1 : -1;
                pose.Left = swing < 0 ? up : new Arm(1, false);
                pose.Right = swing > 0 ? up : new Arm(1, false);
                pose.Legs = swing < 0 ? new[] { 1, 0, 0, 0 } : new[] { 0, 0, 0, 1 };
                if (beat % 8 < 6) pose.Eyes = "happy";
                X += swing * 0.0053 * step;
                lift = beat % 4 == 3 ? 1 : 0;
                if (beat % 3 == 0 && beatMark != beat) { beatMark = beat; Emit("note", X + swing * 9, 9, swing * 2, 6, 1600, 0.6, Pick(Confetti)); }
                return;
            case "breakdance": Breakdance(ms, step); return;
            case "sad":
                pose.Eyes = "sad"; pose.Sink = 1; pose.Left = new Arm(1, false); pose.Right = new Arm(1, false);
                sy = 0.97 + breath * 0.015;
                int tear = (int)(ms / 900);
                if (tear != beatMark)
                {
                    beatMark = tear;
                    parts.Add(new Part { Kind = "tear", X = X + (tear % 2 == 1 ? 2.6 : -2.6), Y = 5, G = 14, Life = 900, Color = "#7CC6F2" });
                }
                return;
            case "startle":
                lift = ms < 320 ? Math.Sin(Math.PI * ms / 320) * 4 : 0;
                pose.Eyes = "wide"; pose.Left = up; pose.Right = up;
                if (Once(1, 0)) Emit("bang", X - 0.6, 15 + Above, 0, 1, 800, 0.6, "#F2C14E");
                return;
            case "yawn":
                double yawn = Math.Sin(Math.PI * Math.Min(1, ms / 1500));
                pose.Eyes = ms > 350 ? "closed" : "half";
                if (ms < 1500) { pose.Mouth = 2.2 * yawn; pose.Right = up; }
                sy = 1 + 0.07 * yawn;
                pose.Sink = ms > 1700 ? 1 : 0;
                return;
            case "love":
                pose.Eyes = "happy"; sy = 1 + 0.04 * Math.Sin(ms / 90);
                if (Once(1, 0) || Once(2, 450)) Emit("heart", X + Rand(-6, 4), 11, 0, 7, 1600, 0.6, "#E55381");
                return;
            case "look":
                pose.LookX = ms < 1000 ? -1 : 1; pose.LookY = 0;
                if (Math.Abs(ms - 1000) < 90) pose.Eyes = "closed";
                return;
            case "stretch":
                double st = Math.Sin(Math.PI * ms / 2000);
                sy = 1 + 0.24 * st; sx = 1 - 0.1 * st;
                pose.Left = up; pose.Right = up;
                pose.Eyes = st > 0.45 ? "closed" : "half";
                if (st > 0.9) X += ((int)(ms / 60) % 2 == 0 ? 0.003 : -0.003) * step;
                return;
            case "hula": Hula(ms, step); return;
            case "cocoa": Cocoa(ms); return;
            case "hat":
                double tip = ms > 700 && ms < 1900 ? Math.Sin(Math.PI * (ms - 700) / 1200) * 2.4 : 0;
                // He lifts the one he wears, or puts on the black one for it.
                if (Clothes.Height(Wear.Worn) > 0) pose.Tip = (int)Math.Round(tip); else { pose.Without = "hats"; Hat(tip); }
                pose.Right = new Arm(tip > 1 ? -1 : 0, true);
                if (tip > 0) pose.Eyes = "happy";
                return;
            case "type": Typing(ms, Lasts("type") - ms); return;
            case "matrix": Work("code", breath); return;
            case "think": case "code": case "pc": case "search": case "cook": Work(Act, breath); return;
            case "crab": case "carry":
                double far = walkTo - X, pace = (Act == "crab" ? 0.034 : 0.018) * step;
                int to = Math.Sign(far), foot = (int)(T / (Act == "crab" ? 80 : 140)) % 2;
                pose.LookX = to; pose.LookY = 0;
                pose.Legs = foot == 1 ? new[] { 1, 0, 1, 0 } : new[] { 0, 1, 0, 1 };
                lift = foot * 0.4;
                if (Act == "crab") { pose.Left = new Arm(-foot, true); pose.Right = new Arm(foot - 1, true); }
                else { pose.Left = up; pose.Right = up; File(); }
                X += to * Math.Min(Math.Abs(far), pace);
                if (Math.Abs(far) <= pace) Act = "";
                return;
            case "touch":
                // Down softly: a little bend in the knees, and the parachute sinks behind him.
                double sunk = Math.Min(1, ms / 260), gone = ms < 260 ? 1 : Math.Max(0, 1 - (ms - 260) / 140);
                if (ms < 200) sy = 0.9 + 0.1 * ms / 200;
                pose.Eyes = "happy";
                if (gone > 0) Canopy(behind, 5 * sunk, -16 + 16 * sunk * sunk, gone, 1 - 0.75 * sunk);
                return;
            case "land": double l = ms / 320; sy = 0.7 + 0.3 * l; sx = 1.2 - 0.2 * l; return;
            case "walk":
                double way = walkTo - X, go = 0.016 * step;
                int dir = Math.Sign(way), stride = (int)(T / 130) % 2;
                pose.Turn = dir;
                pose.LookX = 0; pose.LookY = 0;
                pose.Legs = stride == 1 ? new[] { 1, 0, 1, 0 } : new[] { 0, 1, 0, 1 };
                pose.Left = new Arm(stride, false);
                lift = stride * 0.4;
                X += dir * Math.Min(Math.Abs(way), go);
                if (Math.Abs(way) <= go) Act = "";
                return;
            default: if (Hobby(ms, step)) return; break;
        }

        if (Asleep)
        {
            pose.Eyes = "closed"; pose.Cap = true; pose.Sink = 2;
            pose.Left = new Arm(1, false); pose.Right = new Arm(1, false);
            sy = 1 + 0.045 * Math.Sin(T / 900);
            if (T > zAt) { zAt = T + 1500; parts.Add(new Part { Kind = "z", X = X + 6, Y = 10, Vx = 2.2, Vy = 4, Life = 3200, Scale = 0.45, Grow = 0.15, Color = "#AFC3F0" }); }
        }
        else if (world.Asking || world.Permission)
        {
            double b = T % 2600;
            if (b < 840) Hop(b, 2.2);
            pose.Right = new Arm((int)(T / 220) % 2 == 1 ? -1 : 0, true);
        }
        else if (world.Working)
        {
            if (world.Work == "code") Sit();
            string kind = world.Work == "search" ? "search" : world.Work == "code" ? desk : "think";
            // Without what fits he thinks, and without that he just stands there.
            if (kind == "" || Off(kind)) kind = "think";
            if (Off(kind)) sy = 1 + breath * 0.02; else Work(kind, breath);
        }
        else
        {
            sy = 1 + breath * 0.02;
            if (world.Perch) Dangle();
        }
    }

    /// He sits on the edge of a window, and his legs swing before it.
    void Dangle()
    {
        pose.Sink = 2;
        double a = Math.Sin(T / 620) * 0.5, b = Math.Sin(T / 620 + 1.2) * 0.5;
        int[] at = { -4, -2, 1, 3 };
        for (int i = 0; i < 4; i++) props.Add(new Px(at[i], 0, 1, 1.7 + (i % 2 == 0 ? a : b), i == 0 || i == 3 ? Sprite.Body : Sprite.Near));
    }

    /// His parachute, in its two colours: its middle, its lower edge, how wide and how high it is.
    static void Canopy(List<Px> to, double x, double y, double wide, double high)
    {
        double[] half = { 4, 7, 9, 10, 10, 10, 10 };
        for (int row = 0; row < half.Length; row++)
            for (int i = 0; i < 5; i++)
            {
                double a = Math.Max(-10 + 4 * i, -half[row]), b = Math.Min(-6 + 4 * i, half[row]);
                // The lower edge is open between the stripes.
                if (row == 6) { a += 0.7; b -= 0.7; }
                if (b > a) to.Add(new Px(x + a * wide, y - (half.Length - row) * high, (b - a) * wide, high, Chutes.Now[i % 2]));
            }
    }

    /// Him below it, for the window where its colours are chosen.
    public static List<Px> Hanging()
    {
        var l = Sprite.Draw(new Pose { Eyes = "happy", Left = new Arm(0, true), Right = new Arm(0, true) }).Select(q => new Px(q.X - Sprite.Mid, q.Y - Sprite.Ground, q.W, q.H, q.Color)).ToList();
        foreach (int hand in new[] { -1, 1 })
            for (int i = 0; i <= 12; i++)
            {
                l.Add(new Px(hand * (5 + i / 3.0) - 0.25, -9.4 - 6.4 * i / 12, 0.5, 0.7, "#D8D2C6"));
                if (i > 0) l.Add(new Px(hand * (5 - 2.5 * i / 12) - 0.25, -9.4 - 6.4 * i / 12, 0.5, 0.7, "#D8D2C6"));
            }
        Canopy(l, 0, -16, 1, 1);
        return l;
    }

    /// Places a prop, mirrored when he has it on his other side.
    void Put(double x, double y, double w, double h, string color) { props.Add(new Px(side < 0 ? -x - w : x, y, w, h, color)); }

    void Hold(Arm a) { if (side > 0) pose.Right = a; else pose.Left = a; }

    void Steam(double x, double y, double every)
    {
        if (T < steamAt) return;
        steamAt = T + every;
        parts.Add(new Part { Kind = "steam", X = X + side * x, Y = y, Vx = Rand(-1, 1), Vy = 5, Life = 1500, W = Rand(1, 2), Color = "#9AA3AD" });
    }

    void Work(string kind, double breath)
    {
        int tap = (int)(Now / 150 % 2);
        if (kind == "search")
        {
            double sweep = Math.Sin(Now / 480);
            pose.Prop = "glass"; pose.GlassX = 1 + sweep; pose.LookX = sweep; pose.LookY = 0;
        }
        else if (kind == "code")
        {
            pose.Prop = "laptop"; pose.Left = new Arm(tap, false); pose.Right = new Arm(1 - tap, false);
            pose.LookX = (int)(Now / 700 % 2) == 1 ? 0.5 : -0.5; pose.LookY = 1;
            long now = (long)(Now / 550);
            if (now != bit)
            {
                bit = now;
                parts.Add(new Part { Kind = "bit", X = X + Beat.Hash(bit, 3) % 101 / 10.0 - 5, Y = 9, Vy = 7, Life = 1100, W = 0.8 + Beat.Hash(bit, 4) % 17 / 10.0, Color = Confetti[Beat.Hash(bit, 5) % 6] });
            }
        }
        else if (kind == "type")
        {
            // Back from a look into a file he types on; after longer he gets it out again.
            if (T - typedAt > 300) typeAt = T - typedAt > 15000 ? T : T - 1200;
            typedAt = T;
            double till;
            Beat.StretchAt(Now, out till);
            Typing(T - typeAt, till - Now);
        }
        else if (kind == "pc") Computer(tap);
        else if (kind == "cook") Cook();
        else
        {
            pose.Right = new Arm(1, true); pose.LookX = 0.6; pose.LookY = -1; sy = 1 + breath * 0.02;
            int lit = (int)(Now / 380 % 4);
            for (int i = 0; i < 3; i++) props.Add(new Px(5 + i * 2.2, -12.5 - (lit == i ? 0.7 : 0), 1.3, 1.3, lit > i ? "#E8E3DA" : "#8D877E"));
        }
    }

    const string Metal = "#9C9C98";

    /// His laptop on the ground, seen from the side: `open` 0 is shut, 1 wide open.
    void Laptop(double open, double up)
    {
        Put(4.9, -0.6 - up, 2.6, 0.6, Metal);
        for (int i = 0; i < 6; i++) Put(7.2 + 0.45 * i, -1 - up - 0.5 * i * open, 0.6, 0.7, Metal);
    }

    /// A wink, the laptop comes out from behind him, and off he types; `left` ms before
    /// the end he puts it away again.
    void Typing(double ms, double left)
    {
        pose.LookX = 0; pose.LookY = 0;
        if (ms < 430)
        {
            if (ms < 100) return;
            Behind(); pose.Wink = -side;
        }
        else if (ms < 510)
        {
            Hold(new Arm(0, true));
            Put(4.6, -11, 1, 1, Metal); Put(5.4, -10.4, 1.2, 0.9, Metal); Put(4.8, -9.5, 2.6, 0.6, Metal); Put(6.4, -10.1, 1.6, 1.2, Metal);
        }
        else if (ms < 720)
        {
            // There it is.
            Hold(new Arm(0, true));
            Put(4.7, -9.6, 3, 0.6, Metal); Put(7.2, -12.2, 0.5, 3, Metal);
        }
        else if (ms < 820)
        {
            Hold(new Arm(1, false));
            Put(5.2, -4.8, 2.6, 0.7, Metal); Put(7.2, -5.6, 1.4, 1.2, Metal); Put(7.9, -6.3, 1, 1, Metal);
        }
        else if (ms < 890) { Hold(new Arm(2, false)); Laptop(1, 0); }
        else if (ms < 980) Laptop(0.45, 0);
        else if (ms < 1060)
        {
            pose.Left = new Arm(-1, true); pose.Right = new Arm(-1, true);
            sy = 1.06; Laptop(1, 0.4);
        }
        else if (ms < 1150 || left > 560 && left < 640) { Bend("tall", 2); sy = 0.97; Laptop(1, 0); }
        else if (left >= 640) { Bend("open", (int)(Now / 75 % 3)); sy = 0.92; Laptop(1, 0); }
        else if (left > 450)
        {
            Hold(new Arm(1, false));
            for (int i = 0; i < 5; i++) Put(5.4 + 0.6 * i, -5.4 + 0.45 * i, 1, 1.9 - 0.3 * i, Metal);
        }
        else if (left > 180) Behind();
    }

    void Behind()
    {
        sy = 0.94;
        Hold(new Arm(1, false));
        if (side > 0) pose.Left = new Arm(-1, false); else pose.Right = new Arm(-1, false);
    }

    void Bend(string eyes, int tap) { pose.Lean = true; pose.Turn = side; pose.Eyes = eyes; pose.Tap = tap; }

    /// The PC, the laptop before him or the one at his side: whose turn it is by the clock.
    void Sit()
    {
        double till;
        string turn = Beat.DeskAt(Beat.StretchAt(Now, out till), Beat.Desks.Where(d => !Off(d)).ToArray());
        if (turn == desk) return;
        desk = turn;
        typedAt = -1e9;
    }

    void Computer(int tap)
    {
        Hold(new Arm(1 + tap, false));
        pose.LookX = side; pose.LookY = 0;
        Put(9, -11, 11, 8, "#C5CAD1");
        Put(10, -10, 9, 6, "#1E2430");
        Put(13, -3, 3, 2, "#8C939D");
        Put(11, -1, 7, 1, "#8C939D");
        Put(5, -1, 5, 1, "#E3E6EA");
        // Lines of code, growing one by one.
        double[] widths = { 5, 3, 6, 4, 2, 5, 7 };
        long line = (long)(Now / 900);
        for (int i = 0; i < 3; i++)
        {
            long n = line + i;
            double w = i == 2 ? widths[n % 7] * (Now % 900) / 900 : widths[n % 7];
            props.Add(new Px(side > 0 ? 11 + n % 2 : -18 + n % 2, -9 + i * 2, Math.Max(0.3, w), 0.9, Confetti[n % 5]));
        }
    }

    void Cook()
    {
        double stir = Math.Sin(T / 420);
        bool flick = (int)(T / 160) % 2 == 0;
        pose.Without = "hats";
        // Chef's hat
        props.Add(new Px(-3, -10, 6, 2, "#F4EFE6"));
        props.Add(new Px(-4, -13, 8, 3, "#FFFFFF"));
        props.Add(new Px(-3, -14, 3, 1, "#FFFFFF"));
        props.Add(new Px(1, -14, 2, 1, "#FFFFFF"));
        Hold(new Arm(stir > 0.5 ? -1 : 0, true));
        pose.LookX = side * 0.8; pose.LookY = 0.6;
        // The spoon goes from his hand down into the pot.
        for (int i = 0; i < 5; i++) Put(5.2 + i * (1.1 + 0.12 * stir), -9.2 + i * 0.7, 1.2, 1, "#BE8E5C");
        for (int i = 0; i < 9; i++) Put(8 + i, -1, 1, 1, (i % 2 == 0) == flick ? "#F59E0B" : "#EF4444");
        for (int i = flick ? 0 : 1; i < 9; i += 3) Put(8 + i, -2, 1, 1, "#FDE047");
        Put(7, -7, 11, 1, "#94A0B0");
        Put(8, -7, 9, 1, "#E9B44C");
        Put(8, -6, 9, 4, "#5F6B7A");
        Put(16, -6, 1, 4, "#465160");
        Put(9 + (int)(T / 300) % 6, -7.6, 1, 0.6, "#E9B44C");
        Steam(12 + Rand(-3, 3), 9, 420);
    }

    static readonly string Iron = "#5F6B7A", Rim = "#94A0B0", Bar = "#C5CAD1";

    /// Curls with a dumbbell in each hand, then a barbell over his head.
    void Train(double ms)
    {
        if (ms < 3700)
        {
            for (int i = -1; i <= 1; i += 2)
            {
                double up = Math.Sin(ms / 290) * i;
                var arm = up > 0.35 ? new Arm(0, true) : new Arm(up > -0.35 ? 0 : 1, false);
                if (i < 0) pose.Left = arm; else pose.Right = arm;
                double y = arm.Up ? -8.4 : -5 + arm.Dy, x = i * 6.6;
                props.Add(new Px(x - 1.6, y - 0.4, 3.2, 0.8, Bar));
                foreach (double at in new[] { x - 2.4, x + 1.2 })
                {
                    props.Add(new Px(at, y - 1.6, 1.2, 3.2, Iron));
                    props.Add(new Px(at, y - 1.6, 1.2, 0.5, Rim));
                }
            }
            pose.LookX = Math.Sin(ms / 290) > 0 ? 0.8 : -0.8; pose.LookY = 0;
        }
        else if (ms < 6500)
        {
            double push = 0.5 - 0.5 * Math.Cos((ms - 3700) / 2800 * Math.PI * 6);
            int dy = push > 0.6 ? -1 : push > 0.25 ? 0 : 1;
            pose.Left = new Arm(dy, true); pose.Right = new Arm(dy, true);
            pose.Eyes = push > 0.25 ? "closed" : "wide";
            sy = 0.95 + 0.07 * push;
            double y = -9.4 + dy - push * 0.6;
            props.Add(new Px(-11, y - 0.4, 22, 0.8, Bar));
            for (int i = -1; i <= 1; i += 2)
            {
                props.Add(new Px(i * 8.2 - 0.6, y - 2, 1.2, 4, Rim));
                props.Add(new Px(i * 9.7 - 0.8, y - 2.8, 1.6, 5.6, Iron));
                props.Add(new Px(i * 9.7 - 0.8, y - 2.8, 1.6, 0.6, Rim));
            }
        }
        else { Hop(ms - 6500, 2.5); pose.Eyes = "happy"; pose.Left = new Arm(0, true); pose.Right = new Arm(0, true); }
        // It is hard work.
        int drop = (int)(ms / 620);
        if (drop > 1 && ms < 6600 && drop != beatMark)
        {
            beatMark = drop;
            int to = drop % 2 == 0 ? 1 : -1;
            parts.Add(new Part { Kind = "tear", X = X + to * 4.4, Y = 8.5, Vx = to * 5, Vy = 6, G = 30, Life = 700, Color = "#7CC6F2" });
        }
    }

    /// In his cinema seat, with the red and blue glasses on and popcorn at hand.
    void Watch(double ms)
    {
        behind.Add(new Px(-5.5, -12.5, 11, 10.5, "#8E2F35"));
        behind.Add(new Px(-4.7, -11.8, 9.4, 9, "#B23B42"));
        props.Add(new Px(-5.5, -2, 11, 2, "#B23B42"));
        props.Add(new Px(-5.5, -0.6, 11, 0.6, "#8E2F35"));
        for (int i = -1; i <= 1; i += 2) props.Add(new Px(i < 0 ? -7.2 : 5.2, -4, 2, 4, "#8E2F35"));
        for (int i = -1; i <= 1; i += 2) props.Add(new Px(i < 0 ? -7.2 : 5.2, -4, 2, 0.6, "#C9545B"));
        pose.Sink = 2; pose.Without = "shades glasses hearts threed eyepatch monocle";
        double jump = Math.Min(1, ms / 380);
        lift = 2 + Math.Sin(Math.PI * jump) * 3;
        // Glasses: a white frame, one red eye and one blue.
        double y = -lift - 5.6;
        props.Add(new Px(-4.3, y, 8.6, 2.6, "#F4EFE6"));
        props.Add(new Px(-0.5, y + 1.7, 1, 0.9, Sprite.Body));
        props.Add(new Px(-3.7, y + 0.5, 3, 1.6, "#E0323C"));
        props.Add(new Px(0.7, y + 0.5, 3, 1.6, "#2F7FE0"));
        double glint = (T / 1400) % 3;
        if (glint < 1) for (int i = 0; i < 2; i++) props.Add(new Px((i == 0 ? -3.6 : 0.8) + glint * 2.2, y + 0.6, 0.6, 1.4, i == 0 ? "#F58A90" : "#8FBFF5"));
        if (jump < 1) return;
        // His feet over the edge, swinging a little.
        double kick = Math.Sin(T / 700) * 0.3;
        props.Add(new Px(-3, -2, 1.2, 1.5 + kick, Sprite.Body));
        props.Add(new Px(1.8, -2, 1.2, 1.5 - kick, Sprite.Body));
        // Popcorn on the arm of the seat, a piece now and then.
        for (int i = 0; i < 4; i++) props.Add(new Px(5 + i, -7, 1, 3, i % 2 == 0 ? "#F4EFE6" : "#D9534F"));
        props.Add(new Px(4.8, -8, 1.6, 1.2, "#F7E3A1")); props.Add(new Px(6.2, -8.4, 1.6, 1.5, "#FFF3C9")); props.Add(new Px(7.6, -7.9, 1.5, 1.1, "#F7E3A1"));
        double bite = (ms % 3400) - 1500;
        if (bite > 0 && bite < 520)
        {
            double k = bite / 520;
            props.Add(new Px(5.6 - k * 5.9, -8.4 - Math.Sin(Math.PI * k) * 1.6 + k * 4.4, 1, 1, "#FFF3C9"));
        }
        if (bite > 380 && bite < 1100) pose.Mouth = (int)(bite / 120) % 2 == 0 ? 1.3 : 0.6;
        pose.Right = new Arm(bite > 0 && bite < 260 ? -1 : 0, false);
    }

    /// In his beanbag with headset and controller: he steers, his thumbs fly, and in the
    /// end he wins one round and loses the next.
    void Game(double ms)
    {
        const double Round = 9000;
        int round = (int)(ms / Round);
        double at = ms % Round, down = Math.Min(1, ms / 380);
        bool won = round % 2 == 0, hot = at > 4300 && at < 6100, over = at >= 6100 && at < 8400;
        // The beanbag gives way under him.
        string bag = "#3E6FA8", fold = "#315A8A", shine = "#5587C2";
        behind.Add(new Px(-6, -7.6, 12, 7.6, fold));
        behind.Add(new Px(-5, -8.4, 10, 1, fold));
        behind.Add(new Px(-7.4, -4.6, 14.8, 4.6, bag));
        behind.Add(new Px(-8.2, -2.8, 16.4, 2.8, bag));
        behind.Add(new Px(-7.4, -4.6, 2.4, 0.6, shine));
        pose.Sink = 2; pose.Without = "hats";
        lift = 1 + Math.Sin(Math.PI * down) * 3;
        // He leans into the bends, another way every now and then.
        double t = ms / 1000, bend = Math.Sin(t * 2.3) + 0.6 * Math.Sin(t * 3.7 + 1);
        double steer = over || down < 1 ? 0 : Math.Max(-1, Math.Min(1, bend));
        double shake = hot ? ((int)(ms / 60) % 2 == 0 ? 0.25 : -0.25) : 0;
        pose.LookX = steer * 0.8; pose.LookY = 0.8;
        if (hot) { pose.Eyes = "wide"; pose.Mouth = 0.9; }
        double hold = 0; // how high he holds it
        if (over && won)
        {
            double k = Math.Min(1, (at - 6100) / 200);
            hold = 6.6 * k;
            pose.Eyes = "happy"; pose.LookX = pose.LookY = 0;
            lift += Math.Abs(Math.Sin((at - 6100) / 190)) * 1.4;
            // Confetti for a win now and then, not for each.
            if (beatMark != round) { beatMark = round; if (T >= cheerAt) { cheerAt = T + 10 * 60000; Burst(16); } }
        }
        else if (over)
        {
            // Lost: he lets his head hang and shakes it.
            pose.Eyes = at < 6500 ? "wide" : "sad";
            lift = 0.6; hold = -0.2;
            pose.LookX = at < 6500 ? 0 : Math.Sin((at - 6500) / 130); pose.LookY = 0;
            if (beatMark != round) { beatMark = round; Emit("bang", X - 0.6, 14, 0, 1, 800, 0.6, "#F2C14E"); }
        }
        double b = -lift, top = b - 6;
        // The headset.
        props.Add(new Px(-4.6, top - 0.9, 9.2, 0.9, "#2B2F3A"));
        for (int i = -1; i <= 1; i += 2)
        {
            props.Add(new Px(i < 0 ? -4.9 : 4.1, top - 0.5, 0.8, 1.6, "#2B2F3A"));
            props.Add(new Px(i < 0 ? -5.3 : 3.9, top + 0.8, 1.4, 2.4, "#2B2F3A"));
            props.Add(new Px(i < 0 ? -5.3 : 4.7, top + 1.4, 0.6, 1.2, Glow(T / 700)));
        }
        if (hold < 3)
        {
            props.Add(new Px(-4.7, top + 3.1, 0.5, 0.9, "#2B2F3A"));
            props.Add(new Px(-4.7, top + 3.6, 1.9, 0.5, "#2B2F3A"));
        }
        // The controller, tilted by the way he steers.
        bool raised = hold > 3;
        double y = b - 2.4 - hold + shake, tilt = steer * 0.45;
        Func<double, double> dip = x => y + x / 4 * tilt;
        pose.Left = pose.Right = raised ? new Arm(0, true) : new Arm(1, false);
        for (int i = -1; i <= 1; i += 2) props.Add(new Px(i < 0 ? -3.7 : 2.1, dip(i * 3) + 1.1, 1.6, 1.5, "#C9CED8"));
        for (int i = 0; i < 5; i++) props.Add(new Px(-3.5 + i * 1.4, dip(-2.8 + i * 1.4), 1.4, 1.9, "#ECEFF4"));
        props.Add(new Px(-0.5, dip(0) + 0.4, 1, 0.5, Glow(T / 700)));
        // Its buttons light up as he presses them.
        int press = over ? -1 : (int)(ms / (hot ? 90 : 210)) * 7 % 5;
        string[] keys = { "#6BB35A", "#D64545", "#5B8DEF", "#E9B93F" };
        for (int i = 0; i < 4; i++)
            props.Add(new Px(2 + (i == 0 || i == 3 ? 0 : i == 1 ? 0.55 : -0.55), dip(2) + (i == 0 ? 1.1 : i == 3 ? 0.1 : 0.6), 0.5, 0.5, press == i ? "#FFFFFF" : keys[i]));
        props.Add(new Px(-2.6 + steer * 0.3, dip(-2) + 0.45, 0.9, 0.9, "#2B2F3A"));
        // His hands hold it by its ends, the thumbs go up and down.
        double left = over ? 0 : (int)(ms / (hot ? 90 : 260)) % 2 * 0.4, right = over ? 0 : press % 2 * 0.4;
        props.Add(new Px(-4.9, dip(-4) + 0.3 - left, 1.6, 1.7, Sprite.Near));
        props.Add(new Px(3.3, dip(4) + 0.3 - right, 1.6, 1.7, Sprite.Near));
        // His feet, before the beanbag.
        double tap = over && won ? 0.5 : 0.25 * Math.Sin(ms / (hot ? 70 : 330));
        props.Add(new Px(-3.2, -1.3 - Math.Max(0, tap), 1.4, 1.3, Sprite.Body));
        props.Add(new Px(1.8, -1.3 - Math.Max(0, -tap), 1.4, 1.3, Sprite.Body));
    }

    /// The lights on what a gamer has, from colour to colour.
    static string Glow(double t) { return new[] { "#5BC0EB", "#B388EB", "#E55381", "#F2C14E", "#9BC53D" }[(int)t % 5]; }

    void File()
    {
        double b = lift;
        pose.Without = "hats";
        props.Add(new Px(-3, -17 - b, 5, 7, "#F4EFE6"));
        props.Add(new Px(2, -15.5 - b, 1.5, 5.5, "#F4EFE6"));
        props.Add(new Px(2, -17 - b, 1, 1.5, "#C9C2B4"));
        for (int i = 0; i < 3; i++) props.Add(new Px(-2, -15 + i * 1.6 - b, i == 2 ? 2.5 : 4, 0.6, "#8D877E"));
    }

    void Hula(double ms, double step)
    {
        double sway = Math.Sin(ms / 230);
        int to = sway > 0 ? 1 : -1;
        pose.Eyes = "happy";
        pose.Left = to < 0 ? new Arm(0, true) : new Arm(0, false);
        pose.Right = to > 0 ? new Arm(0, true) : new Arm(0, false);
        pose.Legs = to < 0 ? new[] { 0, 0, 0, 1 } : new[] { 1, 0, 0, 0 };
        string[] flowers = { "#E55381", "#F2C14E", "#FFFFFF", "#B388EB" };
        for (int i = 0; i < 8; i++)
        {
            props.Add(new Px(-4 + i, -5 + (i > 1 && i < 6 ? 0.6 : 0), 1, 1, flowers[i % 4]));
            props.Add(new Px(-4 + i + sway * 0.7, -2.4, 1, 1.9 + i % 2 * 0.4, i % 2 == 0 ? "#6FA83A" : "#9BC53D"));
        }
        props.Add(new Px(-4.3, -3, 8.6, 0.7, "#C99A5B"));
        if (!Clothes.Hatted(Wear.Worn))
        {
            props.Add(new Px(2, -9, 2, 1, "#E55381"));
            props.Add(new Px(2.5, -9.5, 1, 2, "#E55381"));
            props.Add(new Px(2.6, -8.9, 0.8, 0.8, "#F2C14E"));
        }
        X += Math.Cos(ms / 230) * 0.003 * step;
    }

    void Cocoa(double ms)
    {
        bool sip = ms > 1700 && ms < 3100;
        double x = sip ? -1.5 : 5.5, y = sip ? -5.2 : -8;
        pose.Eyes = sip ? "closed" : ms > 3100 ? "happy" : "open";
        Hold(new Arm(0, !sip));
        if (sip) sy = 1.02;
        Put(x, y, 3, 3, "#E9E4DA");
        Put(x + 3, y + 0.6, 1, 0.6, "#E9E4DA");
        Put(x + 3.6, y + 0.6, 0.6, 1.8, "#E9E4DA");
        Put(x + 3, y + 1.8, 1, 0.6, "#E9E4DA");
        Put(x + 0.3, y, 2.4, 0.6, "#6E4326");
        Put(x + 1, y + 1.2, 1, 1, "#E55381");
        if (!sip) Steam(7, 9, 500);
        if (Once(1, 3200)) Emit("heart", X - side * 5, 11, 0, 7, 1600, 0.6, "#E55381");
    }

    void Hat(double tip)
    {
        double y = -9 - tip;
        props.Add(new Px(-4.5, y, 9, 1, "#2B2B33"));
        props.Add(new Px(-3, y - 4, 6, 4, "#2B2B33"));
        props.Add(new Px(-3, y - 1.2, 6, 1.2, "#D9534F"));
    }

    /// How much higher than usual a sign over his head has to be, for his hat.
    public static double Above { get { return Math.Max(0, Clothes.Height(Wear.Worn) - 1); } }

    /// This frame in pixels: x from his middle, y down from the ground he stands on.
    public List<Px> Frame()
    {
        var list = new List<Px>();
        double wet = WetSince();
        if (wet >= 0) Beat.Rain(list, Now, wet);
        list.AddRange(company);
        list.AddRange(behind);
        if (!vanished) foreach (var r in Sprite.Draw(pose))
            list.Add(new Px(slide + (r.X - Sprite.Mid) * sx, -lift - (Sprite.Ground - r.Y) * sy, r.W * sx, r.H * sy, r.Color));
        list.AddRange(props);
        if (Act == "" && !world.Held && !world.Falling && (world.Asking || world.Permission))
            Sprite.Glyph(list, world.Asking ? "quest" : "bang", world.Asking ? -1.9 : -0.9, -lift - 15 - Above + Math.Sin(T / 260) * 0.4, 0.95, "#F2C14E");
        foreach (var q in parts)
        {
            double x = q.X - X, y = -q.Y;
            if (q.Kind == "confetti") list.Add(new Px(x, y, 1.1, 0.35 + 0.9 * Math.Abs(Math.Sin(q.Age / 110 + q.Spin)), q.Color));
            else if (q.Kind == "tear") list.Add(new Px(x, y, 0.8, 1.1, q.Color));
            else if (q.Kind == "steam") { double g = q.W + q.Age / 900; list.Add(new Px(x - g / 2 + Math.Sin(q.Age / 300), y, g, 0.8, q.Color)); }
            else if (q.Kind == "bit") list.Add(new Px(x, y, q.W, 0.6, q.Color));
            else Sprite.Glyph(list, q.Kind, x + (q.Kind == "z" ? Math.Sin(q.Age / 420) : 0), y, q.Scale + q.Grow * q.Age / 1000, q.Color);
        }
        return list;
    }
}

/// Draws a frame; what he does not cover stays see-through and passes clicks on.
class PetView : FrameworkElement
{
    public const int W = 90, H = 46, Low = 3; // the room around him, in pixels, and that below his feet
    static readonly Dictionary<string, Brush> Brushes = new Dictionary<string, Brush>();
    public double Scale = 6;
    public List<Px> Frame = new List<Px>();

    static Brush Paint(string color)
    {
        Brush b;
        if (!Brushes.TryGetValue(color, out b))
        {
            b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
            b.Freeze();
            Brushes[color] = b;
        }
        return b;
    }

    /// Snapped to whole points on both edges, so neighbours always meet.
    Px Snap(Px r, double midX, double ground)
    {
        double x = Math.Round(midX + r.X * Scale), y = Math.Round(ground + r.Y * Scale);
        return new Px(x, y, Math.Round(midX + (r.X + r.W) * Scale) - x, Math.Round(ground + (r.Y + r.H) * Scale) - y, r.Color);
    }

    /// The next frame: drawn only if on the screen it is another than the last.
    public void Show(List<Px> next)
    {
        bool same = next.Count == Frame.Count;
        for (int i = 0; i < next.Count && same; i++)
        {
            Px a = Snap(next[i], 0, 0), b = Snap(Frame[i], 0, 0);
            same = a.X == b.X && a.Y == b.Y && a.W == b.W && a.H == b.H && a.Color == b.Color;
        }
        if (same) return;
        Frame = next;
        InvalidateVisual();
    }

    public void Paint(DrawingContext dc, double midX, double ground)
    {
        foreach (var r in Frame)
        {
            var q = Snap(r, midX, ground);
            if (q.W > 0 && q.H > 0 && q.Y > -2000) dc.DrawRectangle(Paint(q.Color), null, new Rect(q.X, q.Y, q.W, q.H));
        }
    }

    protected override void OnRender(DrawingContext dc) { Paint(dc, Math.Round(W * Scale / 2), Math.Round(H * Scale)); }
}
