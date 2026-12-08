using System;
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

        Console.WriteLine(failures == 0 ? "PASS: ShowtimeProviders" : "FAIL: ShowtimeProviders");
        return failures == 0 ? 0 : 1;
    }
}
