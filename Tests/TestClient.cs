using System;
using System.IO;
using ShowTimes;

internal static class TestClient
{
    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Usage: TestClient <fixture.json>");
            return 2;
        }

        CinemaConfig cinema = new CinemaConfig();
        cinema.Label = "Fixture";
        cinema.Name = "Fixture Cinema";
        cinema.Location = "Fixture City";
        cinema.Gl = "us";
        cinema.Hl = "en";

        string json = File.ReadAllText(args[0]);
        CinemaSchedule schedule = new SerpApiClient().Parse(json, cinema);
        if (!string.IsNullOrEmpty(schedule.Error))
        {
            Console.Error.WriteLine("ERROR: " + schedule.Error);
            return 1;
        }

        Console.WriteLine("DAYS: " + schedule.Days.Count);
        Console.WriteLine("MOVIES: " + schedule.MovieCount);
        foreach (ShowtimeDay day in schedule.Days)
        {
            Console.WriteLine(day.Day + ": " + day.Movies.Count + " movies");
            foreach (ShowtimeMovie movie in day.Movies)
            {
                Console.WriteLine("  " + movie.Name + " | " + movie.TimesText);
            }
        }

        if (schedule.MovieCount == 0)
        {
            Console.Error.WriteLine("No movies parsed.");
            return 3;
        }
        return 0;
    }
}
