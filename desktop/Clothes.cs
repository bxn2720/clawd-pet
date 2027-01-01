// What he can put on: a hat, something on his nose, something round his neck. All of it
// in his own pixels, so it moves with him; the app's Clawd (hooks/wear.js) wears the same.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

/// `kleidung.txt`: what he wears, as "crown shades", at most one thing of each kind; the
/// app's Clawd and `/clawd crown` share it.
static class Wear
{
    public static readonly string[][] Kinds = {
        new[] { "hats", "tophat cap crown cowboy wizard partyhat beanie santa pirate viking phones halo helmet catears bobble chef bunny cone egg beret flowers cheese bucket berry fez fishhat pumpkin froghat cupcake sombrero cactus avocado mushroom radish feelers sushi captain graduate propeller unicorn sprout duckhat burger donut jester bearears sharkfin antlers grassblock pineapple octopus ribbon candle" },
        new[] { "face", "shades glasses stache eyepatch monocle clownnose beard hearts threed" },
        new[] { "neck", "bowtie scarf necktie medal bell lei bandana" } };
    static string file, was = "";
    public static string[] Now = { };
    public static Action Changed = delegate { };

    /// A birthday: who wears no hat of his own gets the one for parties.
    public static bool Party;
    public static string[] Worn { get { return Party && !Now.Any(Kinds[0][1].Split(' ').Contains) ? Now.Concat(new[] { "partyhat" }).ToArray() : Now; } }

    public static bool Is(string id) { return Now.Contains(id); }
    static string[] Kind(string id) { var k = Kinds.FirstOrDefault(x => x[1].Split(' ').Contains(id)); return k == null ? new string[0] : k[1].Split(' '); }

    /// `worn` without some: their names, or that of a whole kind.
    public static string[] But(string[] worn, string without)
    {
        if (without == "" || worn.Length == 0) return worn;
        var off = without.Split(' ');
        return worn.Where(id => !off.Contains(id) && !Kinds.Any(k => off.Contains(k[0]) && k[1].Split(' ').Contains(id))).ToArray();
    }

    public static void Load(string dir) { file = Path.Combine(dir, "kleidung.txt"); was = ""; Now = new string[0]; Look(); }

    public static void Look()
    {
        try
        {
            string now = File.Exists(file) ? File.ReadAllText(file).Trim() : "";
            if (now == was) return;
            was = now;
            Now = Kinds.Select(k => now.Split(' ').FirstOrDefault(k[1].Split(' ').Contains)).Where(id => id != null).ToArray();
            Changed();
        }
        catch (Exception) { }
    }

    /// Puts it on in place of what he had of its kind, or takes it off again.
    public static void Set(string id)
    {
        var others = Now.Except(Kind(id));
        Save(Is(id) ? others : others.Concat(new[] { id }));
    }

    public static void Clear() { Save(new string[0]); }

    static void Save(IEnumerable<string> ids)
    {
        Now = ids.ToArray();
        was = string.Join(" ", Now);
        File.WriteAllText(file, was);
        Changed();
    }
}

static class Clothes
{
    class Hat
    {
        public int X, Down; public string[] Rows; // from his left edge; how far it reaches down beside his head
        public Hat(int x, int down, params string[] rows) { X = x; Down = down; Rows = rows; }
    }

    static readonly Dictionary<char, string> Inks = new Dictionary<char, string> {
        { 'K', "#2B2B33" }, { 'R', "#D9534F" }, { 'B', "#3C78D8" }, { 'D', "#2C5AA8" }, { 'W', "#F4EFE6" }, { 'Y', "#F2C14E" }, { 'G', "#C99A2E" },
        { 'T', "#A9713F" }, { 'N', "#6B4226" }, { 'P', "#6A4BC0" }, { 'V', "#4B3391" }, { 'M', "#E55381" }, { 'C', "#2E8C8C" }, { 'E', "#E9E4DA" },
        { 'S', "#9AA3AD" }, { 'L', "#C7CDD5" }, { 'A', "#C0392B" },
        { 'O', "#FF9EC4" }, { 'Q', "#F2A04E" }, { 'b', "#5A8DEE" }, { 'c', "#7FD6E8" }, { 'd', "#44843A" }, { 'g', "#69B45C" }, { 'q', "#E07E2C" }, { 'r', "#F0564A" }, { 't', "#DBB48C" }, { 'v', "#9B7BE0" }, { 'y', "#FFE8A8" } };

