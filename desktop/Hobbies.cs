// What he does for fun when left alone: music, sport, tricks and something to eat.
// The one in the app does the same (hooks/hobby.js).
using System;
using System.Collections.Generic;
using System.Linq;

partial class Pet
{
    int roll; // the way he sets off on his board

    bool Hobby(double ms, double step)
    {
        switch (Act)
        {
            case "guitar": Guitar(ms); return true;
            case "skate": Skate(ms, step); return true;
            case "pizza": Pizza(ms); return true;
            case "juggle": Juggle(ms); return true;
            case "magic": Magic(ms); return true;
            case "gum": Gum(ms); return true;
            case "jetpack": Jetpack(ms, step); return true;
            case "paint": Paint(ms); return true;
        }
        Show show;
        if (!Shows.TryGetValue(Act, out show)) return false;
        show.Plays(this, ms);
        return true;
    }

    void Other(Arm a) { if (side > 0) pose.Left = a; else pose.Right = a; }

    void Disc(double x, double y, double r, string color)
    {
        for (double d = -r; d < r - 0.1; d += 0.5)
        {
            double w = Math.Round(2 * Math.Sqrt(Math.Max(0, r * r - (d + 0.25) * (d + 0.25)))) / 2;
            if (w > 0) props.Add(new Px(x - w, y + d, 2 * w, 0.5, color));
        }
    }

    void Spark(double x, double y, double vx, double vy, double g, double life, double w, string color)
    {
        parts.Add(new Part { Kind = "bit", X = X + x, Y = y, Vx = vx, Vy = vy, G = g, Life = life, W = w, Color = color });
    }

    /// A few bars, a solo with the neck held high, and a jump for the last chord.
    void Guitar(double ms)
    {
        int beat = (int)(ms / 190);
        bool solo = ms > 3000 && ms < 5100, last = ms >= 5100;
        double strum = Math.Sin(ms / (solo ? 45 : 95));
        if (last) { Hop(Math.Min(ms - 5100, 839), 4); pose.Eyes = "happy"; }
        else
        {
            pose.Eyes = solo ? "closed" : beat % 8 < 5 ? "happy" : "open";
            sy = 1 + 0.03 * Math.Abs(Math.Sin(ms / 190 * Math.PI / 2)) * (beat % 2 == 0 ? 1 : -1);
            pose.Legs = beat % 2 == 0 ? new[] { 0, 0, 0, 0 } : side > 0 ? new[] { 0, 0, 0, 1 } : new[] { 1, 0, 0, 0 };
        }
        double l = lift, slope = solo ? 0.85 : last ? 0.6 : 0.3;
        Hold(solo || last ? new Arm(0, true) : new Arm(-1, false));
        Other(last ? new Arm(0, true) : new Arm(1, false));
        const string Red = "#C2303A", Dark = "#8E2026", Wood = "#6B4226";
        Put(-4.4, -5.3 - l, 2.9, 4.2, Red); Put(-4.4, -1.6 - l, 2.9, 0.5, Dark);
        Put(-1.5, -4.7 - l, 1.1, 2.9, Red); Put(-1.5, -2.3 - l, 1.1, 0.5, Dark);
        Put(-0.4, -5.1 - l, 1.9, 3.5, Red); Put(-0.4, -2.1 - l, 1.9, 0.5, Dark);
        Put(-3, -3.9 - l, 3.2, 1.3, "#F4EFE6");
        for (int i = 0; i < 12; i++) Put(1.4 + i * 0.6, -4.1 - i * 0.6 * slope - l, 0.8, 0.9, Wood);
        Put(8.5, -4.4 - 7.2 * slope - l, 1.6, 1.5, "#2B2B33");
        int fret = solo ? 2 + beat * 7 % 6 : 5 + beat / 4 % 3 * 2;
        Put(1.2 + fret * 0.6, -4.4 - fret * 0.6 * slope - l, 1.5, 1.6, Sprite.Near);
        if (!last) Put(-2.4 + strum * 0.3, -4 - l + strum * 0.8, 1.6, 1.6, Sprite.Near);
        if (beatMark != beat && (solo ? beat % 2 == 0 : beat % 3 == 0) && !last)
        {
            beatMark = beat;
            Emit("note", X + side * Rand(6, 11), 10 + 6 * slope, side * Rand(1, 4), 6, 1500, 0.6, Pick(Confetti));
        }
        if (Once(1, 5160)) for (int i = -1; i <= 1; i++) Emit("note", X + i * 7, 13, i * 4, 8, 1500, 0.6, Pick(Confetti));
    }

