using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using ShowTimes;

internal static class TestProviders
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
        Check(ShowtimeProviders.Create(ShowtimeProviders.SerpApi) is SerpApiClient, "SerpApi factory");
        Check(ShowtimeProviders.Create(ShowtimeProviders.ApiCinema) is ApiCinemaClient, "API Cinéma factory");
        Check(ShowtimeProviders.Create(ShowtimeProviders.ShowtimesApi) is ShowtimesApiClient, "Showtimes API factory");
        Check(ShowtimeProviders.Normalize("unknown") == ShowtimeProviders.SerpApi, "unknown provider fallback");
        Check(ShowtimeProviders.CountryCode("uk") == "GB", "UK country mapping");
        Check(ShowtimeProviders.CountryCode("de") == "DE", "DE country mapping");

        Thread.CurrentThread.CurrentUICulture = new CultureInfo("de-DE");
        Check(ApiCinemaClient.DayLabel(DateTime.Today) == "Heute", "German today label");
        Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
        Check(ApiCinemaClient.DayLabel(DateTime.Today) == "Today", "English today label");

        Check(ApiCinemaClient.ExtractError("{\"error\":\"Unsupported location\"}") == "Unsupported location",
            "API Cinéma error extraction");
        Check(ShowtimesApiClient.ExtractError("{\"message\":\"Unknown country\"}") == "Unknown country",
            "Showtimes API error extraction");

        string usageJson = "{\"plan_name\":\"Free\",\"searches_left\":0,\"total_searches_left\":241,\"plan_searches_left\":241,\"searches_per_month\":250,\"this_month_usage\":9}";
        ApiUsageInfo usage = new SerpApiClient().ParseUsage(usageJson);
        Check(usage.PlanName == "Free" && usage.SearchesLeft == 241 && usage.SearchesPerMonth == 250,
            "SerpApi usage parse");
        Check(usage.Summary == "Free: 241/250 searches left", "SerpApi usage summary");

        string placesJson = "[{\"name\":\"CinemaxX Berlin\",\"display_name\":\"CinemaxX Berlin, Potsdamer Platz, Berlin, Deutschland\",\"lat\":\"52.5\",\"lon\":\"13.3\",\"address\":{\"city\":\"Berlin\",\"country\":\"Deutschland\"}},{\"display_name\":\"Kino, Hamburg, Deutschland\",\"lat\":\"53.5\",\"lon\":\"10.0\",\"address\":{\"city\":\"Hamburg\",\"country\":\"Deutschland\"}}]";
        List<CinemaCandidate> places = CinemaFinder.Parse(placesJson);
        Check(places.Count == 2, "OSM cinema count");
        Check(places[0].Name == "CinemaxX Berlin" && places[0].City == "Berlin", "OSM cinema name/city");

        Console.WriteLine(failures == 0 ? "PASS: ShowtimeProviders" : "FAIL: ShowtimeProviders");
        return failures == 0 ? 0 : 1;
    }
}
