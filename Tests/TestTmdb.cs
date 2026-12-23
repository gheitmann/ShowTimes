using System;
using System.IO;
using ShowTimes;

internal static class TestTmdb
{
    private static int failures;

    private static void Check(bool condition, string message)
    {
        if (condition)
        {
            Console.WriteLine("PASS: " + message);
        }
        else
        {
            failures++;
            Console.WriteLine("FAIL: " + message);
        }
    }

    private static int Main(string[] args)
    {
        string fixtureDir = args.Length > 0 ? args[0] : "fixtures";
        TmdbClient client = new TmdbClient();

        string searchJson = File.ReadAllText(Path.Combine(fixtureDir, "tmdb-search.json"));
        TmdbMovieInfo info = client.ParseSearch(searchJson);
        Check(info != null, "search fixture parses");
        Check(info != null && info.Id == 1300968, "search id");
        Check(info != null && info.Year == "2026", "release year");
        Check(info != null && info.OriginalTitle == "The Hunger Games: Sunrise on the Reaping", "search original title");
        Check(info != null && !string.IsNullOrEmpty(info.PosterPath), "poster path");
        Check(info != null && !string.IsNullOrEmpty(info.BackdropPath), "backdrop path");
        Check(info != null && info.VoteAverage > 7.3, "vote average");

        string detailsJson = File.ReadAllText(Path.Combine(fixtureDir, "tmdb-details.json"));
        client.ParseDetails(detailsJson, info, "DE");
        Check(info != null && info.TrailerKey == "Lk9nOAKNxgE", "German trailer selected");
        Check(info != null && info.Streaming == "Netflix, Amazon Prime Video, Apple TV", "streaming providers");
        Check(info != null && info.TrailerUrl == "https://www.youtube.com/watch?v=Lk9nOAKNxgE", "trailer URL");
        Check(info != null && info.Runtime == 142, "runtime");
        Check(info != null && info.Genres == "Science Fiction, Abenteuer", "genres");
        Check(info != null && info.Director == "Regisseurin Test", "director");
        Check(info != null && info.Cast == "Schauspieler Eins, Schauspieler Zwei, Schauspieler Drei", "cast");
        Check(info != null && info.Certification == "FSK 12", "German FSK certification");
        Check(info != null && info.Studio == "Beispiel Studios, Zweite Film GmbH", "production companies");
        Check(info != null && info.Country == "Vereinigte Staaten", "production country");
        Check(info != null && info.Language == "English, Deutsch", "spoken languages");
        Check(info != null && info.ReleaseDate == "2026-11-18", "details release date");
        Check(info != null && info.Writer == "Autor Test (Writer)", "writer with job");
        TmdbMovieInfo writerInfo = client.ParseDetails(
            "{\"credits\":{\"crew\":[{\"job\":\"Screenplay\",\"name\":\"A\"},{\"job\":\"Writer\",\"name\":\"A\"},{\"job\":\"Story\",\"name\":\"B\"}]}}",
            new TmdbMovieInfo());
        Check(writerInfo != null && writerInfo.Writer == "A (Screenplay), B (Story)", "writer jobs deduplicated");
        TmdbMovieInfo originalTitleInfo = client.ParseDetails(
            "{\"original_title\":\"Original Title\"}", new TmdbMovieInfo());
        Check(originalTitleInfo != null && originalTitleInfo.OriginalTitle == "Original Title",
            "details original title");
        TmdbMovieInfo languageFallback = client.ParseDetails(
            "{\"original_language\":\"fr\",\"spoken_languages\":[]}",
            new TmdbMovieInfo());
        Check(languageFallback != null && languageFallback.Language == "fr",
            "original language fallback");
        TmdbMovieInfo noProduction = client.ParseDetails(
            "{\"production_companies\":[],\"production_countries\":[]}",
            new TmdbMovieInfo());
        Check(noProduction != null && noProduction.Studio == string.Empty &&
            noProduction.Country == string.Empty, "empty production lists");
        TmdbMovieInfo usInfo = client.ParseDetails(detailsJson, new TmdbMovieInfo(), "US");
        Check(usInfo != null && usInfo.Certification == "PG-13", "US certification");
        TmdbMovieInfo legacyInfo = client.ParseDetails(
            "{\"release_dates\":{\"results\":{\"DE\":{\"releases\":[{\"certification\":\"16\"}]}}}}",
            new TmdbMovieInfo(), "DE");
        Check(legacyInfo != null && legacyInfo.Certification == "FSK 16", "legacy object certification");

        Check(TmdbClient.LanguageCode("DE", "de") == "de-DE", "de-DE language code");
        Check(TmdbClient.LanguageCode("US", "en") == "en-US", "en-US language code");
        Check(TmdbClient.LanguageCode("GB", "en") == "en-GB", "en-GB language code");
        Check(TmdbClient.LanguageCode("FR", "fr") == "fr-FR", "fr-FR language code");

        if (args.Length > 1)
        {
            string apiKey = File.ReadAllText(args[1]).Trim();
            string movie = args.Length > 2 ? args[2] : "Die Tribute von Panem - Sunrise on the Reaping";
            TmdbMovieInfo live = client.Resolve(movie, "de-DE", apiKey);
            Check(live != null, "live lookup: " + movie);
            if (live != null)
            {
                Console.WriteLine("  id={0} title={1} year={2} rating={3}", live.Id, live.Title, live.Year, live.VoteAverage);
                Check(live.Id > 0, "live id");
                Check(!string.IsNullOrEmpty(live.PosterPath), "live poster");
                Check(!string.IsNullOrEmpty(live.TrailerUrl), "live trailer");
                string poster = client.DownloadImage(client.PosterUrl(live), "test-poster-" + live.Id);
                Check(!string.IsNullOrEmpty(poster) && File.Exists(poster), "poster download");
                if (!string.IsNullOrEmpty(poster))
                {
                    Console.WriteLine("  poster={0} bytes={1}", poster, new FileInfo(poster).Length);
                }
            }
        }

        Console.WriteLine(failures == 0 ? "PASS: TmdbClient" : "FAIL: TmdbClient");
        return failures == 0 ? 0 : 1;
    }
}
