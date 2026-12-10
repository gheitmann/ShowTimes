using System;
using ShowTimes;

internal static class TestTrailerPlayback
{
    private static int failures;

    private static void Check(bool condition, string message)
    {
        Console.WriteLine((condition ? "PASS: " : "FAIL: ") + message);
        if (!condition)
        {
            failures++;
        }
    }

    private static int Main()
    {
        Check(TrailerPlayback.Normalize(null) == TrailerPlayback.Browser, "null mode is browser");
        Check(TrailerPlayback.Normalize("") == TrailerPlayback.Browser, "empty mode is browser");
        Check(TrailerPlayback.Normalize("OnlineVideos") == TrailerPlayback.OnlineVideos,
            "OnlineVideos mode normalized");
        Check(TrailerPlayback.Normalize("trailers") == TrailerPlayback.Trailers,
            "Trailers plugin mode normalized");
        Check(TrailerPlayback.Normalize("unknown") == TrailerPlayback.Browser,
            "unknown mode falls back to browser");

        Check(TrailerPlayback.IsDirectVideoUrl("https://example.com/trailer.mp4"), "mp4 is direct");
        Check(TrailerPlayback.IsDirectVideoUrl("https://example.com/live/index.m3u8"), "m3u8 is direct");
        Check(TrailerPlayback.IsDirectVideoUrl("file:///C:/video/trailer.mkv"), "file URL is direct");
        Check(!TrailerPlayback.IsDirectVideoUrl("https://www.youtube.com/watch?v=abc123"),
            "YouTube page is not direct");
        Check(!TrailerPlayback.IsDirectVideoUrl(""), "empty URL is not direct");
        Check(!TrailerPlayback.IsDirectVideoUrl("not a url"), "relative text is not direct");

        Check(TrailerPlayback.BuildOnlineVideosParameter("Movie | Title\nTrailer")
            == "site:YouTube|search:Movie Title Trailer", "OnlineVideos parameter sanitized");
        Check(TrailerPlayback.BuildOnlineVideosParameter("  ")
            == "site:YouTube|search:movie trailer", "empty search uses default");
        Check(TrailerPlayback.BuildOnlineVideosParameter("Die Tribute von Panem")
            == "site:YouTube|search:Die Tribute von Panem", "search keeps title");

        Check(!TrailerPlayback.IsOnlineVideosInstalled(),
            "test folder has no OnlineVideos installation");

        Console.WriteLine(failures == 0 ? "PASS: TrailerPlayback" : "FAIL: TrailerPlayback");
        return failures == 0 ? 0 : 1;
    }
}
