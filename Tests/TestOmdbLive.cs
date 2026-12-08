using System;
using System.IO;
using ShowTimes;

internal static class TestOmdbLive
{
    private static int Main(string[] args)
    {
        string key = File.ReadAllText(args[0]).Trim();
        string title = args.Length > 1 ? args[1] : "Fight Club";
        OmdbClient client = new OmdbClient();
        TmdbMovieInfo info = client.Resolve(title, null, key);
        if (info == null)
        {
            Console.WriteLine("FAIL: OMDb lookup for " + title + ": " + (client.LastError ?? "unknown"));
            return 1;
        }
        Console.WriteLine("PASS: " + info.Title + " (" + info.Year + ")");
        Console.WriteLine("imdb=" + info.ImdbId);
        Console.WriteLine("rating=" + info.VoteAverage);
        Console.WriteLine("runtime=" + info.Runtime);
        Console.WriteLine("genres=" + info.Genres);
        Console.WriteLine("director=" + info.Director);
        Console.WriteLine("cast=" + info.Cast);
        Console.WriteLine("poster=" + (string.IsNullOrEmpty(info.PosterDirectUrl) ? "(none)" : info.PosterDirectUrl));
        Console.WriteLine("plot=" + (info.Overview.Length > 80 ? info.Overview.Substring(0, 80) + "..." : info.Overview));
        return string.IsNullOrEmpty(info.Title) ? 1 : 0;
    }
}
