// The big bag of emotes: shows, sport, adventures, cosy things and nonsense. Written in the
// words of Stage.cs alone, because twin.pl makes the app's hooks/more.js out of this file.
using System;
using System.Collections.Generic;

partial class Pet
{
    // ---- nonsense

    /// Three friends come down from above, stand on his head one on the other, and hop off again.
    void Stack(double ms)
    {
        string[] who = new[] { "#5B8DEF", "#6BB35A", "#E87FB0" };
        double z = Min(0.85, (Ceiling() - 9) / 25), tall = 8 * z;
        bool full = ms > 3300 && ms < 6000;
        Without("hats");
        Left(0, true); Right(0, true);
        LookAt(0, -1);
        if (full) Eyes("happy");
        for (int i = 0; i < 3; i++)
        {
            double from = 400 + i * 950, down = (ms - from) / 450, off = (ms - 6100 - (2 - i) * 480) / 650, land = ms - from - 450;
            if (land > 0 && land < 160) { sy = 0.86 + 0.14 * land / 160; sx = 2 - sy; Eyes("closed"); }
            if (down <= 0 || off >= 1) continue;
            int to = i % 2 == 0 ? side : -side;
            double y = -8 - i * tall, x = Sin(ms / 300) * (i + 1) * (full ? 0.8 : 0.25);
            if (down < 1) y = y - (Ceiling() - 8 - tall * (i + 1)) * (1 - down * down);
            if (off > 0) { x = x + to * Min(15, (i % 2 == 0 ? Reach() : Aside()) - 5) * off; y = y * (1 - off * off) - Arc(off) * 4; }
            int hands = full ? (I(ms / 180 + i) % 2 == 0 ? 1 : 2) : down < 1 || off > 0 ? 3 : 0;
            Mini(x, y, z, who[i], full || off > 0 ? "happy" : "open", hands, off > 0 || down < 1 ? I(ms / 90) % 2 : 2);
        }
        for (int i = 0; i < 3; i++) if (Once(i + 1, 6100 + i * 480 + 640)) Poof(i % 2 == 0 ? side * 15 : -side * Min(15, Aside() - 5), 3, 5);
        if (full && Each(ms, 900, 3300)) Sign("heart", Rand(-5, 3), Min(40, 10 + 3 * tall), 0, 6, 900, 0.5, "#E55381");
    }

    /// A small Clawd: his feet at `x` and `y`. Hands: 0 down, 1 and 2 one of them up, 3 both;
    /// `foot` 0 or 1 is the step he is in, 2 stands.
    void Mini(double x, double y, double z, string c, string eyes, int hands, int foot)
    {
        F(x - 6 * z, y - (hands % 2 == 1 ? 9 : 6) * z, 2 * z, 2 * z, c);
        F(x + 4 * z, y - (hands > 1 ? 9 : 6) * z, 2 * z, 2 * z, c);
        for (int i = 0; i < 4; i++) F(x + (i < 2 ? i * 2 - 4 : i * 2 - 3) * z, y - 2.2 * z, z, (i % 2 == foot ? 1.2 : 2.2) * z, c);
        F(x - 4 * z, y - 8 * z, 8 * z, 6 * z, c);
        for (int i = 0; i < 2; i++)
        {
            double at = x + (i == 0 ? -3 : 2) * z, top = y - 7 * z;
            if (eyes == "closed") F(at - 0.1 * z, top + 0.6 * z, 1.2 * z, 0.4 * z, Sprite.Eye);
            else if (eyes == "happy") { F(at - 0.3 * z, top + 0.45 * z, 0.55 * z, 0.6 * z, Sprite.Eye); F(at + 0.1 * z, top, 0.8 * z, 0.6 * z, Sprite.Eye); F(at + 0.75 * z, top + 0.45 * z, 0.55 * z, 0.6 * z, Sprite.Eye); }
            else F(at, top, z, z, Sprite.Eye);
        }
    }

    /// A little cloud of dust.
    void Poof(double x, double y, int n)
    {
        for (int i = 0; i < n; i++) Puff(x + Rand(-2.5, 2.5), Max(1, y + Rand(-1.5, 1.5)), Rand(-7, 7), Rand(0, 5), 700, Rand(1, 2.4), "#C9C4BA");
    }

    /// He steps out of himself, meets himself, and they slap hands.
    void Twins(double ms)
    {
        double apart = ms < 700 ? 0 : ms < 1900 ? Ease((ms - 700) / 1200) : ms < 2500 ? 1 - 0.3 * Ease((ms - 1900) / 500) : ms < 4700 ? 0.7 : 0.7 * (1 - Ease((ms - 4700) / 900));
        double x = 19 * apart, clap = (ms - 2500) % 700;
        bool at = ms > 2400 && ms < 4600, hit = at && clap < 160;
        if (ms < 700) { double shake = I(ms / 45) % 2 == 0 ? 0.5 : -0.5; slide = shake * ms / 700; Eyes("closed"); }
        if (apart > 0.02)
        {
            Back();
            int step = ms < 2400 || ms > 4700 ? I(ms / 130) % 2 : 2;
            Mini(side * x, at && clap > 300 ? -Arc((clap - 300) / 400) * 2.5 : 0, 1, Sprite.Near, at ? "happy" : "open", at ? (side > 0 ? 1 : 2) : 0, step);
            Fore();
        }
        if (at)
        {
            Eyes("happy"); Hold(hit ? 0 : -1, true);
            if (clap > 300) lift = Arc((clap - 300) / 400) * 2.5;
            if (Each(ms, 700, 2500)) for (int i = 0; i < 6; i++) Bit(side * 6.7, 9, Rand(-12, 12), Rand(-3, 14), 20, 450, 0.7, i % 2 == 0 ? "#F2C14E" : "#FFFFFF");
        }
        else LookAt(side, 0);
        if (ms > 5600) { sy = 1 + 0.12 * Sin(Unit((ms - 5600) / 300) * 3.14); sx = 2 - sy; Eyes("happy"); }
        if (Once(1, 720) || Once(2, 5560)) Poof(side * 2, 4, 6);
    }

    /// A white sheet with two holes, and he floats.
    void Ghost(double ms)
    {
        double on = ms < 600 ? 0 : ms < 1000 ? Ease((ms - 600) / 400) : ms < 4600 ? 1 : 1 - Ease((ms - 4600) / 350);
        bool boo = ms > 2300 && ms < 3500;
        if (ms < 600 || ms > 4700) { LookAt(ms < 600 ? -side : side, 0); if (ms > 4900) Eyes("happy"); }
        if (on <= 0) return;
        Without("hats face neck");
        lift = on * (2 + Sin(ms / 340) * 1.1);
        double b = -lift, wave = ms / 170, top = b - 9.6 * on;
        string white = "#F7F5F0", fold = "#D6D2CA";
        F(-3.4, top, 6.8, 1, white); F(-4.6, top + 1, 9.2, 1, white); F(-5.4, top + 2, 10.8, Max(0, -1.4 + lift * 0.4 - top + b), white);
        for (int i = 0; i < 6; i++) F(-5.4 + i * 1.8, b - 1.6, 1.8, 1.2 + Sin(wave + i * 1.9) * 0.6, i % 2 == 0 ? white : fold);
        for (int i = -1; i <= 1; i += 2)
        {
            if (boo) { F(i < 0 ? -8 : 5.2, b - 6.4, 2.8, 1.6, white); F(i < 0 ? -8.6 : 7.2, b - 8, 1.4, 2.6, white); F(i < 0 ? -7.6 : 6.4, b - 4.8, 1.2, 0.9, fold); }
            else F(i < 0 ? -6.6 : 5.2, b - 6.2, 1.4, 2.6, white);
            F(i < 0 ? -3 : 1.6, b - 7.2 - (boo ? 0.4 : 0), 1.4, boo ? 2.4 : 1.9, "#23232B");
        }
        if (boo) F(-1, b - 4.4, 2, 2.2, "#23232B");
        if (Once(1, 2320)) for (int i = -1; i <= 1; i += 2) Sign("bang", i * 9, 11, i * 3, 2, 900, 0.5, "#F2C14E");
        if (Once(2, 4980)) Sign("heart", -1.5, 11, 0, 7, 1000, 0.5, "#E55381");
    }

    /// Too funny: he falls over and rolls about on the floor.
    void Laugh(double ms)
    {
        bool down = ms > 1100 && ms < 4300;
        double shake = Abs(Sin(ms / 70));
        Eyes("happy");
        if (!down)
        {
            sy = 1 - 0.07 * shake; sx = 1 + 0.05 * shake;
            Mouth(ms < 1100 || ms < 4700 ? 1.4 + 0.5 * shake : 0);
            Left(0, false); Right(0, false);
            if (ms > 4700) Hold(I(ms / 160) % 2 - 1, true);
            return;
        }
        // Rolling to and fro, a quarter at a time.
        double k = (ms - 1100) / 3200;
        int n = I(k * 10);
        int[] way = new[] { 1, 2, 3, 2, 1, 2, 3, 2, 1, 1 };
        Lie(side * 90 * way[n]);
        slide = side * (way[n] - 1) * 2.6 * Unit((1 - k) * 8);
        lift = shake * 0.5;
        Legs(I(ms / 90) % 2, I(ms / 90 + 1) % 2, I(ms / 90) % 2, I(ms / 90 + 1) % 2);
        if (Each(ms, 260, 1100)) Bit(slide + Rand(-3, 3), 7, Rand(-14, 14), Rand(8, 16), 40, 700, 0.8, "#7CC6F2");
    }

    /// It tickles, it tickles more, and then it throws him back.
    void Sneeze(double ms)
    {
        if (ms < 1900)
        {
            double k = ms < 800 ? 0.5 * Arc(ms / 800) : Ease((ms - 800) / 1000);
            Eyes(k > 0.3 ? "closed" : "half");
            Mouth(k * 1.8);
            sy = 1 + 0.13 * k; sx = 1 - 0.06 * k;
            Hold(-1, k > 0.5);
            return;
        }
        double t = ms - 1900, far = Min(11, Aside() - 7);
        if (t < 700)
        {
            slide = -side * far * (1 - (1 - t / 700) * (1 - t / 700));
            Eyes("closed"); Mouth(t < 250 ? 2.4 : 0.8);
            Left(1, false); Right(1, false);
            sy = 0.84 + 0.16 * Unit(t / 300); sx = 2 - sy;
            if (t < 90) Tilt(0);
        }
        else
        {
            slide = -side * far * (1 - Ease((t - 1100) / 700));
            if (t < 1100) { Eyes("wide"); Mouth(0.8); } else { Eyes(t > 1600 ? "happy" : "open"); if (t < 1800) Feet(I(ms / 120)); Facing(t < 1750 ? side : 0); }
        }
        if (Once(1, 1910))
        {
            for (int i = 0; i < 12; i++) Bit(side * 4, Rand(4, 6), side * Rand(14, 42), Rand(-4, 12), 26, 620, Rand(0.5, 1), "#9AD8EE");
            for (int i = 0; i < 5; i++) Puff(side * 6, Rand(3, 7), side * Rand(8, 24), Rand(-1, 3), 700, Rand(1, 2.4), "#DDE6EA");
        }
    }

    /// Stars go round his head, and the floor will not hold still.
    void Dizzy(double ms)
    {
        double fade = 1 - Unit((ms - 2600) / 600), a = ms / 230;
        slide = Sin(ms / 300) * 2.8 * fade;
        sy = 1 - Abs(Cos(ms / 300)) * 0.07 * fade; sx = 2 - sy;
        if (ms < 2600) { Feet(I(ms / 190)); LookAt(Cos(a), Sin(a)); }
        Eyes(ms < 2600 ? "half" : "open");
        Left(I(ms / 190) % 2, false); Right(1 - I(ms / 190) % 2, false);
        if (ms > 2600) return;
        double high = Head() + 3.4;
        for (int i = 0; i < 4; i++)
        {
            double at = a + i * 1.571, x = slide + Cos(at) * 7, y = -high + Sin(at) * 1.8;
            if (Sin(at) < 0) Back(); else Fore();
            string c = i % 2 == 0 ? "#F2C14E" : "#FFF0B8";
            F(x - 0.4, y - 1.1, 0.8, 2.2, c); F(x - 1.1, y - 0.4, 2.2, 0.8, c);
        }
        Fore();
    }

    /// Jerk by jerk: he is a machine now, with an aerial and lamps on his chest.
    void Robot(double ms)
    {
        int beat = I(ms / 420), a = beat * 5 % 7;
        double into = ms - beat * 420, stiff = into < 70 ? 0.4 : 0;
        string steel = "#9AA3AD", dark = "#5F6B7A", light = "#D5DAE0";
        Without("hats");
        slide = (beat % 4 == 1 ? 1.5 : beat % 4 == 3 ? -1.5 : 0) + stiff;
        lift = beat % 2 == 0 ? 0 : 0.6;
        Left(a % 3 - 1, a % 2 == 0); Right(1 - a % 3, a % 2 == 1);
        if (beat % 2 == 0) Legs(1, 0, 0, 0); else Legs(0, 0, 0, 1);
        double b = -lift, x = slide, turn = beat % 3 - 1;
        F(x - 4, b - 8, 8, 6, steel); F(x - 4, b - 8, 8, 0.6, light); F(x - 4, b - 2.6, 8, 0.6, dark);
        for (int i = -1; i <= 1; i += 2) F(x + i * 3.5 - 0.3, b - 7.3, 0.6, 0.6, dark);
        // His eyes are a lit strip, with the light running in it.
        F(x - 3.2, b - 7, 6.4, 1.6, "#1E2430");
        F(x - 2.6 + turn * 0.4, b - 6.7, 1.1, 1, "#5BE3F0"); F(x + 1.5 + turn * 0.4, b - 6.7, 1.1, 1, "#5BE3F0");
        F(x - 2.2, b - 4.8, 4.4, 1.5, "#1E2430");
        string[] lamps = new[] { "#D9434B", "#F2C14E", "#6BB35A" };
        for (int i = 0; i < 3; i++) F(x - 1.8 + i * 1.3, b - 4.4, 0.9, 0.7, (beat + i) % 3 == 0 ? lamps[i] : "#3A4252");
        F(x - 0.3, b - 10.6, 0.6, 2.6, dark);
        Ball(x, b - 11.2, 0.9, I(ms / 210) % 2 == 0 ? "#D9434B" : "#FF9A9F");
        if (Each(ms, 840, 300)) Sign("note", x + (beat % 4 < 2 ? 7 : -9), 10, beat % 4 < 2 ? 2 : -2, 5, 1100, 0.5, "#5BE3F0");
        if (ms > 5600) { Eyes("happy"); if (Once(1, 5650)) Poof(0, 5, 6); }
    }

