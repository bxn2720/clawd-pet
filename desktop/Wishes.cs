// What can be set about him besides his looks: who comes along, the colours of his
// parachute, how lively and how smooth he is, whether he sits on windows, and birthdays.
// Each has one small file in the folder he shares with the one in the app.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

/// One such file: what it says now, read again and again, since others write it, too.
class Note
{
    readonly string name; readonly Action<string> take;
    string file, was;
    public Note(string name, Action<string> take) { this.name = name; this.take = take; }

    public void Load(string dir) { file = Path.Combine(dir, name); was = null; Look(); }

    public void Look()
    {
        try
        {
            string now = File.Exists(file) ? File.ReadAllText(file).Trim() : "";
            if (now == was) return;
            was = now;
            take(now);
        }
        catch (Exception) { } // being written just now
    }

    public void Set(string text) { was = text; take(text); File.WriteAllText(file, text, new UTF8Encoding(false)); }
}

/// `begleiter.txt`: who walks along with him, as "ladybug bee", three at the most.
static class Companions
{
    public const int Most = 3;
    public static readonly string[] All = "ladybug beetle bee butterfly firefly snail caterpillar frog chick cat hedgehog penguin mouse slime bat mini skin".Split(' ');
    public static string[] Now = { };
    public static Action Changed = delegate { };
    public static readonly Note Note = new Note("begleiter.txt", t => { Now = t.Split(' ').Where(All.Contains).Distinct().Take(Most).ToArray(); Changed(); });

    public static bool Is(string id) { return Now.Contains(id); }
    /// Comes along, or stays at home again; where there are three the first one makes room.
    public static void Set(string id)
    {
        var l = Is(id) ? Now.Where(o => o != id) : Now.Skip(Now.Length == Most ? 1 : 0).Concat(new[] { id });
        Note.Set(string.Join(" ", l));
    }
    public static void Clear() { Note.Set(""); }
}

/// `fallschirm.txt`: the two colours of his parachute, as "#D64545 #F4EFE6".
static class Chutes
{
    public static readonly string[] Usual = { "#D64545", "#F4EFE6" };
    public static readonly string[] All = { "#D64545", "#F4EFE6", "#F2C14E", "#F08A3C", "#6BB35A", "#3FB8AF", "#5B8DEF", "#9B7BE0", "#E87FB0", "#3A3A3D" };
    public static string[] Now = Usual;
    public static readonly Note Note = new Note("fallschirm.txt", t => {
        var c = t.ToUpperInvariant().Split(' ');
        Now = c.Length == 2 && c.All(o => Regex.IsMatch(o, "^#[0-9A-F]{6}$")) ? c : Usual;
    });
    public static void Set(int which, string color) { Note.Set(which == 0 ? color + " " + Now[1] : Now[0] + " " + color); }
}

/// `lebhaft.txt`: after how many seconds he does something of his own, as "10 50"; "0 0" is never.
static class Lively
{
    public static readonly string[][] Ways = { new[] { "never", "0 0" }, new[] { "calm", "300 900" }, new[] { "usualpace", "60 300" }, new[] { "lively", "30 120" }, new[] { "verylively", "10 50" } };
    public static int From = 60, To = 300;
    public static readonly Note Note = new Note("lebhaft.txt", t => {
        var n = t.Split(' '); int a, b;
        if (n.Length == 2 && int.TryParse(n[0], out a) && int.TryParse(n[1], out b) && a >= 0 && b >= a && b <= 7200 && (a > 0 || b == 0)) { From = a; To = b; }
        else { From = 60; To = 300; }
    });
    public static string Text { get { return From + " " + To; } }
    public static void Set(int from, int to) { Note.Set(from + " " + to); }

    static readonly int[] Steps = { 5, 10, 15, 20, 30, 40, 50, 60, 90, 120, 180, 300, 600, 900, 1800, 3600 };
    /// The next number up or down from `now`; the two never cross.
    public static void Nudge(bool first, int by)
    {
        int now = first ? From : To;
        int next = by > 0 ? Steps.FirstOrDefault(s => s > now) : Steps.LastOrDefault(s => s < now);
        if (next == 0) return;
        if (first) Set(next, Math.Max(next, To)); else Set(Math.Min(next, Math.Max(Steps[0], From)), next);
    }
}

