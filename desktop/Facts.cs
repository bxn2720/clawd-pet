// Useless knowledge: what Claude has done for the person by now, counted from the logs
// Claude Code keeps on this PC. Only numbers are kept, in `wissen.txt`, and none leaves it.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

/// The numbers, and how far each log has been read: it only grows, so the next count goes on
/// from there, and what is counted stays when Claude Code throws an old log away.
class Tally
{
    public readonly Dictionary<string, long> Of = new Dictionary<string, long>();
    public readonly SortedDictionary<string, long> Days = new SortedDictionary<string, long>(StringComparer.Ordinal); // messages a day
    public readonly long[] Hours = new long[24];
    public readonly HashSet<int> Files = new HashSet<int>();
    public readonly Dictionary<string, long> Read = new Dictionary<string, long>();

    public long this[string what] { get { long n; return Of.TryGetValue(what, out n) ? n : 0; } set { Of[what] = value; } }

    public static Tally Load(string file)
    {
        var t = new Tally();
        try
        {
            foreach (var l in File.ReadAllLines(file))
            {
                var p = l.Split(' ');
                if (p[0] == "day") t.Days[p[1]] = long.Parse(p[2]);
                else if (p[0] == "hours") for (int i = 0; i < 24; i++) t.Hours[i] = long.Parse(p[i + 1]);
                else if (p[0] == "files") t.Files.UnionWith(p.Skip(1).Where(x => x != "").Select(int.Parse));
                else if (p[0] == "read") t.Read[p[1]] = long.Parse(p[2]);
                else t[p[0]] = long.Parse(p[1]);
            }
            return t;
        }
        catch (Exception) { return new Tally(); } // none yet, or broken: counted anew
    }

    public void Save(string file)
    {
        var l = Of.Select(o => o.Key + " " + o.Value).Concat(Days.Select(d => "day " + d.Key + " " + d.Value)).Concat(Read.Select(r => "read " + r.Key + " " + r.Value)).ToList();
        l.Add("hours " + string.Join(" ", Hours));
        l.Add("files " + string.Join(" ", Files));
        File.WriteAllLines(file + ".neu", l);
        if (File.Exists(file)) File.Replace(file + ".neu", file, null); else File.Move(file + ".neu", file);
    }

    // ---- reading a log

    string id = ""; long tokens; // of the answer the last line belonged to: it is spread over several

