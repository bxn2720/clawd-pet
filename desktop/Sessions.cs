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
        Func<string, string> bare = t => Regex.Replace(Clean(t), @"\s+", " ");
        var said = Last(s, 400);
        int at = said.FindLastIndex(m => m.You && bare(m.Text) == bare(words));
        var answer = at < 0 ? null : said.Skip(at + 1).LastOrDefault(m => !m.You);
        return answer == null ? null : answer.Text;
    }

    /// The last things said, oldest first.
    public List<Said> Last(Session s, int most)
    {
        var said = new List<Said>();
        if (!GoodLog(s.Log) || !Directory.Exists(logs)) return said;
        string file = Directory.GetDirectories(logs).Select(d => Path.Combine(d, s.Log + ".jsonl")).FirstOrDefault(File.Exists);
        if (file == null) return said;
        // Only the end is read: a log can be hundreds of megabytes long.
        foreach (int room in new[] { 400000, 4000000 })
        {
            said = Tail(file, room);
            if (said.Count >= most) break;
        }
        return said.Skip(Math.Max(0, said.Count - most)).ToList();
    }

    static List<Said> Tail(string file, int room)
    {
        var said = new List<Said>();
        byte[] bytes;
        bool cut;
        using (var f = Open(file))
        {
            cut = f.Length > room;
            if (cut) f.Seek(-room, SeekOrigin.End);
            bytes = new byte[Math.Min(room, f.Length)];
            int n = 0, got;
            while (n < bytes.Length && (got = f.Read(bytes, n, bytes.Length - n)) > 0) n += got;
        }
        var json = Json();
        foreach (var line in Encoding.UTF8.GetString(bytes).Split('\n').Skip(cut ? 1 : 0))
        {
            if (!line.Contains("\"message\"") || line.Contains("\"isMeta\":true") || line.Contains("\"isSidechain\":true")) continue;
            try
            {
                var d = json.DeserializeObject(line) as Dictionary<string, object>;
                string type = Get(d, "type") as string;
                if (type != "user" && type != "assistant") continue;
                object content = Get(Get(d, "message") as Dictionary<string, object>, "content");
                var words = content is string ? new[] { (string)content }
                    : ((content as object[]) ?? new object[0]).OfType<Dictionary<string, object>>().Where(b => "text".Equals(Get(b, "type"))).Select(b => Get(b, "text") as string ?? "");
                string text = Clean(string.Join("\n", words));
                if (text != "") said.Add(new Said { You = type == "user", Text = text });
            }
            catch (Exception) { }
        }
        return said;
    }

    /// What a person would call the message: no notes of the program in it.
    static string Clean(string t)
    {
        t = Regex.Replace(t, @"<(system-reminder|task-notification|local-command-[a-z]+|command-[a-z]+)>.*?</\1>", "", RegexOptions.Singleline);
        t = Regex.Replace(t, @"^\[(SYSTEM NOTIFICATION|Request interrupted|Image:).*", "", RegexOptions.Multiline);
        t = t.Replace("**", "").Trim();
        return t.Length > 600 ? t.Substring(0, 600).TrimEnd() + " \u2026" : t;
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
