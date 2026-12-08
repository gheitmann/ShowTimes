using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace ShowTimes
{
    public static class ScheduleStore
    {
        public static string DefaultFolder
        {
            get { return Path.Combine(Path.GetTempPath(), "ShowTimes", "cache"); }
        }

        public static bool TryLoadFresh(CinemaConfig cinema, int maxAgeMinutes, string folder, out CinemaSchedule schedule)
        {
            if (!TryLoadAny(cinema, folder, out schedule))
            {
                return false;
            }
            if (DateTime.Now - schedule.FetchedAt > TimeSpan.FromMinutes(Math.Max(1, maxAgeMinutes)))
            {
                schedule = null;
                return false;
            }
            return true;
        }

        public static bool TryLoadAny(CinemaConfig cinema, string folder, out CinemaSchedule schedule)
        {
            schedule = null;
            if (cinema == null || string.IsNullOrEmpty(cinema.Name))
            {
                return false;
            }
            try
            {
                string path = PathFor(cinema, folder);
                if (!File.Exists(path))
                {
                    return false;
                }
                CinemaSchedule loaded = JsonConvert.DeserializeObject<CinemaSchedule>(File.ReadAllText(path, Encoding.UTF8));
                if (loaded == null || loaded.Days == null || loaded.Days.Count == 0 || !string.IsNullOrEmpty(loaded.Error))
                {
                    return false;
                }
                if (loaded.Cinema == null)
                {
                    loaded.Cinema = cinema;
                }
                schedule = loaded;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void Save(CinemaSchedule schedule, string folder)
        {
            if (schedule == null || schedule.Cinema == null || string.IsNullOrEmpty(schedule.Cinema.Name))
            {
                return;
            }
            if (!string.IsNullOrEmpty(schedule.Error) || schedule.Days == null || schedule.Days.Count == 0)
            {
                return;
            }
            try
            {
                Directory.CreateDirectory(folder);
                string path = PathFor(schedule.Cinema, folder);
                string temp = path + ".tmp";
                File.WriteAllText(temp, JsonConvert.SerializeObject(schedule), Encoding.UTF8);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                File.Move(temp, path);
            }
            catch
            {
            }
        }

        public static string PathFor(CinemaConfig cinema, string folder)
        {
            string key = (cinema == null ? string.Empty : cinema.Provider) + "|"
                + (cinema == null ? string.Empty : cinema.Name) + "|"
                + (cinema == null ? string.Empty : cinema.Location) + "|"
                + (cinema == null ? string.Empty : cinema.EffectiveQuery);
            return Path.Combine(folder, Hash(key) + ".json");
        }

        private static string Hash(string value)
        {
            using (SHA1 sha = SHA1.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty));
                StringBuilder builder = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
