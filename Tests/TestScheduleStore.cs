using System;
using System.IO;
using ShowTimes;

internal static class TestScheduleStore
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
        string folder = Path.Combine(Path.GetTempPath(), "ShowTimesTest", Guid.NewGuid().ToString("N"));
        try
        {
            CinemaConfig cinema = new CinemaConfig();
            cinema.Label = "Berlin";
            cinema.Name = "CinemaxX Berlin Potsdamer Platz";
            cinema.Location = "Berlin, Germany";
            cinema.Gl = "de";
            cinema.Hl = "de";

            CinemaSchedule schedule = new CinemaSchedule();
            schedule.Cinema = cinema;
            schedule.FetchedAt = DateTime.Now;
            ShowtimeDay day = new ShowtimeDay();
            day.Day = "Heute";
            ShowtimeMovie movie = new ShowtimeMovie();
            movie.Name = "Test Movie";
            ShowtimeShowing showing = new ShowtimeShowing();
            showing.Type = "Standard";
            showing.Times.Add("20:00");
            movie.Showings.Add(showing);
            day.Movies.Add(movie);
            schedule.Days.Add(day);

            ScheduleStore.Save(schedule, folder);
            CinemaConfig otherProvider = cinema.Clone();
            otherProvider.Provider = "apicinema";
            Check(ScheduleStore.PathFor(cinema, folder) != ScheduleStore.PathFor(otherProvider, folder),
                "provider changes cache path");
            CinemaSchedule loaded;
            Check(ScheduleStore.TryLoadFresh(cinema, 60, folder, out loaded), "fresh cache loads");
            Check(loaded != null && loaded.Days.Count == 1, "day count");
            Check(loaded != null && loaded.Days[0].Movies[0].Name == "Test Movie", "movie name");
            Check(loaded != null && loaded.Days[0].Movies[0].Showings[0].Times[0] == "20:00", "showtime");

            CinemaConfig oldCinema = cinema.Clone();
            oldCinema.Name = "Old Cinema";
            CinemaSchedule oldSchedule = new CinemaSchedule();
            oldSchedule.Cinema = oldCinema;
            oldSchedule.FetchedAt = DateTime.Now.AddHours(-2);
            ShowtimeDay oldDay = new ShowtimeDay();
            oldDay.Day = "Gestern";
            oldSchedule.Days.Add(oldDay);
            ScheduleStore.Save(oldSchedule, folder);
            CinemaSchedule tooOld;
            Check(!ScheduleStore.TryLoadFresh(oldCinema, 60, folder, out tooOld), "expired cache is rejected");
            CinemaSchedule stale;
            Check(ScheduleStore.TryLoadAny(oldCinema, folder, out stale), "stale cache can be loaded for fallback");

            CinemaSchedule withError = new CinemaSchedule();
            withError.Cinema = cinema;
            withError.Error = "HTTP 500";
            withError.FetchedAt = DateTime.Now;
            string path = ScheduleStore.PathFor(cinema, folder);
            File.Delete(path);
            ScheduleStore.Save(withError, folder);
            Check(!File.Exists(path), "error schedules are not cached");

            CinemaSchedule missing;
            Check(!ScheduleStore.TryLoadFresh(cinema, 60, folder, out missing), "missing cache returns false");
        }
        finally
        {
            try { Directory.Delete(folder, true); } catch { }
        }

        Console.WriteLine(failures == 0 ? "PASS: ScheduleStore" : "FAIL: ScheduleStore");
        return failures == 0 ? 0 : 1;
    }
}
