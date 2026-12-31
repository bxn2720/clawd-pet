// Your last Claude sessions, as the Claude app keeps them on this computer.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

class Session
{
    public string Id = "", Log = "", Title = "", Folder = "";
    public double At;
    public bool Live; // the mod runs in it, so a prompt can go straight in

    /// The folder's name, or "" for a session that was started without one.
    public string Project { get { return Folder == "" || Folder.Contains("scratch-workspaces") ? "" : Path.GetFileName(Folder.TrimEnd('\\', '/')); } }

    public string When
    {
        get
        {
            var then = new DateTime(1970, 1, 1).AddMilliseconds(At).ToLocalTime();
            var ago = DateTime.Now - then;
            if (ago.TotalMinutes < 2) return L.T("justnow");
            if (ago.TotalMinutes < 60) return L.T("minutes", (int)ago.TotalMinutes);
            if (then.Date == DateTime.Today) return L.T("today", then.ToString("t", L.Culture));
            if (then.Date == DateTime.Today.AddDays(-1)) return L.T("yesterday", then.ToString("t", L.Culture));
            return then.ToString("d", L.Culture);
        }
    }
}

class Said { public bool You; public string Text; }

/// One step of the list Claude works through: "pending", "in_progress" or "completed".
class Doing { public string Text, State; }

/// That list, followed from call to call as Claude keeps it.
class Plan
{
    public List<Doing> Steps = new List<Doing>();
    public bool Missed; // a step came whose list was not read
    public bool Old;    // the person has written again since

    /// The tools that keep such a list; both spell a step the same way.
    public static bool Is(string tool) { return tool == "mcp__ccd_turn__update_plan" || tool == "TodoWrite"; }

    public void Take(Dictionary<string, object> input)
    {
        Func<string, object> get = k => { object v; return input != null && input.TryGetValue(k, out v) ? v : null; };
        var items = (get("items") ?? get("todos")) as object[];
        if (items != null)
        {
            Steps = items.OfType<Dictionary<string, object>>().Select(i => {
                object text, state;
                i.TryGetValue("content", out text); i.TryGetValue("status", out state);
                return new Doing { Text = text as string ?? "", State = state as string ?? "pending" };
            }).Where(i => i.Text != "").ToList();
            Missed = false;
        }
        Old = false;
        if (Steps.Count == 0) { Missed = items == null; return; }
        if (true.Equals(get("advance")))
        {
            Ended();
            var next = Steps.FirstOrDefault(i => i.State == "pending");
            if (next != null) next.State = "in_progress";
        }
        // These count from one.
        foreach (var n in (get("done") as object[]) ?? new object[0]) Set(n, "completed");
        if (get("start") != null) Set(get("start"), "in_progress");
    }

    void Set(object number, string state)
    {
        int n = number is int ? (int)number : 0;
        if (n > 0 && n <= Steps.Count) Steps[n - 1].State = state;
    }

    /// The step he was at is done: he went on to the next, or his answer is there.
    public void Ended() { foreach (var i in Steps) if (i.State == "in_progress") i.State = "completed"; }
}

/// The conversation of one session, read on as it grows.
class Story
{
    readonly string file;
    readonly JavaScriptSerializer json = new JavaScriptSerializer { MaxJsonLength = 60000000, RecursionLimit = 200 };
    long end; // read up to here, always behind a whole line
    public readonly List<Said> Said = new List<Said>();
    public Plan Plan = new Plan();

    /// Only the end is read: a log can be hundreds of megabytes long.
    public Story(string file, int most)
    {
        this.file = file;
        foreach (int room in new[] { 400000, 4000000 })
        {
            Said.Clear(); Plan = new Plan();
            foreach (var line in Back(room, long.MaxValue)) Take(line, false);
            if (Said.Count >= most) break;
        }
    }

    /// In long work the list lies further back than the last things said.
    public void FindPlan()
    {
        if (!Plan.Missed && (Plan.Steps.Count > 0 || Plan.Old)) return;
        Plan = new Plan();
        foreach (var line in Back(32000000, end)) Take(line, true);
    }

    /// Takes in what was added since.
    public void More()
    {
        if (new FileInfo(file).Length <= end) return;
        foreach (var line in Lines(end, long.MaxValue)) Take(line, false);
        if (Said.Count > 400) Said.RemoveRange(0, Said.Count - 400);
    }

    IEnumerable<string> Back(long room, long to)
    {
        long from = Math.Max(0, Math.Min(to, new FileInfo(file).Length) - room);
        // It begins somewhere within a line.
        return Lines(from, to).Skip(from > 0 ? 1 : 0);
    }

