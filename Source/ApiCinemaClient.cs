using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using Newtonsoft.Json.Linq;

namespace ShowTimes
{
    public sealed class ApiCinemaClient : IShowtimeProvider
    {
        private const string Endpoint = "https://api.api-cinema.com/v1";

        public string Id { get { return ShowtimeProviders.ApiCinema; } }
        public string DisplayName { get { return ShowtimeProviders.DisplayName(Id); } }

        public CinemaSchedule Fetch(CinemaConfig cinema, string apiKey)
        {
            CinemaSchedule schedule = new CinemaSchedule();
            schedule.Cinema = cinema;
            schedule.FetchedAt = DateTime.Now;
            if (string.IsNullOrEmpty(apiKey))
            {
                schedule.Error = "API Cinéma key is not configured.";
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
                string slug = ResolveCinema(cinema, apiKey, country);
                if (string.IsNullOrEmpty(slug))
                {
                    schedule.Error = "API Cinéma could not find the cinema.";
                    return schedule;
                }

                string from = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                string to = DateTime.Today.AddDays(6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                string url = Endpoint + "/cinemas/" + Uri.EscapeDataString(slug)
                    + "/showtimes?from=" + from + "&to=" + to
                    + "&include=movie,cinema&limit=50";
                List<JObject> showtimes = ReadPages(url, apiKey);
                if (showtimes.Count == 0)
                {
                    schedule.Error = "No showtimes in the API Cinéma response.";
                    return schedule;
                }

                SortedDictionary<DateTime, ShowtimeDay> days = new SortedDictionary<DateTime, ShowtimeDay>();
                string resolvedName = cinema.Name;
                foreach (JObject item in showtimes)
                {
                    DateTime startsAt;
                    string startsAtText = (string)item["startsAt"];
                    if (!DateTime.TryParse(startsAtText, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out startsAt))
                    {
                        continue;
                    }
                    JObject movieToken = item["movie"] as JObject;
                    if (movieToken == null)
                    {
                        continue;
                    }
                    string title = (string)movieToken["title"];
                    if (string.IsNullOrEmpty(title))
                    {
                        continue;
                    }
                    JObject cinemaToken = item["cinema"] as JObject;
                    if (cinemaToken != null && !string.IsNullOrEmpty((string)cinemaToken["name"]))
                    {
                        resolvedName = (string)cinemaToken["name"];
                    }

                    DateTime date = startsAt.Date;
                    ShowtimeDay day;
                    if (!days.TryGetValue(date, out day))
                    {
                        day = new ShowtimeDay();
                        day.Date = date;
                        day.Day = DayLabel(date);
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
                        movie.Link = (string)item["bookingLink"];
                        if (string.IsNullOrEmpty(movie.Link))
                        {
                            movie.Link = (string)item["bookingUrl"] ?? string.Empty;
                        }
                        day.Movies.Add(movie);
                    }

                    string version = (string)item["version"];
                    if (string.Equals(version, "UNKNOWN", StringComparison.OrdinalIgnoreCase))
                    {
                        version = string.Empty;
                    }
                    string type = (version + " " + (string)item["format"]).Trim();
                    string room = (string)item["room"];
                    if (!string.IsNullOrEmpty(room))
                    {
                        type = (type + " - " + room).Trim();
                    }
                    if (string.IsNullOrEmpty(type))
                    {
                        type = "Standard";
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
                if (schedule.Cinema != null && !string.IsNullOrEmpty(resolvedName))
                {
                    schedule.Cinema.Name = resolvedName;
                }
                if (schedule.Days.Count == 0)
                {
                    schedule.Error = "No usable showtimes in the API Cinéma response.";
                }
            }
            catch (WebException ex)
            {
                schedule.Error = ProviderHttp.StatusText(ex);
                string body = ProviderHttp.ErrorBody(ex);
                string detail = ExtractError(body);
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

        private static string ResolveCinema(CinemaConfig cinema, string apiKey, string country)
        {
            string query = (cinema.Query ?? string.Empty).Trim();
            if (query.StartsWith("cnc_", StringComparison.OrdinalIgnoreCase) ||
                (query.IndexOf('-') > 0 && query.IndexOf(' ') < 0))
            {
                return query;
            }

            string url = Endpoint + "/cinemas?q=" + Uri.EscapeDataString(cinema.Name)
                + "&country=" + Uri.EscapeDataString(country) + "&limit=20";
            string json = ProviderHttp.GetString(url, apiKey);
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
            return best == null ? string.Empty : (string)best["slug"];
        }

        private static List<JObject> ReadPages(string url, string apiKey)
        {
            List<JObject> result = new List<JObject>();
            string next = url;
            for (int page = 0; page < 8 && !string.IsNullOrEmpty(next); page++)
            {
                string json = ProviderHttp.GetString(next, apiKey);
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
                string cursor = meta == null ? null : (string)meta["nextCursor"];
                if (string.IsNullOrEmpty(cursor))
                {
                    break;
                }
                next = url + "&cursor=" + Uri.EscapeDataString(cursor);
            }
            return result;
        }

        internal static string ExtractError(string json)
        {
            try
            {
                JObject root = JObject.Parse(json);
                string error = (string)root["error"];
                if (!string.IsNullOrEmpty(error))
                {
                    return error;
                }
                return (string)root["message"] ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        internal static string DayLabel(DateTime date)
        {
            bool german = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
                .Equals("de", StringComparison.OrdinalIgnoreCase);
            if (date.Date == DateTime.Today)
            {
                return german ? "Heute" : "Today";
            }
            if (date.Date == DateTime.Today.AddDays(1))
            {
                return german ? "Morgen" : "Tomorrow";
            }
            return date.ToString("ddd dd.MM.", CultureInfo.CurrentCulture);
        }
    }
}