    /// Off with a push, a jump, round he goes, a flip of the board on his way back.
    void Skate(double ms, double step)
    {
        if (Once(1, 0)) roll = X - world.MinX > world.MaxX - X ? -1 : 1;
        int dir = ms < 2700 ? roll : -roll;
        double pace = ms < 300 ? 0 : ms < 2300 ? 1 : ms < 3000 ? (2700 - ms) / 400 : ms < 4900 ? -1 : Math.Min(0, (ms - 5300) / 400);
        bool stop = world.Menu || world.Asking || world.Permission || world.Stay;
        if (!stop) X += roll * pace * 0.028 * step;
        double ollie = (ms - 1200) / 620, flip = (ms - 3600) / 700, k = ollie > 0 && ollie < 1 ? ollie : flip > 0 && flip < 1 ? flip : 0;
        double high = k > 0 ? 4 * (flip > 0 ? 9 : 6.5) * k * (1 - k) : 0, board = high * (flip > 0 && k > 0 ? 0.72 : 0.9);
        lift = 1.9 + high;
        pose.LookX = dir; pose.LookY = 0;
        double sway = Math.Sin(ms / 260);
        if (ms < 1100 && ms > 250)
        {
            // He pushes off twice.
            bool push = (int)((ms - 250) / 210) % 2 == 0;
            pose.Kick = push ? -dir : 0;
            pose.Legs = push ? dir > 0 ? new[] { 2, 0, 0, 0 } : new[] { 0, 0, 0, 2 } : new[] { 0, 0, 0, 0 };
        }
        if (k > 0) { pose.Left = pose.Right = new Arm(0, true); pose.Eyes = k < 0.5 ? "wide" : "happy"; pose.Legs = new[] { 1, 1, 1, 1 }; }
        else
        {
            pose.Left = sway > 0.3 ? new Arm(0, true) : new Arm(sway < -0.3 ? 1 : 0, false);
            pose.Right = sway < -0.3 ? new Arm(0, true) : new Arm(sway > 0.3 ? 1 : 0, false);
            // Down on his knees before he jumps and where he comes down.
            double near = Math.Min(Math.Abs(ms - 1120), Math.Min(Math.Abs(ms - 1900), Math.Min(Math.Abs(ms - 3520), Math.Abs(ms - 4380))));
            if (near < 90) { sy = 0.86; sx = 1.07; }
            if (ms > 4400) pose.Eyes = "happy";
        }
        double turn = flip > 0 && flip < 1 ? Math.Sin(flip * 2 * Math.PI) : 0, tip = ollie > 0 && ollie < 1 ? Math.Sin(ollie * 2 * Math.PI) * 1.6 * roll : 0;
        double thick = Math.Max(0.8, 2.4 * Math.Abs(turn)), y = -1.9 - board - thick / 2 + 0.4;
        for (int i = -6; i <= 6; i++)
            props.Add(new Px(i - 0.5, y - i / 6.0 * tip - (Math.Abs(i) == 6 ? 0.5 : 0), 1, thick, turn > 0.25 ? "#F2C14E" : "#2E8C8C"));
        if (Math.Abs(turn) < 0.3)
            foreach (int i in new[] { -4, 4 })
            {
                props.Add(new Px(i - 0.8, -1.2 - board - i / 6.0 * tip, 1.6, 1.2, "#F4EFE6"));
                props.Add(new Px(i - 0.3, -0.9 - board - i / 6.0 * tip, 0.6, 0.6, (int)(ms / 90) % 2 == 0 ? "#8C939D" : "#5F6B7A"));
            }
    }