    /// One red mushroom, and he grows far over his own head.
    void Giant(double ms)
    {
        double most = Min(2.3, Min((Ceiling() - 2) / (Head() + 2), Aside() / 5)), up = (ms - 1500) / 900, down = (ms - 5000) / 700;
        // He grows in jumps: bigger, smaller, bigger still.
        double k = up < 0 ? 0 : up < 1 ? (I(up * 6) % 2 == 0 ? up * 0.6 : up) : down < 0 ? 1 : down < 1 ? (I(down * 6) % 2 == 0 ? 1 - down : 1 - down * 0.6) : 0;
        double size = 1 + (most - 1) * k;
        sx = size; sy = size;
        if (ms < 1500)
        {
            double eat = Ease((ms - 800) / 450), x = 11 - 9.5 * eat, y = -4.6 * eat;
            LookAt(side, eat > 0.3 ? 0 : 1);
            if (ms < 1300)
            {
                P(x - 1, y - 2, 2, 2, "#F4EFE6"); P(x - 2.4, y - 4, 4.8, 2, "#D9434B"); P(x - 1.6, y - 4.8, 3.2, 0.9, "#D9434B");
                P(x - 1.6, y - 3.6, 0.9, 0.9, "#FFFFFF"); P(x + 0.7, y - 4.2, 0.9, 0.9, "#FFFFFF");
            }
            Hold(eat > 0 ? -1 : 0, false);
            if (ms > 1150) Mouth(I(ms / 90) % 2 == 0 ? 1.4 : 0.6);
            return;
        }
        if (up < 1 || down > 0 && down < 1) { Eyes("wide"); Left(0, true); Right(0, true); return; }
        if (down >= 1) { Eyes("happy"); return; }
        int stamp = I((ms - 2400) / 520);
        double t = (ms - 2400) % 520;
        Eyes("happy"); Mouth(0.9);
        Left(stamp % 2 - 1, true); Right(-(stamp % 2), true);
        if (stamp % 2 == 0) Legs(t < 260 ? 1 : 0, 0, 0, 0); else Legs(0, 0, 0, t < 260 ? 1 : 0);
        slide = t > 260 && t < 330 ? 0.6 : 0;
        if (Each(ms, 520, 2660)) Poof(stamp % 2 == 0 ? -8 : 8, 1.5, 4);
    }

    /// He spins himself into a whirlwind, and what lies about flies with him.
    void Tornado(double ms)
    {
        double k = ms < 700 ? Ease(ms / 700) : ms < 3900 ? 1 : 1 - Ease((ms - 3900) / 700);
        Without("hats");
        if (ms < 4600)
        {
            Whirl(ms < 700 ? 360 * ms * ms / 490000 : 360 + (ms - 700) * 1.3);
            slide = side * (3 + Sin(ms / 520) * 4) * k;
            lift = 2.5 * k;
            double high = Min(26, Ceiling() - 4) * k;
            for (int i = 0; i < 9; i++)
            {
                double y = high * i / 9.0, wide = 3 + y * 0.27, a = ms / 75 - i * 0.9, x = slide + Sin(ms / 300 + i * 0.4) * i * 0.35;
                for (int j = 0; j < 2; j++)
                {
                    double at = a + j * 3.14;
                    if (Sin(at) < 0) Back(); else Fore();
                    F(x + Cos(at) * wide - wide * 0.35, -y - 1.2, wide * 0.7, 0.9, i % 2 == 0 ? "#C7CDD5" : "#9AA3AD");
                }
            }
            string[] stuff = new[] { "#6BB35A", "#D9A066", "#E87FB0", "#F2C14E" };
            for (int i = 0; i < 4; i++)
            {
                double at = ms / 190 + i * 1.6, y = high * (0.35 + 0.17 * i);
                if (Sin(at) < 0) Back(); else Fore();
                F(slide + Cos(at) * (5 + y * 0.25), -y - 2, 1.3, 1.3, stuff[i]);
            }
            Fore();
            return;
        }
        Eyes("half");
        Tilt(Sin(ms / 190) * 15 * (1 - Unit((ms - 4600) / 1000)));
    }

    // ---- shows

    /// His song, in the light of a lamp.
    void Sing(double ms)
    {
        bool high = ms > 3600 && ms < 5300;
        double sway = Sin(ms / 420), on = Unit(ms / 250) * Unit((6400 - ms) / 250);
        Back();
        double top = Min(26, Ceiling() - 2) * on;
        F(-1.6, -top - 1.6, 3.2, 1.7, "#9AA3AD"); F(-1.2, -top, 2.4, 0.5, "#FFF0B8");
        for (int i = 1; i < 9; i++) for (int j = -1; j <= 1; j += 2) F(j * (1.2 + i * 0.9) - 0.25, -top + i * top / 9, 0.5, 1.3, "#E8D48A");
        F(-9 * on, -0.5, 18 * on, 0.5, "#FFF0B8");
        Fore();
        Eyes(high ? "closed" : I(ms / 840) % 3 == 0 ? "happy" : "closed");
        Mouth(high ? 1.9 : 0.6 + Abs(Sin(ms / 130)) * 1.1);
        slide = sway * 0.8; sy = 1 + 0.03 * Sin(ms / 210);
        Hold(0, false);
        if (high) Other(0, true); else Other(I(ms / 420) % 2, false);
        P(2.6, -5.2, 2.6, 1, "#5F6B7A"); PBall(2, -4.9, 1.1, "#2B2B33"); P(1.6, -5.4, 0.5, 0.5, "#9AA3AD");
        PLine(5.2, -4.6, 5.8, -0.6, 0.6, "#9AA3AD"); P(4, -0.6, 3.8, 0.6, "#5F6B7A");
        if (Each(ms, high ? 260 : 620, 200)) Sign("note", side * Rand(6, 12), Rand(8, 12), side * Rand(1, 5), Rand(5, 8), 1500, 0.6, Pick(Confetti));
        if (Once(1, 5400)) { Sign("heart", -9, 10, -2, 6, 1000, 0.5, "#E55381"); Sign("heart", 6, 11, 2, 6, 1000, 0.5, "#E55381"); }
    }

    /// Bass, snare and two cymbals; at the end everything at once.
    void Drums(double ms)
    {
        int beat = I(ms / 150), hit = beat % 4;
        bool roll = ms > 4300 && ms < 5700, last = ms >= 5700;
        double kick = beat % 4 == 0 ? 0.3 : 0;
        Eyes(roll ? "closed" : "happy");
        sy = 1 - (beat % 2 == 0 ? 0.03 : 0);
        Left(last || beat % 2 == 0 ? -1 : 1, last || beat % 2 == 0); Right(last || beat % 2 == 1 ? -1 : 1, last || beat % 2 == 1);
        // His sticks.
        for (int i = -1; i <= 1; i += 2)
        {
            bool up = last || (beat % 2 == 0) == (i < 0);
            Line(i * 5.5, up ? -10 : -5.4, i * 8.6, up ? -13 : -5.8, 0.6, "#D9A066");
        }
        for (int i = -1; i <= 1; i += 2)
        {
            double tip = (i < 0 ? hit == 1 : hit == 3) || last ? 0.8 : 0;
            F(i * 9 - 0.3, -8, 0.6, 8, "#5F6B7A"); F(i * 9 - 1.6, -0.5, 3.2, 0.5, "#5F6B7A");
            F(i * 9 - 2.4, -8.6 + (i < 0 ? tip : 0), 2.4, 0.7, "#F2C14E"); F(i * 9, -8.6 + (i < 0 ? 0 : tip), 2.4, 0.7, "#E0AE38");
            F(i * 7.2 - 2, -4.2, 4, 2.4, "#3C78D8"); F(i * 7.2 - 2.2, -4.6, 4.4, 0.6, "#F4EFE6"); F(i * 7.2 - 2, -1.8, 4, 0.5, "#C7CDD5");
            F(i * 7.2 - 1.6, -1.3, 0.4, 1.3, "#5F6B7A"); F(i * 7.2 + 1.2, -1.3, 0.4, 1.3, "#5F6B7A");
        }
        Ball(0, -2.2, 2.5 + kick, "#3C78D8"); Ball(0, -2.2, 1.9 + kick, "#F4EFE6"); F(-0.9, -2.9, 1.8, 1.3, Sprite.Body); F(-0.5, -2.6, 0.4, 0.4, Sprite.Eye); F(0.2, -2.6, 0.4, 0.4, Sprite.Eye);
        if (Each(ms, roll ? 300 : 600, 100)) Sign("note", beat % 8 < 4 ? 11 : -13, 11, beat % 8 < 4 ? 3 : -3, 6, 1200, 0.6, Pick(Confetti));
        if (Once(1, 5720)) for (int i = 0; i < 10; i++) Bit(i % 2 == 0 ? 9 : -9, 10, Rand(-14, 14), Rand(4, 18), 30, 700, 0.7, "#FFF0B8");
    }

    /// Two turntables, coloured lamps, and one hand on the record.
    void Dj(double ms)
    {
        int beat = I(ms / 230);
        double scratch = Sin(ms / 70) * (I(ms / 920) % 2 == 0 ? 1 : 0.2), high = Min(26, Ceiling() - 3);
        string[] lamp = new[] { "#E55381", "#5BC0EB", "#F2C14E", "#9B7BE0" };
        Back();
        for (int i = 0; i < 4; i++)
        {
            double to = Sin(ms / 500 + i * 1.5) * 8, x = -10 + i * 6.7;
            if ((beat + i) % 4 == 3) continue;
            for (int j = 0; j < 8; j++) F(x + (to - x) * j * 0.07 - 0.3, -high + j * high / 8, 0.6, high / 8 - 0.9, lamp[i]);
            F(x - 1, -high - 1, 2, 1.2, "#5F6B7A");
        }
        Fore();
        lift = beat % 2 == 0 ? 0.5 : 0;
        Eyes(beat % 8 < 6 ? "happy" : "closed");
        Left(I(Unit(scratch) + 0.5), false); Right(beat % 2 - 1, true);
        if (!Hatted()) { double b = -lift; F(-4.8, b - 9, 9.6, 0.9, "#2B2B33"); F(-5.6, b - 8.2, 1.7, 3, "#E55381"); F(3.9, b - 8.2, 1.7, 3, "#E55381"); }
        F(-11, -4, 22, 4, "#5F6B7A"); F(-11, -4, 22, 0.6, "#9AA3AD"); F(-3.8, -3.1, 7.6, 2.9, "#2B2B33");
        for (int i = -1; i <= 1; i += 2)
        {
            F(i * 7 - 3, -4.9, 6, 1, "#2B2B33"); F(i * 7 - 0.9 + (i < 0 ? scratch : Sin(ms / 160)) * 1.4, -4.9, 1.8, 0.5, "#D9434B");
        }
        for (int i = 0; i < 6; i++)
        {
            double tall = 0.6 + Abs(Sin(ms / 140 + i * 1.7)) * 2.2;
            F(-3.4 + i * 1.2, -0.5 - tall, 0.8, tall, i < 2 ? "#6BB35A" : i < 4 ? "#F2C14E" : "#D9434B");
        }
        if (Each(ms, 520, 0)) Sign("note", beat % 4 < 2 ? 9 : -11, 8, beat % 4 < 2 ? 2 : -2, 7, 1300, 0.6, Pick(Confetti));
    }

    /// The keys light up under his hands.
    void Piano(double ms)
    {
        int beat = I(ms / 200), l = beat * 3 % 5, r = beat * 5 % 7;
        bool last = ms > 5500;
        Eyes(last ? "happy" : I(ms / 1600) % 2 == 0 ? "closed" : "open"); LookAt(Sin(ms / 600), 1);
        slide = Sin(ms / 600) * 1.2;
        if (last) { Left(0, true); Right(0, true); } else { Left(beat % 2, false); Right(1 - beat % 2, false); }
        F(-11.2, -4.4, 22.4, 1.2, "#8A5A3C"); F(-11.2, -4.4, 22.4, 0.4, "#A9713F"); F(-11.2, -1.2, 22.4, 1.2, "#6B4226");
        for (int i = 0; i < 14; i++)
        {
            bool on = !last && (i == l + 1 || i == r + 7);
            F(-10.9 + i * 1.56, -3.2, 1.4, 2, on ? Confetti[i % 5] : "#F4EFE6");
            if (i % 7 != 2 && i % 7 != 6) F(-9.9 + i * 1.56, -3.2, 0.8, 1.1, "#2B2B33");
        }
        if (!last && Each(ms, 400, 0)) Sign("note", -9.5 + (beat % 2 == 0 ? l + 1 : r + 7) * 1.56, 6, Rand(-1, 1), 8, 1500, 0.6, Confetti[(l + r) % 5]);
        if (Once(1, 5560)) Sign("heart", -1.5, 12, 0, 7, 1000, 0.6, "#E55381");
    }

    /// Small ones join him, and off goes the line.
    void Conga(double ms)
    {
        int beat = I(ms / 250);
        double way = Sin(ms / 900) * 5, out_ = Ease((ms - 6300) / 900);
        string[] who = new[] { "#F2C14E", "#5BC0EB", "#9B7BE0" };
        bool right = Cos(ms / 900) > 0;
        Eyes("happy"); slide = side * way;
        Left(beat % 2 - 1, true); Right(-(beat % 2), true);
        Feet(beat); lift = beat % 4 == 3 ? 1.4 : beat % 2 * 0.4;
        Facing(0);
        Back();
        for (int i = 0; i < 3; i++)
        {
            double come = Ease((ms - 300 - i * 500) / 700), x = 10.5 + i * 8.2 + Sin(ms / 900 - (i + 1) * 0.35) * 5 + (1 - come) * 10 + out_ * 9;
            if (come <= 0 || out_ >= 1) continue;
            double y = (beat + i + 1) % 4 == 3 ? -1.3 : 0;
            if (x + 4 < Reach()) Mini(side * x, y, 0.68, who[i], "happy", (beat + i) % 2 == 0 ? 1 : 2, (beat + i) % 2);
        }
        Fore();
        if (Each(ms, 500, 500)) Sign("note", side * Rand(-4, 20), 12, right ? 3 : -3, 6, 1300, 0.6, Pick(Confetti));
    }

    // ---- sport

