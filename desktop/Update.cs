// Keeps Clawd.exe up to date: asks GitHub for the newest release and takes its place.
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;

[assembly: AssemblyVersion("0.5.10")]
[assembly: AssemblyTitle("Clawd")]
[assembly: AssemblyProduct("Clawd")]

static class Update
{
    const string Site = "https://github.com/bxn2720/clawd-pet";
    const int First = 30000, Step = 60000, Soon = 60000, Hour = 60 * 60 * 1000;

    public static readonly Version Mine = Assembly.GetExecutingAssembly().GetName().Version;
    static string dir;
    static int looking;
    static Timer timer;
    static volatile string ready;
    static volatile Version have = Whole(Mine); // the newest one he has: himself, or the one that is ready
    static long lookedAt; // 0: not yet
    static volatile int failed; // so many times in a row
    static bool wasResting;
    const int Nap = 10 * 60 * 1000; // falling asleep again and again he does not ask each time

    static string Me { get { return Process.GetCurrentProcess().MainModule.FileName; } }
    static string Choice { get { return Path.Combine(dir, "update.txt"); } }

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

    /// The clock on the wall: a timer stands still while the PC sleeps.
    static long Now { get { return DateTime.UtcNow.Ticks / 10000; } }

    /// Whether `usual` has gone by since he last looked. Where that came to nothing, with no
    /// network yet after the start for one, he tries again after 1, 2, 4... minutes.
    static bool Due(long usual)
    {
        long gone = Now - Interlocked.Read(ref lookedAt);
        if (failed > 0) usual = Math.Min(usual, Math.Min(Hour, (long)Soon << Math.Min(failed - 1, 10)));
        return gone < 0 || gone >= usual; // below 0: the clock was put back
    }

    /// Every `hours`, 0 for only while he sleeps, below 0 for never.
    public static void Set(int hours)
    {
        File.WriteAllText(Choice, hours < 0 ? "off" : "on");
        if (hours >= 0) File.WriteAllText(Pace, hours.ToString());
        if (hours >= 0 && timer != null) ThreadPool.QueueUserWorkItem(delegate { Look(); });
    }

    /// Told again and again whether he rests: as he falls asleep he looks, and in a long
    /// sleep once an hour.
    public static void Rest(bool resting)
    {
        bool began = resting && !wasResting;
        wasResting = resting;
        if (!resting || timer == null) return;
        if (!Due(began ? Nap : Hour)) { wasResting = !began; return; }
        Interlocked.Exchange(ref lookedAt, Now);
        ThreadPool.QueueUserWorkItem(delegate { Look(); });
    }

    public static void Load(string to) { dir = to; }

    public static void Watch()
    {
        // Built from its source: whoever does that updates the source.
        if (File.Exists(Path.Combine(Path.GetDirectoryName(Me), "Pet.cs"))) return;
        ThreadPool.QueueUserWorkItem(delegate { Clean(); });
        timer = new Timer(delegate { int h = Hours; if (h > 0 && Due((long)h * Hour)) Look(); }, null, First, Step);
    }

    static void Look()
    {
        if (!On || Interlocked.Exchange(ref looking, 1) == 1) return;
        Interlocked.Exchange(ref lookedAt, Now);
        bool well = false;
        try
        {
            // .NET does not offer today's TLS by itself here.
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
            string tag = Newest();
            var version = tag == null ? null : new Version(tag.Substring(1));
            if (version != null && version <= have) { well = true; failed = 0; }
            // Also while one is ready and waits for its moment: he goes straight to the newest.
            else if (version != null)
            {
                string file = Fetch(tag);
                if (file != null) { have = version; ready = file; well = true; }
            }
        }
        catch (Exception) { } // no network, or GitHub is away: he tries again soon
        finally { if (!well) failed++; looking = 0; }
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
        string folder = Path.Combine(dir, "update", tag), file = Path.Combine(folder, "Clawd.exe");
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
            have = Whole(Mine); failed++; Interlocked.Exchange(ref lookedAt, Now);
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
