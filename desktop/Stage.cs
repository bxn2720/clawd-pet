// What his newer emotes (Emotes.cs) and his companions (Friends.cs) are drawn with. Those two
// keep to the few words defined here, so that twin.pl can turn them into the app's
// hooks/more.js: there the same words stand for the same (twin.js).
using System;
using System.Collections.Generic;
using System.Linq;

partial class Pet
{
    List<Px> layer;  // what is drawn goes here: before him, or at his back
    bool vanished;
    double slide;    // how far he is beside his place, within his own picture

    static double Sin(double x) { return Math.Sin(x); }
    static double Cos(double x) { return Math.Cos(x); }
    static double Abs(double x) { return Math.Abs(x); }
    static double Sqrt(double x) { return Math.Sqrt(Math.Max(0, x)); }
    static double Min(double a, double b) { return Math.Min(a, b); }
    static double Max(double a, double b) { return Math.Max(a, b); }
    static int I(double x) { return (int)Math.Floor(x); }
    /// Degrees of the way from here to there, clockwise, 0 to the right.
    static double Way(double dx, double dy) { return Math.Atan2(dy, dx) * 180 / Math.PI; }

    /// Within 0 and 1.
    static double Unit(double x) { return x < 0 ? 0 : x > 1 ? 1 : x; }
    /// From 0 to 1, softly off and softly on.
    static double Ease(double x) { x = Unit(x); return x * x * (3 - 2 * x); }
    /// A throw: 0 at 0 and at 1, and 1 in the middle.
    static double Arc(double k) { return k <= 0 || k >= 1 ? 0 : 4 * k * (1 - k); }

    void Back() { layer = behind; }
    void Fore() { layer = props; }

    /// A block: x from his middle, y from the ground, up is less.
    void F(double x, double y, double w, double h, string c) { if (w > 0.01 && h > 0.01) layer.Add(new Px(x, y, w, h, c)); }
    /// The same on his open side.
    void P(double x, double y, double w, double h, string c) { F(side < 0 ? -x - w : x, y, w, h, c); }

    void Ball(double x, double y, double r, string c)
    {
        double by = r < 2.6 ? 0.5 : 1;
        for (double d = -r; d < r - 0.1; d += by)
        {
            double w = Math.Round(2 * Math.Sqrt(Math.Max(0, r * r - (d + by / 2) * (d + by / 2)))) / 2;
            if (w > 0) F(x - w, y + d, 2 * w, by, c);
        }
    }
    void PBall(double x, double y, double r, string c) { Ball(side * x, y, r, c); }

    /// Steps of a pixel each from one point to the other, `w` thick.
    void Line(double x1, double y1, double x2, double y2, double w, string c)
    {
        double dx = x2 - x1, dy = y2 - y1;
        int n = Math.Abs(dx) < 0.3 || Math.Abs(dy) < 0.3 ? 1 : (int)Math.Ceiling(Math.Max(Math.Abs(dx), Math.Abs(dy)));
        for (int i = 0; i < n; i++)
        {
            double a = x1 + dx * i / n, b = y1 + dy * i / n;
            F(Math.Min(a, a + dx / n) - w / 2, Math.Min(b, b + dy / n) - w / 2, Math.Abs(dx) / n + w, Math.Abs(dy) / n + w, c);
        }
    }
    void PLine(double x1, double y1, double x2, double y2, double w, string c) { Line(side * x1, y1, side * x2, y2, w, c); }

    /// A block about its middle, turned by so many degrees.
    void Slab(double x, double y, double w, double h, double degrees, string c)
    {
        double a = degrees * Math.PI / 180, cos = Math.Cos(a), sin = Math.Sin(a);
        for (double i = 0.5 - w / 2; i < w / 2; i++)
            for (double j = 0.5 - h / 2; j < h / 2; j++) F(x + i * cos - j * sin - 0.65, y + i * sin + j * cos - 0.65, 1.3, 1.3, c);
    }

    /// A picture of letters, each a colour: its middle, its lower edge, its pixels' size.
    void Art(string[] rows, double x, double y, double z, bool mirrored)
    {
        for (int j = 0; j < rows.Length; j++)
            for (int i = 0; i < rows[j].Length; i++)
            {
                char c = rows[j][i];
                if (c == '.') continue;
                int n = 1;
                while (i + n < rows[j].Length && rows[j][i + n] == c) n++;
                double at = (i - rows[j].Length / 2.0) * z;
                F(x + (mirrored ? -at - n * z : at), y + (j - rows.Length) * z, n * z, z, Dyes[c]);
                i += n - 1;
            }
    }
    static readonly Dictionary<char, string> Dyes = new Dictionary<char, string> {
        { 'K', "#2B2B33" }, { 'W', "#F4EFE6" }, { 'R', "#D9434B" }, { 'r', "#A52F38" }, { 'O', "#F08A3C" }, { 'Y', "#F2C14E" }, { 'y', "#C99A2E" },
        { 'G', "#6BB35A" }, { 'g', "#4A8A3F" }, { 'B', "#5B8DEF" }, { 'b', "#3C5FB0" }, { 'C', "#9AD8EE" }, { 'P', "#E87FB0" }, { 'p', "#B7558A" },
        { 'V', "#9B7BE0" }, { 'v', "#6A4BC0" }, { 'N', "#8A5A3C" }, { 'n', "#5E3B26" }, { 'T', "#D9A066" }, { 'S', "#9AA3AD" }, { 's', "#5F6B7A" }, { 'L', "#D5DAE0" } };