    /// Keeps the ball up with foot and head, and then into the goal.
    void Soccer(double ms)
    {
        double far = Min(27, Reach() - 9), goal = far + 1;
        // The goal, and the net behind it.
        Back();
        bool scored = ms > 4650;
        double bulge = scored ? Arc((ms - 4650) / 500) * 1.6 : 0;
        for (int i = 0; i < 4; i++) P(goal + 1 + i * 2 + bulge * (i == 3 ? 1 : 0), -11.5 + i * 0.6, 0.35, 11.5 - i * 0.6, "#B9BFC8");
        for (int i = 0; i < 5; i++) P(goal, -10 + i * 2.2, 7.4 + bulge, 0.35, "#B9BFC8");
        P(goal, -12.4, 7.6, 1, "#F4EFE6"); P(goal - 0.4, -12.4, 1, 12.4, "#F4EFE6");
        Fore();
        double x, y;
        if (ms < 4200)
        {
            int n = I(ms / 700);
            double k = ms % 700 / 700;
            bool head = n % 3 == 2, next = n % 3 == 1;
            double a = head ? Head() + 1.4 : 1.8, b = next ? Head() + 1.4 : 1.8, top = next || head ? 5 : 9;
            x = (head ? 0 : 6) + ((next ? 0 : 6) - (head ? 0 : 6)) * k; y = a + (b - a) * k + Arc(k) * top;
            LookAt(side * 0.8, y > 9 ? -1 : 1);
            if (k < 0.16 && !head) { pose.Kick = side; if (side > 0) Legs(0, 0, 0, 2); else Legs(2, 0, 0, 0); Other(0, true); }
            if (k < 0.16 && head) { sy = 1.07; lift = 0.6; }
        }
        else if (ms < 4650)
        {
            double k = (ms - 4200) / 450;
            x = 6 + (goal - 2) * k; y = 1.8 + 5 * k + Arc(k) * 1.5;
            pose.Kick = side; if (side > 0) Legs(0, 0, 0, 2); else Legs(2, 0, 0, 0);
            Hold(0, true); Other(0, true); LookAt(side, 0);
        }
        else
        {
            double k = (ms - 4650) / 700;
            x = goal + 4 + bulge; y = Max(1.4, 6.8 - 14 * k * k);
            Hop(ms - 4650, 3.4); Eyes("happy"); Left(0, true); Right(0, true);
        }
        PBall(x, -y, 1.6, "#F4EFE6");
        double spin = ms / 130 * side;
        for (int i = 0; i < 3; i++) F(side * x + Cos(spin + i * 2.1) * 0.9 - 0.35, -y + Sin(spin + i * 2.1) * 0.9 - 0.35, 0.7, 0.7, "#2B2B33");
    }

    /// Dribbles, takes aim, and it goes in off the board.
    void Basket(double ms)
    {
        double far = Min(24, Reach() - 7), high = Min(22, Ceiling() - 9);
        Back();
        P(far + 4, -high - 6, 0.9, high + 6, "#8C939D"); P(far + 2.6, -high - 7, 1.4, 8.4, "#F4EFE6"); P(far + 2.6, -high - 3.4, 0.5, 2.6, "#D9434B");
        Fore();
        double x, y;
        bool inside = false;
        if (ms < 2200)
        {
            double k = ms % 440 / 440;
            x = 7.4; y = 1.6 + 5 * Abs(Cos(k * 3.14));
            Hold(k < 0.25 || k > 0.75 ? 0 : 1, false); LookAt(side, 1); sy = 0.97;
        }
        else if (ms < 2800)
        {
            x = 5.4; y = 9.4 + 2.4 * Ease((ms - 2200) / 300);
            Hold(-1, true); LookAt(side, -1); sy = 1 - 0.1 * Ease((ms - 2500) / 300);
        }
        else if (ms < 3750)
        {
            double k = (ms - 2800) / 950;
            x = 5.4 + (far - 0.4 - 5.4) * k; y = 11.8 + (high + 1.5 - 11.8) * k + Arc(k) * Min(11, Ceiling() - high - 3);
            Hold(-1, true); Other(-1, true); LookAt(side, -1); lift = Arc((ms - 2800) / 400) * 3.4;
        }
        else
        {
            double t = (ms - 3750) / 1000;
            x = far - 0.4; y = high + 1.5 - 42 * t * t;
            inside = y > high - 4;
            if (y < 1.6) { double k = Sqrt(high / 42), u = t - k; x = x - u * 7; y = 1.6 + Abs(Sin(u * 7)) * 6 * Max(0, 1 - u * 0.8); }
            Eyes("happy"); Hop(ms - 3750, 3); Left(0, true); Right(0, true);
        }
        PBall(x, -y, 1.7, "#E8853A"); P(x - 0.25, -y - 1.6, 0.5, 3.2, "#8A4A1C"); P(x - 1.6, -y - 0.25, 3.2, 0.5, "#8A4A1C");
        // The ring and its net come before the ball.
        P(far - 3, -high, 5.8, 0.8, "#D9434B");
        for (int i = 0; i < 4; i++) P(far - 2.6 + i * 1.5 + (inside ? 0 : i * -0.1), -high + 0.8, 0.4, inside ? 3.6 : 3, "#F4EFE6");
        P(far - 2.2, -high + 2.1, 4, 0.35, "#F4EFE6");
        if (Once(1, 3800)) for (int i = 0; i < 6; i++) Bit(side * far, high, Rand(-10, 10), Rand(0, 12), 26, 600, 0.7, "#F2C14E");
    }

    /// Left, right, and the bag comes back for him.
    void Boxing(double ms)
    {
        bool hurt = ms > 5000;
        double swing = 0;
        int n = I((ms - 500) / 420);
        double t = (ms - 500) % 420;
        bool on = ms > 500 && ms < 4200;
        if (on) swing = (t < 90 ? t / 90 : Max(0, 1 - (t - 90) / 300)) * 16;
        else if (ms >= 4200 && ms < 4700) swing = 46 * Sin((ms - 4200) / 500 * 1.57);
        else if (ms >= 4700 && ms < 5000) swing = 46 - 72 * Ease((ms - 4700) / 300);
        else if (hurt) swing = -26 * Cos((ms - 5000) / 330) * Max(0, 1 - (ms - 5000) / 1200);
        double a = (90 - swing) * 3.14159 / 180, top = Min(24, Ceiling() - 2), long_ = top - 6, px = 13 + Cos(a) * long_, py = -top + Sin(a) * long_;
        P(7, -top - 0.8, 12, 0.9, "#5F6B7A"); P(18, -top, 0.9, top, "#5F6B7A"); P(16, -0.6, 4.6, 0.6, "#5F6B7A");
        PLine(13, -top, 13 + Cos(a) * (long_ - 5), -top + Sin(a) * (long_ - 5), 0.5, "#9AA3AD");
        for (int i = 0; i < 9; i++) PBall(px + Cos(a) * (i - 5), py + Sin(a) * (i - 5), 2.3, i == 2 || i == 6 ? "#8E2026" : "#C2303A");
        if (hurt)
        {
            double k = Unit((ms - 5000) / 500);
            slide = -side * 8 * Ease(k) * (1 - Ease((ms - 6000) / 500)); lift = Arc(k) * 4;
            Eyes(ms < 5700 ? "closed" : "half"); Left(0, ms < 5500); Right(0, ms < 5500);
            if (Once(1, 5010)) for (int i = 0; i < 5; i++) Bit(side * 5, 6, Rand(-16, 10), Rand(4, 16), 24, 700, 0.9, "#F2C14E");
        }
        else
        {
            bool punch = on && t < 130;
            LookAt(side, 0); Eyes(ms > 4200 ? "wide" : "open"); sy = 0.96;
            Hold(punch && n % 2 == 0 ? 0 : -1, !(punch && n % 2 == 0)); Other(-1, !punch || n % 2 == 0);
            slide = side * (punch ? 2 : 0);
            if (Each(ms, 420, 500) && on) for (int i = 0; i < 3; i++) Bit(side * 10, 6, Rand(-8, 8), Rand(2, 10), 30, 380, 0.7, "#FFF0B8");
        }
        // Gloves over his hands.
        double near = pose.Right.Up == pose.Left.Up && !hurt ? 0 : 1;
        for (int i = -1; i <= 1; i += 2)
        {
            bool up = i < 0 ? pose.Left.Up : pose.Right.Up;
            double y = -lift - (up ? 10 : 6.4), x = slide + i * 5.3 + (near > 0 && !up && !hurt ? i * 3.4 : 0);
            F(x - 1.7, y, 3.4, 3.4, "#3C78D8"); F(x - 1.2, y + 0.4, 1, 0.8, "#8FB6F2"); F(x - 1.5, y + 2.9, 3, 0.7, "#F4EFE6");
        }
    }

    /// Hop, hop, and the rope comes round.
    void Rope(double ms)
    {
        bool fast = ms > 2700;
        double a = ms < 2700 ? ms / 520 : 2700 / 520.0 + (ms - 2700) / 300, turn = (a - I(a)) * 6.283;
        // The rope is under his feet at half a turn.
        double under = Abs(turn - 3.14159), up = under < 1.3 ? Cos(under / 1.3 * 1.57) * 3.6 : 0;
        lift = up; sy = up > 0.3 ? 1.04 : 0.93; sx = 2 - sy;
        Eyes(fast ? "happy" : "open");
        Left(0, false); Right(0, false);
        double y = -5.5 - Cos(turn) * (Cos(turn) > 0 ? Head() - 3.5 : 5.2);
        if (Sin(turn) < 0) Back(); else Fore();
        for (int i = -1; i <= 1; i += 2)
        {
            Line(i * 6.4, -5 - lift * 0.4, i * 8, (y - 5) / 2, 0.6, "#E87FB0"); Line(i * 8, (y - 5) / 2, i * 5, y * 0.94 - 0.3, 0.6, "#E87FB0");
        }
        F(-5, y - 0.3, 10, 0.6, "#E87FB0");
        Fore();
        for (int i = -1; i <= 1; i += 2) F(i * 6.4 - 0.5, -6 - lift * 0.4, 1, 1.9, "#8A5A3C");
        if (ms > 5300) Eyes("happy");
    }

    /// A ring about his middle, faster and faster, up to his arms and down to the floor.
    void Hoop(double ms)
    {
        double a = ms / 95, high = ms < 2600 ? 3.6 : ms < 4300 ? 3.6 + 4.2 * Ease((ms - 2600) / 500) : 7.8 - 7.3 * Ease((ms - 4300) / 500);
        bool on = ms < 4800;
        slide = on ? Cos(a) * 1.1 : 0; sy = 1 + 0.02 * Sin(a);
        Left(0, true); Right(0, true); Eyes("happy");
        if (high > 6) { Left(-1, true); Right(-1, true); }
        for (int i = 0; i < 20; i++)
        {
            double at = i * 0.3142, x = Cos(at) * 8.6 - (on ? Cos(a) * 1.6 : 0), y = -high - Sin(at) * 1.5 + Cos(at - a) * (on ? 0.7 : 0);
            if (Sin(at) > 0) Back(); else Fore();
            F(x - 0.9, y - 0.5, 1.8, 1, I(i / 2.0 + ms / 110) % 2 == 0 ? "#E55381" : "#F2C14E");
        }
        Fore();
        if (Once(1, 4900)) Sign("heart", -1.5, 11, 0, 7, 900, 0.5, "#E55381");
    }

    /// Higher with every jump, and at the top he turns over.
    void Trampoline(double ms)
    {
        int n = I(ms / 900);
        double k = ms % 900 / 900, most = Min(6 + n * 5, Ceiling() - 7 - Head()), up = ms < 6300 ? Arc(k) * most : 0, bend = k < 0.1 ? 1 - k / 0.1 : k > 0.9 ? (k - 0.9) / 0.1 : 0;
        lift = 4 + up - bend * 1.6;
        if (ms < 6300)
        {
            bool over = n >= 3 && k > 0.12 && k < 0.88, high = up > 2 && !over;
            Eyes(up > most * 0.6 ? "happy" : "open"); Left(high || over ? 0 : 1, high); Right(high || over ? 0 : 1, high);
            if (high) Legs(1, 0, 0, 1);
            if (over) { Tilt((n % 2 == 0 ? 360 : -360) * (n == 6 ? 2 : 1) * Ease((k - 0.12) / 0.76)); }
            sy = 1 - bend * 0.14; sx = 1 + bend * 0.12;
        }
        else { Eyes("happy"); lift = 4; Hold(I(ms / 150) % 2 - 1, true); }
        for (int i = -1; i <= 1; i += 2) { Line(i * 9, -3.6, i * 10.5, 0, 0.8, "#9AA3AD"); F(i * 5 - 0.4, -3.4, 0.8, 3.4, "#7C8794"); }
        F(-10.5, -4, 3.4, 1, "#3C78D8"); F(7.1, -4, 3.4, 1, "#3C78D8");
        F(-7.1, -3.9 + bend * 1.1, 14.2, 0.7, "#8C939D");
    }

    /// Up and down the wave, and for a moment he is out of the water.
    void Surf(double ms)
    {
        double on = Ease(ms / 600) * (1 - Ease((ms - 6700) / 600)), t = ms / 620, from = -Min(20, Aside() - 1), far = Min(26, Reach() - 2) - from;
        double high = 7 * on, tilt = Sin(t) * 15;
        bool jump = ms > 3600 && ms < 4700;
        double air = jump ? Arc((ms - 3600) / 1100) * 7 : 0;
        Back();
        for (int i = 0; i < 24; i++)
        {
            double x = from + i * far / 24, y = (high * 0.55 + Sin(i * 0.5 - t * 1.6) * 1.4) * on + on * 3 * Max(0, 1 - Abs(x - 13) / 7);
            P(x, -y, far / 24 + 0.05, y, i % 2 == 0 ? "#3C8FD0" : "#3A89C8");
        }
        Fore();
        lift = high * 0.72 + Sin(t) * 0.8 * on + air;
        Left(-I(Unit(Sin(t)) + 0.5), true); Right(I(Unit(Sin(t)) + 0.5), false);
        if (jump) { Right(0, true); Eyes("happy"); } else Eyes(ms > 2400 ? "happy" : "open");
        LookAt(side, 0);
        for (int i = -7; i <= 7; i++) F(i - 0.5, -lift - 0.2 - i * side * tilt * 0.011 - (i * side > 5 ? 0.5 : 0), 1, 1, i % 5 == 0 ? "#D9434B" : "#F4EFE6");
        // Foam before the board.
        for (int i = 0; i < 12; i++)
        {
            double x = from + i * far / 12, y = (high * 0.34 + Sin(i * 1.1 - t * 2) * 0.7) * on;
            P(x, -y, far / 12 + 0.05, y, "#5BB0E8"); P(x + 0.5, -y - 0.5 * on, far / 12 - 1, 0.7 * on, "#E6F5FC");
        }
        if (on > 0.6 && Each(ms, 140, 0)) Bit(-side * 7, lift + 0.5, -side * Rand(4, 14), Rand(4, 12), 34, 600, Rand(0.6, 1.1), "#E6F5FC");
        if (Once(1, 4700)) for (int i = 0; i < 12; i++) Bit(Rand(-7, 7), 5, Rand(-16, 16), Rand(8, 20), 40, 700, 0.9, "#E6F5FC");
    }