    static readonly Dictionary<string, Hat> Hats = new Dictionary<string, Hat> {
        { "tophat", new Hat(-1, 0, "..KKKKKK..", "..KKKKKK..", "..KKKKKK..", "..RRRRRR..", "KKKKKKKKKK") },
        { "cap", new Hat(0, 0, "..BBBBB....", ".BBBWBBB...", "BBBBBBBDDDD") },
        { "crown", new Hat(0, 0, "Y..YY..Y", "YY.YY.YY", "YYYYYYYY", "GRGBBGRG") },
        { "cowboy", new Hat(-3, 0, "....TT..TT....", "....TTTTTT....", "....TTTTTT....", "T...NNNNNN...T", "TTTTTTTTTTTTTT") },
        { "wizard", new Hat(-1, 0, "......PP..", ".....PP...", "....PPPP..", "....PYPP..", "...PPPPPP.", "..PPPPYPP.", "VVVVVVVVVV") },
        { "partyhat", new Hat(1, 0, "..WW..", "..MM..", "..YY..", ".MMMM.", ".YYYY.", "MMMMMM") },
        { "beanie", new Hat(0, 0, "...EE...", ".CCCCCC.", "CCCCCCCC", "EEEEEEEE") },
        { "santa", new Hat(0, 2, "...AAAA....", "..AAAAAAA..", ".AAAAAAAAA.", "WWWWWWWW.A.", ".........WW", ".........WW") },
        { "pirate", new Hat(-2, 0, "....KKKK....", "..KKKWWKKK..", ".KKKKWWKKKK.", "KYYYYYYYYYYK") },
        { "viking", new Hat(-2, 0, "E..........E", "EE........EE", ".EE.SSSS.EE.", "..ESSLLSSE..", "..GGGGGGGG..") },
        { "phones", new Hat(-2, 3, "..KKKKKKKK..", ".KK......KK.", "MM........MM", "MM........MM") },
        { "halo", new Hat(0, 0, ".YYYYYY.", "Y......Y", ".GGGGGG.", "........") },
        { "helmet", new Hat(-1, 0, "....GG....", ".YYYGGYYY.", ".YYYGGYYY.", "YYYYYYYYYY") },
        { "catears", new Hat(0, 0, "KK....KK", "KOK..KOK", "KKK..KKK") },
        { "bobble", new Hat(0, 0, "...WW...", ".MMMMMM.", "MMMMMMMM", "MOMOOMOM", "WWWWWWWW") },
        { "chef", new Hat(-1, 0, ".WW.WW.WW.", "WWWWWWWWWW", "WWWWWWWWWW", ".WWWWWWWW.", ".LLLLLLLL.") },
        { "bunny", new Hat(0, 0, ".WW..WW.", ".WO..OW.", ".WO..OW.", ".WO..OW.", ".WW..WW.") },
        { "cone", new Hat(-1, 0, "....QQ....", "...QQQQ...", "...WWWW...", "..QQQQQQ..", "..WWWWWW..", "QQQQQQQQQQ") },
        { "egg", new Hat(-1, 0, "....YY....", "...YYYy...", ".WWYYYYWW.", "WWWWWWWWWW") },
        { "beret", new Hat(0, 0, "...K.....", ".rrrrrrr.", "rrrrrrrrr", ".AAAAAA..") },
        { "flowers", new Hat(-1, 0, ".O..YY..v.", "OYOYvvYvWv", "gOggYYggvg") },
        { "cheese", new Hat(0, 0, "......YY", "....YYYY", "..YYyYYY", "YYYYYYyY", "YyYYYYYY") },
        { "bucket", new Hat(-1, 0, "..LLLLLL..", ".LLLLLLLL.", ".LSSSSSSL.", ".LLLLLLLL.", "SLLLLLLLLS") },
        { "berry", new Hat(0, 0, "..gddg..", ".gggggg.", "rryrryrr", "rrrrrrrr", ".ryrrrr.", "..rrrr..") },
        { "fez", new Hat(0, 0, "..rrrrY.", ".rrrrrY.", ".rrrrrrY", ".rrrrrr.") },
        { "fishhat", new Hat(-1, 0, "...bbbb..b", ".bbbbbbbbb", "bKbbcbbbb.", ".bbbbbb.bb", "...bb....b") },
        { "pumpkin", new Hat(-1, 0, "....gg....", "..QQQQQQ..", "qqQKQQKQqq", "qqQQQQQQqq", "qqQKKKKQqq", ".qQQQQQQq.") },
        { "froghat", new Hat(-1, 0, ".WW....WW.", ".WK....KW.", "gggggggggg", "gddddddddg", "gggggggggg") },
        { "cupcake", new Hat(0, 0, "...rr...", "..OOOO..", ".OOOOOO.", "OOyOObOO", "NTNTTNTN", ".TNTTNT.") },
        { "sombrero", new Hat(-3, 0, ".....tttt.....", "....tttttt....", "....rgYrgY....", "tttttttttttttt", ".TTTTTTTTTTTT.") },
        { "cactus", new Hat(0, 0, "...MM...", "...gg...", "g..gg..g", "g..gg..g", "gggggggg", "...gg...", ".TTTTTT.") },
        { "avocado", new Hat(1, 0, "..dd..", ".dggd.", "dggggd", "dgTTgd", "dgTTgd", ".dddd.") },
        { "mushroom", new Hat(-1, 0, "...rrrr...", ".rrWWrrrr.", "rrrWWrrWWr", "rWrrrrrWWr", "..yyyyyy..") },
        { "radish", new Hat(0, 0, ".g....g.", "ggg..ggg", ".gg..gg.", "...gg...", ".rrrrrr.", "..rrrr..") },
        { "feelers", new Hat(0, 0, "gg....gg", "gg....gg", ".g....g.", ".g....g.", "..g..g..") },
        { "sushi", new Hat(-1, 0, ".QQQQQQQQ.", "QQyQQyQQyQ", "WWWWWWWWWW", ".WWWKKWWW.") },
        { "captain", new Hat(-2, 0, "....KKKK....", "..KKKWWKKK..", ".KKKKWWKKKK.", "KKKKKKKKKKKK", "YYYYYYYYYYYY") },
        { "graduate", new Hat(-2, 0, "...KKKKKK...", "KKKKKKKKKKKK", ".YKKKKKKKK..", ".Y.KKKKKK...") },
        { "propeller", new Hat(-1, 0, "rrrr..bbbb", "....KK....", "...YYYY...", "..rYYbbr..", ".rrYYbbrr.", "rrrYYbbrrr") },
        { "unicorn", new Hat(0, 0, "....y...", "...YY...", "...yY...", "..YYyY..", "W.OvbO.W", "WWOvbOWW") },
        { "sprout", new Hat(0, 0, ".gg...dd.", "gggg.dddd", ".ggggddd.", "....gd...", "...gd....", "..TTTTT..") },
        { "duckhat", new Hat(-1, 0, "....YYY...", "...YYKYQQ.", "...YYYYQQ.", "Y..YYYY...", "YYYyyyYYY.", ".YYYYYYY..") },
        { "burger", new Hat(-1, 0, "..tttttt..", ".tytttytt.", "tttytttytt", "gggggggggg", "NNNNNNNNNN", "YYrrYYrrYY", ".tttttttt.") },
        { "donut", new Hat(-1, 0, "..OOOOOO..", ".ObOOYOOO.", "OOOONNOgOO", "OvOONNOOOO", "tOOOOOObOt", ".tttttttt.") },
        { "jester", new Hat(-2, 0, "YY........YY", "PPP......rrr", ".PPPP..rrrr.", "..PPPPrrrr..", "..PPPPrrrr..", "..YYYYYYYY..") },
        { "bearears", new Hat(-1, 0, ".NN....NN.", "NttN..NttN", "NNNN..NNNN") },
        { "sharkfin", new Hat(0, 0, "...SS...", "..SSL...", ".SSSL...", ".SSSSL..", "SSSSSSSS", "W.WWWW.W") },
        { "antlers", new Hat(-2, 0, "N..N....N..N", "NN.N....N.NN", ".NNN....NNN.", "..NN....NN..", "...NN..NN...") },
        { "grassblock", new Hat(0, 0, "gggggggg", "gdggdggg", "dNgdNdgN", "NNTNNNNN", "NTNNNTNN", "NNNNTNNN") },
        { "pineapple", new Hat(0, 0, "..d..d..", "d.dddd.d", ".dddddd.", "..QYYQ..", ".YQYYQY.", ".QYYQYY.", ".YYQYYQ.", "..YQYY..") },
        { "octopus", new Hat(-1, 0, "..vvvvvv..", ".vvvvvvvv.", ".vWKvvWKv.", "vvvvvvvvvv", "vPvPvvPvPv", "v.v.vv.v.v") },
        { "ribbon", new Hat(0, 0, "MM....MM", "MMM..MMM", "MMMAAMMM", "MMM..MMM", "MM....MM") },
        { "candle", new Hat(0, 0, "...Q....", "...QY...", "...yy...", "...WE...", "...WE...", "...WE...", ".GGGGGG.") },
    };