    /// Three bites, and the cheese pulls its threads.
    void Pizza(double ms)
    {
        int n = (int)(ms / 1500);
        double c = ms % 1500;
        if (n >= 3)
        {
            pose.Eyes = "happy";
            sy = 1 + 0.03 * Math.Sin(ms / 110);
            pose.Left = pose.Right = new Arm(1, false);
            if (Once(1, 4650)) Emit("heart", X - 1.5, 11, 0, 7, 1600, 0.6, "#E55381");
            return;
        }
        double k = c < 480 ? 0 : c < 720 ? (c - 480) / 240 : c < 980 ? 1 : c < 1220 ? (1220 - c) / 240 : 0;
        int gone = (n + (c > 840 ? 1 : 0)) * 2;
        Hold(new Arm(0, k < 0.5));
        pose.LookX = side * (1 - k); pose.LookY = k > 0.5 ? 1 : 0;
        if (k > 0.5) pose.Mouth = c < 840 ? 2 : 0;
        else if (c >= 1220 || c < 400 && n > 0) { pose.Mouth = (int)(ms / 130) % 2 == 0 ? 1.2 : 0.5; pose.Eyes = "happy"; }
        double x = 5.6 - 5 * k - 0.9 * (c > 840 ? 2 * n + 2 * (1 - k) : 2 * n), y = -8.4 + 3.9 * k;
        for (int i = gone; i < 6; i++)
        {
            double h = 1 + i * 0.62;
            Put(x + i * 0.9, y - h / 2, 0.9, h, i == 5 ? "#C98A4B" : "#F2C14E");
            if (i == 5) Put(x + i * 0.9 + 0.5, y - h / 2, 0.4, h, "#A86B33");
        }
        if (gone <= 2) Put(x + 2.4, y - 0.6, 1, 1, "#C2303A");
        if (gone < 4) { Put(x + 3.7, y - 1.3, 0.9, 0.9, "#C2303A"); Put(x + 3.5, y + 0.4, 0.9, 0.9, "#C2303A"); }
        if (gone == 2 && c > 980 && c < 1160) for (int i = 0; i < 5; i++) Put(0.6 + (x + 1.2 - 0.6) * i / 5, -4.6 + (y + 4.6) * i / 5 + (i == 2 ? 0.5 : 0.2), Math.Max(0.4, (x + 1.2) / 5), 0.35, "#F7E3A1");
    }

    static readonly string[] Balls = { "#D9534F", "#F2C14E", "#3C78D8" };

    /// Three balls go round, until one comes down on his head.
    void Juggle(double ms)
    {
        const double End = 4900, Air = 900;
        double t = Math.Min(ms, End) / Air, head = 9 + Clothes.Height(Wear.Worn), after = Math.Max(0, ms - End) / 1000;
        pose.LookY = -1; pose.LookX = Math.Sin(t * Math.PI * 1.5) * 0.7;
        if (ms < End)
        {
            pose.Left = new Arm(t * 1.5 % 1 < 0.45 ? -1 : 0, true);
            pose.Right = new Arm((t * 1.5 + 0.5) % 1 < 0.45 ? -1 : 0, true);
        }
        else pose.Left = pose.Right = new Arm(0, true);
        for (int i = 0; i < 3; i++)
        {
            double u = t + i * 2 / 3.0, k = u - Math.Floor(u);
            int from = (long)u % 2 == 0 ? -1 : 1;
            double x = from * 5.2 * (1 - 2 * k), y = 10.6 + 36 * k * (1 - k);
            if (after > 0 && i > 0)
            {
                // These two he still catches.
                double into = Math.Min(1, after / 0.35), hand = i == 1 ? 1 : -1;
                x += (hand * 5.2 - x) * into; y = Math.Max(10.6, y - 45 * after * after);
            }
            else if (after > 0)
            {
                double down = Math.Sqrt((y - head - 1) / 45);
                if (after < down) y -= 45 * after * after;
                else
                {
                    double since = after - down;
                    x += side * since * 15; y = Math.Max(1, head + 1 + 15 * since - 45 * since * since);
                    pose.LookX = 0; pose.LookY = 0;
                    if (since < 0.3) { pose.Eyes = "closed"; sy = 0.9 + since / 3; sx = 1.05; } else { pose.Eyes = "happy"; pose.LookX = side; }
                }
            }
            Disc(x, -y, 1, Balls[i]);
        }
    }