    // ---- how he stands

    void Eyes(string how) { pose.Eyes = how; }
    void LookAt(double x, double y) { pose.LookX = x; pose.LookY = y; }
    void Mouth(double size) { pose.Mouth = size; }
    void Left(int dy, bool up) { pose.Left = new Arm(dy, up); }
    void Right(int dy, bool up) { pose.Right = new Arm(dy, up); }
    void Hold(int dy, bool up) { if (side > 0) Right(dy, up); else Left(dy, up); }
    void Other(int dy, bool up) { if (side > 0) Left(dy, up); else Right(dy, up); }
    void Legs(int a, int b, int c, int d) { pose.Legs = new[] { a, b, c, d }; }
    /// His feet in turn, at `beat`.
    void Feet(int beat) { if (beat % 2 == 1) Legs(1, 0, 1, 0); else Legs(0, 1, 0, 1); }
    void Sink(int by) { pose.Sink = by; }
    void Facing(int to) { pose.Turn = to; }
    void Wink(int eye) { pose.Wink = eye; }
    void Without(string what) { pose.Without = what; }
    /// Turned about his middle, in steps of fifteen degrees.
    void Tilt(double degrees) { pose.Angle = Math.Round(degrees / 15) * 15; }
    /// Turned, and his lowest point on the ground.
    void Lie(double degrees) { Tilt(degrees); pose.Floor = true; }
    /// Not to be seen for now, though what belongs to him is.
    void Vanish() { vanished = true; }
    void Whirl(double degrees) { pose.Spin = degrees; }
    bool Hatted() { return Clothes.Hatted(Wear.Worn); }
    /// How high his head reaches with what he has on it.
    double Head() { return 8 + Clothes.Height(Wear.Worn); }

    // ---- what flies about: `x` from his middle, `y` up from the ground

    void Bit(double x, double y, double vx, double vy, double g, double life, double w, string c) { Spark(x, y, vx, vy, g, life, w, c); }
    void Puff(double x, double y, double vx, double vy, double life, double w, string c)
    {
        parts.Add(new Part { Kind = "steam", X = X + x, Y = y, Vx = vx, Vy = vy, Life = life, W = w, Color = c });
    }
    void Sign(string kind, double x, double y, double vx, double vy, double life, double size, string c) { Emit(kind, X + x, y, vx, vy, life, size, c); }

    /// True once in each stretch of `ms`, counted from `from`.
    bool Each(double at, double ms, double from)
    {
        int n = (int)Math.Floor((at - from) / ms);
        if (at < from || n == beatMark) return false;
        beatMark = n;
        return true;
    }

    /// How high there is room, and how far to his open side and to the other.
    double Ceiling() { return PetView.H - 2; }
    double Reach() { return Math.Max(12, Math.Min(PetView.W / 2 - 3, (side > 0 ? world.MaxX - X : X - world.MinX) + 7)); }
    double Aside() { return Math.Max(7, Math.Min(PetView.W / 2 - 3, (side > 0 ? X - world.MinX : world.MaxX - X) + 7)); }

    // ---- his companions

    class Friend { public string Id = ""; public double At, High, Next, Stray, Jump = -1e9; public int Face = 1; public bool Air, Walks; }
    readonly List<Friend> friends = new List<Friend>();
    readonly List<Px> company = new List<Px>();

    /// 1 or -1 on his way somewhere, else 0.
    int Heading() { return Going ? walkTo > X ? 1 : -1 : 0; }
    /// The person's own figure out of Steve.cs: 0 stands, 1 and 2 walk, 3 has his arms up.
    void Figure(double x, double y, int face, int frame)
    {
        if (!Steve.Has) return;
        const double z = 0.5;
        var rows = Steve.Frames[frame];
        bool mirrored = face < 0 && (frame == 1 || frame == 2);
        for (int j = 0; j < rows.Length; j++)
            for (int i = 0; i < rows[j].Length; i++)
            {
                string c = rows[j][i];
                if (c == null) continue;
                int n = 1;
                while (i + n < rows[j].Length && rows[j][i + n] == c) n++;
                double at = (i - rows[j].Length / 2.0) * z;
                F(x + (mirrored ? -at - n * z : at), y + (j - rows.Length) * z, n * z, z, c);
                i += n - 1;
            }
    }

