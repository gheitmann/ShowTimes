using System;
using System.IO;
using ShowTimes;

internal static class TestMetadataLive
{
    private static int Main(string[] args)
    {
        string omdbKey = File.ReadAllText(args[0]).Trim();
        string fanartKey = File.ReadAllText(args[1]).Trim();

        TmdbClient tmdb = new TmdbClient();
        TmdbMovieInfo info = tmdb.Resolve("Fight Club", "en-US", string.Empty, null);
        Console.WriteLine("tmdb-without-key=" + (info == null ? "null" : "unexpected"));

        OmdbClient omdb = new OmdbClient();
        info = omdb.Resolve("Fight Club", null, omdbKey);
        if (info == null)
        {
            Console.WriteLine("FAIL: OMDb: " + (omdb.LastError ?? "unknown"));
            return 1;
        }
        Console.WriteLine("PASS: OMDb " + info.Title + " (" + info.Year + ")");
        Console.WriteLine("imdb=" + info.ImdbId);
        Console.WriteLine("rating=" + info.VoteAverage);
        Console.WriteLine("runtime=" + info.Runtime);

        FanartClient fanart = new FanartClient();
        bool fanartChanged = fanart.Apply(info, fanartKey);
        Console.WriteLine("fanart-changed=" + fanartChanged);
        Console.WriteLine("fanart-poster=" + (string.IsNullOrEmpty(info.PosterDirectUrl) ? "(none)" : info.PosterDirectUrl));
        Console.WriteLine("fanart-backdrop=" + (string.IsNullOrEmpty(info.BackdropDirectUrl) ? "(none)" : info.BackdropDirectUrl));

        string poster = tmdb.DownloadImage(tmdb.PosterUrl(info), "live-poster");
        Console.WriteLine("poster-file=" + (string.IsNullOrEmpty(poster) ? "(none)" : poster));
        if (!string.IsNullOrEmpty(poster))
        {
            Console.WriteLine("poster-bytes=" + new FileInfo(poster).Length);
        }

        bool ok = !string.IsNullOrEmpty(info.Title) &&
                  !string.IsNullOrEmpty(info.ImdbId) &&
                  !string.IsNullOrEmpty(poster) &&
                  new FileInfo(poster).Length > 0;
        Console.WriteLine(ok ? "PASS: MetadataLive" : "FAIL: MetadataLive");
        return ok ? 0 : 1;
    }
}
