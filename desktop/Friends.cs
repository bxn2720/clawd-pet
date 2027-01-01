// Who comes along with him: sixteen small companions and the person's own Minecraft figure, up to three at a time. They walk or fly
// after him, sit down when nothing goes on, and hop when he shows something. Written in the
// words of Stage.cs, because twin.pl makes the app's hooks/more.js out of this file, too.
using System;
using System.Collections.Generic;

partial class Pet
{
    /// Each in two pictures, looking to the right: the letters are the colours of Stage.cs.
    string[] Creature(string id, int step)
    {
        bool one = step % 2 == 0;
        if (id == "ladybug") return one
            ? new[] { "..RRRR...", ".RKRRKRs.", "RRRRKRssW", "RKRRRRsss", ".s.s.s..." }
            : new[] { "..RRRR...", ".RKRRKRs.", "RRRRKRssW", "RKRRRRsss", "..s.s.s.." };
        if (id == "beetle") return one
            ? new[] { "........K", "..GGGG..K", ".GCCGGgK.", "GGCGGggKW", "gGGGgggKK", ".K.K.K..." }
            : new[] { "........K", "..GGGG..K", ".GCCGGgK.", "GGCGGggKW", "gGGGgggKK", "..K.K.K.." };
        if (id == "bee") return one
            ? new[] { ".CC.CC...", "..CCCC.K.", ".YKYKYYK.", "KYKYKYWK.", ".YKYKYYY." }
            : new[] { ".........", "CCCCC..K.", ".YKYKYYK.", "KYKYKYWK.", ".YKYKYYY." };
        if (id == "butterfly") return one
            ? new[] { ".BB.K.BB.", "BCBBKBBCB", ".BBBKBBB.", "..VBKBV..", ".VPV.VPV." }
            : new[] { "....K....", "..BBKBB..", "..CBKBC..", "..VBKBV..", "...PKP..." };
        if (id == "firefly") return one
            ? new[] { "..SS.....", "...SSS...", ".nnKKKKr.", "YYnnKKKrW", "YY.n.K.r." }
            : new[] { ".........", ".SSSSS...", ".nnKKKKr.", "YYnnKKKrW", "YY.n.K.r." };
        if (id == "snail") return one
            ? new[] { "..PPP...T.", ".PpppP..T.", "PpPPpP.TTT", "PppPPP.TKT", ".PPPPTTTT.", ".TTTTTTT.." }
            : new[] { "..PPP...T.", ".PpppP..T.", "PpPPpP.TTT", "PppPPP.TKT", ".PPPPTTTT.", "TTTTTTTT.." };
        if (id == "caterpillar") return one
            ? new[] { ".........K.", ".GG.gg.GGG.", "GGGGggGGGKG", "GGGGggGGGGG", ".K.K.K.K..." }
            : new[] { "....gg...K.", "...Gggg.GG.", ".GGG..GGGKG", "GGG....GGGG", ".K......K.." };
        if (id == "frog") return one
            ? new[] { "..WK.WK.", ".GGGGGGG", "GGGGGGGG", "GgGRRRRG", "GGgGGGG.", "GGG..GG." }
            : new[] { "..WK.WK.", ".GGGGGGG", "GGGGGGGG", "GgGRRRRG", ".GGGGGG.", "GG....G." };
        if (id == "cat") return one
            ? new[] { "s.....S.S.", "S.....SSS.", ".SSsSsSKSP", ".SSSSSSSS.", ".S.S..S.S." }
            : new[] { "......S.S.", "s.....SSS.", "SSSsSsSKSP", ".SSSSSSSS.", "..S.S.S.S." };
        if (id == "hedgehog") return one
            ? new[] { "..nNnNn...", ".nNnNnNn..", "nNnNnNnTT.", "NnNnNnTKTT", ".TTTTTTTTK", "..T.T.T..." }
            : new[] { "..nNnNn...", ".nNnNnNn..", "nNnNnNnTT.", "NnNnNnTKTT", ".TTTTTTTTK", "...T.T.T.." };
        if (id == "penguin") return one
            ? new[] { "..bbbb.", "..bWKWO", ".bbWWW.", "bbWWWWb", ".bWWWW.", "..O.O.." }
            : new[] { "..bbbb.", "..bWKWO", "bbbWWWb", ".bWWWW.", ".bWWWW.", "...O.O." };
        if (id == "mouse") return one
            ? new[] { "......PP..", "..LLLLPP..", ".LLLLLLKL.", "PLLLLLLLLP", "..P.P.P..." }
            : new[] { "......PP..", "P.LLLLPP..", "PLLLLLLKL.", ".LLLLLLLLP", "...P.P.P.." };
        if (id == "slime") return one
            ? new[] { "..GGGG..", ".GWGGGG.", ".GGKGKG.", "GGGGGGGG", "gGGGGGGg" }
            : new[] { "........", ".GGGGGG.", "GWGGKGKG", "GGGGGGGG", "gGGGGGGg" };
        if (id == "bat") return one
            ? new[] { "V..v.v..V", "VV.vvv.VV", "VVvWvWvVV", ".VvvvvvV.", "...v.v..." }
            : new[] { "...v.v...", "...vvv...", ".VvWvWvV.", "VVvvvvvVV", "VV.v.v.VV" };
        return one
            ? new[] { "..YYYY.", "..YYKYO", "Y.YYYYO", "YYyyYY.", ".YYYYY.", "..O.O.." }
            : new[] { "..YYYY.", "..YYKYO", "Y.YYYYO", "YYyyYY.", ".YYYYY.", "...O.O." };
    }