/// `fps.txt`: how many pictures a second he is drawn in while he moves.
static class Smooth
{
    public static readonly int[] All = { 30, 60, 120, 144, 165, 240 };
    public static int Now = 60;
    public static readonly Note Note = new Note("fps.txt", t => { int n; Now = int.TryParse(t, out n) && n >= 30 && n <= 240 ? n : 60; });
    public static void Set(int fps) { Note.Set(fps.ToString()); }
}

/// `springen.txt`: "off" where he shall neither fly and bounce when thrown, nor leap about by himself.
static class Hops
{
    public static bool On = true;
    public static readonly Note Note = new Note("springen.txt", t => On = t != "off");
    public static void Set(bool on) { Note.Set(on ? "on" : "off"); }
}

/// `sitzen.txt`: "off" where he shall not land and sit on the windows.
static class Sits
{
    public static bool On = true;
    public static readonly Note Note = new Note("sitzen.txt", t => On = t != "off");
    public static void Set(bool on) { Note.Set(on ? "on" : "off"); }
}

/// `geburtstage.txt`: a line each, as "06-24 clawd", "03-09 you" or "12-01 name Anna".
static class Birthdays
{
    public class Day { public int Month, Date; public string Who = ""; public string Name = ""; public bool Is(DateTime d) { return d.Month == Month && (d.Day == Date || Month == 2 && Date == 29 && d.Day == 28 && !DateTime.IsLeapYear(d.Year)); } }
    public static List<Day> All = new List<Day>();
    public static readonly Note Note = new Note("geburtstage.txt", t => {
        All = t.Split('\n').Select(l => Regex.Match(l.Trim(), "^([01][0-9])-([0-3][0-9]) (clawd|you|name (.{1,40}))$")).Where(m => m.Success)
            .Select(m => new Day { Month = int.Parse(m.Groups[1].Value), Date = int.Parse(m.Groups[2].Value), Who = m.Groups[4].Success ? "name" : m.Groups[3].Value, Name = m.Groups[4].Value.Trim() })
            .Where(d => d.Month >= 1 && d.Month <= 12 && d.Date >= 1 && d.Date <= DateTime.DaysInMonth(2024, d.Month)).ToList();
    });
    public static Func<DateTime> Clock = () => DateTime.Now;

    /// For "clawd" and "you" there is one, for other people one for each name.
    public static Day Of(string who, string name) { return All.FirstOrDefault(d => d.Who == who && (who != "name" || d.Name == name)); }
    /// No month takes it away again.
    public static void Set(string who, string name, int month, int date)
    {
        name = Regex.Replace(name, @"\s+", " ").Trim();
        if (name.Length > 40) name = name.Substring(0, 40);
        if (who == "name" && name == "") return;
        var l = All.Where(d => d != Of(who, name)).ToList();
        if (month > 0) l.Add(new Day { Who = who, Name = name, Month = month, Date = Math.Min(date, DateTime.DaysInMonth(2024, month)) });
        Note.Set(string.Join("\n", l.Select(d => string.Format("{0:00}-{1:00} {2}", d.Month, d.Date, d.Who == "name" ? "name " + d.Name : d.Who))));
    }
    /// Whose it is today, the person's own first.
    public static List<Day> Today { get { var now = Clock(); return All.Where(d => d.Is(now)).OrderBy(d => d.Who == "you" ? 0 : d.Who == "clawd" ? 1 : 2).ToList(); } }
    public static string Write(Day d) { return new DateTime(2024, d.Month, d.Date).ToString(L.Culture.DateTimeFormat.MonthDayPattern, L.Culture); }
    /// Days until then, 0 on the day itself.
    public static int Until(Day d)
    {
        var now = Clock().Date;
        for (int i = 0; i < 367; i++) if (d.Is(now.AddDays(i))) return i;
        return 0;
    }
}

static class Wishes
{
    static readonly Note[] All = { Steve.Note, Companions.Note, Chutes.Note, Lively.Note, Smooth.Note, Hops.Note, Sits.Note, Birthdays.Note };
    public static void Load(string dir) { foreach (var n in All) n.Load(dir); }
    public static void Look() { foreach (var n in All) n.Look(); }
}