    /// He is in somebody's hand, or falls.
    bool Shaken() { return world.Held || world.Falling; }
    bool Performing() { return Act != "" && !Going && Act != "yawn" && Act != "watch" && Act != "game"; }
    /// The small parachute over a companion, in the colours of the big one.
    void Landing(double x, double y)
    {
        if (!world.Chute || world.Held) return;
        for (int i = 0; i < 5; i++) F(x - 2.5 + i, y - 3.4 - (i == 0 || i == 4 ? 0 : 0.8), 1, i == 0 || i == 4 ? 0.9 : 1.7, i % 2 == 0 ? Chutes.Now[0] : Chutes.Now[1]);
        F(x - 2.3, y - 2.5, 0.3, 2.5, "#D8D2C6"); F(x + 2, y - 2.5, 0.3, 2.5, "#D8D2C6");
    }

    /// Those the person chose come; the others stay at home.
    void Together(double ms)
    {
        var who = world.Friends;
        if (friends.Count != who.Length || friends.Where((f, i) => f.Id != who[i]).Any())
        {
            var were = friends.ToList();
            friends.Clear();
            foreach (string id in who) friends.Add(were.FirstOrDefault(f => f.Id == id) ?? new Friend { Id = id, At = 1e9, Next = T + Rand(3000, 9000), Air = true });
        }
        company.Clear();
        layer = company;
        for (int i = 0; i < friends.Count; i++) Follow(friends[i], i, ms);
        Fore();
    }

    /// One of them alone, for the window where they are chosen.
    public static List<Px> Portrait(string id)
    {
        var p = new Pet();
        p.Fore();
        if (id == "firefly") p.PGlow(-2.2, -1, true);
        p.Companion(id, 0, 0, 1, id == "mini" ? 2 : 0);
        return p.props;
    }

    // ---- which there are

    class Show
    {
        public double Long; public Action<Pet, double> Plays;
        public Show(double ms, Action<Pet, double> plays) { Long = ms; Plays = plays; }
    }