    /// Two taps with the wand, and out of the hat looks a rabbit.
    void Magic(double ms)
    {
        if (Wear.Is("tophat")) pose.Without = "hats"; // it is his own
        bool shown = ms > 2300 && ms < 5300;
        double r = ms < 2300 ? 0 : ms < 5300 ? Math.Min(1, (ms - 2300) / 380) : Math.Max(0, 1 - (ms - 5300) / 380);
        double wiggle = shown && (int)(ms / 420) % 4 == 1 ? 0.5 : 0, top = -11.8 + 7.2 * (1 - r) - (r == 1 ? Math.Abs(Math.Sin(ms / 300)) * 0.5 : 0);
        Action<double, double, double, double, string> rabbit = (x, y, w, h, c) => { double low = Math.Min(y + h, -8); if (low > y) Put(x, y, w, low - y, c); };
        rabbit(9.2, top - 3.4 + wiggle, 1.3, 3.6, "#F4F1EC"); rabbit(11.6, top - 3.4, 1.3, 3.6, "#F4F1EC");
        rabbit(9.6, top - 2.7 + wiggle, 0.5, 2.3, "#F2A7B5"); rabbit(12, top - 2.7, 0.5, 2.3, "#F2A7B5");
        rabbit(8.8, top, 4.5, 4, "#F4F1EC");
        rabbit(9.7, top + 1.1, 0.7, 0.9, "#2B2B33"); rabbit(11.7, top + 1.1, 0.7, 0.9, "#2B2B33");
        rabbit(10.8, top + 2.1, 0.6, 0.5, "#E55381");
        Put(8.3, -7.5, 5.4, 4.5, "#2B2B33"); Put(8.3, -6.7, 5.4, 1, "#D9534F");
        Put(6.8, -8.2, 8.4, 0.9, "#2B2B33"); Put(8.3, -8.2, 5.4, 0.35, "#50505C");
        Put(6.8, -3, 8.4, 0.9, "#8A5A3C"); Put(7.6, -2.1, 0.9, 2.1, "#6B4226"); Put(13.5, -2.1, 0.9, 2.1, "#6B4226");

        pose.LookX = side; pose.LookY = -0.4;
        bool tap = ms > 900 && ms < 1150 || ms > 1500 && ms < 1750;
        double lean = ms > 1950 && ms < 2300 ? 0.95 : tap ? 0.05 : 0.5;
        if (ms < 2450)
        {
            Hold(new Arm(tap ? 0 : -1, true));
            for (int i = 0; i < 7; i++) Put(5.3 + i * 0.6, -9.6 - i * 0.6 * lean + (tap ? 0.6 : 0), 0.8, 0.7, i > 4 ? "#FFFFFF" : "#2B2B33");
        }
        else
        {
            pose.Left = pose.Right = new Arm(ms < 3600 && (int)(ms / 170) % 2 == 0 ? -1 : 0, true);
            pose.Eyes = "happy";
        }
        if (Once(1, 950) || Once(2, 1550)) for (int i = 0; i < 5; i++) Spark(side * 10.5 + Rand(-3, 3), 9.5, Rand(-4, 4), Rand(5, 10), 8, 700, 0.6, Pick(Confetti));
        if (Once(3, 2280)) for (int i = 0; i < 6; i++) parts.Add(new Part { Kind = "steam", X = X + side * 11 + Rand(-3, 3), Y = Rand(8, 11), Vx = Rand(-4, 4), Vy = Rand(2, 6), Life = 800, W = Rand(1, 2.5), Color = "#D9D3EA" });
    }