    /// Legs crossed, eyes closed, and the ground lets go of him.
    void Yoga(double ms)
    {
        double k = Ease((ms - 700) / 1300) * (1 - Ease((ms - 5600) / 900)), y = k * 6 + Sin(ms / 420) * 0.7 * k;
        lift = y; Sink(1); Legs(1, 1, 1, 1);
        Eyes("closed"); Left(1, false); Right(1, false);
        sy = 1 + 0.02 * Sin(ms / 600);
        F(-4.6, -y - 1.2, 9.2, 1.2, Sprite.Body); F(-4.6, -y - 0.4, 9.2, 0.4, Sprite.Shade);
        F(-6.6, -0.4, 13.2, 0.4, "#9B7BE0");
        for (int j = 0; j < 2; j++)
            for (int i = 0; i < 6; i++)
            {
                double a = ms / (j == 0 ? 900 : -1300) + i * 1.047, r = (9 + j * 2) * (0.5 + 0.5 * k), q = 0.9 - j * 0.3;
                if (k < 0.1) continue;
                if (Sin(a) < 0) Back(); else Fore();
                F(Cos(a) * r - q / 2, -y - 5 + Sin(a) * r * 0.45, q, q, j == 0 ? "#F2C14E" : "#B9A3F0");
            }
        Fore();
        if (k > 0.8 && Each(ms, 1100, 0)) Sign("heart", Rand(-7, 5), 14 + y, 0, 4, 1200, 0.4, "#B9A3F0");
    }

    /// Back and forth on a swing, until he dares to let go.
    void Swing(double ms)
    {
        double grow = Ease(ms / 2200) * (1 - Ease((ms - 5200) / 1500)), a = Sin(ms / 430) * 0.95 * grow, top = Min(25, Ceiling() - 2), long_ = top - 2.6;
        // At the edge of the screen it stands further in, and he goes there.
        double c = side * Max(0, Min(25 - Aside(), Reach() - 25)), there = Ease(ms / 450) * (1 - Ease((ms - 6550) / 450));
        slide = c * there + Sin(a) * long_; lift = (top - Cos(a) * long_) * there + Arc(there) * 2;
        Sink(1);
        Back();
        for (int i = -1; i <= 1; i += 2) { Line(c + i * 11, 0, c + i * 9, -top, 1, "#8A5A3C"); Line(c + i * 5, 0, c + i * 9, -top, 1, "#6B4226"); }
        F(c - 10.5, -top - 1, 21, 1.2, "#8A5A3C");
        Fore();
        for (int i = -1; i <= 1; i += 2) Line(c + i * 4.6, -top, c * (1 - there) + slide + i * 5.1, -(there < 1 ? 2.6 : lift) - 1, 0.45, "#D8D2C6");
        F(c * (1 - there) + slide - 5.8, -(there < 1 ? 2.6 : lift) - 0.9, 11.6, 0.9, "#D9434B");
        Left(0, true); Right(0, true);
        bool fore = Cos(ms / 430) > 0;
        if (fore) Legs(0, 0, 1, 1); else Legs(1, 1, 0, 0);
        Eyes(grow > 0.7 ? "happy" : "open"); LookAt(fore ? 1 : -1, 0);
        if (grow > 0.9 && Each(ms, 1350, 2300)) Sign("note", slide, 20, fore ? 4 : -4, 4, 1000, 0.5, "#F2C14E");
    }

    /// Sits by his pond: a boot first, and then a real one.
    void Fish(double ms)
    {
        double bob = Sin(ms / 330) * 0.3;
        bool boot = ms > 2500 && ms < 3800, caught = ms > 6000, pull = ms > 2300 && ms < 3800 || ms > 5600;
        double far = Min(19, Reach() - 9), k = boot ? Unit((ms - 2500) / 450) : caught ? Unit((ms - 6000) / 500) : 0;
        for (int i = 0; i < 4; i++) P(far - 7 + (i == 0 ? 2 : i == 3 ? 1.5 : 0), -1.6 + i * 0.4, 14 - (i == 0 ? 4 : i == 3 ? 3 : 0), 0.45, i == 0 ? "#8FCDF0" : "#4E9FD6");
        P(far - 9, -0.5, 2.4, 0.5, "#6BB35A"); P(far + 6.6, -0.5, 2.4, 0.5, "#6BB35A"); P(far + 7, -2.6, 0.5, 2.2, "#4A8A3F"); P(far + 8, -3.4, 0.5, 3, "#4A8A3F");
        Hold(pull ? -1 : 0, true); LookAt(side, pull ? -0.5 : 0.8);
        double tipX = pull ? 11 : 14, tipY = pull ? -17 : -12.5, x = far, y = -1.6 + bob;
        if (boot || caught) { x = far - (far - tipX) * k; y = -1.6 + (tipY + 6 + 1.6) * k - Arc(k) * 2; }
        PLine(5.4, -8.6, tipX, tipY, 0.7, "#8A5A3C");
        PLine(tipX, tipY, x, y, 0.3, "#E3E6EA");
        if (boot) { P(x - 1.4, y, 1.8, 3, "#6B4226"); P(x - 1.4, y + 2.2, 3.6, 1.5, "#6B4226"); P(x - 1.4, y + 3.5, 3.6, 0.5, "#3B2417"); Eyes(ms > 3000 ? "sad" : "wide"); }
        else if (caught)
        {
            double flap = I(ms / 90) % 2 * 0.7;
            P(x - 1.2, y, 2.4, 4.4, "#F08A3C"); P(x - 0.6, y - 0.5, 1.2, 0.6, "#F08A3C"); P(x - 1.6 - flap, y + 4.2, 1.5, 1.4, "#E0702A"); P(x + 0.1 + flap, y + 4.2, 1.5, 1.4, "#E0702A"); P(x - 0.2, y + 0.9, 0.7, 0.7, "#23232B"); P(x - 1.2, y + 2, 2.4, 0.5, "#F4EFE6");
            Eyes("happy"); lift = Abs(Sin((ms - 6000) / 190)) * 1.6;
        }
        else { P(x - 0.7, y - 1, 1.4, 0.8, "#D9434B"); P(x - 0.7, y - 0.2, 1.4, 0.6, "#F4EFE6"); if (ms > 5100 && ms < 5600) { Eyes("wide"); P(x - 2.6, -1.9, 5.2, 0.4, "#E6F5FC"); } }
        if (Once(1, 2510) || Once(2, 6010)) for (int i = 0; i < 9; i++) Bit(side * far + Rand(-2, 2), 1.5, Rand(-10, 10), Rand(8, 17), 38, 650, 0.8, "#BFE6FA");
        if (Once(3, 6500)) Sign("heart", -side * 6, 11, 0, 7, 1100, 0.5, "#E55381");
    }

    /// Engine on, off with smoking tyres, a turn, and home again.
    void Race(double ms)
    {
        double far = Min(25, Reach() - 12), x, speed = 0;
        bool back = ms > 3500;
        if (ms < 1100) x = 0;
        else if (ms < 3100) { x = far * Ease((ms - 1100) / 1700); speed = Arc((ms - 1100) / 1700); }
        else if (ms < 3900) x = far;
        else { x = far * (1 - Ease((ms - 3900) / 1700)); speed = Arc((ms - 3900) / 1700); }
        double shake = ms < 1100 || speed > 0.1 ? (I(ms / 40) % 2 == 0 ? 0.25 : -0.25) : 0, turn = ms > 3100 && ms < 3900 ? Cos((ms - 3100) / 800 * 3.14) : back ? -1 : 1;
        slide = side * x; lift = 2.4 + shake; sy = 0.86;
        double dir = side * turn, w = Abs(turn) < 0.35 ? 0.35 : Abs(turn);
        LookAt(dir, 0); Left(0, false); Right(0, false); Eyes(speed > 0.5 ? "happy" : "open"); Without("hats");
        double b = -shake, m = side * x;
        // A helmet, and the car with its bonnet to the front.
        F(m - 4.4, b - 10.4, 8.8, 2, "#F4EFE6"); F(m - 3.6, b - 11.2, 7.2, 0.9, "#F4EFE6"); F(m - 0.8, b - 11.3, 1.6, 2.9, "#D9434B");
        F(m - 9 * w, b - 4.4, 18 * w, 3, "#D9434B"); F(m + (dir > 0 ? 4 : -9) * w, b - 5.2, 5 * w, 1, "#D9434B"); F(m - 9 * w, b - 2, 18 * w, 0.7, "#8E2026");
        F(m + (dir > 0 ? -9.6 : 8) * w, b - 7.4, 1.6 * w, 3.4, "#8E2026"); F(m + (dir > 0 ? 8 : -9.4) * w, b - 3.8, 1.4 * w, 1, "#FFF0B8");
        Ball(m - 1 * w, b - 3.2, 1.3, "#F4EFE6"); F(m - 1 * w - 0.3, b - 4, 0.6, 1.5, "#2B2B33");
        for (int i = -1; i <= 1; i += 2)
        {
            double wx = m + i * 5.6 * w;
            Ball(wx, -1.7, 1.7, "#2B2B33"); F(wx - 0.5 + (I(ms / 50) % 2 == 0 && speed > 0.05 ? 0.3 : 0), -2.1, 1, 0.8, "#C7CDD5");
        }
        if ((ms > 700 && ms < 1700 || ms > 3800 && ms < 4300) && Each(ms, 70, 0)) Puff(m - dir * 9, 1.5, -dir * Rand(2, 8), Rand(1, 5), 800, Rand(1.2, 2.4), "#C9C4BA");
        if (ms > 5700) { Eyes("happy"); Hold(I(ms / 150) % 2 - 1, true); }
    }

    // ---- adventures

    /// Where the rails are after `t`: 0 to 1 up the hill, then down, round, up once more, and home.
    double RailX(double t)
    {
        if (t < 1) return 11 * t;
        if (t < 2) return 11 + 10 * (t - 1);
        if (t < 3) return 21 + 8 * Sin((t - 2) * 6.2832);
        if (t < 4) return 21 + 14 * (t - 3);
        return 35 - 35 * (t - 4);
    }
    double RailY(double t)
    {
        if (t < 1) return -20 * Ease(t);
        if (t < 2) return -20 + 19 * Ease(t - 1);
        if (t < 3) return -9 + 8 * Cos((t - 2) * 6.2832);
        if (t < 4) return -1 - 13 * Ease(t - 3);
        return -14 + 13.5 * Ease(t - 4);
    }

    /// The rollercoaster: clack, clack, clack up the hill, down, through the loop, and home.
    void Coaster(double ms)
    {
        double g = Min(1, Min((Reach() - 1) / 40, (Ceiling() - 2) / 28)), t;
        if (ms < 700) t = 0;
        else if (ms < 2900) t = (ms - 700) / 2200 * 0.96;
        else if (ms < 3600) t = 0.96 + 1.04 * ((ms - 2900) / 700) * ((ms - 2900) / 700);
        else if (ms < 4450) t = 2 + (ms - 3600) / 850;
        else if (ms < 5350) { double k = (ms - 4450) / 900; t = 3 + k * (2 - k); }
        else t = 4 + Ease((ms - 5350) / 1750);
        Back();
        double[] posts = new[] { 0.35, 0.6, 0.8, 1, 1.25, 1.5, 3.4, 3.65, 3.97 };
        for (int i = 0; i < 9; i++) P(RailX(posts[i]) * g - 0.3, RailY(posts[i]) * g, 0.6, -RailY(posts[i]) * g, "#6D7785");
        for (int i = 0; i < 20; i++) { double a = 4 + i / 20.0, b = a + 0.05; PLine(RailX(a) * g, RailY(a) * g, RailX(b) * g, RailY(b) * g, 0.5, "#7A4650"); }
        for (int i = 0; i < 64; i++) { double a = i / 16.0, b = a + 0.0625; PLine(RailX(a) * g, RailY(a) * g, RailX(b) * g, RailY(b) * g, 0.8, I(a) % 2 == 0 ? "#F2C14E" : "#F08A3C"); }
        Fore();
        double small = 1 - 0.5 * Ease((ms - 250) / 450) * (1 - Ease((ms - 7200) / 450)), e = 0.03;
        double x = RailX(t) * g, y = RailY(t) * g, way = Way(RailX(t + e) - RailX(t), RailY(t + e) - RailY(t));
        if (t >= 4) way = way + 180;
        if (ms < 700 || ms > 7100) way = 0;
        double a0 = way * 3.14159 / 180, nx = Sin(a0), ny = -Cos(a0);
        Tilt(side * way);
        sx = small; sy = small;
        double up = small < 0.9 ? 1.6 * g + 4 * small : 4;
        slide = side * (x + nx * up); lift = -(y + ny * up) - 4 * small;
        bool fast = ms > 2900 && ms < 5300;
        Left(0, true); Right(0, true); Without("hats");
        if (way == 0) Eyes(ms > 7000 ? "happy" : "open");
        if (fast && Each(ms, 90, 2900)) Bit(side * x, -y + 1, -side * Rand(2, 8), Rand(0, 4), 0, 380, 0.7, "#FFF0B8");
        // The car, before his feet.
        if (small < 0.8) { Slab(side * (x + nx * 2), y + ny * 2, 7, 2, side * way, "#D9434B"); Slab(side * (x + nx * 0.9), y + ny * 0.9, 7, 1, side * way, "#8E2026"); }
    }

