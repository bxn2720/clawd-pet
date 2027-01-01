// "Claude!" - he listens for that one word and opens his window; the same word again, or
// "bye, Claude", closes it. The recogniser of Windows
// that does it works on the PC alone: it needs no network, and nothing it hears is kept.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Speech.Recognition;
using System.Speech.Recognition.SrgsGrammar;
using System.Threading;
using System.Windows.Threading;

/// `ruf.txt`: "on" where he shall listen for his name. Off until the person wants it,
/// because the microphone stays open for it. `diktat.txt`: "off" where the chat that is
/// chosen then shall only open, without the dictation of the app.
static class Call
{
    static string file, dictate;
    public static bool On, Dictates = true;
    public static string Why = ""; // what keeps him from listening: "", "mic" or "pack"

    public static void Load(string dir)
    {
        file = Path.Combine(dir, "ruf.txt");
        try { On = File.Exists(file) && File.ReadAllText(file).Trim() == "on"; } catch (Exception) { On = false; }
        dictate = Path.Combine(dir, "diktat.txt");
        try { Dictates = !(File.Exists(dictate) && File.ReadAllText(dictate).Trim() == "off"); } catch (Exception) { Dictates = true; }
    }

    public static void Set(bool on) { On = on; Why = ""; File.WriteAllText(file, on ? "on" : "off"); }
    public static void SetDictates(bool on) { Dictates = on; File.WriteAllText(dictate, on ? "on" : "off"); }
}

/// Whether the person talks with the Claude app. It starts when the app records, and it goes on
/// while the app answers out loud, in case it closes the microphone for that.
class Turns
{
    public const double After = 4000, Answer = 120000; // a breath between two turns; the longest answer
    double heard, recorded;
    public bool On { get; private set; }

    public bool Next(bool records, bool sounds, double now)
    {
        if (records) heard = recorded = now;
        else if (On && sounds && now - recorded < Answer) heard = now;
        return On = records || On && now - heard < After;
    }
}