    /// He chews, he blows, it grows and grows, and then he has it all over his face.
    void Gum(double ms)
    {
        const string Pink = "#F08FBA", Light = "#F9C4DC";
        if (ms < 900) { pose.Mouth = (int)(ms / 150) % 2 == 0 ? 1.3 : 0.6; return; }
        if (ms < 3400)
        {
            double k = (ms - 900) / 2500, r = Math.Round(2 * (0.5 + 3.1 * Math.Min(1, k * 1.15))) / 2 + (ms < 2700 ? 0.25 * Math.Sin(ms / 130) : (int)(ms / 50) % 2 * 0.25);
            pose.Eyes = ms < 2400 ? "half" : "wide"; pose.LookX = 0; pose.LookY = 1;
            pose.Left = pose.Right = ms > 2500 ? new Arm(0, true) : new Arm(0, false);
            double y = -4.9 + r * 0.25;
            Disc(0, y, r, Pink);
            if (r > 1.2) { props.Add(new Px(-r * 0.55, y - r * 0.6, r * 0.35, r * 0.35, Light)); props.Add(new Px(-r * 0.62, y - r * 0.2, r * 0.2, r * 0.25, Light)); }
            return;
        }
        if (Once(1, 3400)) for (int i = 0; i < 12; i++) Spark(Rand(-2, 2), Rand(4, 7), Rand(-16, 16), Rand(2, 16), 30, 700, Rand(0.6, 1.3), i % 3 == 0 ? Light : Pink);
        if (ms < 4300)
        {
            pose.Eyes = "closed";
            lift = ms < 3600 ? Math.Sin(Math.PI * (ms - 3400) / 200) * 1.5 : 0;
            pose.Left = pose.Right = new Arm(ms < 3700 ? 0 : 1, ms < 3700);
            double l = lift, drip = Math.Max(0, (ms - 3700) / 600);
            props.Add(new Px(-2, -6 - l, 4, 2.2, Pink)); props.Add(new Px(-2.9, -5.2 - l, 1, 1.4, Pink)); props.Add(new Px(1.9, -5.7 - l, 1.2, 1.5, Pink));
            props.Add(new Px(-1.3, -4 - l, 0.8, 0.5 + drip, Pink)); props.Add(new Px(0.7, -4 - l, 0.9, 0.4 + drip * 1.5, Pink)); props.Add(new Px(-1.4, -5.6 - l, 1, 0.6, Light));
            return;
        }
        // All gone, and on he chews.
        pose.Eyes = "happy";
        pose.Mouth = (int)(ms / 150) % 2 == 0 ? 1.2 : 0.5;
    }

    /// Two tanks on his back: they cough, and up he goes.
    void Jetpack(double ms, double step)
    {
        double k = ms < 900 ? 0 : ms < 2000 ? (ms - 900) / 1100 : ms < 4900 ? 1 : ms < 6100 ? 1 - (ms - 4900) / 1200 : 0;
        k = k * k * (3 - 2 * k);
        bool on = ms > 350 && ms < 6150, air = k > 0.02;
        lift = k * 15 + (air ? Math.Sin(ms / 240) * 0.8 * k : 0);
        double shake = on && !air ? ((int)(ms / 50) % 2 == 0 ? 0.3 : -0.3) : 0;
        pose.Eyes = !on ? "open" : ms < 1800 ? "wide" : ms < 4900 ? "happy" : "open";
        pose.Left = air ? new Arm(ms < 1800 ? 0 : (int)(ms / 260) % 2, ms < 1800) : new Arm(1, false);
        pose.Right = air ? new Arm(ms < 1800 ? 0 : 1 - (int)(ms / 260) % 2, true) : new Arm(1, false);
        if (air) pose.Legs = (int)(ms / 200) % 2 == 0 ? new[] { 1, 0, 1, 0 } : new[] { 0, 1, 0, 1 };
        pose.LookY = ms < 2000 ? -1 : 1; pose.LookX = Math.Sin(ms / 700);
        if (air && !(world.Menu || world.Asking || world.Permission || world.Stay)) X += Math.Cos(ms / 650) * 0.006 * step;
        if (ms > 6150 && ms < 6400) { sy = 0.8 + (ms - 6150) / 1250; sx = 1.1; }
        for (int i = -1; i <= 1; i += 2)
        {
            double x = i * 5.1 + shake, y = -lift;
            behind.Add(new Px(x - 1.5, y - 8.6, 3, 6.4, "#9AA3AD")); behind.Add(new Px(x - 1.5, y - 8.6, 0.8, 6.4, "#C7CDD5"));
            behind.Add(new Px(x - 1, y - 9.6, 2, 1, "#D9534F")); behind.Add(new Px(x - 1, y - 2.2, 2, 0.8, "#5F6B7A"));
            if (!on) continue;
            double fire = (air ? 3.2 : 1.4) + (int)(ms / 60 + i) % 3 * 0.6;
            fire = Math.Min(fire, lift + 1.4);
            behind.Add(new Px(x - 0.9, y - 1.4, 1.8, fire, "#EF4444")); behind.Add(new Px(x - 0.6, y - 1.4, 1.2, fire * 0.7, "#F59E0B")); behind.Add(new Px(x - 0.3, y - 1.4, 0.6, fire * 0.45, "#FDE047"));
        }
        if (on && T >= steamAt)
        {
            steamAt = T + (air ? 130 : 90);
            int to = rnd.Next(2) * 2 - 1;
            parts.Add(new Part { Kind = "steam", X = X + to * 5.1, Y = Math.Max(0.6, lift - 2), Vx = to * Rand(1, 7), Vy = Rand(-1, 2), Life = 900, W = Rand(1, 2.2), Color = "#B9BFC8" });
        }
    }

