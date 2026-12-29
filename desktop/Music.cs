// Whether music is playing on this computer, as Windows' own media controls know it.
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Windows.Foundation;
using Windows.Media;
using Windows.Media.Control;

static class Music
{
    static volatile bool playing, video;
    public static bool Playing { get { return playing; } }
    public static bool Video { get { return video; } }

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

    /// Whether a full screen of this program would be the film itself, not a game.
    public static bool IsPlayer(string process)
    {
        process = process.ToLowerInvariant();
        return Cinemas.Any(process.Contains) || new[] { "chrome", "msedge", "firefox", "opera", "brave", "vivaldi", "applicationframehost", "wwahost", "video.ui", "microsoft.media.player", "mpc-hc", "mpc-be", "mpv", "potplayer" }.Any(process.StartsWith);
    }

    static T Wait<T>(IAsyncOperation<T> op)
    {
        for (int i = 0; i < 150 && op.Status == AsyncStatus.Started; i++) Thread.Sleep(20);
        if (op.Status != AsyncStatus.Completed) { op.Cancel(); throw new TimeoutException(); }
        return op.GetResults();
    }

    static bool Look(StringBuilder log, out bool film)
    {
        var manager = Wait(GlobalSystemMediaTransportControlsSessionManager.RequestAsync());
        bool any = false;
        film = false;
        foreach (var s in manager.GetSessions())
        {
            var info = s.GetPlaybackInfo();
            bool runs = info.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
            string album = "";
            if (runs) try { album = Wait(s.TryGetMediaPropertiesAsync()).AlbumTitle; } catch (Exception) { }
            bool music = runs && IsMusic(s.SourceAppUserModelId, info.PlaybackType, album);
            if (log != null) log.AppendLine(s.SourceAppUserModelId + " | laeuft: " + runs + " | Art: " + info.PlaybackType + " | Album genannt: " + (album != "") + " | Musik: " + music);
            any |= music;
            film |= runs && IsVideo(s.SourceAppUserModelId, info.PlaybackType, album);
        }
        return any;
    }

    /// Looks every other second, off the thread that draws him.
    public static void Watch()
    {
        var t = new Thread(delegate () {
            bool was = false;
            while (true)
            {
                bool film = false;
                try { playing = Look(null, out film); } catch (Exception) { playing = false; }
                // Seen twice in a row: a video one only scrolls past does not count.
                video = film && was;
                was = film;
                Thread.Sleep(1500);
            }
        });
        t.IsBackground = true;
        t.Start();
    }

    /// `--music file.txt`: what he hears right now.
    public static void Report(string file)
    {
        var log = new StringBuilder();
        bool film;
        try { log.AppendLine("Musik: " + Look(log, out film)); log.AppendLine("Film: " + film); } catch (Exception e) { log.AppendLine("Fehler: " + e); }
        File.WriteAllText(file, log.ToString());
    }
}