    /// How far what is on his head rises above it.
    public static int Height(string[] worn)
    {
        string hat = worn.FirstOrDefault(Hats.ContainsKey);
        return hat == null || hat == "phones" ? 0 : Hats[hat].Rows.Length - Hats[hat].Down;
    }

    public static bool Hatted(string[] worn) { return worn.Any(Hats.ContainsKey); }

    /// Drawn twice: first what stays behind his hands, then what hangs down beside his head.
    public static void Head(string[] g, string[] worn, int top, bool over)
    {
        string name = worn.FirstOrDefault(Hats.ContainsKey);
        if (name == null || Hats[name].Down > 0 != over) return;
        var hat = Hats[name];
        for (int j = 0; j < hat.Rows.Length; j++)
            for (int i = 0; i < hat.Rows[j].Length; i++)
            {
                char c = hat.Rows[j][i];
                if (c != '.') Sprite.Fill(g, Sprite.BL + hat.X + i, top + hat.Down - hat.Rows.Length + j, 1, 1, Inks[c]);
            }
    }

    const string Dark = "#1B1B22", Glint = "#5A6270", Fur = "#3B2417", Red = "#C2303A", Blue = "#3E7CB1", Cream = "#F4EFE6";

    /// On his nose and round his neck: `a` and `b` are where his eyes begin, `eye` their height.
    public static void Front(List<Px> to, string[] worn, double a, double b, double eye, double top)
    {
        double mid = (a + b + 1) / 2;
        Action<double, double, double, double, string> put = (x, y, w, h, c) => to.Add(new Px(x, y, w, h, c));
        foreach (string one in worn)
            switch (one)
            {
                case "shades":
                    put(a - 0.9, eye - 0.35, b - a + 2.8, 0.6, Dark);
                    foreach (double x in new[] { a, b }) { put(x - 0.9, eye - 0.35, 2.8, 1.9, Dark); put(x - 0.5, eye + 0.1, 0.7, 0.5, Glint); }
                    break;
                case "glasses":
                    put(a + 1.8, eye + 0.2, b - a - 2.6, 0.4, Sprite.Eye);
                    foreach (double x in new[] { a, b })
                    {
                        put(x - 0.9, eye - 0.8, 2.8, 0.4, Sprite.Eye); put(x - 0.9, eye + 1.4, 2.8, 0.4, Sprite.Eye);
                        put(x - 0.9, eye - 0.8, 0.4, 2.6, Sprite.Eye); put(x + 1.5, eye - 0.8, 0.4, 2.6, Sprite.Eye);
                    }
                    break;
                case "stache":
                    put(mid - 2, top + 2.8, 4, 0.8, Fur); put(mid - 0.3, top + 2.6, 0.6, 0.4, Fur);
                    put(mid - 2.8, top + 2.4, 0.9, 0.8, Fur); put(mid + 1.9, top + 2.4, 0.9, 0.8, Fur);
                    break;
                case "bowtie":
                    put(mid - 2.3, top + 3.9, 1.5, 1.9, Red); put(mid + 0.8, top + 3.9, 1.5, 1.9, Red);
                    put(mid - 1.1, top + 4.3, 2.2, 1.1, Red); put(mid - 0.5, top + 4.2, 1, 1.3, "#8E2026");
                    break;
                case "scarf":
                    put(Sprite.BL - 0.3, top + 3.9, 8.6, 1.3, Blue); put(Sprite.BL + 5.2, top + 5, 1.9, 2.3, Blue);
                    put(Sprite.BL + 5.2, top + 6.3, 1.9, 0.5, Cream); put(Sprite.BL + 1.2, top + 3.9, 0.7, 1.3, Cream); put(Sprite.BL + 3.6, top + 3.9, 0.7, 1.3, Cream);
                    break;
                case "eyepatch":
                    put(mid - 4, eye - 1.1, 8, 0.5, "#1B1B22"); put(a - 0.8, eye - 0.6, 2.6, 1.9, "#1B1B22"); put(a - 0.3, eye + 1.3, 1.6, 0.4, "#1B1B22");
                    break;
                case "monocle":
                    put(b - 0.9, eye - 0.8, 2.8, 0.4, "#C99A2E"); put(b - 0.9, eye + 1.4, 2.8, 0.4, "#C99A2E"); put(b - 0.9, eye - 0.8, 0.4, 2.6, "#C99A2E");
                    put(b + 1.5, eye - 0.8, 0.4, 2.6, "#C99A2E"); put(b + 1.6, eye + 1.8, 0.3, 2.4, "#C99A2E");
                    break;
                case "clownnose":
                    put(mid - 0.7, top + 1.9, 1.4, 2, "#E23B3B"); put(mid - 1, top + 2.2, 2, 1.4, "#E23B3B"); put(mid - 0.5, top + 2.2, 0.6, 0.5, "#FFA3A3");
                    break;
                case "beard":
                    put(mid - 3.6, top + 2.9, 7.2, 1.3, "#7A4A2B"); put(mid - 3, top + 4.2, 6, 0.9, "#7A4A2B"); put(mid - 2, top + 5.1, 4, 0.9, "#7A4A2B");
                    put(mid - 0.9, top + 3.4, 1.8, 0.45, "#2B1A10");
                    break;
                case "hearts":
                    put(mid - 1, eye - 0.1, 2, 0.5, "#E55381"); put(a - 1.1, eye - 0.5, 1.3, 1.1, "#E55381"); put(a + 0.8, eye - 0.5, 1.3, 1.1, "#E55381");
                    put(a - 1.1, eye + 0.1, 3.2, 0.8, "#E55381"); put(a - 0.5, eye + 0.9, 2, 0.6, "#E55381"); put(a + 0.1, eye + 1.5, 0.8, 0.4, "#E55381");
                    put(a - 0.7, eye - 0.2, 0.6, 0.5, "#FFC2D6"); put(b - 1.1, eye - 0.5, 1.3, 1.1, "#E55381"); put(b + 0.8, eye - 0.5, 1.3, 1.1, "#E55381");
                    put(b - 1.1, eye + 0.1, 3.2, 0.8, "#E55381"); put(b - 0.5, eye + 0.9, 2, 0.6, "#E55381"); put(b + 0.1, eye + 1.5, 0.8, 0.4, "#E55381");
                    put(b - 0.7, eye - 0.2, 0.6, 0.5, "#FFC2D6");
                    break;
                case "threed":
                    put(a - 1.1, eye - 0.6, b - a + 3.2, 0.7, "#F4EFE6"); put(a - 1.1, eye - 0.6, 3.2, 2.3, "#F4EFE6"); put(b - 1.1, eye - 0.6, 3.2, 2.3, "#F4EFE6");
                    put(a - 0.6, eye - 0.1, 2.2, 1.3, "#E23B3B"); put(b - 0.6, eye - 0.1, 2.2, 1.3, "#39C6E0");
                    break;
                case "necktie":
                    put(mid - 0.9, top + 3.8, 1.8, 0.9, "#2C5AA8"); put(mid - 0.6, top + 4.7, 1.2, 0.5, "#3C78D8"); put(mid - 0.9, top + 5.2, 1.8, 1.5, "#3C78D8");
                    put(mid - 0.5, top + 6.7, 1, 0.6, "#3C78D8"); put(mid - 0.9, top + 5.6, 1.8, 0.4, "#F4EFE6");
                    break;
                case "medal":
                    put(mid - 2.4, top + 3.6, 1, 0.9, "#D9534F"); put(mid - 1.7, top + 4.2, 1, 0.9, "#D9534F"); put(mid + 1.4, top + 3.6, 1, 0.9, "#3C78D8");
                    put(mid + 0.7, top + 4.2, 1, 0.9, "#3C78D8"); put(mid - 1.1, top + 4.8, 2.2, 2.3, "#F2C14E"); put(mid - 1.4, top + 5.2, 2.8, 1.5, "#F2C14E");
                    put(mid - 0.5, top + 5.4, 1, 1.1, "#C99A2E");
                    break;
                case "bell":
                    put(Sprite.BL - 0.2, top + 3.9, 8.4, 0.9, "#C2303A"); put(mid - 0.8, top + 4.4, 1.6, 0.6, "#F2C14E"); put(mid - 1.1, top + 4.9, 2.2, 1.5, "#F2C14E");
                    put(mid - 0.3, top + 5.8, 0.6, 0.6, "#6B4226");
                    break;
                case "lei":
                    put(Sprite.BL - 0.1, top + 3.8, 1.4, 1.4, "#FF9EC4"); put(Sprite.BL + 0.4, top + 4.2, 0.5, 0.5, "#F4EFE6"); put(Sprite.BL + 1.4 - 0.1, top + 4.3, 1.4, 1.4, "#F2C14E");
                    put(Sprite.BL + 1.8, top + 4.7, 0.5, 0.5, "#F4EFE6"); put(Sprite.BL + 2.8 - 0.1, top + 4.7, 1.4, 1.4, "#9B7BE0"); put(Sprite.BL + 3.2, top + 5.1, 0.5, 0.5, "#F4EFE6");
                    put(Sprite.BL + 4.2 - 0.1, top + 4.7, 1.4, 1.4, "#FF9EC4"); put(Sprite.BL + 4.6, top + 5.1, 0.5, 0.5, "#F4EFE6"); put(Sprite.BL + 5.6 - 0.1, top + 4.3, 1.4, 1.4, "#F2C14E");
                    put(Sprite.BL + 6, top + 4.7, 0.5, 0.5, "#F4EFE6"); put(Sprite.BL + 7 - 0.1, top + 3.8, 1.4, 1.4, "#9B7BE0"); put(Sprite.BL + 7.4, top + 4.2, 0.5, 0.5, "#F4EFE6");
                    break;
                case "bandana":
                    put(Sprite.BL - 0.2, top + 3.7, 8.4, 1, "#D9434B"); put(mid - 2.7, top + 4.7, 5.4, 0.8, "#D9434B"); put(mid - 1.8, top + 5.5, 3.6, 0.8, "#D9434B");
                    put(mid - 0.8, top + 6.3, 1.6, 0.7, "#D9434B"); put(mid - 1.5, top + 4.5, 0.6, 0.5, "#F4EFE6"); put(mid + 0.9, top + 4.5, 0.6, 0.5, "#F4EFE6");
                    put(mid - 0.3, top + 5.5, 0.6, 0.5, "#F4EFE6");
                    break;
            }
    }