    /// Each with its length in ms. Behind it, for twin.pl, the room it needs in the app: to
    /// his open side, to the other, and upwards.
    static readonly Dictionary<string, Show> Shows = new Dictionary<string, Show> {
        { "stack", new Show(8000, (p, ms) => p.Stack(ms)) },           // 16 11 31
        { "twins", new Show(6000, (p, ms) => p.Twins(ms)) },           // 27 7 13
        { "ghost", new Show(5600, (p, ms) => p.Ghost(ms)) },           // 9 9 15
        { "laugh", new Show(5200, (p, ms) => p.Laugh(ms)) },           // 14 11 11
        { "sneeze", new Show(4000, (p, ms) => p.Sneeze(ms)) },         // 16 11 11
        { "dizzy", new Show(3300, (p, ms) => p.Dizzy(ms)) },           // 10 10 14
        { "robot", new Show(6200, (p, ms) => p.Robot(ms)) },           // 9 9 14
        { "giant", new Show(6000, (p, ms) => p.Giant(ms)) },           // 12 11 25
        { "tornado", new Show(5700, (p, ms) => p.Tornado(ms)) },       // 18 11 26
        { "sing", new Show(6500, (p, ms) => p.Sing(ms)) },             // 12 11 20
        { "drums", new Show(6600, (p, ms) => p.Drums(ms)) },           // 12 11 15
        { "dj", new Show(7000, (p, ms) => p.Dj(ms)) },                 // 13 11 20
        { "piano", new Show(6400, (p, ms) => p.Piano(ms)) },           // 12 11 14
        { "conga", new Show(7300, (p, ms) => p.Conga(ms)) },           // 34 11 14
        { "soccer", new Show(6200, (p, ms) => p.Soccer(ms)) },         // 34 8 20
        { "basket", new Show(5600, (p, ms) => p.Basket(ms)) },         // 30 8 30
        { "boxing", new Show(6700, (p, ms) => p.Boxing(ms)) },         // 22 11 20
        { "rope", new Show(5600, (p, ms) => p.Rope(ms)) },             // 9 9 15
        { "hoop", new Show(5600, (p, ms) => p.Hoop(ms)) },             // 11 11 13
        { "trampoline", new Show(7000, (p, ms) => p.Trampoline(ms)) }, // 11 11 32
        { "surf", new Show(7400, (p, ms) => p.Surf(ms)) },             // 24 11 20
        { "yoga", new Show(6700, (p, ms) => p.Yoga(ms)) },             // 11 11 18
        { "swing", new Show(7000, (p, ms) => p.Swing(ms)) },           // 22 11 26
        { "fish", new Show(7600, (p, ms) => p.Fish(ms)) },             // 27 7 18
        { "race", new Show(6500, (p, ms) => p.Race(ms)) },             // 36 10 13
        { "coaster", new Show(7900, (p, ms) => p.Coaster(ms)) },       // 40 7 28
        { "firework", new Show(6800, (p, ms) => p.Firework(ms)) },     // 32 7 32
        { "rocket", new Show(6000, (p, ms) => p.Rocket(ms)) },         // 38 8 24
        { "moon", new Show(7200, (p, ms) => p.Moon(ms)) },             // 20 11 24
        { "ufo", new Show(7000, (p, ms) => p.Ufo(ms)) },               // 36 9 32
        { "balloon", new Show(7000, (p, ms) => p.Balloon(ms)) },       // 18 11 32
        { "cannon", new Show(6900, (p, ms) => p.Cannon(ms)) },         // 34 11 26
        { "hero", new Show(6200, (p, ms) => p.Hero(ms)) },             // 30 9 24
        { "treasure", new Show(6900, (p, ms) => p.Treasure(ms)) },     // 23 7 14
        { "ninja", new Show(5400, (p, ms) => p.Ninja(ms)) },           // 24 11 12
        { "saber", new Show(6100, (p, ms) => p.Saber(ms)) },           // 30 7 21
        { "campfire", new Show(7900, (p, ms) => p.Campfire(ms)) },     // 20 11 14
        { "rain", new Show(7400, (p, ms) => p.Rain(ms)) },             // 22 11 24
        { "snowman", new Show(6900, (p, ms) => p.Snowman(ms)) },       // 20 9 24
        { "garden", new Show(7200, (p, ms) => p.Garden(ms)) },         // 21 7 17
        { "kite", new Show(7400, (p, ms) => p.Kite(ms)) },             // 32 7 32
        { "bubbles", new Show(7100, (p, ms) => p.Bubbles(ms)) },       // 30 9 30
        { "selfie", new Show(5200, (p, ms) => p.Selfie(ms)) },         // 17 7 20
        { "gift", new Show(5200, (p, ms) => p.Gift(ms)) },             // 24 7 17
        { "cake", new Show(6200, (p, ms) => p.Cake(ms)) },             // 21 7 15
        { "icecream", new Show(6900, (p, ms) => p.Icecream(ms)) },     // 13 7 15
        { "read", new Show(7000, (p, ms) => p.Read(ms)) },             // 8 8 14
        { "stars", new Show(7300, (p, ms) => p.Stars(ms)) },           // 32 11 30
        { "sax", new Show(6800, (p, ms) => p.Sax(ms)) },                // 17 9 16
        { "disco", new Show(7000, (p, ms) => p.Disco(ms)) },            // 15 15 32
        { "charmer", new Show(6800, (p, ms) => p.Charmer(ms)) },        // 18 8 21
        { "bowling", new Show(5900, (p, ms) => p.Bowling(ms)) },        // 38 9 17
        { "golf", new Show(6400, (p, ms) => p.Golf(ms)) },              // 36 9 20
        { "ski", new Show(6700, (p, ms) => p.Ski(ms)) },                // 30 18 24
        { "archer", new Show(6000, (p, ms) => p.Archer(ms)) },          // 32 9 15
        { "unicycle", new Show(6500, (p, ms) => p.Unicycle(ms)) },      // 19 9 20
        { "pogo", new Show(6200, (p, ms) => p.Pogo(ms)) },              // 11 9 32
        { "mine", new Show(6900, (p, ms) => p.Mine(ms)) },              // 21 8 20
        { "carpet", new Show(6800, (p, ms) => p.Carpet(ms)) },          // 20 10 28
        { "submarine", new Show(7200, (p, ms) => p.Submarine(ms)) },    // 30 18 22
        { "portal", new Show(6400, (p, ms) => p.Portal(ms)) },          // 9 9 32
        { "dino", new Show(7100, (p, ms) => p.Dino(ms)) },              // 28 12 20
        { "bath", new Show(7000, (p, ms) => p.Bath(ms)) },              // 11 11 18
        { "hammock", new Show(7000, (p, ms) => p.Hammock(ms)) },        // 16 16 20
        { "sandcastle", new Show(7000, (p, ms) => p.Sandcastle(ms)) },  // 22 8 18
        { "popcorn", new Show(7000, (p, ms) => p.Popcorn(ms)) },        // 20 8 22
        { "banana", new Show(5700, (p, ms) => p.Banana(ms)) },          // 24 8 22
        { "pie", new Show(6000, (p, ms) => p.Pie(ms)) },                // 32 9 15
        { "melt", new Show(6300, (p, ms) => p.Melt(ms)) },              // 20 12 30
    };
}
