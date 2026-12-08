using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using Newtonsoft.Json.Linq;

namespace ShowTimes
{
    public sealed class SerpApiClient : IShowtimeProvider
    {
        private const string Endpoint = "https://serpapi.com/search.json";

        public string Id { get { return ShowtimeProviders.SerpApi; } }
        public string DisplayName { get { return ShowtimeProviders.DisplayName(Id); } }

        public ApiUsageInfo GetUsage(string apiKey)
        {
            ApiUsageInfo usage = new ApiUsageInfo();
            if (string.IsNullOrEmpty(apiKey))
            {
                usage.Error = "key missing";
                return usage;
            }
            try
            {
                string json = DownloadString("https://serpapi.com/account?api_key="
                    + Uri.EscapeDataString(apiKey));
                return ParseUsage(json);
            }
            catch (Exception ex)
            {
                usage.Error = ex.GetType().Name;
                return usage;
            }
        }

        public ApiUsageInfo ParseUsage(string json)
        {
            ApiUsageInfo usage = new ApiUsageInfo();
            try
            {
                JObject root = JObject.Parse(json);
                usage.PlanName = (string)root["plan_name"] ?? string.Empty;
                usage.SearchesLeft = IntValue(root["total_searches_left"]);
                if (usage.SearchesLeft == 0)
                {
                    usage.SearchesLeft = IntValue(root["plan_searches_left"]);
                }
                if (usage.SearchesLeft == 0)
                {
                    usage.SearchesLeft = IntValue(root["searches_left"]);
                }
                usage.SearchesPerMonth = IntValue(root["searches_per_month"]);
                usage.ThisMonthUsage = IntValue(root["this_month_usage"]);
            }
            catch
            {
                usage.Error = "parse";
            }
            return usage;
        }

        private static int IntValue(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null)
            {
                return 0;
            }
            try
            {
                return (int)token;
            }
            catch
            {
                return 0;
            }
        }

        public CinemaSchedule Fetch(CinemaConfig cinema, string apiKey)
        {
            CinemaSchedule schedule = new CinemaSchedule();
            schedule.Cinema = cinema;
            schedule.FetchedAt = DateTime.Now;

            if (string.IsNullOrEmpty(apiKey))
            {
                schedule.Error = "SerpApi key is not configured.";
                return schedule;
            }
            if (cinema == null || string.IsNullOrEmpty(cinema.Name))
            {
                schedule.Error = "Cinema is not configured.";
                return schedule;
            }

            string url = BuildUrl(cinema, apiKey, true);
            bool locationFallback = false;

            for (int attempt = 0; attempt < 3; attempt++)
            {
                try
                {
                    string json = DownloadString(url);
                    CinemaSchedule result = Parse(json, cinema);
                    bool retryable = !string.IsNullOrEmpty(result.Error) &&
                        (result.Error.IndexOf("Checking browser", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         result.Error.IndexOf("429", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         result.Error.IndexOf("rate limit", StringComparison.OrdinalIgnoreCase) >= 0);
                    if (retryable && attempt < 2)
                    {
                        Thread.Sleep(2000 * (attempt + 1));
                        continue;
                    }
                    return result;
                }
                catch (WebException ex)
                {
                    int status = 0;
                    HttpWebResponse response = ex.Response as HttpWebResponse;
                    if (response != null)
                    {
                        status = (int)response.StatusCode;
                    }
                    if (status == 400 && !locationFallback && !string.IsNullOrEmpty(cinema.Location))
                    {
                        string body = ReadErrorBody(ex);
                        if (body.IndexOf("location", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            body.IndexOf("unsupported", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            locationFallback = true;
                            url = BuildUrl(cinema, apiKey, false);
                            attempt--;
                            Thread.Sleep(500);
                            continue;
                        }
                    }
                    if (attempt < 2 && (status == 429 || status >= 500 || status == 0))
                    {
                        Thread.Sleep(2000 * (attempt + 1));
                        continue;
                    }
                    schedule.Error = status > 0
                        ? "HTTP " + status + " " + response.StatusDescription
                        : ex.Message;
                    return schedule;
                }
                catch (Exception ex)
                {
                    schedule.Error = ex.Message;
                    return schedule;
                }
            }

            schedule.Error = "SerpApi request failed after retries.";
            return schedule;
        }

        private static string BuildUrl(CinemaConfig cinema, string apiKey, bool includeLocation)
        {
            string url = Endpoint
                + "?engine=google"
                + "&q=" + Uri.EscapeDataString(cinema.EffectiveQuery);
            if (includeLocation && !string.IsNullOrEmpty(cinema.Location))
            {
                url += "&location=" + Uri.EscapeDataString(cinema.Location);
            }
            return url
                + "&gl=" + Uri.EscapeDataString(string.IsNullOrEmpty(cinema.Gl) ? "us" : cinema.Gl)
                + "&hl=" + Uri.EscapeDataString(string.IsNullOrEmpty(cinema.Hl) ? "en" : cinema.Hl)
                + "&api_key=" + Uri.EscapeDataString(apiKey);
        }

        private static string ReadErrorBody(WebException ex)
        {
            try
            {
                if (ex.Response == null)
                {
                    return string.Empty;
                }
                using (Stream stream = ex.Response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string DownloadString(string url)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "ShowTimes-MP1/0.1";
            request.Timeout = 20000;
            request.ReadWriteTimeout = 20000;
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }

        public CinemaSchedule Parse(string json, CinemaConfig cinema)
        {
            CinemaSchedule schedule = new CinemaSchedule();
            schedule.Cinema = cinema;
            schedule.FetchedAt = DateTime.Now;

            JObject root = JObject.Parse(json);
            JToken error = root["error"];
            if (error != null && error.Type != JTokenType.Null)
            {
                schedule.Error = error.ToString();
                return schedule;
            }

            JToken metadata = root["search_metadata"];
            string status = metadata == null ? null : (string)metadata["status"];
            if (!string.IsNullOrEmpty(status) && status != "Success")
            {
                schedule.Error = "SerpApi status: " + status;
                return schedule;
            }

            JArray days = root["showtimes"] as JArray;
            if (days == null)
            {
                schedule.Error = "No showtimes in the response.";
                return schedule;
            }

            int dayIndex = 0;
            foreach (JObject dayToken in days)
            {
                JArray movies = dayToken["movies"] as JArray;
                if (movies == null || movies.Count == 0)
                {
                    continue;
                }

                ShowtimeDay day = new ShowtimeDay();
                day.Day = (string)dayToken["day"];
                day.Date = DateTime.Today.AddDays(dayIndex);
                dayIndex++;

                foreach (JObject movieToken in movies)
                {
                    ShowtimeMovie movie = new ShowtimeMovie();
                    movie.Name = (string)movieToken["name"];
                    movie.Link = (string)movieToken["link"];

                    JArray showings = movieToken["showing"] as JArray;
                    if (showings != null)
                    {
                        foreach (JObject showingToken in showings)
                        {
                            ShowtimeShowing showing = new ShowtimeShowing();
                            showing.Type = (string)showingToken["type"];
                            JArray times = showingToken["time"] as JArray;
                            if (times != null)
                            {
                                foreach (JToken time in times)
                                {
                                    showing.Times.Add((string)time);
                                }
                            }
                            movie.Showings.Add(showing);
                        }
                    }

                    day.Movies.Add(movie);
                }

                schedule.Days.Add(day);
            }

            if (schedule.Days.Count == 0)
            {
                schedule.Error = "No movie entries in the response.";
            }

            return schedule;
        }
    }
}
