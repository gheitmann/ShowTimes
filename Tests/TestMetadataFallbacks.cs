using System;
using System.IO;
using ShowTimes;

internal static class TestMetadataFallbacks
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

    private static int Main(string[] args)
    {
        string omdbJson = File.ReadAllText(args[0]);
        string fanartJson = File.ReadAllText(args[1]);

        OmdbClient omdb = new OmdbClient();
        TmdbMovieInfo info = omdb.Parse(omdbJson);
        Check(info != null, "OMDb response parses");
        Check(info.Title == "Die Tribute von Panem - Sunrise on the Reaping", "OMDb title");
        Check(info.OriginalTitle == "Die Tribute von Panem - Sunrise on the Reaping", "OMDb original title fallback");
        Check(info.Year == "2026", "OMDb year");
        Check(info.Runtime == 145, "OMDb runtime");
        Check(info.VoteAverage > 7.5 && info.VoteAverage < 7.7, "OMDb rating");
        Check(info.Genres == "Action, Adventure, Sci-Fi", "OMDb genres");
        Check(info.Certification == "PG-13", "OMDb rated");
        Check(info.Director == "Francis Lawrence", "OMDb director");
        Check(info.Writer == "Suzanne Collins, Michael Arndt", "OMDb writer");
        Check(info.Cast.Contains("Jennifer Lawrence"), "OMDb cast");
        Check(info.ImdbId == "tt1234567", "OMDb imdb id");
        Check(info.PosterDirectUrl == "https://m.media-amazon.com/images/M/example-panem.jpg",
            "OMDb poster direct URL");
        Check(info.Overview.Contains("50th Hunger Games"), "OMDb plot");
        Check(info.ReleaseDate == "2026-11-20", "OMDb release date");
        Check(info.Studio == "Lionsgate", "OMDb production");
        Check(info.Country == "United States", "OMDb country");
        Check(info.Language == "English", "OMDb language");

        OmdbClient missing = new OmdbClient();
        Check(missing.Parse("{\"Response\":\"False\",\"Error\":\"Movie not found!\"}") == null,
            "OMDb error returns null");
        Check(missing.LastError == "Movie not found!", "OMDb error message");

        TmdbMovieInfo series = omdb.Parse(omdbJson.Replace("\"2026\"", "\"2026–2027\""));
        Check(series != null && series.Year == "2026", "OMDb year range");

        TmdbClient tmdb = new TmdbClient();
        TmdbMovieInfo direct = new TmdbMovieInfo();
        direct.PosterDirectUrl = "https://example.com/poster.jpg";
        direct.BackdropDirectUrl = "https://example.com/backdrop.jpg";
        Check(tmdb.PosterUrl(direct) == "https://example.com/poster.jpg", "direct poster URL");
        Check(tmdb.BackdropUrl(direct) == "https://example.com/backdrop.jpg", "direct backdrop URL");

        FanartClient fanart = new FanartClient();
        TmdbMovieInfo empty = new TmdbMovieInfo();
        bool changed = fanart.ApplyJson(empty, fanartJson);
        Check(changed, "Fanart applies images");
        Check(empty.PosterDirectUrl.EndsWith("poster-en.jpg"), "Fanart prefers English poster");
        Check(empty.BackdropDirectUrl.EndsWith("background-en.jpg"), "Fanart prefers English backdrop");
        Check(empty.ImdbId == "tt1234567", "Fanart fills imdb id");
        Check(!fanart.ApplyJson(empty, fanartJson), "Fanart keeps existing images");

        TmdbMovieInfo withTmdbPoster = new TmdbMovieInfo();
        withTmdbPoster.PosterPath = "/tmdb-poster.jpg";
        fanart.ApplyJson(withTmdbPoster, fanartJson);
        Check(string.IsNullOrEmpty(withTmdbPoster.PosterDirectUrl), "Fanart keeps TMDB poster");
        Check(withTmdbPoster.BackdropDirectUrl.EndsWith("background-en.jpg"),
            "Fanart fills missing backdrop");

        Check(FanartClient.BestUrl(null) == string.Empty, "Fanart empty list");
        Check(FanartClient.BuildUrl("tt123", "client_key", "abc")
            == "https://webservice.fanart.tv/v3/movies/tt123?client_key=abc",
            "Fanart personal-key URL");
        Check(FanartClient.BuildUrl("tt123", "api_key", "abc")
            == "https://webservice.fanart.tv/v3/movies/tt123?api_key=abc",
            "Fanart project-key URL");

        Console.WriteLine(failures == 0 ? "PASS: MetadataFallbacks" : "FAIL: MetadataFallbacks");
        return failures == 0 ? 0 : 1;
    }
}