    /// The whole lines between the two; one that is still being written waits for the next time.
    string[] Lines(long from, long to)
    {
        byte[] bytes;
        int n = 0, got;
        using (var f = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
        {
            f.Seek(from, SeekOrigin.Begin);
            bytes = new byte[Math.Max(0, Math.Min(to, f.Length) - from)];
            while (n < bytes.Length && (got = f.Read(bytes, n, bytes.Length - n)) > 0) n += got;
        }
        int last = n == 0 ? -1 : Array.LastIndexOf(bytes, (byte)'\n', n - 1);
        if (last < 0) return new string[0];
        end = from + last + 1;
        return Encoding.UTF8.GetString(bytes, 0, last).Split('\n');
    }

    void Take(string line, bool planOnly)
    {
        // The other kinds of lines, some of them very long, are passed over unread.
        bool his = line.Contains("\"type\":\"assistant\"");
        if (!his && !line.Contains("\"type\":\"user\"") || !line.Contains("\"message\"") || line.StartsWith("{\"type\":\"api-request")) return;
        if (line.Contains("\"isMeta\":true") || line.Contains("\"isSidechain\":true") || line.Contains("\"isCompactSummary\":true")) return;
        bool ended = his && line.Contains("\"stop_reason\":\"end_turn\"");
        if (planOnly && (his ? !ended && !line.Contains("update_plan\"") && !line.Contains("\"TodoWrite\"") : line.Contains("\"tool_result\""))) return;
        try
        {
            var d = json.DeserializeObject(line) as Dictionary<string, object>;
            string type = Get(d, "type") as string;
            if (type != "user" && type != "assistant") return;
            object content = Get(Get(d, "message") as Dictionary<string, object>, "content");
            var parts = ((content as object[]) ?? new object[0]).OfType<Dictionary<string, object>>().ToList();
            var words = content is string ? new[] { (string)content } : parts.Where(b => "text".Equals(Get(b, "type"))).Select(b => Get(b, "text") as string ?? "");
            string text = Clean(string.Join("\n", words));
            if (text != "") Said.Add(new Said { You = type == "user", Text = text });
            if (type == "user") { if (text != "") Plan.Old = true; return; }
            foreach (var b in parts)
                if ("tool_use".Equals(Get(b, "type")) && Plan.Is(Get(b, "name") as string)) Plan.Take(Get(b, "input") as Dictionary<string, object>);
            if (ended) Plan.Ended();
        }
        catch (Exception) { }
    }

    static object Get(Dictionary<string, object> d, string k) { object v; return d != null && d.TryGetValue(k, out v) ? v : null; }

    /// What a person would call the message: no notes of the program in it.
    public static string Clean(string t)
    {
        t = Regex.Replace(t, @"<(system-reminder|task-notification|local-command-[a-z]+|command-[a-z]+)>.*?</\1>", "", RegexOptions.Singleline);
        t = Regex.Replace(t, @"^\[(SYSTEM NOTIFICATION|Request interrupted|Image:).*", "", RegexOptions.Multiline);
        t = t.Replace("**", "").Trim();
        return t.Length > 600 ? t.Substring(0, 600).TrimEnd() + " \u2026" : t;
    }
}

/// How things stand in a session, at one look.
class News
{
    public List<Said> Said = new List<Said>();
    public List<Doing> Steps = new List<Doing>();
    public bool Works, Permission;
    public Ask Ask;
}

class Sessions
{
    readonly string pet, store, logs;

    /// `pet`: the folder shared with the mod; `store`: the app's own; `logs`: the conversations.
    public Sessions(string pet, string store, string logs)
    {
        this.pet = pet; this.store = store; this.logs = logs;
        Directory.CreateDirectory(Path.Combine(pet, "prompts"));
    }

    public static Sessions OfThisPc(string pet)
    {
        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return new Sessions(pet, Path.Combine(local, "Claude-Data"), Path.Combine(home, ".claude", "projects"));
    }

    static readonly DateTime Epoch = new DateTime(1970, 1, 1);
    static double Now { get { return (DateTime.UtcNow - Epoch).TotalMilliseconds; } }
    static object Get(Dictionary<string, object> d, string k) { object v; return d != null && d.TryGetValue(k, out v) ? v : null; }
    static JavaScriptSerializer Json() { return new JavaScriptSerializer { MaxJsonLength = 60000000, RecursionLimit = 200 }; }

    static FileStream Open(string file) { return new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete); }

    static Dictionary<string, object> Load(string file)
    {
        using (var f = Open(file)) using (var r = new StreamReader(f, Encoding.UTF8)) return Json().DeserializeObject(r.ReadToEnd()) as Dictionary<string, object>;
    }

    IEnumerable<FileInfo> Files()
    {
        // <store>/<app>/claude-code-sessions/<account>/<organization>/local_*.json
        if (!Directory.Exists(store)) yield break;
        foreach (var app in Directory.GetDirectories(store))
        {
            string root = Path.Combine(app, "claude-code-sessions");
            if (!Directory.Exists(root)) continue;
            foreach (var account in Directory.GetDirectories(root))
                foreach (var org in Directory.GetDirectories(account))
                    foreach (var file in new DirectoryInfo(org).GetFiles("local_*.json")) yield return file;
        }
    }

