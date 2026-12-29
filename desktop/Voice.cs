// Speaking instead of typing: a talk with a session, out loud in both directions.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using Windows.Foundation;
using Windows.Media.SpeechRecognition;
using Windows.Media.SpeechSynthesis;
using Windows.Storage.Streams;

/// What listens. `Ended` says why by itself: "" nothing was said, "setting" Windows does
/// not allow it yet, "mic" there is no microphone for it, "other" anything else.
interface IEar
{
    Action<string> Guess { set; }
    Action<string> Heard { set; }
    Action<string> Ended { set; }
    void Start(string language);
    void Stop();
}

interface IMouth
{
    void Say(string text, string language, Action done);
    void Stop();
}

/// The compiler that comes with Windows cannot wait for these by itself.
static class Soon
{
    static void End<T>(TaskCompletionSource<T> t, Func<T> get) { try { t.TrySetResult(get()); } catch (Exception e) { t.TrySetException(e); } }

    public static Task<T> Of<T>(IAsyncOperation<T> what)
    {
        var t = new TaskCompletionSource<T>();
        what.Completed = (o, s) => End(t, o.GetResults);
        return t.Task;
    }

    public static Task<uint> Of(DataReaderLoadOperation what)
    {
        var t = new TaskCompletionSource<uint>();
        what.Completed = (o, s) => End(t, o.GetResults);
        return t.Task;
    }

    public static Task<bool> Of(IAsyncAction what)
    {
        var t = new TaskCompletionSource<bool>();
        what.Completed = (o, s) => End(t, () => { o.GetResults(); return true; });
        return t.Task;
    }
}

/// The dictation of Windows, the one that needs its "online speech recognition".
class WindowsEar : IEar
{
    public Action<string> Guess { private get; set; }
    public Action<string> Heard { private get; set; }
    public Action<string> Ended { private get; set; }
    readonly Dispatcher home = Dispatcher.CurrentDispatcher;
    SpeechRecognizer now;
    int run;

    void Tell(int mine, Action what) { home.BeginInvoke(new Action(delegate { if (mine == run) what(); })); }

    public async void Start(string language)
    {
        Stop();
        int mine = run;
        SpeechRecognizer r = null;
        string why = null;
        try
        {
            var tongue = SpeechRecognizer.SupportedTopicLanguages.FirstOrDefault(l => l.LanguageTag.StartsWith(language, StringComparison.OrdinalIgnoreCase));
            r = tongue == null ? new SpeechRecognizer() : new SpeechRecognizer(tongue);
            now = r;
            r.Constraints.Add(new SpeechRecognitionTopicConstraint(SpeechRecognitionScenario.Dictation, "dictation"));
            r.HypothesisGenerated += (s, e) => { string t = e.Hypothesis.Text; Tell(mine, () => Guess(t)); };
            r.ContinuousRecognitionSession.AutoStopSilenceTimeout = TimeSpan.FromSeconds(25);
            r.ContinuousRecognitionSession.ResultGenerated += (s, e) => {
                string t = e.Result.Confidence == SpeechRecognitionConfidence.Rejected ? "" : e.Result.Text;
                Tell(mine, () => Heard(t));
            };
            r.ContinuousRecognitionSession.Completed += (s, e) => { string w = Why(e.Status); Tell(mine, () => { Stop(); Ended(w); }); };
            var ready = await Soon.Of(r.CompileConstraintsAsync());
            if (mine != run) return;
            if (ready.Status != SpeechRecognitionResultStatus.Success) why = Why(ready.Status);
            else await Soon.Of(r.ContinuousRecognitionSession.StartAsync());
            // Stopped while it was still starting.
            if (mine != run) Close(r);
        }
        catch (Exception e) { why = Why(e.HResult); }
        if (why != null) Tell(mine, () => { Stop(); Ended(why); });
    }

    static string Why(SpeechRecognitionResultStatus s)
    {
        return s == SpeechRecognitionResultStatus.Success || s == SpeechRecognitionResultStatus.TimeoutExceeded || s == SpeechRecognitionResultStatus.UserCanceled ? ""
            : s == SpeechRecognitionResultStatus.MicrophoneUnavailable ? "mic" : "other";
    }

