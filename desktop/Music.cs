// Whether music is playing on this computer, as Windows' own media controls know it.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Windows.Foundation;
using Windows.Media;
using Windows.Media.Control;

/// Whether he is at the cinema. A pause does not end a film: he keeps his seat for it.
class Film
{
    public const double Pause = 120000, Gap = 6000;
    string app = "";
    int seen;
    double last;
    public bool On { get; private set; }

    /// `plays`: the app that plays a video now, or null; `open`: every app that has something loaded.
    public bool Next(string plays, ICollection<string> open, double now)
    {
        if (plays != null)
        {
            // Seen twice in a row: a video one only scrolls past does not count.
            if (++seen >= 2 || On) { On = true; app = plays; last = now; }
        }
        else
        {
            seen = 0;
            if (On && now - last > (open.Contains(app) ? Pause : Gap)) On = false;
        }
        return On;
    }
}

static class Music
{
    static volatile bool playing, video, loaded;
    public static bool Playing { get { return playing; } }
    public static bool Video { get { return video; } }
    /// A video is there, be it running or not.
    public static bool Loaded { get { return loaded; } }

    // Here a video looks like a song, but only a song names its album.
    static readonly string[] Mixed = { "chrome", "msedge", "firefox", "308046b0af4a39cb", "opera", "brave", "vivaldi", "discord", "claude", "tiktok" };

    public static bool IsMusic(string app, MediaPlaybackType? type, string album)
    {
        app = app.ToLowerInvariant();
        if (app.Contains("spotify")) return true;
        if (Cinemas.Any(app.Contains)) return false;
        if (Mixed.Any(app.Contains)) return !string.IsNullOrWhiteSpace(album);
        return type == MediaPlaybackType.Music;
    }

    static readonly string[] Cinemas = { "netflix", "appletv", "disney", "primevideo", "amazonvideo", "tiktok", "zunevideo", "vlc", "plex" };

    /// A film or a video: what plays in a browser and names no album, and what a video app plays.
    public static bool IsVideo(string app, MediaPlaybackType? type, string album)
    {
        if (IsMusic(app, type, album) && !Cinemas.Any(app.ToLowerInvariant().Contains)) return false;
        app = app.ToLowerInvariant();
        // Calls and voices, not something to sit down for.
        if (app.Contains("discord") || app.Contains("claude")) return false;
        return type == MediaPlaybackType.Video || Cinemas.Any(app.Contains) || Mixed.Any(app.Contains);
    }

    static readonly string[] Browsers = { "chrome", "msedge", "firefox", "opera", "brave", "vivaldi" };
    static readonly string[] Players = { "video.ui", "microsoft.media.player", "mpc-hc", "mpc-be", "mpv", "potplayer" };
    // Windows' own frame around store apps: films as well as games.
    static readonly string[] Frames = { "applicationframehost", "wwahost" };

    /// Whether a full screen of this program is a film, not a game: a browser or a player is,
    /// also while it pauses.
    public static bool IsPlayer(string process, bool loaded)
    {
        process = process.ToLowerInvariant();
        return Cinemas.Any(process.Contains) || Browsers.Any(process.StartsWith) || Players.Any(process.StartsWith) || loaded && Frames.Any(process.StartsWith);
    }

    static T Wait<T>(IAsyncOperation<T> op)
    {
        for (int i = 0; i < 150 && op.Status == AsyncStatus.Started; i++) Thread.Sleep(20);
        if (op.Status != AsyncStatus.Completed) { op.Cancel(); throw new TimeoutException(); }
        return op.GetResults();
    }

    static bool Look(StringBuilder log, out string film, ICollection<string> open)
    {
        var manager = Wait(GlobalSystemMediaTransportControlsSessionManager.RequestAsync());
        bool any = false;
        film = null;
        bool there = false;
        foreach (var s in manager.GetSessions())
        {
            var info = s.GetPlaybackInfo();
            bool runs = info.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
            string album = "";
            if (runs) try { album = Wait(s.TryGetMediaPropertiesAsync()).AlbumTitle; } catch (Exception) { }
            bool music = runs && IsMusic(s.SourceAppUserModelId, info.PlaybackType, album);
            if (log != null) log.AppendLine(s.SourceAppUserModelId + " | laeuft: " + runs + " | Art: " + info.PlaybackType + " | Album genannt: " + (album != "") + " | Musik: " + music);
            any |= music;
            open.Add(s.SourceAppUserModelId);
            bool video = IsVideo(s.SourceAppUserModelId, info.PlaybackType, album);
            there |= video;
            if (runs && video) film = s.SourceAppUserModelId;
        }
        loaded = there;
        return any;
    }

    /// Looks every other second, off the thread that draws him.
    public static void Watch()
    {
        var t = new Thread(delegate () {
            var cinema = new Film();
            var clock = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    string film;
                    var open = new HashSet<string>();
                    bool music = Look(null, out film, open);
                    playing = music;
                    video = cinema.Next(film, open, clock.ElapsedMilliseconds);
                }
                catch (Exception) { } // no answer this time: it stays as it was
                Thread.Sleep(1000);
            }
        });
        t.IsBackground = true;
        t.Start();
    }

    /// `--music file.txt`: what he hears right now.
    public static void Report(string file)
    {
        var log = new StringBuilder();
        string film;
        try { log.AppendLine("Musik: " + Look(log, out film, new HashSet<string>())); log.AppendLine("Film: " + (film ?? "nein") + ", geladen: " + loaded); } catch (Exception e) { log.AppendLine("Fehler: " + e); }
        File.WriteAllText(file, log.ToString());
    }
}