    /// On from where the last count ended; a line that is not finished waits for the next.
    public void Add(string log)
    {
        string name = Path.GetFileNameWithoutExtension(log);
        long from;
        bool known = Read.TryGetValue(name, out from);
        id = ""; tokens = 0;
        long before = this["prompts"];
        using (var f = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1 << 16))
        {
            if (from > f.Length) return;
            f.Position = from;
            var part = new byte[1 << 20];
            var line = new MemoryStream();
            bool skip = false;
            long end = from, at = from;
            for (int n; (n = f.Read(part, 0, part.Length)) > 0; at += n)
            {
                for (int i = 0; i < n;)
                {
                    int stop = Array.IndexOf(part, (byte)10, i, n - i), till = stop < 0 ? n : stop;
                    // A line of many MB holds pictures, no writing.
                    if (!skip) { line.Write(part, i, till - i); skip = line.Length > 8000000; }
                    if (stop < 0) break;
                    if (!skip) Line(line.GetBuffer(), (int)line.Length);
                    line.SetLength(0); skip = false;
                    i = stop + 1; end = at + i;
                }
            }
            Read[name] = end;
        }
        if (!known && this["prompts"] > before) this["sessions"]++;
    }

    static readonly byte[] Start = Encoding.ASCII.GetBytes("{\"parentUuid\"");
    static readonly Regex Time = new Regex("\"timestamp\":\"([0-9T:.-]+Z)\"", RegexOptions.RightToLeft), Id = new Regex("\"id\":\"(msg_[^\"]+)\""), Out = new Regex("\"output_tokens\":([0-9]+)"),
        Tool = new Regex("\"type\":\"tool_use\",\"id\":\"[^\"]*\",\"name\":\"([^\"]+)\""), Path_ = new Regex("\"(?:file_path|notebook_path)\":\"((?:[^\"\\\\]|\\\\.)*)\""),
        Kind_ = new Regex(@"\b(bitte|danke|dankeschön|please|thanks|thank you|thx|por favor|gracias|merci|s'il te pla[iî]t|per favore|grazie|obrigad[oa]|alsjeblieft|bedankt|dank je|proszę|dziękuję|dzięki|lütfen|teşekkür\w*)\b", RegexOptions.IgnoreCase);

    void Line(byte[] b, int n)
    {
        if (n < 60) return;
        for (int i = 0; i < Start.Length; i++) if (b[i] != Start[i]) return;
        string l = Encoding.UTF8.GetString(b, 0, n);
        if (l.IndexOf("\"isSidechain\":true", 0, Math.Min(l.Length, 300), StringComparison.Ordinal) >= 0) return;
        if (l.Contains("\"role\":\"assistant\"")) Answer(l); else if (l.Contains("\"role\":\"user\"")) Prompt(l);
    }

    /// The string that starts at `at`, as JSON writes it.
    static string Text(string l, int at)
    {
        int i = at;
        while (i < l.Length && l[i] != '"') i += l[i] == '\\' ? 2 : 1;
        return l.Substring(at, Math.Min(i, l.Length) - at);
    }
    static IEnumerable<string> Texts(string l, string before)
    {
        for (int i = l.IndexOf(before, StringComparison.Ordinal); i >= 0; i = l.IndexOf(before, i, StringComparison.Ordinal))
        {
            string t = Text(l, i + before.Length);
            i += before.Length + t.Length;
            yield return t;
            if (i >= l.Length) yield break;
        }
    }
    static int Words(string t) { return t.Replace("\\n", " ").Replace("\\t", " ").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Count(w => w.Any(char.IsLetterOrDigit)); }
    static int Lines(string t) { int n = t == "" ? 0 : 1; for (int i = t.IndexOf("\\n", StringComparison.Ordinal); i >= 0; i = t.IndexOf("\\n", i + 2, StringComparison.Ordinal)) n++; return n; }

    void Answer(string l)
    {
        var m = Id.Match(l);
        if (!m.Success || l.Contains("\"model\":\"<synthetic>\"")) return;
        long now = 0;
        foreach (Match o in Out.Matches(l)) { now = Math.Max(now, long.Parse(o.Groups[1].Value)); }
        if (m.Groups[1].Value != id) { id = m.Groups[1].Value; tokens = 0; }
        if (now > tokens) { this["tokens"] += now - tokens; tokens = now; }
        int at = l.IndexOf("\"content\":[", StringComparison.Ordinal);
        if (at < 0) return;
        foreach (var t in Texts(l, "{\"type\":\"text\",\"text\":\"")) { int w = Words(t); if (w > 0) { this["words"] += w; this["answers"]++; } }
        foreach (Match t in Tool.Matches(l))
        {
            string tool = t.Groups[1].Value;
            this["tools"]++;
            if (tool == "Bash" || tool == "PowerShell") this["commands"]++;
            else if (tool == "Read") this["reads"]++;
            else if (tool == "WebSearch" || tool == "WebFetch") this["web"]++;
            else if (tool == "Edit" || tool == "Write" || tool == "MultiEdit" || tool == "NotebookEdit")
            {
                foreach (string key in new[] { "\"new_string\":\"", "\"content\":\"", "\"new_source\":\"" }) foreach (var n in Texts(l, key)) this["lines"] += Lines(n);
                var p = Path_.Match(l);
                // Told apart by a number made of its name; the name itself is not kept.
                if (p.Success) { int h = 17; foreach (char c in p.Groups[1].Value.ToLowerInvariant().Replace("\\\\", "/")) h = unchecked(h * 31 + c); Files.Add(h); }
            }
        }
    }

    void Prompt(string l)
    {
        if (l.Contains("\"type\":\"tool_result\"") || l.Contains("\"isMeta\":true") || l.Contains("\"isCompactSummary\":true")) return;
        int at = l.IndexOf("\"role\":\"user\",\"content\":", StringComparison.Ordinal);
        if (at < 0) return;
        at += 24;
        string t = at < l.Length && l[at] == '"' ? Text(l, at + 1) : string.Join(" ", Texts(l, "{\"type\":\"text\",\"text\":\"").Where(x => !x.StartsWith("<")));
        // What the program wrote by itself begins with a mark.
        if (t == "" || t.StartsWith("<") || t.StartsWith("[Request interrupted") || t.StartsWith("This session is being continued")) return;
        int words = Words(t);
        this["prompts"]++;
        this["longest"] = Math.Max(this["longest"], words);
        this["please"] += Kind_.Matches(t).Count;
        DateTime when;
        var m = Time.Match(l);
        if (!m.Success || !DateTime.TryParse(m.Groups[1].Value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out when)) return;
        when = when.ToLocalTime();
        string day = when.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        long had; Days.TryGetValue(day, out had);
        Days[day] = had + 1;
        Hours[when.Hour]++;
    }
}

static class Facts
{
    static string file, thrownFile, logs;
    static Tally now;
    static int busy;
    static DateTime counted;
    public static long Thrown;
    public static bool Known { get { return now != null; } }
    static readonly Random Chance = new Random();

