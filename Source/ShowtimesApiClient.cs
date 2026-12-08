using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Threading;
using Newtonsoft.Json.Linq;

namespace ShowTimes
{
    public sealed class ShowtimesApiClient : IShowtimeProvider
    {
        private const string Endpoint = "https://api.showtimes-api.com/v5";
        private static readonly object ThrottleLock = new object();
        private static DateTime lastRequestUtc = DateTime.MinValue;

        public string Id { get { return ShowtimeProviders.ShowtimesApi; } }
        public string DisplayName { get { return ShowtimeProviders.DisplayName(Id); } }

        public CinemaSchedule Fetch(CinemaConfig cinema, string apiKey)
        {
            CinemaSchedule schedule = new CinemaSchedule();
            schedule.Cinema = cinema;
            schedule.FetchedAt = DateTime.Now;
            if (string.IsNullOrEmpty(apiKey))
            {
                schedule.Error = "Showtimes API key is not configured.";
                return schedule;
            }
            if (cinema == null || string.IsNullOrEmpty(cinema.Name))
            {
                schedule.Error = "Cinema is not configured.";
                return schedule;
            }

            try
            {
                string country = ShowtimeProviders.CountryCode(cinema.Gl);
                if (!IsSupportedCountry(country))
                {
                    schedule.Error = "Showtimes API does not cover country " + country + ".";
                    return schedule;
                }

                string cinemaId = ResolveCinema(cinema, apiKey, country);
                if (string.IsNullOrEmpty(cinemaId))
                {
                    schedule.Error = "Showtimes API could not find the cinema.";
                    return schedule;
                }

                Dictionary<string, string> films = ReadFilms(cinemaId, apiKey);
                string from = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                string to = DateTime.Today.AddDays(6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                string url = Endpoint + "/showtimes?cinema_id=" + Uri.EscapeDataString(cinemaId)
                    + "&from=" + from + "&to=" + to + "&per_page=100";
                List<JObject> showtimes = ReadPages(url, apiKey);
                if (showtimes.Count == 0)
                {
                    schedule.Error = "No showtimes in the Showtimes API response.";
                    return schedule;
                }

                SortedDictionary<DateTime, ShowtimeDay> days = new SortedDictionary<DateTime, ShowtimeDay>();
                foreach (JObject item in showtimes)
                {
                    DateTimeOffset startsAt;
                    string startsAtText = (string)item["starts_at"];
                    if (!DateTimeOffset.TryParse(startsAtText, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out startsAt))
                    {
                        continue;
                    }

                    string title = string.Empty;
                    JArray filmIds = item["film_ids"] as JArray;
                    if (filmIds != null)
                    {
                        foreach (JToken filmId in filmIds)
                        {
                            string key = filmId.ToString();
                            if (films.TryGetValue(key, out title))
                            {
                                break;
                            }
                        }
                    }
                    if (string.IsNullOrEmpty(title))
                    {
                        title = "Film";
                    }

                    DateTime date = startsAt.DateTime.Date;
                    ShowtimeDay day;
                    if (!days.TryGetValue(date, out day))
                    {
                        day = new ShowtimeDay();
                        day.Date = date;
                        day.Day = ApiCinemaClient.DayLabel(date);
                        days[date] = day;
                    }

                    ShowtimeMovie movie = null;
                    foreach (ShowtimeMovie existing in day.Movies)
                    {
                        if (string.Equals(existing.Name, title, StringComparison.OrdinalIgnoreCase))
                        {
                            movie = existing;
                            break;
                        }
                    }
                    if (movie == null)
                    {
                        movie = new ShowtimeMovie();
                        movie.Name = title;
                        movie.Link = (string)item["booking_link"] ?? string.Empty;
                        day.Movies.Add(movie);
                    }

                    string type = TypeLabel(item, country);
                    string auditorium = (string)item["auditorium"];
                    if (!string.IsNullOrEmpty(auditorium))
                    {
                        type = type + " - " + auditorium;
                    }
                    ShowtimeShowing showing = null;
                    foreach (ShowtimeShowing existing in movie.Showings)
                    {
                        if (string.Equals(existing.Type, type, StringComparison.OrdinalIgnoreCase))
                        {
                            showing = existing;
                            break;
                        }
                    }
                    if (showing == null)
                    {
                        showing = new ShowtimeShowing();
                        showing.Type = type;
                        movie.Showings.Add(showing);
                    }
                    showing.Times.Add(startsAt.ToString("HH:mm", CultureInfo.InvariantCulture));
                }

                foreach (ShowtimeDay day in days.Values)
                {
                    day.Movies.Sort(delegate(ShowtimeMovie a, ShowtimeMovie b)
                    {
                        return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                    });
                    schedule.Days.Add(day);
                }
                if (schedule.Days.Count == 0)
                {
                    schedule.Error = "No usable showtimes in the Showtimes API response.";
                }
            }
            catch (WebException ex)
            {
                schedule.Error = ProviderHttp.StatusText(ex);
                string detail = ExtractError(ProviderHttp.ErrorBody(ex));
                if (!string.IsNullOrEmpty(detail))
                {
                    schedule.Error += " " + detail;
                }
            }
            catch (Exception ex)
            {
                schedule.Error = ex.Message;
            }
            return schedule;
        }

        private static bool IsSupportedCountry(string country)
        {
            return country == "GB" || country == "IE" || country == "NL" || country == "BE"
                || country == "LU" || country == "US" || country == "CA";
        }

        private static string ResolveCinema(CinemaConfig cinema, string apiKey, string country)
        {
            string query = (cinema.Query ?? string.Empty).Trim();
            int numeric;
            if (int.TryParse(query, NumberStyles.Integer, CultureInfo.InvariantCulture, out numeric))
            {
                return numeric.ToString(CultureInfo.InvariantCulture);
            }

            string url = Endpoint + "/cinemas?search_query=" + Uri.EscapeDataString(cinema.Name)
                + "&country=" + Uri.EscapeDataString(country) + "&per_page=50";
            string json = GetString(url, apiKey);
            JObject root = JObject.Parse(json);
            JArray data = root["data"] as JArray;
            if (data == null || data.Count == 0)
            {
                return string.Empty;
            }
            JObject best = null;
            foreach (JObject item in data)
            {
                string name = (string)item["name"];
                if (string.Equals(name, cinema.Name, StringComparison.OrdinalIgnoreCase))
                {
                    best = item;
                    break;
                }
                if (best == null)
                {
                    best = item;
                }
            }
            return best == null ? string.Empty : best["id"].ToString();
        }

        private static Dictionary<string, string> ReadFilms(string cinemaId, string apiKey)
        {
            Dictionary<string, string> films = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string url = Endpoint + "/films?cinema_id=" + Uri.EscapeDataString(cinemaId) + "&per_page=100";
            string next = url;
            for (int page = 0; page < 8 && !string.IsNullOrEmpty(next); page++)
            {
                string json = GetString(next, apiKey);
                JObject root = JObject.Parse(json);
                JArray data = root["data"] as JArray;
                if (data != null)
                {
                    foreach (JObject item in data)
                    {
                        string id = item["id"] == null ? string.Empty : item["id"].ToString();
                        string title = (string)item["title"];
                        if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(title))
                        {
                            films[id] = title;
                        }
                    }
                }
                JObject meta = root["meta"] as JObject;
                string cursor = meta == null ? null : (string)meta["next_cursor"];
                next = string.IsNullOrEmpty(cursor)
                    ? null : url + "&cursor=" + Uri.EscapeDataString(cursor);
            }
            return films;
        }