    /// The privacy setting is off; access denied or no device to record with.
    public static string Why(int code)
    {
        uint c = unchecked((uint)code);
        return c == 0x80045509 ? "setting" : c == 0x80070005 || c == 0xC00DABE0 || c == 0x80070490 ? "mic" : "other";
    }

    static async void Close(SpeechRecognizer r)
    {
        try { await Soon.Of(r.ContinuousRecognitionSession.CancelAsync()); } catch (Exception) { } // it did not run
        try { r.Dispose(); } catch (Exception) { }
    }

    public void Stop()
    {
        run++;
        var r = now;
        now = null;
        if (r != null) Close(r);
    }
}

/// One of the voices Windows has, played by the program itself.
class WindowsMouth : IMouth
{
    readonly Dispatcher home = Dispatcher.CurrentDispatcher;
    System.Media.SoundPlayer player;
    int run;

    public static async Task<byte[]> Make(string text, string language)
    {
        using (var synth = new SpeechSynthesizer())
        {
            var usual = SpeechSynthesizer.DefaultVoice;
            if (!usual.Language.StartsWith(language, StringComparison.OrdinalIgnoreCase))
                synth.Voice = SpeechSynthesizer.AllVoices.FirstOrDefault(v => v.Language.StartsWith(language, StringComparison.OrdinalIgnoreCase)) ?? usual;
            using (var made = await Soon.Of(synth.SynthesizeTextToStreamAsync(text)))
            using (var from = new DataReader(made.GetInputStreamAt(0)))
            {
                var sound = new byte[(int)made.Size];
                await Soon.Of(from.LoadAsync((uint)sound.Length));
                from.ReadBytes(sound);
                return sound;
            }
        }
    }

    public async void Say(string text, string language, Action done)
    {
        Stop();
        int mine = run;
        byte[] sound = null;
        try { sound = await Make(text, language); } catch (Exception) { } // no voice here: he goes on without
        if (mine != run) return;
        ThreadPool.QueueUserWorkItem(delegate {
            try
            {
                if (sound != null)
                    using (var p = new System.Media.SoundPlayer(new MemoryStream(sound))) { player = p; if (mine == run) p.PlaySync(); }
            }
            catch (Exception) { }
            home.BeginInvoke(new Action(delegate { if (mine == run) done(); }));
        });
    }

    public void Stop()
    {
        run++;
        var p = player;
        player = null;
        try { if (p != null) p.Stop(); } catch (Exception) { }
    }
}

/// The talk itself: he listens, sends what was said after a pause, waits for Claude, reads
/// the answer aloud and listens again, until the person ends it or says nothing.
class Talk
{
    readonly IEar ear;
    readonly IMouth mouth;
    readonly DispatcherTimer tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
    readonly Stopwatch clock = Stopwatch.StartNew();

    public Action<string> Show = delegate { };   // the words, as they come
    public Action<string> Note = delegate { };   // what he is doing
    public Action<string> Over = delegate { };   // ended, and why as `IEar.Ended` says it; "live": the session is gone
    public Func<string> Doing = () => "";        // "working", "ask", "idle", or "" for a session that is gone
    public Func<string, string> Answer = t => null;
    public Action<string> Send = delegate { };
    public Func<bool> Fetched = () => true;
    public Action TakeBack = delegate { };
    public double Pause = 1800, Patience = 90000;

    string stage = "off", said = "", guess = "", mine = "";
    double since;
    int idle, run;
    bool heard, looking;

    public bool On { get { return stage != "off"; } }
    public string Stage { get { return stage; } }

    public Talk(IEar ear, IMouth mouth)
    {
        this.ear = ear; this.mouth = mouth;
        ear.Guess = t => { if (stage != "listen") return; guess = t; since = Now; Show(Join(said, guess)); };
        ear.Heard = t => {
            if (stage != "listen") return;
            guess = "";
            if (t.Trim() != "") { said = Join(said, t); heard = true; }
            since = Now; Show(said);
        };
        ear.Ended = why => { if (stage != "listen") return; if (why == "" && heard) Submit(said); else End(why); };
        tick.Tick += delegate { Step(); };
    }