    public List<Session> Recent(int most)
    {
        var list = new List<Session>();
        foreach (var file in Files().OrderByDescending(f => f.LastWriteTimeUtc).Take(most * 3))
        {
            try
            {
                var d = Load(file.FullName);
                var s = new Session { Id = Get(d, "sessionId") as string ?? "", Log = Get(d, "cliSessionId") as string ?? "", Title = Get(d, "title") as string ?? "", Folder = Get(d, "originCwd") as string ?? Get(d, "cwd") as string ?? "", At = Convert.ToDouble(Get(d, "lastActivityAt") ?? 0) };
                if (true.Equals(Get(d, "isArchived")) || !Regex.IsMatch(s.Id, "^local_[A-Za-z0-9-]{1,64}$")) continue;
                if (s.Title.Trim() == "") s.Title = L.T("untitled");
                s.Live = IsLive(s);
                list.Add(s);
            }
            catch (Exception) { }
        }
        return list.OrderByDescending(s => s.At).Take(most).ToList();
    }

    static bool GoodLog(string id) { return Regex.IsMatch(id, "^[A-Za-z0-9-]{8,64}$"); }

    public bool IsLive(Session s)
    {
        if (!GoodLog(s.Log)) return false;
        try { return Now - Convert.ToDouble(Get(Load(Path.Combine(pet, "sessions", s.Log + ".json")), "at")) < 75000; }
        catch (Exception) { return false; }
    }

    /// What Claude does there: "working", "ask" while it waits for the person, "idle", "" when it is gone.
    public string Doing(Session s)
    {
        if (!IsLive(s)) return "";
        try
        {
            var d = Load(Path.Combine(pet, "sessions", s.Log + ".json"));
            return Get(d, "ask") != null || true.Equals(Get(d, "permission")) ? "ask" : true.Equals(Get(d, "working")) ? "working" : "idle";
        }
        catch (Exception) { return "working"; } // being written just now
    }

    /// The last thing Claude said to these very words, or null while there is none.
    public string AnswerTo(Session s, string words)
    {
        Func<string, string> bare = t => Regex.Replace(Story.Clean(t), @"\s+", " ");
        var said = Last(s, 400);
        int at = said.FindLastIndex(m => m.You && bare(m.Text) == bare(words));
        var answer = at < 0 ? null : said.Skip(at + 1).LastOrDefault(m => !m.You);
        return answer == null ? null : answer.Text;
    }

    string LogOf(Session s)
    {
        if (!GoodLog(s.Log) || !Directory.Exists(logs)) return null;
        return Directory.GetDirectories(logs).Select(d => Path.Combine(d, s.Log + ".jsonl")).FirstOrDefault(File.Exists);
    }

    /// The last things said, oldest first.
    public List<Said> Last(Session s, int most)
    {
        string file = LogOf(s);
        return file == null ? new List<Said>() : Ending(new Story(file, most).Said, most);
    }

    static List<Said> Ending(List<Said> said, int most) { return said.Skip(Math.Max(0, said.Count - most)).ToList(); }

    /// Follows a session: each call of what it returns is a look at how things stand there.
    public Func<News> Follow(Session s, int most)
    {
        Story story = null;
        var was = new News();
        return () => {
            var now = new News { Works = was.Works, Permission = was.Permission, Ask = was.Ask };
            if (story != null) story.More();
            else
            {
                string file = LogOf(s);
                if (file != null) { story = new Story(file, most); story.FindPlan(); }
            }
            if (story != null)
            {
                now.Said = Ending(story.Said, most);
                if (!story.Plan.Old) now.Steps = story.Plan.Steps.Select(i => new Doing { Text = i.Text, State = i.State }).ToList();
            }
            try
            {
                string told = Path.Combine(pet, "sessions", s.Log + ".json");
                var d = GoodLog(s.Log) && File.Exists(told) ? Load(told) : null;
                bool here = d != null && Now - Convert.ToDouble(Get(d, "at")) < 75000;
                now.Ask = here ? Link.Parse(Get(d, "ask") as Dictionary<string, object>) : null;
                now.Works = here && true.Equals(Get(d, "working"));
                now.Permission = here && now.Ask == null && true.Equals(Get(d, "permission"));
            }
            catch (Exception) { } // being written just now: as it was a moment ago
            return was = now;
        };
    }

    string PromptFile(Session s) { return Path.Combine(pet, "prompts", s.Log + ".json"); }

    /// Hands a prompt to the mod in that session.
    public void Send(Session s, string text)
    {
        string to = PromptFile(s), tmp = to + ".tmp";
        File.WriteAllText(tmp, Json().Serialize(new Dictionary<string, object> { { "text", text }, { "at", Math.Floor(Now) } }), new UTF8Encoding(false));
        if (File.Exists(to)) File.Delete(to);
        File.Move(tmp, to);
    }

    /// Whether the prompt was fetched; what nobody fetches is taken back.
    public bool Fetched(Session s) { return !File.Exists(PromptFile(s)); }
    public void TakeBack(Session s) { try { File.Delete(PromptFile(s)); } catch (Exception) { } }

    public static string LinkTo(Session s) { return "claude://code/continue?session=" + s.Id; }

    /// A new session in the folder, the prompt ready in its box. A long one does not fit a link: null.
    public static string LinkToNew(string folder, string text)
    {
        string link = "claude://code/new?" + (folder == "" ? "" : "folder=" + Uri.EscapeDataString(folder) + "&") + "q=" + Uri.EscapeDataString(text);
        return link.Length < 1900 ? link : null;
    }
}