    /// At his easel, with a beret: it becomes a picture of himself.
    void Paint(double ms)
    {
        const double From = 400, Each = 360, Cx = 9, Cy = -13;
        string sky = "#BFE3F5", grass = "#9BC53D";
        var strokes = new[] {
            new Px(0, 0, 9, 1.5, sky), new Px(0, 1.5, 9, 1.5, sky), new Px(0, 3, 9, 1.5, sky), new Px(0, 4.5, 9, 1, sky), new Px(0, 5.5, 9, 1.5, grass),
            new Px(6.9, 0.6, 1.4, 1.4, "#F2C14E"), new Px(2.5, 2, 4, 1.6, Sprite.Body), new Px(2.5, 3.6, 4, 1.4, Sprite.Body), new Px(1.5, 3, 6, 1, Sprite.Body),
            new Px(2.5, 5, 0.6, 1, Sprite.Body), new Px(3.5, 5, 0.6, 1, Sprite.Body), new Px(4.9, 5, 0.6, 1, Sprite.Body), new Px(5.9, 5, 0.6, 1, Sprite.Body),
            new Px(3.1, 2.6, 0.5, 0.6, Sprite.Eye), new Px(5.4, 2.6, 0.5, 0.6, Sprite.Eye) };
        Put(8.6, -4.6, 1, 4.6, "#8A5A3C"); Put(17.4, -4.6, 1, 4.6, "#8A5A3C"); Put(13, -14.4, 1, 1, "#8A5A3C");
        Put(8, -5.6, 11, 1, "#A9713F"); Put(8.6, -13.4, 9.8, 7.8, "#D8D2C6"); Put(Cx, Cy, 9, 7, "#FFFFFF");
        double at = (ms - From) / Each, tx = 3, ty = 3;
        string wet = null;
        for (int i = 0; i < strokes.Length && i < at; i++)
        {
            var q = strokes[i];
            double k = Math.Min(1, at - i);
            Put(Cx + q.X, Cy + q.Y, q.W * k, q.H, q.Color);
            if (k < 1) { tx = q.X + q.W * k; ty = q.Y + q.H / 2; wet = q.Color; }
        }
        if (!Clothes.Hatted(Wear.Worn))
        {
            props.Add(new Px(-4.4, -9, 8, 1.2, "#B23B42")); props.Add(new Px(-3.6, -9.9, 6.4, 1, "#B23B42")); props.Add(new Px(-0.7, -10.6, 0.7, 0.8, "#8E2F35"));
        }
        if (at < strokes.Length)
        {
            pose.LookX = side; pose.LookY = -0.5 + ty / 7;
            double hx = 5.4, hy = ty < 3 ? -8.6 : -6.4, x = Cx + tx, y = Cy + ty;
            Hold(ty < 3 ? new Arm(0, true) : new Arm(-1, false));
            for (int i = 0; i <= 8; i++) { double k = i / 8.0; Put(hx + (x - hx) * k - 0.3, hy + (y - hy) * k - 0.3, 0.8, 0.7, i == 8 ? wet ?? "#F4EFE6" : i == 7 ? "#C5CAD1" : "#6B4226"); }
            Other(new Arm(0, false));
            Put(-8.6, -5.6, 3.2, 2.2, "#C98A4B"); Put(-8.2, -5.2, 0.7, 0.7, "#C2303A"); Put(-7.1, -5.3, 0.7, 0.7, "#3C78D8"); Put(-7.8, -4.3, 0.7, 0.7, "#F2C14E");
            return;
        }
        pose.Left = pose.Right = new Arm((int)(ms / 170) % 2 == 0 ? -1 : 0, true);
        pose.Eyes = "happy";
        if (Once(1, From + Each * strokes.Length + 100)) Emit("heart", X - side * 5, 12, 0, 7, 1400, 0.6, "#E55381");
    }
}