    class Flat { public int Row, Wide; public string Ink; public Flat(int row, int wide, string ink) { Row = row; Wide = wide; Ink = ink; } }

    /// What the later things are in whole pixels: their row from the top, how wide, and the colour.
    static readonly Dictionary<string, Flat> Flats = new Dictionary<string, Flat> {
        { "eyepatch", new Flat(1, 8, "#1B1B22") },
        { "clownnose", new Flat(2, 2, "#E23B3B") },
        { "beard", new Flat(3, 6, "#7A4A2B") },
        { "hearts", new Flat(1, 8, "#E55381") },
        { "threed", new Flat(1, 8, "#F4EFE6") },
        { "necktie", new Flat(4, 2, "#3C78D8") },
        { "medal", new Flat(4, 2, "#F2C14E") },
        { "bell", new Flat(4, 8, "#C2303A") },
        { "lei", new Flat(4, 8, "#FF9EC4") },
        { "bandana", new Flat(4, 8, "#D9434B") },
    };

    /// The same in whole pixels, for when he turns head over heels.
    public static void Turning(string[] g, string[] worn, int top)
    {
        foreach (string one in worn)
            switch (one)
            {
                case "shades": Sprite.Fill(g, Sprite.BL, top + 1, 8, 1, Dark); break;
                case "stache": Sprite.Fill(g, Sprite.BL + 2, top + 3, 4, 1, Fur); break;
                case "bowtie": Sprite.Fill(g, Sprite.BL + 2, top + 4, 4, 1, Red); break;
                case "scarf": Sprite.Fill(g, Sprite.BL, top + 4, 8, 1, Blue); Sprite.Fill(g, Sprite.BL + 5, top + 5, 2, 2, Blue); break;
                default: if (Flats.ContainsKey(one)) { var f = Flats[one]; Sprite.Fill(g, Sprite.BL + (8 - f.Wide) / 2, top + f.Row, f.Wide, 1, f.Ink); } break;
            }
    }

