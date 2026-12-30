// "Claude!" - he listens for that one word and opens his window. The recogniser of Windows
// that does it works on the PC alone: it needs no network, and nothing it hears is kept.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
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

interface ICaller
{
    Action Called { set; }
    void Start(string language);
    void Stop();
}

class WindowsCaller : ICaller
{
    // How the name sounds, in German and in English mouths. A soft d at the end
    // is easily heard as an s. Nobody calls out "Kloß", so that counts as well.
    static readonly string[] Sounds = { "klo\u02D0t", "klo\u02D0d", "kl\u0254\u02D0d", "klo\u02D0s" }, English = { "kl\u0254\u02D0d" };
    static readonly string[] Before = { "Hey", "Hallo", "Okay" }, EnglishBefore = { "Hey", "Hello" }; // "okay, cool" sounds too much like it
    // How sure it has to be. The German one is seldom sure of so short a word, and seldom wrong.
    const float Sure = 0.2f, SureElsewhere = 0.4f;
    static readonly TimeSpan Longest = TimeSpan.FromSeconds(2); // a call is short; in the middle of a sentence it is none

    // Words that sound like it, for what is said besides. Measured with the voices of Windows,
    // this keeps the two apart better than its dictation does, and takes next to no work.
    const string Like_de = "Kleid Klaus Cloud Brot Klo flott laut Lob Tod Not rot Clown Auto Boot gro\u00DF blo\u00DF Schrott so doch noch gut Lot los Hey Hallo Okay ja nein genau klar geht Gott Glocke Block Blut Schloss Leute Flotte Kloster Scho\u00DF was_ist_los alles_los na_los los_geht_es los_gehts wie_gro\u00DF Klaus_kommt", Like_en = "cloud clock close clear load road loud rot boat hello hey okay no so clown clout cloth lot called cool cold claw flawed applaud crawl clouds caught clout clause closed cord god good";

    public Action Called { private get; set; }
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
            e.LoadGrammar(new Grammar(Name(who.Culture)) { Name = "name", Priority = 1 });
            // Everything else that is said has somewhere to go, so that it is not taken for the name.
            string l = who.Culture.TwoLetterISOLanguageName, like = l == "de" ? Like_de : l == "en" ? Like_en : null;
            if (like != null)
            {
                // With "hey" before it or not, like the name: else "Hey, Klaus" could only be the name.
                var rest = new GrammarBuilder { Culture = who.Culture };
                rest.Append(new GrammarBuilder(new Choices(l == "en" ? EnglishBefore : Before)), 0, 1);
                rest.Append(new Choices(like.Split(' ').Select(w => w.Replace('_', ' ')).ToArray()));
                e.LoadGrammar(new Grammar(rest) { Name = "rest" });
            }
            else e.LoadGrammar(new DictationGrammar { Name = "rest", Weight = 0.3f });
            e.InitialSilenceTimeout = TimeSpan.Zero; e.BabbleTimeout = TimeSpan.Zero;
            return e;
        }
        catch (Exception) { e.Dispose(); throw; }
    }

    static SrgsDocument Name(CultureInfo culture)
    {
        bool english = culture.TwoLetterISOLanguageName == "en";
        var name = new SrgsOneOf();
        foreach (string sound in english ? English : Sounds) { var i = new SrgsItem(); i.Add(new SrgsToken("Claude") { Pronunciation = sound }); name.Add(i); }
        var rule = new SrgsRule("name");
        rule.Elements.Add(new SrgsItem(0, 1, new SrgsOneOf(english ? EnglishBefore : Before)));
        rule.Elements.Add(name);
        var doc = new SrgsDocument { Culture = culture, PhoneticAlphabet = SrgsPhoneticAlphabet.Ipa };
        doc.Rules.Add(rule); doc.Root = rule;
        return doc;
    }

    public static bool Meant(RecognitionResult r, string language)
    {
        return r != null && r.Grammar.Name == "name" && r.Confidence >= (language == "de" ? Sure : SureElsewhere) && r.Audio != null && r.Audio.Duration < Longest;
    }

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
                    e.SpeechRecognized += (s, a) => { if (Meant(a.Result, l)) home.BeginInvoke(new Action(delegate { if (mine == run) Called(); })); };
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

    void Fail(int mine, string why) { home.BeginInvoke(new Action(delegate { if (mine == run) Call.Why = why; })); }

    public void Stop()
    {
        SpeechRecognitionEngine was;
        lock (gate) { run++; was = now; now = null; }
        if (was != null) ThreadPool.QueueUserWorkItem(delegate { try { was.RecognizeAsyncCancel(); was.Dispose(); } catch (Exception) { } });
    }
}