    public static void Load(string dir, string itsLogs)
    {
        file = Path.Combine(dir, "wissen.txt"); thrownFile = Path.Combine(dir, "geworfen.txt"); logs = itsLogs;
        now = File.Exists(file) ? Tally.Load(file) : null; counted = new DateTime();
        try { Thrown = File.Exists(thrownFile) ? long.Parse(File.ReadAllText(thrownFile)) : 0; } catch (Exception) { Thrown = 0; }
    }

    public static void Throw() { Thrown++; if (thrownFile != null) try { File.WriteAllText(thrownFile, Thrown.ToString()); } catch (Exception) { } }

    /// Counts what is new, slowly and behind everything else, at most once in `minutes`; `done`
    /// is told on that other thread.
    public static void Count(double minutes, Action done)
    {
        if (file == null || (DateTime.Now - counted).TotalMinutes < minutes || Interlocked.Exchange(ref busy, 1) == 1) return;
        new Thread(delegate() {
            try
            {
                var t = Tally.Load(file);
                if (Directory.Exists(logs))
                    foreach (var log in Directory.GetDirectories(logs).SelectMany(d => Directory.GetFiles(d, "*.jsonl")).OrderBy(File.GetLastWriteTimeUtc))
                        try { t.Add(log); } catch (IOException) { } catch (UnauthorizedAccessException) { }
                t.Save(file);
                now = t; counted = DateTime.Now;
            }
            catch (Exception) { }
            busy = 0;
            done();
        }) { IsBackground = true, Priority = ThreadPriority.Lowest }.Start();
    }

    static string N(double n) { return n.ToString("N0", L.Culture); }
    static string D(string day) { return DateTime.ParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("d", L.Culture); }

    /// The longest row of days without a gap.
    public static int Streak(IEnumerable<string> days)
    {
        int best = 0, run = 0; DateTime was = DateTime.MinValue;
        foreach (var d in days.Select(d => DateTime.ParseExact(d, "yyyy-MM-dd", CultureInfo.InvariantCulture))) { run = was != DateTime.MinValue && (d - was).Days == 1 ? run + 1 : 1; best = Math.Max(best, run); was = d; }
        return best;
    }

    /// All there is to say by now, each a whole sentence. What is not worth it yet is left out.
    public static List<string> All()
    {
        var l = new List<string>();
        var t = now;
        Action<bool, string> say = (worth, text) => { if (worth) l.Add(text); };
        if (t != null)
        {
            say(t["prompts"] > 1, L.T("f_prompts", N(t["prompts"])));
            say(t["answers"] > 1, L.T("f_answers", N(t["answers"])));
            say(t["sessions"] > 1, L.T("f_sessions", N(t["sessions"])));
            say(t["tools"] > 1, L.T("f_tools", N(t["tools"])));
            say(t["commands"] > 1, L.T("f_commands", N(t["commands"])));
            say(t["lines"] > 100, L.T("f_lines", N(t["lines"]), N(Math.Ceiling(t["lines"] / 50.0))));
            say(t["lines"] > 1000, L.T("f_paper", N(t["lines"] * 0.0045)));
            say(t["words"] > 500, L.T("f_words", N(t["words"])));
            say(t["words"] > 18000, L.T("f_aloud", N(t["words"] / 150.0 / 60)));
            say(t.Files.Count > 1, L.T("f_files", N(t.Files.Count)));
            say(t["reads"] > 1, L.T("f_reads", N(t["reads"])));
            say(t["web"] > 1, L.T("f_web", N(t["web"])));
            say(t["tokens"] > 1000, L.T("f_tokens", N(t["tokens"])));
            say(t["prompts"] > 20, L.T("f_hour", Array.IndexOf(t.Hours, t.Hours.Max())));
            say(t.Hours.Take(5).Sum() > 4, L.T("f_night", N(t.Hours.Take(5).Sum())));
            say(Streak(t.Days.Keys) > 1, L.T("f_streak", N(Streak(t.Days.Keys))));
            if (t.Days.Count > 1)
            {
                l.Add(L.T("f_days", N(t.Days.Count), D(t.Days.Keys.First())));
                var most = t.Days.OrderByDescending(d => d.Value).First();
                say(most.Value > 1, L.T("f_busiest", D(most.Key), N(most.Value)));
            }
            say(t["please"] > 1, L.T("f_please", N(t["please"])));
            say(t["longest"] > 20, L.T("f_longest", N(t["longest"])));
        }
        say(Thrown > 1, L.T("f_thrown", N(Thrown)));
        return l;
    }

    static string last = "";
    /// Any of them but the one told last; "" where there is none.
    public static string One()
    {
        var all = All();
        if (all.Count > 1) all.Remove(last);
        return last = all.Count == 0 ? "" : all[Chance.Next(all.Count)];
    }
}