    /// Three rockets in their bottles: he lights them, and the sky is full.
    void Firework(double ms)
    {
        string[] c = new[] { "#F2C14E", "#E55381", "#5BC0EB" };
        double top = Min(33, Ceiling() - 7);
        int lit = ms < 800 ? -1 : ms < 2000 ? 0 : ms < 3200 ? 1 : ms < 4400 ? 2 : 3;
        for (int i = 0; i < 3; i++)
        {
            double x = 10 + i * 5.5, go = ms - 1400 - i * 1200, k = Unit(go / 620), y = 3 + k * k * (top - 3) * 0.3 + k * (top - 3) * 0.7, sway = Sin(go / 60) * 0.4 * k, to = x + (i - 1) * 2.5 * k;
            P(x - 1, -2.6, 2, 2.6, "#4A8A3F"); P(x - 0.5, -3.6, 1, 1.1, "#4A8A3F"); P(x - 0.7, -2, 0.4, 1.4, "#8FC47F");
            if (go < 620)
            {
                P(to + sway - 0.2, -y - 1, 0.4, 3.4, "#D9A066"); P(to + sway - 0.9, -y - 3.6, 1.8, 3, c[i]); P(to + sway - 0.9, -y - 2.4, 1.8, 0.6, "#F4EFE6"); P(to + sway - 0.5, -y - 4.5, 1, 1, "#F4EFE6");
                if (go > -600 && go < 0) P(x - 0.3 + Sin(ms / 30) * 0.2, -y + 0.6, 0.8, 0.8, I(ms / 50) % 2 == 0 ? "#FDE047" : "#F59E0B");
                if (go > 0) P(to + sway - 0.5, -y - 0.4, 1, 1.6 + I(ms / 40) % 2, "#F59E0B");
                continue;
            }
            // Its star: rays that open, fall and go out.
            double t = (go - 620) / 1300;
            if (t >= 1) continue;
            for (int j = 0; j < 12; j++)
            {
                double a = j * 0.5236 + i * 0.3, r = (j % 2 == 0 ? 8.5 : 5) * Sqrt(t), q = 1.2 * (1 - t) + 0.25, sx0 = side * (x + (i - 1) * 2.5) + Cos(a) * r, sy0 = -top + Sin(a) * r + 5 * t * t;
                F(sx0 - q / 2, sy0 - q / 2, q, q, j % 2 == 0 ? c[i] : "#FFFFFF");
                if (t < 0.6) F(sx0 - Cos(a) * 1.5 - 0.25, sy0 - Sin(a) * 1.5 - 0.25, 0.5, 0.5, c[i]);
            }
        }
        for (int i = 0; i < 3; i++) if (ms - 1400 - i * 1200 > 0 && ms - 1400 - i * 1200 < 620 && Each(ms, 60, 0)) Puff(side * (10 + i * 5.5), 3 + (top - 3) * (ms - 1400 - i * 1200) / 900, 0, -1, 700, 1, "#C9C4BA");
        bool lights = lit >= 0 && lit < 3 && (ms - 800) % 1200 < 420;
        if (lights) { Hold(0, false); LookAt(side, 1); P(6, -4.6, 2.6 + lit * 5.5 * 0.2, 0.5, "#D9A066"); P(8.5 + lit * 1.1, -5.2, 0.9, 1.1, "#F59E0B"); }
        else { LookAt(side * 0.7, -1); if (ms > 2000) { Eyes(I(ms / 600) % 2 == 0 ? "happy" : "wide"); Left(0, true); Right(0, true); } }
    }

    /// A tube on his shoulder, two small rockets, and one target less.
    void Rocket(double ms)
    {
        double far = Min(33, Reach() - 5), high = 13;
        bool gone = ms > 4450;
        for (int n = 0; n < 2; n++)
        {
            double go = (ms - (n == 0 ? 1500 : 3700)) / 750;
            if (go <= 0 || go >= 1) continue;
            double x = 11 + (far - 12) * go, y = n == 0 ? 9.5 + 15 * go : 9.5 + (high - 9.5) * go + Arc(go) * 3;
            P(x - 2, -y - 0.8, 3.4, 1.6, "#F4EFE6"); P(x + 1.4, -y - 0.5, 1, 1, "#D9434B"); P(x - 2.4, -y - 1.5, 1.1, 0.8, "#D9434B"); P(x - 2.4, -y + 0.7, 1.1, 0.8, "#D9434B");
            P(x - 3.8 - I(ms / 40) % 2, -y - 0.5, 1.6 + I(ms / 40) % 2, 1, "#F59E0B");
            if (Each(ms, 45, 0)) Puff(side * (x - 4), y, -side * 2, 1, 800, 1.4, "#C9C4BA");
        }
        // The target on its stand.
        if (!gone)
        {
            P(far - 0.4, -high, 0.8, high, "#8A5A3C"); P(far - 2, -0.6, 4, 0.6, "#8A5A3C");
            PBall(far, -high, 3.6, "#D9434B"); PBall(far, -high, 2.4, "#F4EFE6"); PBall(far, -high, 1.1, "#D9434B");
        }
        else { P(far - 0.4, -high * 0.5, 0.8, high * 0.5, "#8A5A3C"); P(far - 2, -0.6, 4, 0.6, "#8A5A3C"); }
        double t = ms < 3000 ? ms - 1500 : ms - 3700, kick = t > 0 && t < 260 ? Arc(t / 260 * 0.5 + 0.5) : 0;
        slide = -side * kick * 2.5;
        double b = slide * side, tip = ms < 1400 || ms > 2400 && ms < 3600 ? Sin(ms / 400) * 0.4 : 0;
        Hold(0, true); LookAt(side, ms > 1500 && ms < 2400 ? -1 : 0); Eyes(kick > 0 ? "closed" : gone ? "happy" : "open");
        P(b - 3, -11.2 + tip, 13, 2.8, "#6BB35A"); P(b - 3, -9 + tip, 13, 0.6, "#4A8A3F"); P(b + 9.4, -11.6 + tip, 1.4, 3.6, "#4A8A3F"); P(b - 3.8, -11.6 + tip, 1.2, 3.6, "#4A8A3F"); P(b + 4, -12.4 + tip, 1.6, 1.3, "#2B2B33"); P(b + 5, -8.4 + tip, 1, 1.6, "#2B2B33");
        if (ms > 2150 && ms < 3300 && ms % 300 < 200) Eyes("sad");
        if (Once(1, 1500) || Once(2, 3700)) { Poof(-side * 6, 10, 6); beatMark = -1; }
        if (Once(3, 4450))
        {
            for (int i = 0; i < 18; i++) Bit(side * far, high, side * Rand(-22, 8), Rand(-8, 24), 30, 900, Rand(0.7, 1.6), i % 3 == 0 ? "#F4EFE6" : i % 3 == 1 ? "#D9434B" : "#F59E0B");
            Poof(side * far, high, 8);
        }
        if (gone) { Hop(ms - 4450, 3); Other(0, true); }
    }

    /// On the moon: a glass helmet, long slow jumps, and his flag.
    void Moon(double ms)
    {
        double k = ms % 1700 / 1700, up = ms < 5100 ? Arc(k) * Min(9, Ceiling() - 21) : 0, on = Ease(ms / 400);
        int n = I(ms / 1700);
        Back();
        for (int i = 0; i < 9; i++) { double x = -10 + i * 4.4, y = -8 - (i * 7 % 5) * 4.3; if (I(ms / 300 + i) % 5 != 0 && -y < Ceiling() - 1) P(x, y, 0.7, 0.7, i % 3 == 0 ? "#FFF0B8" : "#FFFFFF"); }
        double ey = -Min(26, Ceiling() - 5);
        PBall(17, ey, 3, "#3C78D8"); P(15.4, ey - 1.6, 2, 1.4, "#6BB35A"); P(17.4, ey + 0.2, 1.8, 1.2, "#6BB35A");
        Fore();
        double edge = Min(17, Aside());
        P(-edge * on, -1, (edge + 18) * on, 1, "#B9BFC8"); P(-(edge - 2) * on, -1.5, (edge + 14) * on, 0.6, "#D5DAE0");
        F(-11, -0.9, 3, 0.5, "#8C939D"); F(6, -0.8, 4, 0.4, "#8C939D"); F(-2, -0.6, 2, 0.3, "#8C939D");
        double path = ms < 5100 ? (ms < 1700 ? 6 * k : ms < 3400 ? 6 - 12 * k : -6 + 6 * k) : 0;
        slide = side * path; lift = 1.2 + up;
        Legs(up > 1 ? 1 : 0, 0, up > 1 ? 1 : 0, 0);
        Left(up > 1 ? 0 : 1, up > 1); Right(up > 1 ? 0 : 1, up > 1); Without("hats");
        double b = -lift, m = slide;
        // Glass about his head, a pack at his back.
        F(m - 4.8, b - 9.8, 9.6, 0.6, "#E3E6EA"); F(m - 5.4, b - 9.2, 0.6, 5.4, "#E3E6EA"); F(m + 4.8, b - 9.2, 0.6, 5.4, "#E3E6EA"); F(m - 5, b - 3.9, 10, 0.9, "#9AA3AD"); F(m + 2.6, b - 8.8, 1.4, 0.6, "#FFFFFF"); F(m + 3.4, b - 8.2, 0.6, 1.4, "#FFFFFF");
        if (k < 0.1 && n > 0 && ms < 5300 && Each(ms, 1700, 0)) Poof(slide, 2, 5);
        if (ms > 3900)
        {
            double set = Ease((ms - 5100) / 350), x = ms < 5100 ? path + 6 : 9, y = ms < 5100 ? lift + 3 : 1.2 + 3 * (1 - set);
            P(x - 0.25, -y - 12, 0.5, 12, "#D5DAE0");
            for (int i = 0; i < 6; i++) P(x + 0.25 + i, -y - 12 + Sin(ms / 200 + i * 0.9) * 0.35, 1.05, 3.8, i % 2 == 0 ? Sprite.Body : Sprite.Near);
            if (ms < 5300) Hold(0, true); else { Eyes("happy"); Hold(I(ms / 170) % 2 - 1, true); }
        }
    }

    /// A saucer comes, takes him up in its light, thinks better of it, and lets him drop.
    void Ufo(double ms)
    {
        double top = Min(33, Ceiling() - 7), come = Ease(ms / 1100), leave = Ease((ms - 5900) / 1000), x = side * (Min(30, Reach() - 7) * (1 - come + leave)), y = -top - 3 * (1 - come) + Sin(ms / 260) * 0.7 - 4 * leave;
        bool beam = ms > 1200 && ms < 4700, wobble = ms > 3300 && ms < 4300;
        double rise = ms < 1500 ? 0 : ms < 3300 ? Ease((ms - 1500) / 1800) : ms < 4400 ? 1 : ms < 5050 ? 1 - ((ms - 4400) / 650) * ((ms - 4400) / 650) : 0;
        if (wobble) x = x + Sin(ms / 45) * 0.9;
        Back();
        if (beam)
        {
            double open = Unit((ms - 1200) / 250) * Unit((4700 - ms) / 200);
            for (int i = 0; i < 9; i++) { double yy = y + 2 + i * (-y - 2) / 9, w = (3 + i * 0.85) * open; F(x - w, yy, 2 * w, (-y - 2) / 9 + 0.05, (i + I(ms / 90)) % 3 == 0 ? "#F7E9A8" : "#EBD98A"); }
        }
        Fore();
        bool inside = rise > 0.93;
        lift = rise * (top - 9);
        double small = 1 - 0.75 * Ease((rise - 0.6) / 0.35);
        sx = small; sy = small;
        if (rise > 0.02) { Eyes(ms < 4400 ? "wide" : "closed"); Left(I(ms / 110) % 2 - 1, true); Right(-(I(ms / 110) % 2), true); Feet(I(ms / 110)); }
        else if (ms < 1500) { LookAt(x / 20, -1); if (ms > 900) Eyes("wide"); }
        if (ms > 4400 && ms < 5050) slide = Sin(ms / 60) * 0.5;
        if (ms > 5050) { double l = Unit((ms - 5050) / 300); sy = 0.68 + 0.32 * l; sx = 2 - sy; Eyes(ms < 6000 ? "half" : "happy"); LookAt(0.5, -1); if (ms > 6000) Hold(I(ms / 160) % 2 - 1, true); }
        if (inside) Vanish();
        Saucer(x, y, ms);
        if (Once(1, 5060)) Poof(0, 2, 8);
        if (inside && Each(ms, 300, 0)) Sign("bang", x - 0.5, -y + 5, Rand(-3, 3), 1, 500, 0.4, "#D9434B");
    }

    void Saucer(double x, double y, double ms)
    {
        F(x - 2.6, y - 4, 5.2, 1, "#BFE3F5"); F(x - 3.4, y - 3, 6.8, 2, "#9AD8EE"); F(x - 1.2, y - 2.6, 2.4, 1.7, "#6BB35A"); F(x - 0.8, y - 2.2, 0.5, 0.6, "#23232B"); F(x + 0.3, y - 2.2, 0.5, 0.6, "#23232B");
        F(x - 5.5, y - 1, 11, 1, "#C7CDD5"); F(x - 7.4, y, 14.8, 1.2, "#9AA3AD"); F(x - 5, y + 1.2, 10, 0.8, "#5F6B7A");
        for (int i = 0; i < 5; i++) F(x - 6 + i * 2.8, y + 0.2, 0.9, 0.8, (I(ms / 120) + i) % 3 == 0 ? "#F2C14E" : "#D9434B");
    }

    /// Three balloons carry him off; one after the other they burst.
    void Balloon(double ms)
    {
        string[] c = new[] { "#D9434B", "#F2C14E", "#5B8DEF" };
        int left = ms < 4300 ? 3 : ms < 4900 ? 2 : ms < 5500 ? 1 : 0;
        double k = Ease((ms - 500) / 1800), most = Min(13, Ceiling() - 27);
        double y = ms < 5500 ? k * most - (3 - left) * 1.6 : Max(0, k * most - 3.2 - 60 * ((ms - 5500) / 1000) * ((ms - 5500) / 1000));
        lift = Max(0, y + Sin(ms / 380) * 0.6 * k * (left > 0 ? 1 : 0)); slide = Sin(ms / 900) * 5 * k * (ms < 5500 ? 1 : 0.6);
        Hold(0, left > 0); Eyes(left == 3 ? (ms > 1200 ? "happy" : "open") : "wide"); LookAt(0, left < 3 ? -1 : 1);
        if (lift > 1) { int kick = I(ms / 260) % 2; Legs(kick, 0, 1 - kick, 0); }
        double hx = slide + side * 5, hy = -lift - 9;
        for (int i = 0; i < left; i++)
        {
            double at = ms / 500 + i * 2, bx = hx + (i - 1) * 4.4 + Sin(at) * 0.7, by = hy - 11 - (i == 1 ? 2.6 : 0);
            Line(hx, hy, bx, by + 2.8, 0.3, "#E3E6EA"); Ball(bx, by, 2.7, c[i]); F(bx - 1.5, by - 1.6, 0.8, 1, "#FFFFFF"); F(bx - 0.4, by + 2.5, 0.8, 0.6, c[i]);
        }
        for (int i = 0; i < 3; i++) if (Once(i + 1, 4300 + i * 600)) { for (int j = 0; j < 8; j++) Bit(hx + (1 - i) * 4.4, -hy + 11, Rand(-16, 16), Rand(-8, 14), 26, 500, 0.9, c[2 - i]); }
        if (ms > 5500 && y <= 0) { double l = Unit((ms - 6000) / 300); sy = 0.72 + 0.28 * l; sx = 2 - sy; Eyes("closed"); if (ms > 6500) Eyes("happy"); }
        if (Once(4, 6000)) Poof(slide, 2, 6);
    }

