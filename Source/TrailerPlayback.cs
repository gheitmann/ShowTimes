using System;
using System.IO;
using MediaPortal.GUI.Library;

namespace ShowTimes
{
    public static class TrailerPlayback
    {
        public const string Browser = "browser";
        public const string OnlineVideos = "onlinevideos";
        public const string Trailers = "trailers";
        public const int OnlineVideosWindowId = 4755;
        public const int TrailersWindowId = 1189;

        // The Trailers plugin adds its play button to the source window and handles
        // the click in GUIWindowManager.Receivers: any control id in 11899..11901
        // starts a trailer search for the current item.
        private const int TrailersButtonId = 11899;

        private static readonly string[] DirectExtensions =
        {
            ".mp4", ".m4v", ".mov", ".avi", ".mkv", ".wmv", ".webm", ".mpg", ".mpeg"
        };

        private static readonly string[] DirectStreamExtensions =
        {
            ".m3u8", ".mpd", ".ism", ".ts"
        };

        public static string Normalize(string mode)
        {
            string value = (mode ?? string.Empty).Trim();
            if (value.Equals(OnlineVideos, StringComparison.OrdinalIgnoreCase))
            {
                return OnlineVideos;
            }
            if (value.Equals(Trailers, StringComparison.OrdinalIgnoreCase))
            {
                return Trailers;
            }
            return Browser;
        }

        public static bool IsDirectVideoUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return false;
            }
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps &&
                 uri.Scheme != Uri.UriSchemeFile))
            {
                return false;
            }
            string path = uri.AbsolutePath ?? string.Empty;
            foreach (string extension in DirectExtensions)
            {
                if (path.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            foreach (string extension in DirectStreamExtensions)
            {
                if (path.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsOnlineVideosInstalled()
        {
            try
            {
                string plugin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    "plugins", "Windows", "OnlineVideos.MediaPortal1.dll");
                return File.Exists(plugin);
            }
            catch
            {
                return false;
            }
        }

        public static bool IsTrailersInstalled()
        {
            try
            {
                string plugin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    "plugins", "Windows", "Trailers.dll");
                return File.Exists(plugin);
            }
            catch
            {
                return false;
            }
        }

        // The Trailers plugin only reacts to clicks on its own trailer buttons
        // (ids 11899-11901) inside a supported window. Send that click so the
        // trailer is played by the plugin instead of an external browser.
        public static bool TryPlayWithTrailersPlugin(int windowId)
        {
            try
            {
                if (!IsTrailersInstalled())
                {
                    return false;
                }
                GUIWindow window = GUIWindowManager.GetWindow(TrailersWindowId);
                if (window == null)
                {
                    return false;
                }
                GUIMessage message = new GUIMessage(
                    GUIMessage.MessageType.GUI_MSG_CLICKED, windowId, 0, TrailersButtonId, 0, 0, null);
                message.SenderControlId = TrailersButtonId;
                GUIGraphicsContext.SendMessage(message);
                MediaPortal.GUI.Library.Log.Info("ShowTimes: handed the trailer to the Trailers plugin");
                return true;
            }
            catch (Exception error)
            {
                MediaPortal.GUI.Library.Log.Info("ShowTimes: Trailers plugin call failed: " + error.GetType().Name);
                return false;
            }
        }

        public static string BuildOnlineVideosParameter(string search)
        {
            string query = (search ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(query))
            {
                query = "movie trailer";
            }
            query = query.Replace("|", " ").Replace("\r", " ").Replace("\n", " ");
            while (query.IndexOf("  ", StringComparison.Ordinal) >= 0)
            {
                query = query.Replace("  ", " ");
            }
            return "site:YouTube|search:" + query.Trim();
        }
    }
}
