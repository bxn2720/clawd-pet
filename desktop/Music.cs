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
    static volatile bool playing;
    public static bool Playing { get { return playing; } }

    // Here a video looks like a song, but only a song names its album.
    static readonly string[] Mixed = { "chrome", "msedge", "firefox", "308046b0af4a39cb", "opera", "brave", "vivaldi", "discord", "claude", "tiktok" };

    public static bool IsMusic(string app, MediaPlaybackType? type, string album)
    {
        app = app.ToLowerInvariant();
        if (app.Contains("spotify")) return true;
        if (Mixed.Any(app.Contains)) return !string.IsNullOrWhiteSpace(album);
        return type == MediaPlaybackType.Music;
    }

    static T Wait<T>(IAsyncOperation<T> op)
    {
        for (int i = 0; i < 150 && op.Status == AsyncStatus.Started; i++) Thread.Sleep(20);
        if (op.Status != AsyncStatus.Completed) { op.Cancel(); throw new TimeoutException(); }
        return op.GetResults();
    }

    static bool Look(StringBuilder log)
    {
        var manager = Wait(GlobalSystemMediaTransportControlsSessionManager.RequestAsync());
        bool any = false;
        foreach (var s in manager.GetSessions())
        {
            var info = s.GetPlaybackInfo();
            bool runs = info.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
            string album = "";
            if (runs) try { album = Wait(s.TryGetMediaPropertiesAsync()).AlbumTitle; } catch (Exception) { }
            bool music = runs && IsMusic(s.SourceAppUserModelId, info.PlaybackType, album);
            if (log != null) log.AppendLine(s.SourceAppUserModelId + " | laeuft: " + runs + " | Art: " + info.PlaybackType + " | Album genannt: " + (album != "") + " | Musik: " + music);
            any |= music;
        }
        return any;
    }

    /// Looks every other second, off the thread that draws him.
    public static void Watch()
    {
        var t = new Thread(delegate () {
            while (true)
            {
                try { playing = Look(null); } catch (Exception) { playing = false; }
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
        try { log.AppendLine("Musik: " + Look(log)); } catch (Exception e) { log.AppendLine("Fehler: " + e); }
        File.WriteAllText(file, log.ToString());
    }
}