    /// One of them with his feet at `x` and `y`, looking to the right where `face` is 1.
    void Companion(string id, double x, double y, int face, int step)
    {
        if (id == "mini") Mini(x, y, 0.5, Sprite.Body, "open", step % 2 == 0 ? 0 : 1, step > 1 ? 2 : step);
        else if (id == "skin") Figure(x, y, face, step);
        else Art(Creature(id, step), x, y, 2 / 3.0, face < 0);
    }

    bool Winged(string id) { return id == "bee" || id == "butterfly" || id == "firefly" || id == "bat"; }

    /// Where companion number `i` is by now, and what it does there.
    void Follow(Friend f, int i, double ms)
    {
        double away = 11 + i * 7.5;
        bool shaken = Shaken(), busy = Performing();
        // Behind him as he walks, else on the side where his things are not; but never off the screen.
        int to = Heading() != 0 ? -Heading() : -side;
        if ((to == side ? Reach() : Aside()) < away + 3) to = -to;
        double here = X + to * away;
        if (f.At < X - 60 || f.At > X + 60) f.At = here;

        if (Winged(f.Id))
        {
            if (T > f.Next) { f.Air = !f.Air; f.Next = T + (f.Air ? Rand(5000, 11000) : Rand(14000, 45000)); }
            bool air = f.Air && !Asleep || shaken || busy || Heading() != 0;
            // The butterfly likes to sit on his head best.
            bool head = !air && f.Id == "butterfly" && !busy && !Hatted() && !Asleep;
            double high = air ? 11 + i * 2.5 + 2 * Sin(T / 430 + i * 2) : head ? 8 : 0;
            double x = head ? X + 0.5 : air ? here + 3.5 * Sin(T / 700 + i * 2) : here;
            double off = x - f.At;
            if (Abs(off) > 1.5) f.Face = off > 0 ? 1 : -1; else if (!air) f.Face = -to;
            if (Abs(off) < 0.05) f.At = x; else f.At = f.At + off * Min(1, ms / 320);
            if (Abs(high - f.High) < 0.05) f.High = high; else f.High = f.High + (high - f.High) * Min(1, ms / 260);
            bool flaps = f.High > 0.6 && !head;
            if (f.Id == "firefly" && (flaps || Asleep || I(T / 1700) % 2 == 0)) { PGlow(f.At - X - f.Face * 2.2, -f.High - 1, I(T / 850) % 2 == 0); }
            Companion(f.Id, f.At - X, -f.High, f.Face, flaps ? I(T / 70) % 2 : head ? I(T / 900) % 2 : 1);
            return;
        }

        if (shaken)
        {
            // He holds on, and comes down on a little parachute of his own.
            f.At = f.At + (here - f.At) * Min(1, ms / 120);
            f.High = 1.5 + Sin(T / 160 + i * 2) * 1.2;
            f.Walks = false;
            Companion(f.Id, f.At - X, -f.High, f.Face, f.Id == "skin" ? 3 : I(T / 80) % 2);
            Landing(f.At - X, -f.High - (f.Id == "skin" ? 7.5 : 4.5));
            return;
        }
        if (T > f.Next)
        {
            f.Next = T + Rand(6000, 20000);
            if (!Asleep) { f.Stray = Rand(-2.5, 2.5); if (Rand(0, 1) < 0.35) f.Jump = T; }
        }
        if (busy && T > f.Jump + 1100 + i * 260) f.Jump = T;
        double left = here + f.Stray - f.At;
        if (Abs(left) > 4) f.Walks = true;
        if (f.Walks)
        {
            double pace = (Abs(left) > 15 ? 0.05 : f.Id == "snail" ? 0.012 : 0.02) * ms;
            f.Face = left > 0 ? 1 : -1;
            f.At = f.At + f.Face * Min(Abs(left), pace);
            if (Abs(left) <= pace) { f.Walks = false; f.Face = f.At < X ? 1 : -1; }
        }
        double up = Arc((T - f.Jump) / 320) * 2.2;
        bool leaps = f.Id == "frog" || f.Id == "slime";
        if (f.Walks && (leaps || f.Id == "chick" || f.Id == "penguin")) up = Abs(Sin(T / (leaps ? 110 : 75))) * (leaps ? 2.4 : 0.6);
        f.High = f.High > up + 0.3 && f.High > 0.3 ? Max(up, f.High - ms * 0.03) : up;
        int step = f.Walks ? I(T / (f.Id == "snail" || f.Id == "caterpillar" ? 240 : 120)) % 2 : f.Id == "mini" ? 2 : 0;
        if (f.Id == "skin") step = f.Walks ? 1 + I(T / 150) % 2 : f.High > 0.3 ? 3 : 0;
        Companion(f.Id, f.At - X, -f.High, f.Face, step);
    }

    /// The light of the firefly, there and gone.
    void PGlow(double x, double y, bool bright)
    {
        if (bright) Ball(x, y - 0.3, 1.9, "#FFF3A8"); else Ball(x, y - 0.3, 1.2, "#E8C860");
    }
}