    /// Into the barrel, the fuse burns, and off he flies.
    void Cannon(double ms)
    {
        double far = Min(27, Reach() - 8), high = Min(22, Ceiling() - 14), boom = ms - 2700, k = Unit(boom / 1300);
        double into = Ease((ms - 300) / 700), shake = ms > 1100 && ms < 2700 ? Sin(ms / 20) * 0.25 : 0, kick = boom > 0 && boom < 400 ? Arc(boom / 400 * 0.5 + 0.5) * 2 : 0;
        if (ms < 1000) { lift = Arc(into) * 6 + into * 4; slide = -side * 3 * into; sx = 1 - 0.3 * into; sy = sx; if (ms < 300) LookAt(-side, 0); Left(0, true); Right(0, true); }
        else if (boom < 0) Vanish();
        else if (k < 1)
        {
            slide = side * (1 + (far - 1) * k); lift = 9 * (1 - k) + Arc(k) * high;
            Tilt(side * 720 * k); Left(0, true); Right(0, true);
            if (Each(ms, 60, 2700)) Puff(slide, Max(1, lift + 3), 0, 1, 600, 1.4, "#C9C4BA");
        }
        else
        {
            double t = ms - 4000, walk = Ease((t - 900) / 1300);
            slide = side * far * (1 - walk);
            if (t < 900) { sy = 0.66 + 0.34 * Unit(t / 300); sx = 2 - sy; Eyes(t < 400 ? "closed" : "happy"); if (t > 300) { Left(0, true); Right(0, true); } }
            else if (walk < 1) { Facing(-side); Feet(I(ms / 120)); lift = I(ms / 120) % 2 * 0.4; }
            else Eyes("happy");
        }
        if (ms > 5200) return;
        // The barrel points up to his open side.
        double off = ms > 4700 ? (ms - 4700) / 500 * 2 : 0;
        for (int i = 0; i < 12; i++) { double x = -6 + i * 0.85 - kick + shake, y = -3 - i * 0.75 + kick * 0.5; PBall(x, y + off, 2.6 - off - (i == 10 ? -0.5 : 0), i == 10 || i == 1 ? "#5F6B7A" : "#3A4252"); }
        PBall(-3.6 - kick, -2.2, 2.2 - off, "#8A5A3C"); PBall(-3.6 - kick, -2.2, 1 - off * 0.5, "#5E3B26");
        if (ms > 1100 && boom < 0) { double burn = (ms - 1100) / 1600; PLine(-8.4, -3, -10.5 + 2 * burn, -6 + 3 * burn, 0.4, "#D8D2C6"); P(-11 + 2.2 * burn, -6.6 + 3 * burn, 1.1, 1.1, I(ms / 50) % 2 == 0 ? "#FDE047" : "#F59E0B"); }
        if (Once(1, 2700)) { for (int i = 0; i < 12; i++) Puff(side * 4, 12, side * Rand(2, 20), Rand(0, 14), 900, Rand(1.5, 3.4), "#C9C4BA"); for (int i = 0; i < 8; i++) Bit(side * 5, 12, side * Rand(8, 30), Rand(4, 20), 20, 400, 1.1, "#F59E0B"); }
        if (Once(2, 4010)) Poof(side * far, 2, 8);
    }

    /// Mask and cape, one arm ahead, and a round through the air.
    void Hero(double ms)
    {
        string red = "#D9434B", dark = "#A52F38";
        double fly = Ease((ms - 1000) / 600) * (1 - Ease((ms - 5000) / 500)), a = (ms - 1300) / 3700 * 6.2832;
        bool air = ms > 1100 && ms < 5300;
        double r = Min(13, (Reach() - 10) / 2);
        slide = side * r * (1 - Cos(a)) * (ms > 1300 && ms < 5000 ? 1 : 0); lift = fly * (Min(13, Ceiling() - 18) + 3.5 * Sin(a * 2));
        double dir = Sin(a) > 0 || ms < 1300 || ms > 5000 ? side : -side;
        Without("hats face neck");
        double b = -lift, wind = Sin(ms / 90) * 0.7;
        Back();
        if (air) for (int i = 0; i < 11; i++) F(slide - dir * (3 + i) - 0.55, b - 7.6 + Sin(ms / 80 - i * 0.6) * 0.3 * i * 0.4 - i * 0.12, 1.15, 5.4 - i * 0.12, i % 4 == 3 ? dark : red);
        else for (int i = 0; i < 6; i++) F(slide - 5.4 + i * 1.8, b - 7.4, 1.85, 6 + Sin(ms / 170 + i) * 0.5, i % 2 == 0 ? red : dark);
        Fore();
        F(slide - 4, b - 7.5, 8, 2, "#23232B"); F(slide - 3.2, b - 7.1, 1.4, 1.2, "#FFFFFF"); F(slide + 1.8, b - 7.1, 1.4, 1.2, "#FFFFFF"); F(slide - 2.6 + dir * 0.3, b - 6.8, 0.6, 0.7, "#23232B"); F(slide + 2.2 + dir * 0.3, b - 6.8, 0.6, 0.7, "#23232B");
        F(slide - 1.4, b - 5, 2.8, 2, "#F2C14E"); F(slide - 0.8, b - 4.6, 1.6, 0.5, red); F(slide - 0.8, b - 4.6, 0.6, 1.2, red); F(slide - 0.8, b - 3.8, 1.6, 0.5, red);
        if (air) { if (dir > 0) { Right(-1, true); Left(1, false); } else { Left(-1, true); Right(1, false); } Legs(1, 1, 1, 1); }
        else if (ms <= 1100) { Left(0, false); Right(0, false); sy = ms > 800 ? 0.86 : 1 + wind * 0.01; }
        else { Hold(0, true); Other(0, false); }
        if (Once(1, 1120)) Poof(0, 2, 8);
        if (air && Each(ms, 110, 1100)) Bit(slide - dir * 6, lift + Rand(1, 7), -dir * 14, 0, 0, 260, Rand(1.5, 3.5), "#E3E6EA");
    }

    /// He digs until the spade hits wood.
    void Treasure(double ms)
    {
        int n = I(ms / 600);
        double k = ms % 600 / 600, hole = Min(1, ms / 3000), chest = Ease((ms - 3300) / 700), open = Ease((ms - 4300) / 300);
        bool digs = ms < 3300;
        P(7, -0.7 - hole * 0.2, 9, 0.9, "#5E3B26"); P(17 - hole, -1.8 * hole - 0.2, 4 + hole * 2, 1.8 * hole + 0.2, "#8A5A3C"); P(18 - hole, -3 * hole, 2.6 + hole, 1.4 * hole, "#9C6B45");
        if (digs)
        {
            double in_ = k < 0.5 ? Ease(k * 2) : 1 - Ease(k * 2 - 1);
            Hold(I(in_ + 0.5), false); Other(I(in_ + 0.5) - 1, false); LookAt(side, 1); sy = 1 - in_ * 0.08;
            PLine(5.4, -9 + in_ * 3, 9.4, -4 + in_ * 2.6, 0.7, "#D9A066"); P(8.4, -4.4 + in_ * 3, 2.6, 2.4, "#9AA3AD"); P(8.9, -2.1 + in_ * 3, 1.6, 0.8, "#9AA3AD");
            if (Each(ms, 600, 330)) for (int i = 0; i < 7; i++) Bit(side * 11, 1.5, side * Rand(6, 18), Rand(10, 22), 46, 800, Rand(0.7, 1.4), i % 2 == 0 ? "#8A5A3C" : "#6B4226");
            return;
        }
        double y = -5.6 * chest;
        if (Once(1, 3310)) Sign("bang", -0.6, 12, 0, 1, 700, 0.6, "#F2C14E");
        Eyes(ms < 4300 ? "wide" : "happy"); LookAt(side, 0.5);
        P(7.4, y + 1.6, 8.4, 4 * chest, "#8A5A3C"); P(7.4, y + 2.8, 8.4, 0.6, "#C99A2E"); P(8.4, y + 1.6, 0.8, 4 * chest, "#C99A2E"); P(14, y + 1.6, 0.8, 4 * chest, "#C99A2E");
        if (open > 0) { P(8, y + 0.4, 7.2, 1.4, "#FDE58A"); P(8.8, y - 0.5, 1.6, 1.2, "#F2C14E"); P(10.9, y - 0.9, 1.8, 1.5, "#F2C14E"); P(13, y - 0.4, 1.5, 1, "#F2C14E"); P(11.5, y - 0.6, 0.7, 0.7, "#E55381"); }
        P(7.4, y - 0.4 - 2.6 * open, 8.4, 2, "#6B4226"); P(7.4, y - 0.4 - 2.6 * open, 8.4, 0.5, "#C99A2E"); if (open < 0.5) P(11, y + 1, 1.2, 1.4, "#F2C14E");
        if (ms > 4300) { Left(0, true); Right(0, true); lift = Abs(Sin((ms - 4300) / 190)) * 2.2; if (Each(ms, 150, 4300)) Bit(side * Rand(8, 15), -y + 2, Rand(-7, 7), Rand(10, 20), 32, 800, 0.9, I(ms / 150) % 3 == 0 ? "#FFFFFF" : "#F2C14E"); }
    }

    /// A band about his brow; he is here, he is there, and a star flies.
    void Ninja(double ms)
    {
        double[] at = new[] { 0, 13, -4, 16, 0.0 };
        int n = ms < 900 ? 0 : ms < 1900 ? 1 : ms < 2900 ? 2 : ms < 3900 ? 3 : 4;
        double since = ms - (n == 0 ? 0 : 900 + (n - 1) * 1000), far = Min(1, (Reach() - 8) / 16), x = at[n] * far;
        bool there = n == 0 || since > 220;
        slide = side * x; if (!there) Vanish();
        Without("hats face");
        int dir = n == 1 || n == 3 ? -side : side;
        if (there)
        {
            double wind = Sin(ms / 110) * 0.5;
            F(slide - 4, -7.9, 8, 1, "#23232B"); F(slide - 4, -5.9, 8, 3.9, "#33333F"); F(slide - dir * 4 - (dir > 0 ? 3.4 : 0), -7.9 + wind * 0.4, 3.4, 0.7, "#D9434B"); F(slide - dir * 4 - (dir > 0 ? 2.8 : 0), -6.9 - wind * 0.4, 2.8, 0.6, "#D9434B"); F(slide - 4, -8.2, 8, 0.8, "#D9434B");
            LookAt(dir, 0); Left(0, false); Right(0, false);
            if (since > 350 && since < 700) { if (dir > 0) Right(-1, true); else Left(-1, true); }
            if (n == 4 && ms > 4600) { Eyes("happy"); Left(0, true); }
        }
        for (int i = 1; i < 4; i++)
        {
            double t = (ms - 900 - (i - 1) * 1000 - 480) / 420;
            if (t <= 0 || t >= 1) continue;
            int to = i == 2 ? side : -side;
            double sx0 = side * at[i] * far + to * (6 + 20 * t), a = ms / 30;
            if (sx0 * side < Reach() && sx0 * side > 1 - Aside()) for (int j = 0; j < 4; j++) F(sx0 + Cos(a + j * 1.571) * 1.1 - 0.45, -6.5 + Sin(a + j * 1.571) * 1.1 - 0.45, 0.9, 0.9, "#C7CDD5");
        }
        for (int i = 1; i < 5; i++) if (Once(i, 900 + (i - 1) * 1000)) { Poof(side * at[i - 1] * far, 4, 10); Poof(side * at[i] * far, 4, 10); }
    }

    /// A blade of light; what is shot at him goes back.
    void Saber(double ms)
    {
        double out_ = Ease((ms - 300) / 350) * (1 - Ease((ms - 5300) / 300));
        int n = I((ms - 1100) / 850);
        double t = (ms - 1100) % 850;
        bool fight = ms > 1100 && ms < 5300;
        double rest = -62 + Sin(ms / 300) * 5, hit = (n % 2 == 0 ? -20 : -95), a = !fight ? rest : t < 380 ? rest + (hit - rest) * Ease((t - 230) / 150) : hit + (rest - hit) * Ease((t - 480) / 300);
        double r = a * 3.14159 / 180, hx = 6, hy = -7.5, long_ = 12 * out_;
        Hold(0, a < -40); if (a >= -40) hy = -5;
        Eyes(fight && t > 330 && t < 480 ? "closed" : "open"); LookAt(side, 0);
        slide = fight && t > 300 && t < 480 ? -side * 0.7 : 0;
        if (Hatted() == false) { Back(); F(-5.2, -8.8, 10.4, 7.2, "#6B4F3A"); F(-4.4, -9.6, 8.8, 1, "#6B4F3A"); Fore(); }
        PLine(hx + Cos(r) * 1.4, hy + Sin(r) * 1.4, hx + Cos(r) * (1.4 + long_), hy + Sin(r) * (1.4 + long_), 1.3, "#7FE08A"); PLine(hx + Cos(r) * 1.6, hy + Sin(r) * 1.6, hx + Cos(r) * (1.2 + long_), hy + Sin(r) * (1.2 + long_), 0.5, "#F2FFF0");
        PLine(hx - Cos(r), hy - Sin(r), hx + Cos(r) * 1.3, hy + Sin(r) * 1.3, 1.1, "#5F6B7A");
        if (fight)
        {
            double far = Min(38, Reach()), k = t / 380, y = n % 2 == 0 ? -7.5 : -14, x = t < 380 ? far - (far - 12) * k : 12 + (far - 12) * ((t - 380) / 420), yy = t < 380 ? y : y - (t - 380) / 420 * (n % 3) * 4;
            if (x < far - 3) P(x, yy, 3.4, 0.7, t < 380 ? "#FF5A5F" : "#FFB0B3");
            if (Each(ms, 850, 1480)) for (int i = 0; i < 6; i++) Bit(side * 12, -y, Rand(-10, 14), Rand(-8, 10), 0, 260, 0.8, "#FFFFFF");
        }
        if (ms > 5600) Eyes("happy");
    }

    // ---- cosy