    /// And for when he spins on his head: what goes round him from `x` on, and what is on his
    /// face, which begins at `at` and is as wide as `c` says; below 0.3 one sees his back.
    public static void Spinning(string[] g, string[] worn, int top, int x, int wide, int at, double c)
    {
        int face = (int)Math.Floor(8 * Math.Abs(c) + 0.5), part = Math.Max(1, (int)Math.Floor(4 * Math.Abs(c) + 0.5)), mid = at + (face - part) / 2;
        foreach (string one in worn)
            if (one == "scarf") Sprite.Fill(g, x, top + 4, wide, 1, Blue);
            else if (Flats.ContainsKey(one) && Flats[one].Row == 4 && Flats[one].Wide == 8) Sprite.Fill(g, x, top + 4, wide, 1, Flats[one].Ink);
            else if (c < 0.3) continue;
            else if (one == "shades") Sprite.Fill(g, at, top + 1, face, 1, Dark);
            else if (one == "stache") Sprite.Fill(g, mid, top + 3, part, 1, Fur);
            else if (one == "bowtie") Sprite.Fill(g, mid, top + 4, part, 1, Red);
            else if (Flats.ContainsKey(one)) Sprite.Fill(g, Flats[one].Wide == 8 ? at : mid, top + Flats[one].Row, Flats[one].Wide == 8 ? face : part, 1, Flats[one].Ink);
    }
}
