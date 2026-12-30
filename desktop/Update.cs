// Keeps Clawd.exe up to date: asks GitHub for the newest release and takes its place.
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;

[assembly: AssemblyVersion("0.5.4")]
[assembly: AssemblyTitle("Clawd")]
[assembly: AssemblyProduct("Clawd")]

static class Update
{
    const string Site = "https://github.com/bxn2720/clawd-pet";
    const int First = 30000, Every = 6 * 60 * 60 * 1000;

    static string dir;
    static int looking;
    static Timer timer;
    static volatile string ready;
    static readonly Stopwatch clock = Stopwatch.StartNew();
    static long lookedAt = long.MinValue / 2; // not yet
    static bool wasResting;
    const int Nap = 10 * 60 * 1000; // falling asleep again and again he does not ask each time

    static string Me { get { return Process.GetCurrentProcess().MainModule.FileName; } }
    static string Choice { get { return Path.Combine(dir, "update.txt"); } }
    public static readonly Version Mine = Assembly.GetExecutingAssembly().GetName().Version;

    /// A newer Clawd.exe is here, whole and checked.
    public static bool Ready { get { return ready != null && On; } }

    /// `update.txt`: "off" where the person does not want it.
    public static bool On
    {
        get
        {
            try { return dir != null && !(File.Exists(Choice) && File.ReadAllText(Choice).Trim() == "off"); }
            catch (Exception) { return false; }
        }
    }

    static string Pace { get { return Path.Combine(dir, "updatezeit.txt"); } }

    /// `updatezeit.txt`: every how many hours he looks, 0 for only while he sleeps.
    public static int Hours
    {
        get
        {
            int h;
            try { return File.Exists(Pace) && int.TryParse(File.ReadAllText(Pace).Trim(), out h) && h >= 0 && h <= 168 ? h : 6; }
            catch (Exception) { return 6; }
        }
    }

    static int Period { get { int h = Hours; return h == 0 ? Timeout.Infinite : Every / 6 * h; } }

    /// Every `hours`, 0 for only while he sleeps, below 0 for never.
    public static void Set(int hours)
    {
        File.WriteAllText(Choice, hours < 0 ? "off" : "on");
        if (hours >= 0) File.WriteAllText(Pace, hours.ToString());
        if (hours >= 0 && timer != null) timer.Change(0, Period);
    }

    /// Told again and again whether he rests: as he falls asleep he looks, and in a long
    /// sleep once an hour.
    public static void Rest(bool resting)
    {
        bool began = resting && !wasResting;
        wasResting = resting;
        if (!resting || timer == null) return;
        long at = Interlocked.Read(ref lookedAt), now = clock.ElapsedMilliseconds;
        if (now - at < (began ? Nap : Every / 6)) { if (began) wasResting = now - at >= Nap; return; }
        Interlocked.Exchange(ref lookedAt, now);
        ThreadPool.QueueUserWorkItem(delegate { Look(); });
    }

    public static void Load(string to) { dir = to; }

    public static void Watch()
    {
        // Built from its source: whoever does that updates the source.
        if (File.Exists(Path.Combine(Path.GetDirectoryName(Me), "Pet.cs"))) return;
        ThreadPool.QueueUserWorkItem(delegate { Clean(); });
        timer = new Timer(delegate { Look(); }, null, Hours == 0 ? Timeout.Infinite : First, Period);
    }

    static void Look()
    {
        if (!On || ready != null || Interlocked.Exchange(ref looking, 1) == 1) return;
        Interlocked.Exchange(ref lookedAt, clock.ElapsedMilliseconds);
        try
        {
            // .NET does not offer today's TLS by itself here.
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
            string tag = Newest();
            if (tag != null && Whole(new Version(tag.Substring(1))) > Whole(Mine)) ready = Fetch(tag);
        }
        catch (Exception) { } // no network, or GitHub is away: the next look will do
        finally { looking = 0; }
    }

    static Version Whole(Version v) { return new Version(v.Major, v.Minor, Math.Max(0, v.Build)); }

    static HttpWebRequest Ask(string url)
    {
        var r = (HttpWebRequest)WebRequest.Create(url);
        r.UserAgent = "Clawd"; r.Timeout = r.ReadWriteTimeout = 20000;
        return r;
    }

    /// The page of the latest release forwards to its tag.
    static string Newest()
    {
        var ask = Ask(Site + "/releases/latest");
        ask.AllowAutoRedirect = false;
        using (var answer = ask.GetResponse())
        {
            var m = Regex.Match(answer.Headers["Location"] ?? "", "^" + Regex.Escape(Site) + @"/releases/tag/(v\d{1,5}\.\d{1,5}\.\d{1,5})$");
            return m.Success ? m.Groups[1].Value : null;
        }
    }

    /// The file only where it came whole and is the version it is said to be.
    static string Fetch(string tag)
    {
        string folder = Path.Combine(dir, "update"), file = Path.Combine(folder, "Clawd.exe");
        Directory.CreateDirectory(folder);
        long size;
        using (var answer = Ask(Site + "/raw/" + tag + "/desktop/Clawd.exe").GetResponse())
        using (var from = answer.GetResponseStream())
        using (var to = File.Create(file))
        {
            size = answer.ContentLength;
            var some = new byte[65536];
            for (int n; (n = from.Read(some, 0, some.Length)) > 0;)
            {
                to.Write(some, 0, n);
                if (to.Length > 50000000) return null;
            }
            if (size >= 0 && to.Length != size) return null;
        }
        var name = AssemblyName.GetAssemblyName(file);
        return name.Name == "Clawd" && Whole(name.Version) == new Version(tag.Substring(1)) ? file : null;
    }

    /// Puts the new one where this one is and starts it; a running program can be renamed,
    /// not overwritten. False where that was not possible, and then all is as before.
    public static bool Swap(string where)
    {
        string me = Me, fresh = me + ".new", old = me + ".old", from = ready;
        ready = null;
        try
        {
            File.Copy(from, fresh, true);
            if (File.Exists(old)) File.Delete(old);
            File.Move(me, old);
            try
            {
                File.Move(fresh, me);
                Process.Start(new ProcessStartInfo(me, "--auto --updated " + where) { UseShellExecute = false });
            }
            catch (Exception)
            {
                if (File.Exists(me)) File.Delete(me);
                File.Move(old, me);
                throw;
            }
            File.SetAttributes(old, FileAttributes.Hidden);
            return true;
        }
        catch (Exception)
        {
            try { File.Delete(fresh); } catch (Exception) { }
            return false;
        }
    }

    /// The one before is gone from the folder as soon as it has ended.
    static void Clean()
    {
        for (int i = 0; i < 20; i++)
        {
            try
            {
                if (File.Exists(Me + ".old")) { File.SetAttributes(Me + ".old", FileAttributes.Normal); File.Delete(Me + ".old"); }
                if (Directory.Exists(Path.Combine(dir, "update"))) Directory.Delete(Path.Combine(dir, "update"), true);
                return;
            }
            catch (Exception) { Thread.Sleep(500); }
        }
    }
}