    /// A fire, a stick, and a marshmallow that must not burn.
    void Campfire(double ms)
    {
        Back();
        for (int i = 0; i < 7; i++) { double star = -14 - i * 5 % 9 - i; if (I(ms / 400 + i) % 6 != 0 && -star < Ceiling() - 1) P(-10 + i * 4.6, star, 0.6, 0.6, "#FFF0B8"); }
        Fore();
        for (int i = 0; i < 3; i++) P(10 + i * 2, -1.6 + (i % 2) * 0.4, 3.6, 1.2, i % 2 == 0 ? "#6B4226" : "#8A5A3C");
        for (int i = 0; i < 7; i++)
        {
            double tall = (4.6 - Abs(i - 3) * 1.1) * (1 + 0.22 * Sin(ms / 90 + i * 2));
            P(10.2 + i, -1.4 - tall, 1.05, tall, "#EF4444"); if (i > 0 && i < 6) P(10.2 + i, -1.4 - tall * 0.66, 1.05, tall * 0.66, "#F59E0B"); if (i > 1 && i < 5) P(10.2 + i, -1.4 - tall * 0.36, 1.05, tall * 0.36, "#FDE047");
        }
        bool eat = ms > 5600;
        double k = Ease((ms - 5300) / 400), done = Unit((ms - 1200) / 3600), gone = ms > 6300 ? 1 : 0;
        string c = done < 0.35 ? "#FBF7EF" : done < 0.7 ? "#F0D2A0" : "#C98A4B";
        double x = 13.4 - 12 * k, y = -8.2 + Sin(ms / 500) * 0.4 + 3.2 * k;
        Hold(0, !eat); LookAt(side, eat ? 0.6 : 0.5);
        if (ms < 6900) PLine(5.6, eat ? -5 : -7.6, x, y, 0.5, "#8A5A3C");
        if (gone == 0) { P(x - 1.1, y - 1.1, 2.4, 2.1, c); P(x - 1.1, y - 1.1, 2.4, 0.5, "#FFFFFF"); }
        if (ms > 6250) { Eyes("happy"); Mouth(I(ms / 130) % 2 == 0 ? 1.2 : 0.5); } else if (eat) Mouth(1.8); else Eyes(I(ms / 1700) % 3 == 2 ? "happy" : "open");
        if (Each(ms, 240, 0)) Bit(side * Rand(11, 16), 6, Rand(-2, 2), Rand(6, 12), 0, 800, 0.5, "#F59E0B");
        if (Once(1, 7000)) Sign("heart", -1.5, 11, 0, 7, 900, 0.5, "#E55381");
    }

    /// His own little cloud; then the umbrella, and then the rainbow.
    void Rain(double ms)
    {
        double come = Ease(ms / 900), go = Ease((ms - 5100) / 700), y = -Min(21, Ceiling() - 4), x = 14 * (1 - come) + 16 * go;
        bool wet = ms > 900 && ms < 5100, open = ms > 2600 && ms < 5500, grey = ms < 5100;
        double spread = Ease((ms - 2600) / 260) * (1 - Ease((ms - 5300) / 200)), roof = -Head() - 3.5;
        if (ms > 5300)
        {
            string[] bow = new[] { "#D9434B", "#F08A3C", "#F2C14E", "#6BB35A", "#5B8DEF", "#9B7BE0" };
            double k = Unit((ms - 5300) / 600), wide = Min(17, Aside() - 0.5);
            Back();
            for (int i = 0; i < 6; i++) for (int j = 0; j < 18 * k; j++) { double a = 3.14159 - j * 0.1848, r = wide - i * 0.9, a2 = a - 0.1848; Line(Cos(a) * r, -Sin(a) * r, Cos(a2) * r, -Sin(a2) * r, 0.9, bow[i]); }
            Fore();
        }
        if (wet)
            for (int i = 0; i < 9; i++)
            {
                double k = (ms / 520 + i * 0.37) % 1, dx = -6.4 + i * 1.6, end = open && Abs(dx) < 7 ? roof - 1 : 0, yy = y + 2 + k * (end - y - 2);
                P(x + dx, yy, 0.5, 1.5, "#7CC6F2");
            }
        if (spread > 0)
        {
            double w = 9 * spread;
            P(5, roof + 1, 0.6, -roof - 8, "#8A5A3C");
            for (int i = 0; i < 4; i++) F(-w * (0.35 + i * 0.22) + 1 * side, roof - 2.6 + i, w * 2 * (0.35 + i * 0.22), 1.05, i % 2 == 0 ? "#D9434B" : "#F4EFE6");
        }
        if (come < 1 || go < 1)
        {
            string c = grey ? "#8C939D" : "#D5DAE0";
            P(x - 7, y - 1, 14, 3, c); P(x - 4.6, y - 3, 6, 2.2, c); P(x + 0.4, y - 2.2, 4.6, 1.6, c); P(x - 7, y + 1.4, 14, 0.7, grey ? "#6D7785" : "#B9BFC8");
        }
        if (ms < 900) LookAt(side, -1);
        else if (ms < 2600) { Eyes("sad"); Sink(1); Left(1, false); Right(1, false); }
        else if (ms < 5300) { Hold(0, true); Eyes("happy"); }
        else { Eyes("happy"); LookAt(0, -1); Left(0, true); Right(0, true); }
        if (wet && Each(ms, 130, 900)) Bit(side * x + Rand(-7, 7), open ? -roof + 1.5 : 1, Rand(-5, 5), Rand(3, 7), 30, 300, 0.5, "#BFE6FA");
    }

    /// Three balls, a carrot and a hat.
    void Snowman(double ms)
    {
        double[] size = new[] { 3.6, 2.7, 2 };
        double at = 13, y = 0;
        Back();
        for (int i = 0; i < 12; i++) { double k = (ms / 3600 + i * 0.283) % 1; P(-9 + (i * 17 % 37) + Sin(ms / 500 + i) * 1.2, -Min(34, Ceiling() - 2) * (1 - k), 0.8, 0.8, "#FFFFFF"); }
        Fore();
        int n = I(ms / 1300);
        for (int i = 0; i < 3; i++)
        {
            double t = (ms - i * 1300) / 1000;
            if (t <= 0) break;
            double grow = Unit(t * 1.4), r = Max(0.8, size[i] * grow), up = Ease((t - 0.72) / 0.28), yy = -r - y * up, x = 7 + (at - 7) * Unit(t / 0.72);
            if (i == 0) up = 1;
            PBall(x, yy, r, "#F7FAFC"); P(x - r * 0.7, yy + r * 0.45, r * 1.4, r * 0.3, "#D5E3EC");
            y = y + 2 * size[i] - 0.8;
        }
        bool face = ms > 4200;
        if (n < 3) { Hold(I(ms / 130) % 2, false); Other(I(ms / 130) % 2, false); LookAt(side, 0.6); slide = side * 1.5 * Arc(ms % 1300 / 1000); }
        double head = -2 * size[0] - 2 * size[1] + 1.6 - size[2];
        if (face)
        {
            P(at - 1.3, head - 0.7, 0.7, 0.7, "#23232B"); P(at + 0.5, head - 0.7, 0.7, 0.7, "#23232B");
            P(at - 0.4, head + 0.1, 0.8, 0.7, "#F08A3C"); P(at - 2, head + 0.2, 1.7, 0.5, "#F08A3C");
            for (int i = 0; i < 3; i++) P(at - 0.35, head + 3 + i * 1.5, 0.7, 0.7, "#23232B");
        }
        if (ms > 4800) { double d = (1 - Ease((ms - 4800) / 300)) * 6; P(at - 2.6, head - 2.5 - d, 5.2, 0.8, "#2B2B33"); P(at - 1.7, head - 5 - d, 3.4, 2.6, "#2B2B33"); P(at - 1.7, head - 3.2 - d, 3.4, 0.7, "#D9434B"); }
        if (ms > 5100) { P(at - 2.3, head + 1.5, 4.6, 0.9, "#3E7CB1"); P(at + 0.9, head + 2.2, 1, 2.2, "#3E7CB1"); Eyes("happy"); Hop(ms - 5100, 2.6); Left(0, true); Right(0, true); }
        if (Once(1, 5300)) Sign("heart", side * at - 1.5, 17, 0, 6, 1100, 0.5, "#E55381");
    }

    /// Water, patience, and there it is.
    void Garden(double ms)
    {
        double grow = Ease((ms - 2400) / 2000), bloom = Ease((ms - 4400) / 500), x = 12.5, tall = 9.5 * grow;
        bool water = ms > 700 && ms < 3000;
        P(8, -1, 9, 1, "#6B4226"); P(8.6, -1.5, 7.8, 0.6, "#8A5A3C");
        if (tall > 0.2)
        {
            double sway = Sin(ms / 420) * 0.5 * grow;
            PLine(x, -1.4, x + sway, -1.4 - tall, 0.7, "#4A8A3F");
            if (grow > 0.4) { P(x - 2.6 * grow, -4.2, 2.6 * grow, 1, "#6BB35A"); P(x + 0.3, -5.8, 2.6 * grow, 1, "#6BB35A"); }
            double fx = x + sway, fy = -1.6 - tall;
            if (bloom > 0)
            {
                for (int i = 0; i < 6; i++) PBall(fx + Cos(i * 1.047 + ms / 2600) * 2.1 * bloom, fy + Sin(i * 1.047 + ms / 2600) * 2.1 * bloom, 1.2 * bloom + 0.3, i % 2 == 0 ? "#E87FB0" : "#F29CC4");
                PBall(fx, fy, 1.3, "#F2C14E");
            }
            else PBall(fx, fy, 0.9, "#6BB35A");
        }
        if (ms < 3200)
        {
            double tip = water ? 0.55 : 0;
            Hold(0, true); LookAt(side, 0.6);
            P(5.6, -10.6, 3.6, 3, "#3FB8AF"); P(5.6, -10.6, 3.6, 0.6, "#2E8C8C"); PLine(9.2, -9 + tip, 11, -10.6 + 2 * tip, 0.7, "#3FB8AF"); P(10.6, -11.2 + 2 * tip, 1.3, 1, "#2E8C8C"); P(4.4, -10, 1.3, 0.6, "#2E8C8C"); P(4.4, -10, 0.6, 2, "#2E8C8C");
            if (water) for (int i = 0; i < 6; i++) { double k = (ms / 420 + i * 0.27) % 1; P(11.4 + i % 3 * 0.9, -9.4 + k * 8, 0.45, 1, "#7CC6F2"); }
        }
        else if (ms < 4400) { LookAt(side, 0); Eyes("wide"); }
        else { Eyes("happy"); LookAt(side, 0); sy = 1 + 0.03 * Sin(ms / 120); if (ms > 5000) { Left(0, true); Right(0, true); } }
        if (ms > 5000)
        {
            double a = (ms - 5000) / 500, bx = x + Cos(a) * 5 + 3 * (1 - Unit((ms - 5000) / 900)), by = -14 + Sin(a * 1.7) * 2, flap = I(ms / 90) % 2 == 0 ? 1.6 : 0.7;
            P(bx - flap, by - 0.8, flap, 1.8, "#5B8DEF"); P(bx + 0.4, by - 0.8, flap, 1.8, "#5B8DEF"); P(bx, by - 0.6, 0.45, 1.7, "#23232B");
        }
        if (Once(1, 4500)) Sign("heart", -1.5, 11, 0, 7, 1100, 0.5, "#E55381");
    }

    /// A breeze, a long line, and the kite pulls.
    void Kite(double ms)
    {
        double up = Ease((ms - 300) / 1500) * (1 - 0.75 * Ease((ms - 6300) / 900)), a = ms / 620, far = Min(25, Reach() - 7), high = Min(31, Ceiling() - 5);
        double x = 8 + (far - 8) * up + Sin(a) * 3 * up, y = -10 - (high - 11) * up + Cos(a * 1.6) * 2 * up, pull = ms > 3600 && ms < 5400 ? Arc((ms - 3600) / 1800) : 0;
        lift = pull * 3.4 + (pull > 0 ? Sin(ms / 130) * 0.4 : 0); slide = side * pull * 2;
        if (pull > 0.1) { Eyes("wide"); int kick = I(ms / 120) % 2; Legs(kick, 1 - kick, kick, 1 - kick); } else Eyes(ms > 2200 ? "happy" : "open");
        Hold(-1, true); LookAt(side, -1);
        double hx = 5.4 + slide * side, hy = -9.4 - lift;
        PLine(hx, hy, hx + (x - hx) * 0.5, hy + (y - hy) * 0.5 + 1.8, 0.3, "#E3E6EA"); PLine(hx + (x - hx) * 0.5, hy + (y - hy) * 0.5 + 1.8, x, y, 0.3, "#E3E6EA");
        for (int i = 0; i < 7; i++) { double w = i < 4 ? 0.9 + i * 1.5 : 5.4 - (i - 3) * 1.6; P(x - w / 2, y - 4 + i, w / 2, 1.05, i < 4 ? "#D9434B" : "#F2C14E"); P(x, y - 4 + i, w / 2, 1.05, i < 4 ? "#F2C14E" : "#5B8DEF"); }
        for (int i = 0; i < 6; i++) { double tx = x - 0.6 - i * 1.1 + Sin(ms / 150 - i * 0.9) * 0.8, ty = y + 3.2 + i * 1.3; P(tx, ty, 0.5, 1.2, "#E3E6EA"); if (i % 2 == 1) P(tx - 0.8, ty, 2, 0.8, i % 4 == 1 ? "#E55381" : "#6BB35A"); }
    }

    /// Big ones, small ones, and one that he sits in.
    void Bubbles(double ms)
    {
        bool blow = ms % 1500 < 800 && ms < 4800;
        Hold(0, true); LookAt(side, ms < 4800 ? 0 : -1);
        if (ms < 4900) { PLine(5.4, -8, 7.2, -6.4, 0.5, "#E87FB0"); P(6.6, -7.6, 2, 0.4, "#E87FB0"); P(6.6, -5.6, 2, 0.4, "#E87FB0"); P(6.3, -7.4, 0.4, 2, "#E87FB0"); P(8.4, -7.4, 0.4, 2, "#E87FB0"); }
        if (blow) { Mouth(0.9); sy = 0.97; Hold(-1, false); } else Eyes("happy");
        for (int i = 0; i < 12; i++)
        {
            double t = (ms - 300 - i * 390) / (2300 + i * 7 % 5 * 220);
            if (t <= 0) continue;
            double r = (1 + i * 5 % 4 * 0.55) * Unit(t * 6), x = 8 + i * 3 % 7 * 1.9 * t + t * 6 + Sin(ms / 400 + i) * 1.3, y = -6.5 - t * (Min(27, Ceiling() - 8) - i % 3 * 4);
            if (t >= 1)
            {
                // It burst: four drops.
                if (t < 1.06) for (int j = 0; j < 4; j++) P(x + Cos(j * 1.57 + 0.7) * (r + 1), y + Sin(j * 1.57 + 0.7) * (r + 1), 0.5, 0.5, "#E6F5FC");
                continue;
            }
            Ring(side * x, y, r, i % 3 == 0 ? "#F2B6D4" : i % 3 == 1 ? "#A9DCF5" : "#CDBDF5");
            F(side * x - r * 0.5, y - r * 0.6, 0.6, 0.6, "#FFFFFF");
        }
        if (ms > 4900) { double k = Ease((ms - 4900) / 500), y = ms < 6600 ? Ease((ms - 5300) / 900) * 5 : 0; lift = y + Sin(ms / 300) * 0.4; Left(0, true); Right(0, true); Eyes("happy"); if (ms < 6600) { Ring(0, -5 - lift, 8.6 * k, "#A9DCF5"); F(-4.5, -10.6 - lift, 1.4, 0.8, "#FFFFFF"); } }
        if (Once(1, 6600)) for (int i = 0; i < 10; i++) Bit(Cos(i * 0.628) * 8, 8 + Sin(i * 0.628) * 7, Cos(i * 0.628) * 14, Sin(i * 0.628) * 14, 20, 420, 0.7, "#E6F5FC");
    }