/// The voice mode of the Claude app and its dictation: there "Claude" is said to the app and not
/// to him. Windows knows which program records; what it records nobody asks here.
static class AppTalk
{
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Devices { }
    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDevices { [PreserveSig] int EnumAudioEndpoints(int flow, int mask, out IDeviceList all); }
    [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDeviceList { [PreserveSig] int GetCount(out int n); [PreserveSig] int Item(int i, out IDevice d); }
    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDevice { [PreserveSig] int Activate(ref Guid id, int context, IntPtr with, [MarshalAs(UnmanagedType.IUnknown)] out object what); }
    [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ISessions { [PreserveSig] int Control(); [PreserveSig] int Volume(); [PreserveSig] int GetSessionEnumerator(out ISessionList all); }
    [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ISessionList { [PreserveSig] int GetCount(out int n); [PreserveSig] int GetSession(int i, [MarshalAs(UnmanagedType.IUnknown)] out object s); }
    [ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ISession
    {
        [PreserveSig] int GetState(out int state);
        [PreserveSig] int a(); [PreserveSig] int b(); [PreserveSig] int c(); [PreserveSig] int d(); [PreserveSig] int e();
        [PreserveSig] int f(); [PreserveSig] int g(); [PreserveSig] int h(); [PreserveSig] int i(); [PreserveSig] int j();
        [PreserveSig] int GetProcessId(out uint id);
    }
    [ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMeter { [PreserveSig] int GetPeakValue(out float peak); }

    const int Plays = 0, Records = 1;
    static volatile bool on;
    public static bool On { get { return on; } }
    public static Func<bool> Recording = delegate { return Uses(Records); }, Sounding = delegate { return Uses(Plays); };

    static void Free(object o) { if (o != null) Marshal.ReleaseComObject(o); }

    /// Whether the Claude app records right now, or can be heard.
    static bool Uses(int flow)
    {
        object devices = new Devices();
        IDeviceList all = null;
        try
        {
            int n;
            if (((IDevices)devices).EnumAudioEndpoints(flow, 1, out all) != 0 || all.GetCount(out n) != 0) return false;
            for (int i = 0; i < n; i++)
            {
                IDevice device = null; object sessions = null; ISessionList list = null;
                try
                {
                    var id = typeof(ISessions).GUID;
                    int count;
                    if (all.Item(i, out device) != 0 || device.Activate(ref id, 23, IntPtr.Zero, out sessions) != 0) continue;
                    if (((ISessions)sessions).GetSessionEnumerator(out list) != 0 || list.GetCount(out count) != 0) continue;
                    for (int k = 0; k < count; k++)
                    {
                        object session;
                        if (list.GetSession(k, out session) != 0) continue;
                        try { if (Is(session, flow)) return true; } finally { Free(session); }
                    }
                }
                finally { Free(list); Free(sessions); Free(device); }
            }
            return false;
        }
        finally { Free(all); Free(devices); }
    }

    static bool Is(object session, int flow)
    {
        int state; uint id; float peak;
        var s = (ISession)session;
        if (s.GetState(out state) != 0 || state != 1 || s.GetProcessId(out id) < 0 || id == 0) return false;
        // Its sound stays open for a while after the last word, so here the loudness counts.
        if (flow == Plays && (((IMeter)session).GetPeakValue(out peak) != 0 || peak < 0.001f)) return false;
        return Path.GetFileName(Games.PathOf((int)id)).Equals("claude.exe", StringComparison.OrdinalIgnoreCase);
    }

    /// Only while he listens for his name at all, and off the thread that draws him.
    public static void Watch()
    {
        var t = new Thread(delegate () {
            var talk = new Turns();
            var clock = Stopwatch.StartNew();
            while (true)
            {
                try { bool records = Call.On && Recording(); on = talk.Next(records, !records && talk.On && Sounding(), clock.ElapsedMilliseconds); }
                catch (Exception) { on = talk.Next(false, false, clock.ElapsedMilliseconds); } // a device went away: looks again
                Thread.Sleep(500);
            }
        }) { IsBackground = true };
        t.Start();
    }
}

interface ICaller
{
    Action Called { set; }
    Action Parted { set; }
    void Start(string language);
    void Stop();
}

class WindowsCaller : ICaller
{
    // How the name sounds, in German and in English mouths.
    static readonly string[] Sounds = { "klo\u02D0t", "klo\u02D0d", "kl\u0254\u02D0d" }, English = { "kl\u0254\u02D0d" };
    static readonly string[] Before = { "Hey", "Hallo", "Okay" }, EnglishBefore = { "Hey", "Hello" }; // "okay, cool" sounds too much like it
    static readonly string[] Bye = { "Tsch\u00FCss", "Tschau" }, EnglishBye = { "Bye", "Goodbye", "Bye bye" };
    // How sure it has to be. The German one is seldom sure of so short a word, and seldom wrong.
    const float Sure = 0.2f, SureElsewhere = 0.4f;
    static readonly TimeSpan Longest = TimeSpan.FromSeconds(2); // a call is short; in the middle of a sentence it is none

    // Words that sound like it, for what is said besides. Measured with the voices of Windows,
    // this keeps the two apart better than its dictation does, and takes next to no work.
    // Not in the German list: "Cloud". It reads that like the name and then takes the name for it.
    const string Like_de = "Kleid Klaus Brot Klo flott laut Lob Tod Not rot Clown Auto Boot gro\u00DF blo\u00DF Schrott so doch noch gut Lot los Hey Hallo Okay ja nein genau klar geht Gott Glocke Block Blut Schloss Leute Flotte Kloster Scho\u00DF was_ist_los alles_los na_los los_geht_es los_gehts wie_gro\u00DF Klaus_kommt Karotte Karotten Karo Karton Kakao Kabel Karte Kot Kohl Gold kalt Kraut klaut Kult Quote Karl Klara Chlor Klotz Knoten Krone Kr\u00F6te Komet Cola clever Club Klick Klang klug Klima Klavier Klasse Globus Glut glaubt geladen Galopp Salat Pilot Idiot Kompott kaputt Karat Kartoffel verlobt erlaubt Floh Flut Fl\u00F6te Klon Geld Wald toll tot bedroht Claudia Code cool Tsch\u00FCss Tschau", Like_en = "cloud clock close clear load road loud rot boat hello hey okay no so clown clout cloth lot called cool cold claw flawed applaud crawl clouds caught clout clause closed cord god good bye goodbye";

    public Action Called { private get; set; }
    public Action Parted { private get; set; }
    public Action<SpeechRecognitionEngine> From = e => e.SetInputToDefaultAudioDevice();
    readonly Dispatcher home = Dispatcher.CurrentDispatcher;
    readonly object gate = new object();
    SpeechRecognitionEngine now;
    int run;

    /// The recogniser for this language, or whichever there is: the name sounds alike in all.
    public static RecognizerInfo Pick(string language)
    {
        var all = SpeechRecognitionEngine.InstalledRecognizers();
        Func<string, RecognizerInfo> of = l => all.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == l);
        return of(language) ?? of(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName) ?? of("en") ?? all.FirstOrDefault();
    }

    public static SpeechRecognitionEngine Make(RecognizerInfo who)
    {
        var e = new SpeechRecognitionEngine(who);
        try
        {
            // Not to learn from what it hears: one word taken wrongly would be taken wrongly ever more
            // surely, and it would change how Windows understands the person elsewhere.
            foreach (string learns in new[] { "AdaptationOn", "PersistedBackgroundAdaptation" }) try { e.UpdateRecognizerSetting(learns, 0); } catch (Exception) { }
            string l = who.Culture.TwoLetterISOLanguageName, like = l == "de" ? Like_de : l == "en" ? Like_en : null;
            string[] before = l == "en" ? EnglishBefore : Before, bye = l == "en" ? EnglishBye : Bye;
            e.LoadGrammar(new Grammar(Name(who.Culture, before, 0)) { Name = "name", Priority = 1 });
            if (like != null) e.LoadGrammar(new Grammar(Name(who.Culture, bye, 1)) { Name = "bye", Priority = 1 });
            // Everything else that is said has somewhere to go, so that it is not taken for the name.
            if (like != null)
            {
                // With "hey" before it or not, like the name: else "Hey, Klaus" could only be the name.
                var rest = new GrammarBuilder { Culture = who.Culture };
                rest.Append(new GrammarBuilder(new Choices(before.Concat(bye).ToArray())), 0, 1);
                rest.Append(new Choices(like.Split(' ').Select(w => w.Replace('_', ' ')).ToArray()));
                e.LoadGrammar(new Grammar(rest) { Name = "rest" });
            }
            else e.LoadGrammar(new DictationGrammar { Name = "rest", Weight = 0.3f });
            e.InitialSilenceTimeout = TimeSpan.Zero; e.BabbleTimeout = TimeSpan.Zero;
            return e;
        }
        catch (Exception) { e.Dispose(); throw; }
    }

    /// The name, with one of the words `before` it, which may be missing where `least` is 0.
    static SrgsDocument Name(CultureInfo culture, string[] before, int least)
    {
        bool english = culture.TwoLetterISOLanguageName == "en";
        var name = new SrgsOneOf();
        foreach (string sound in english ? English : Sounds) { var i = new SrgsItem(); i.Add(new SrgsToken("Claude") { Pronunciation = sound }); name.Add(i); }
        var rule = new SrgsRule("name");
        rule.Elements.Add(new SrgsItem(least, 1, new SrgsOneOf(before)));
        rule.Elements.Add(name);
        var doc = new SrgsDocument { Culture = culture, PhoneticAlphabet = SrgsPhoneticAlphabet.Ipa };
        doc.Rules.Add(rule); doc.Root = rule;
        return doc;
    }

    public static bool Meant(RecognitionResult r, string language)
    {
        return r != null && r.Grammar.Name != "rest" && r.Confidence >= (language == "de" ? Sure : SureElsewhere) && r.Audio != null && r.Audio.Duration < Longest && OneSound(r, language);
    }

    /// "Carrot" and "Pilot" it takes for the name as surely as the name itself. The sound tells them
    /// apart: between two syllables the voice dips, and "klaut" or "Klaus" have an open a.
    static bool OneSound(RecognitionResult r, string language)
    {
        double dip, open;
        try
        {
            var last = r.Words[r.Words.Count - 1];
            var word = r.GetAudioForWordRange(last, last);
            if (word.Format.BitsPerSample != 16 || word.Format.ChannelCount != 1) return true;
            using (var m = new MemoryStream()) { word.WriteToAudioStream(m); Listen(m.ToArray(), word.Format.SamplesPerSecond, out dip, out open); }
        }
        catch (Exception) { return true; }
        return dip < Dip && (language != "de" || open < Open); // in English the name itself has an open o
    }

    // Measured: the name dips by 0.18 at most, "Carrot" by 0.63 and more; its vowel opens to -5, that of "klaut" to 2 and more.
    const double Dip = 0.35, Open = 1;

    /// How deep the voice dips between two louder parts (0 to 1), and how open the vowel gets (in dB).
    static void Listen(byte[] sound, int rate, out double dip, out double open)
    {
        int length = rate * 32 / 1000, step = rate / 100, count = (sound.Length / 2 - length) / step + 1;
        dip = 0; open = -99;
        if (count < 3) return;
        // The voice between 200 and 1100 Hz: there the vowels are, and hardly anything of a k or t.
        const int Low = 200, Mid = 625, High = 1100, By = 31;
        var voice = new double[count]; var opens = new double[count];
        for (int hz = Low; hz <= High; hz += By)
        {
            var c = new double[length]; var s = new double[length];
            for (int i = 0; i < length; i++)
            {
                double soft = 0.54 - 0.46 * Math.Cos(2 * Math.PI * i / length), at = 2 * Math.PI * hz * i / rate;
                c[i] = soft * Math.Cos(at); s[i] = soft * Math.Sin(at);
            }
            for (int n = 0; n < count; n++)
            {
                double a = 0, b = 0;
                for (int i = 0, k = n * step * 2; i < length; i++, k += 2) { short y = (short)(sound[k] | sound[k + 1] << 8); a += y * c[i]; b += y * s[i]; }
                voice[n] += a * a + b * b;
                if (hz > Mid) opens[n] += a * a + b * b;
            }
        }
        double top = voice.Max();
        var loud = Enumerable.Range(0, count).Where(n => voice[n] > top * 0.05).Select(n => 10 * Math.Log10((opens[n] + 1) / (voice[n] - opens[n] + 1))).OrderBy(x => x).ToArray();
        open = loud[(int)(0.9 * (loud.Length - 1))];
        // What fades out at the start still belongs to the "Hallo" before it.
        int from = 0;
        while (from + 1 < count && voice[from + 1] <= voice[from]) from++;
        for (int n = from + 1; n < count - 1; n++)
        {
            double beside = Math.Min(voice.Skip(from).Take(n - from).Max(), voice.Skip(n + 1).Max());
            if (beside > top * 0.12) dip = Math.Max(dip, 1 - Math.Sqrt(voice[n] / beside));
        }
    }

    /// Of a quick "bye, Claude" it may be sure of the name alone. That it thought of the
    /// goodbye at all is enough: with the bare name it never does.
    public static bool Goodbye(RecognitionResult r) { return r.Grammar.Name == "bye" || r.Alternates.Any(a => a.Grammar != null && a.Grammar.Name == "bye"); }

    public void Start(string language)
    {
        Stop();
        int mine = run;
        // Its model takes a moment to load; he keeps moving meanwhile.
        ThreadPool.QueueUserWorkItem(delegate {
            SpeechRecognitionEngine e = null;
            string why = "";
            try
            {
                var who = Pick(language);
                if (who == null) why = "pack";
                else
                {
                    e = Make(who);
                    string l = who.Culture.TwoLetterISOLanguageName;
                    e.SpeechRecognized += (s, a) => { if (Meant(a.Result, l)) Tell(mine, Goodbye(a.Result)); };
                    // Ended without being told to: the microphone was pulled out.
                    e.RecognizeCompleted += (s, a) => { if (a.Error != null || a.InputStreamEnded) Fail(mine, "mic"); };
                    From(e);
                    lock (gate) if (mine == run) { e.RecognizeAsync(RecognizeMode.Multiple); now = e; e = null; }
                }
            }
            catch (InvalidOperationException) { why = "mic"; }
            catch (Exception) { why = "pack"; }
            if (e != null) e.Dispose();
            Fail(mine, why);
        });
    }

    void Tell(int mine, bool bye) { home.BeginInvoke(new Action(delegate { if (mine == run) (bye ? Parted : Called)(); })); }

    void Fail(int mine, string why) { home.BeginInvoke(new Action(delegate { if (mine == run) Call.Why = why; })); }

    public void Stop()
    {
        SpeechRecognitionEngine was;
        lock (gate) { run++; was = now; now = null; }
        if (was != null) ThreadPool.QueueUserWorkItem(delegate { try { was.RecognizeAsyncCancel(); was.Dispose(); } catch (Exception) { } });
    }
}