        private static List<JObject> ReadPages(string url, string apiKey)
        {
            List<JObject> result = new List<JObject>();
            string next = url;
            for (int page = 0; page < 8 && !string.IsNullOrEmpty(next); page++)
            {
                string json = GetString(next, apiKey);
                JObject root = JObject.Parse(json);
                JArray data = root["data"] as JArray;
                if (data != null)
                {
                    foreach (JObject item in data)
                    {
                        result.Add(item);
                    }
                }
                JObject meta = root["meta"] as JObject;
                string cursor = meta == null ? null : (string)meta["next_cursor"];
                if (string.IsNullOrEmpty(cursor))
                {
                    break;
                }
                next = url + "&cursor=" + Uri.EscapeDataString(cursor);
            }
            return result;
        }

        private static string TypeLabel(JObject item, string country)
        {
            JArray subtitles = item["subtitle_languages"] as JArray;
            JArray audio = item["audio_languages"] as JArray;
            if (subtitles != null && subtitles.Count > 0)
            {
                return "OmU";
            }
            if (audio != null && audio.Count > 0)
            {
                string language = (string)audio[0];
                string local = CountryLanguage(country);
                if (!string.IsNullOrEmpty(language) &&
                    !string.Equals(language, local, StringComparison.OrdinalIgnoreCase))
                {
                    return "OV";
                }
            }
            return "Standard";
        }

        private static string CountryLanguage(string country)
        {
            switch (country)
            {
                case "GB":
                case "IE":
                case "US":
                case "CA":
                    return "eng";
                case "NL":
                    return "nld";
                case "BE":
                    return "fra";
                case "LU":
                    return "fra";
                default:
                    return string.Empty;
            }
        }

        private static string GetString(string url, string apiKey)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                lock (ThrottleLock)
                {
                    TimeSpan wait = TimeSpan.FromMilliseconds(1100)
                        - (DateTime.UtcNow - lastRequestUtc);
                    if (wait > TimeSpan.Zero)
                    {
                        Thread.Sleep(wait);
                    }
                    lastRequestUtc = DateTime.UtcNow;
                }
                try
                {
                    return ProviderHttp.GetString(url, apiKey);
                }
                catch (WebException ex)
                {
                    HttpWebResponse response = ex.Response as HttpWebResponse;
                    if (response == null || (int)response.StatusCode != 429 || attempt == 2)
                    {
                        throw;
                    }
                    int seconds = 2;
                    string retry = response.Headers["Retry-After"];
                    if (!string.IsNullOrEmpty(retry))
                    {
                        int.TryParse(retry, NumberStyles.Integer, CultureInfo.InvariantCulture,
                            out seconds);
                    }
                    Thread.Sleep(Math.Max(2, seconds) * 1000);
                }
            }
            return null;
        }

        internal static string ExtractError(string json)
        {
            try
            {
                JObject root = JObject.Parse(json);
                return (string)root["message"] ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
