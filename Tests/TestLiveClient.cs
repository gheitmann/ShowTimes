using System;
using System.IO;
using ShowTimes;

internal static class TestLiveClient
{
    private static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("Usage: TestLiveClient <key-file>");
            return 2;
        }

        string key = File.ReadAllText(args[0]).Trim();
        string name = args.Length > 1 ? args[1] : "CinemaxX Berlin Potsdamer Platz";
        string location = args.Length > 2 ? args[2] : "Berlin, Germany";
        CinemaConfig cinema = new CinemaConfig();
        cinema.Label = name;
        cinema.Name = name;
        cinema.Query = name + " showtimes";
        cinema.Location = location;
        cinema.Gl = "de";
        cinema.Hl = "de";

        CinemaSchedule schedule = new SerpApiClient().Fetch(cinema, key);
        if (!string.IsNullOrEmpty(schedule.Error))
        {
            Console.Error.WriteLine("ERROR: " + schedule.Error);
            return 1;
        }

        Console.WriteLine("CINEMA: " + schedule.Cinema.Name);
        Console.WriteLine("DAYS: " + schedule.Days.Count);
        Console.WriteLine("MOVIES: " + schedule.MovieCount);
        foreach (ShowtimeDay day in schedule.Days)
        {
            Console.WriteLine(day.Day + ": " + day.Movies.Count + " movies");
            if (day.Movies.Count > 0)
            {
                Console.WriteLine("  " + day.Movies[0].Name + " | " + day.Movies[0].TimesText);
            }
        }
        return schedule.MovieCount > 0 ? 0 : 3;
    }
}