    /// A circle that is only an edge.
    void Ring(double x, double y, double r, string c)
    {
        int n = I(Max(8, r * 6));
        double q = r < 2 ? 0.45 : 0.7;
        for (int i = 0; i < n; i++) F(x + Cos(i * 6.2832 / n) * r - q / 2, y + Sin(i * 6.2832 / n) * r - q / 2, q, q, c);
    }

    /// Hair in place, a smile, and the flash.
    void Selfie(double ms)
    {
        int n = I(ms / 1150);
        double t = ms % 1150;
        bool flash = ms < 3450 && t > 780 && t < 880;
        Hold(0, true); LookAt(side * 0.7, -0.5);
        if (n < 3) { PLine(5.4, -8.4, 9.6, -12.4, 0.5, "#5F6B7A"); P(9, -15.4, 2.4, 4, "#50505C"); P(9.3, -15, 1.8, 3.1, "#9AD8EE"); }
        if (n == 0) { Eyes("happy"); Other(0, false); }
        else if (n == 1) { Wink(-side); Mouth(1); Other(0, true); }
        else if (n == 2) { Eyes("closed"); Mouth(1.4); Other(-1, true); sy = 1.05; }
        else
        {
            // And there is the picture.
            double k = Ease((ms - 3450) / 400), x = 12;
            Eyes("happy"); LookAt(side, 0); Hold(0, false);
            P(x - 4, -14 + 2 * (1 - k), 8 * k, 9 * k, "#FFFFFF"); if (k > 0.95) { P(x - 3.4, -13.4, 6.8, 6, "#9AD8EE"); P(x - 2, -11, 4, 2.6, Sprite.Body); P(x - 2.8, -10.2, 5.6, 0.9, Sprite.Body); P(x - 1.6, -10.6, 0.6, 0.6, Sprite.Eye); P(x + 1, -10.6, 0.6, 0.6, Sprite.Eye); P(x - 2, -8.5, 0.6, 1.1, Sprite.Body); P(x + 1.4, -8.5, 0.6, 1.1, Sprite.Body); }
        }
        if (flash) { Back(); Ball(side * 10, -14.6, 5, "#FFF9E0"); Fore(); PBall(10.2, -16, 1.4, "#FFFFFF"); for (int i = 0; i < 8; i++) P(10.2 + Cos(i * 0.785) * 5 - 0.4, -16 + Sin(i * 0.785) * 5 - 0.4, 0.8, 0.8, "#FFFFFF"); }
    }

    /// What is in it? Somebody small.
    void Gift(double ms)
    {
        double shake = ms < 1700 && ms > 500 ? Sin(ms / 45) * 0.6 : 0, off = Ease((ms - 2000) / 300), pop = (ms - 2100) / 500, x = 12 + shake;
        double bounce = ms > 2100 ? (pop < 1 ? Arc(pop * 0.5) * 1.5 : 1 + 0.18 * Sin((ms - 2600) / 110) * Max(0, 1 - (ms - 2600) / 1500)) : 0;
        Back();
        if (ms > 2100)
        {
            double y = -6.2 - 4.4 * bounce;
            for (int i = 0; i < 5; i++) P(x - 1.2 + (i % 2) * 0.6, y + i * (-5 - y) / 5, 2, 0.5, "#9AA3AD");
            Mini(side * x, y, 0.62, "#F2C14E", "happy", I(ms / 170) % 2 == 0 ? 1 : 2, 2);
        }
        Fore();
        P(x - 4, -6, 8, 6, "#5B8DEF"); P(x - 0.7, -6, 1.4, 6, "#F2C14E"); P(x - 4, -3.6, 8, 1.2, "#F2C14E");
        double ly = -7.4 - 12 * Arc(off * 0.5) * (off > 0 ? 1 : 0), lx = x + 6 * off;
        if (ms < 2900) { double fall = ms > 2300 ? ((ms - 2300) / 600) * ((ms - 2300) / 600) * 16 : 0; P(lx - 4.6, Min(-1.4, ly + fall), 9.2, 1.5, "#3C5FB0"); P(lx - 2.4, Min(-2.8, ly - 1.4 + fall), 2, 1.5, "#F2C14E"); P(lx + 0.4, Min(-2.8, ly - 1.4 + fall), 2, 1.5, "#F2C14E"); }
        LookAt(side, ms < 2100 ? 0.3 : -0.3);
        if (ms > 500 && ms < 1700) { Hold(I(ms / 90) % 2, false); Eyes("happy"); }
        else if (ms > 2100 && ms < 2900) { Eyes("wide"); Left(0, true); Right(0, true); lift = Arc((ms - 2100) / 420) * 4; }
        else if (ms >= 2900) { Eyes("happy"); Hold(I(ms / 170) % 2 - 1, true); sy = 1 + 0.03 * Sin(ms / 120); }
        if (Once(1, 2120)) for (int i = 0; i < 9; i++) Bit(side * 12, 7, Rand(-14, 14), Rand(10, 24), 34, 900, 0.9, Pick(Confetti));
        if (Once(2, 3300)) Sign("heart", side * 5, 12, 0, 6, 1100, 0.5, "#E55381");
    }

    /// Candles, a wish, and one long breath.
    void Cake(double ms)
    {
        bool lit = ms < 3100;
        double x = 13;
        P(x - 7, -0.8, 14, 0.8, "#C7CDD5"); P(x - 6, -4.6, 12, 3.9, "#F7D9B0"); P(x - 6, -2.8, 12, 0.8, "#E87FB0"); P(x - 6, -5.4, 12, 1.4, "#FBE9F1");
        for (int i = 0; i < 6; i++) P(x - 6 + i * 2, -4.1, 1.2, 0.5 + i * 5 % 3 * 0.4, "#FBE9F1");
        P(x - 4, -8.2, 8, 2.9, "#F7D9B0"); P(x - 4, -8.8, 8, 1.2, "#FBE9F1");
        for (int i = 0; i < 4; i++) P(x - 3.6 + i * 2.2, -7.7, 1, 0.5 + i % 2 * 0.5, "#FBE9F1");
        string[] c = new[] { "#5B8DEF", "#F2C14E", "#6BB35A" };
        for (int i = 0; i < 3; i++)
        {
            double cx = x - 2.6 + i * 2.3;
            P(cx, -11.4, 0.7, 2.7, c[i]);
            if (lit) { P(cx - 0.1, -13 + Sin(ms / 70 + i * 2) * 0.2, 0.9, 1.5, "#F59E0B"); P(cx + 0.1, -12.5, 0.5, 0.9, "#FDE047"); }
        }
        if (ms < 1500) { Eyes("happy"); Left(0, true); Right(0, true); Hop(ms, 2); }
        else if (ms < 2300) { Eyes("closed"); Left(0, false); Right(0, false); sy = 1 + 0.1 * Ease((ms - 1900) / 400); }
        else if (ms < 3300) { Eyes("closed"); Mouth(1); LookAt(side, 0); slide = side * 1.2; sy = 1.1 - 0.16 * Unit((ms - 2300) / 900); if (Each(ms, 80, 2300)) Puff(side * 6, 7, side * Rand(12, 22), Rand(2, 6), 500, 1, "#E3E6EA"); }
        else { Eyes("happy"); Hop(ms - 3300, 3); Left(0, true); Right(0, true); }
        if (ms > 3100 && ms < 4300 && Each(ms, 150, 3100)) Puff(side * (x - 2.3 + I(ms / 150) % 3 * 2.3), 12, 0, 4, 900, 0.8, "#9AA3AD");
        if (Once(1, 3350)) Burst(world.Birthday ? 34 : 10);
        if (Once(2, 4200) || Once(3, 5000)) Sign("heart", Rand(-5, 3), 12, 0, 7, 1100, 0.6, "#E55381");
    }

    /// Three scoops; the top one has plans of its own.
    void Icecream(double ms)
    {
        string[] c = new[] { "#F2C9D8", "#8A5A3C", "#CFE8B8" };
        int left = ms < 3200 ? 3 : ms < 4700 ? 2 : ms < 5600 ? 1 : 0;
        bool lick = ms < 2600 && ms % 1100 > 500 || ms > 4400 && ms < 5900 && ms % 500 > 200;
        double x = lick ? 3 : 6.4, y = lick ? -4.4 : -7.6;
        Hold(lick ? -1 : 0, !lick); LookAt(side, 0);
        for (int i = 0; i < 4; i++) P(x - 1.4 + i * 0.35, y + 0.2 + i * 0.9, 2.8 - i * 0.7, 0.95, i % 2 == 0 ? "#D9A066" : "#C98A4B");
        for (int i = 0; i < left; i++) PBall(x + (i == 2 && ms > 2600 ? Ease((ms - 2600) / 600) * 2 : 0), y - 1 - i * 2, 1.55, c[i]);
        if (left == 3) P(x - 0.4 + (ms > 2600 ? Ease((ms - 2600) / 600) * 2 : 0), y - 7.2, 0.9, 0.9, "#D9434B");
        if (ms >= 3200)
        {
            double t = (ms - 3200) / 380;
            if (t < 1) PBall(8.4 + t, -12 + 10.6 * t * t, 1.5, c[2]); else { P(6.8, -0.8, 5, 0.8, c[2]); P(7.8, -1.5, 3, 0.8, c[2]); P(9.4, -2, 0.9, 0.9, "#D9434B"); }
        }
        if (ms > 2600 && ms < 3300) Eyes("wide"); else if (ms >= 3300 && ms < 4400) { Eyes("sad"); LookAt(side, 1); } else if (lick) { Eyes("closed"); Mouth(0.9); } else Eyes("happy");
        if (ms > 5900) { Mouth(I(ms / 130) % 2 == 0 ? 1.1 : 0.5); if (Once(1, 5950)) Sign("heart", -1.5, 11, 0, 7, 1000, 0.5, "#E55381"); }
    }

    /// A book so good that he forgets to blink.
    void Read(double ms)
    {
        double page = ms % 1700, turn = page > 1250 ? (page - 1250) / 450 : 0;
        bool wow = ms > 5100 && ms < 6400;
        Sink(1);
        if (!Wear.Is("glasses") && !Wear.Is("shades"))
        {
            double e = -6.2;
            for (int i = 0; i < 2; i++) { double a = i == 0 ? -3 : 2; F(a - 0.8, e - 0.7, 2.6, 0.35, Sprite.Eye); F(a - 0.8, e + 1.2, 2.6, 0.35, Sprite.Eye); F(a - 0.8, e - 0.7, 0.35, 2.2, Sprite.Eye); F(a + 1.45, e - 0.7, 0.35, 2.2, Sprite.Eye); }
            F(-1.2, e + 0.1, 2.4, 0.35, Sprite.Eye);
        }
        LookAt(page < 1250 ? -1 + page % 420 / 210 : 0, 1); Eyes(wow ? "wide" : "open");
        Left(1, false); Right(1, false);
        F(-6.4, -4.8, 12.8, 4.4, "#8E2026"); F(-5.9, -4.6, 5.7, 3.7, "#FBF7EF"); F(0.2, -4.6, 5.7, 3.7, "#FBF7EF"); F(-0.25, -4.8, 0.5, 4.4, "#C9C2B4");
        for (int i = 0; i < 3; i++) { F(-5.2, -4 + i, 4.2 - i * 0.7, 0.35, "#9A948A"); F(0.9, -4 + i, 3.4 + i * 0.3, 0.35, "#9A948A"); }
        if (turn > 0) { double w = 5.7 * Cos(turn * 3.14159); F(w > 0 ? 0.2 : w - 0.2, -4.8 - Arc(turn) * 1.3, Abs(w), 3.8, "#FFFFFF"); }
        if (wow) { lift = Arc((ms - 5100) / 300) * 1.5; if (Once(1, 5110)) Sign("bang", -0.6, 12, 0, 1, 900, 0.6, "#F2C14E"); }
        if (ms > 6400) Eyes("happy");
        F(-6.9, -2.6, 1.6, 1.8, Sprite.Near); F(5.3, -2.6, 1.6, 1.8, Sprite.Near);
    }

    /// Night behind him, his eye at the glass, and then a wish.
    void Stars(double ms)
    {
        double on = Unit(ms / 500) * Unit((7200 - ms) / 400), high = Min(36, Ceiling() - 1);
        Back();
        for (int i = 0; i < 20; i++)
        {
            double x = -10 + i * 13 % 45, y = 9 + i * 11 % 27;
            if (y > high || I(ms / 260 + i * 3) % 7 == 0) continue;
            double q = (i % 5 == 0 ? 1.1 : 0.65) * on; P(x, -y, q, q, i % 4 == 0 ? "#FFF0B8" : "#FFFFFF");
        }
        PBall(27, -high + 5, 3, "#F7E9A8");
        double shoot = (ms - 3700) / 650;
        if (shoot > 0 && shoot < 1) for (int i = 0; i < 7; i++) P(22 - 30 * shoot + i * 1.2, -high + 3 + 9 * shoot - i * 0.36, 1.2, 0.8 - i * 0.09, i == 0 ? "#FFFFFF" : "#FFF0B8");
        Fore();
        if (ms < 4800)
        {
            PLine(5, -6.6, 13, -12.4, 1.7, "#3C5FB0"); PLine(11.6, -11.4, 13.6, -12.9, 2.4, "#C7CDD5"); P(4.4, -7.2, 1.3, 1.3, "#C7CDD5");
            P(8.6, -8, 0.7, 2, "#5F6B7A"); PLine(9, -6.4, 6.6, 0, 0.5, "#5F6B7A"); PLine(9, -6.4, 11.4, 0, 0.5, "#5F6B7A"); P(8.8, -6.4, 0.5, 6.4, "#5F6B7A");
        }
        if (ms < 3600) { Wink(-side); LookAt(side, -0.5); Hold(0, false); }
        else if (ms < 4800) { Eyes("wide"); LookAt(0, -1); Left(0, true); Right(0, true); }
        else { Eyes("closed"); LookAt(0, 0); sy = 1 + 0.03 * Sin(ms / 300); if (Once(1, 5300)) Sign("heart", -1.5, 11, 0, 5, 1600, 0.6, "#E55381"); }
    }
}