    double Now { get { return clock.Elapsed.TotalMilliseconds; } }
    static string Join(string a, string b) { return (a.Trim() + " " + b.Trim()).Trim(); }

    /// `begun`: what stands in the box already.
    public void Start(string begun) { tick.Start(); Listen(begun); }

    void Go(string to) { stage = to; since = Now; idle = 0; run++; looking = false; }

    void Listen(string begun)
    {
        Go("listen");
        said = begun.Trim(); guess = ""; heard = false;
        Note(L.T("hearing"));
        ear.Start(L.Code);
    }

    public void Submit(string text)
    {
        ear.Stop(); mouth.Stop();
        mine = text.Trim();
        Go("send");
        Show("");
        Note(L.T("sending"));
        try { Send(mine); } catch (Exception) { End("other"); }
    }

    public void Stop() { if (On) End(""); }

    void End(string why)
    {
        Go("off");
        tick.Stop(); ear.Stop(); mouth.Stop();
        Over(why);
    }

    void Step()
    {
        if (stage == "listen")
        {
            // A guess that nothing more comes to counts as said.
            if (guess != "" && Now - since > Pause * 2) { said = Join(said, guess); guess = ""; heard = true; }
            if (heard && guess == "" && Now - since > Pause) Submit(said);
        }
        else if (stage == "send")
        {
            if (Fetched()) { Go("wait"); Note(L.T("claudeworks")); }
            else if (Now - since > 6000) { TakeBack(); Show(mine); End("live"); }
        }
        else if (stage == "wait") Wait();
    }

    void Wait()
    {
        string doing = Doing();
        if (doing == "") { End("live"); return; }
        if (doing != "idle") { idle = 0; since = Now; Note(L.T(doing == "ask" ? "claudeasks" : "claudeworks")); return; }
        // Idle also for a moment before it begins; only an answer to these very words counts.
        if (Now - since > Patience) { End(""); return; }
        if (++idle < 3 || looking) return;
        looking = true;
        int now = run;
        string to = mine;
        var home = Dispatcher.CurrentDispatcher;
        ThreadPool.QueueUserWorkItem(delegate {
            string found = null;
            try { found = Answer(to); } catch (Exception) { }
            home.BeginInvoke(new Action(delegate {
                if (now != run) return;
                looking = false; idle = 0;
                if (found != null) Read(found);
            }));
        });
    }

    void Read(string answer)
    {
        Go("read");
        Note(L.T("reads"));
        mouth.Say(Plain(answer), L.Code, delegate { if (stage == "read") Listen(""); });
    }

    /// An answer as one would read it out: no code, tables, addresses or marks.
    public static string Plain(string t)
    {
        bool isCut = t.EndsWith("\u2026");
        t = Regex.Replace(t, @"```.*?(```|$)", " ", RegexOptions.Singleline);
        t = Regex.Replace(t, @"^\s*\|.*$", "", RegexOptions.Multiline);
        t = Regex.Replace(t, @"!?\[([^\]]*)\]\([^)]*\)?", "$1");
        t = Regex.Replace(t, @"https?://\S+", "");
        t = Regex.Replace(t, @"^\s*(#+|[-*>]|\d+\.)\s+", "", RegexOptions.Multiline);
        t = Regex.Replace(t, @"[`*_#]|[\uD800-\uDFFF]", "").Trim();
        // Every line a sentence, so that the voice takes a breath.
        t = Regex.Replace(t, @"([^.!?:;,\s])[ \t]*\r?\n\s*", "$1. ");
        t = Regex.Replace(t, @"\s+", " ");
        if (isCut)
        {
            t = t.TrimEnd('\u2026', ' ', '.');
            int end = t.LastIndexOfAny(new[] { '.', '!', '?' });
            if (end > 80) t = t.Substring(0, end + 1);
        }
        return t;
    }
}
