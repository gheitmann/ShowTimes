using System;
using System.IO;
using ShowTimes;

internal static class TestShowtimesApiLive
{
    private static int Main(string[] args)
    {
        string key = File.ReadAllText(args[0]).Trim();
        CinemaConfig cinema = new CinemaConfig();
        cinema.Label = "London";
        cinema.Name = args.Length > 1 ? args[1] : "London West End";
        cinema.Query = args.Length > 2 ? args[2] : string.Empty;
        cinema.Location = "London, United Kingdom";
        cinema.Gl = "gb";
        cinema.Hl = "en";
        cinema.Provider = ShowtimeProviders.ShowtimesApi;

        ShowtimesApiClient client = new ShowtimesApiClient();
        CinemaSchedule schedule = client.Fetch(cinema, key);
        Console.WriteLine("error=" + schedule.Error);
        Console.WriteLine("days=" + schedule.Days.Count);
        Console.WriteLine("movies=" + schedule.MovieCount);
        int count = 0;
        foreach (ShowtimeDay day in schedule.Days)
        {
            Console.WriteLine("day=" + day.Date.ToString("yyyy-MM-dd") + " label=" + day.Day + " movies=" + day.Movies.Count);
            foreach (ShowtimeMovie movie in day.Movies)
            {
                if (count++ >= 5)
                {
                    continue;
                }
                Console.Write("  " + movie.Name + " |");
                foreach (ShowtimeShowing showing in movie.Showings)
                {
                    Console.Write(" " + showing.Type + ":" + string.Join(",", showing.Times.ToArray()) + " |");
                }
                Console.WriteLine();
            }
        }
        return string.IsNullOrEmpty(schedule.Error) && schedule.Days.Count > 0 ? 0 : 1;
    }
}
