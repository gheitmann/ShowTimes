using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;

namespace ShowTimes
{
    public sealed class SerpApiClient
    {
        private const string Endpoint = "https://serpapi.com/search.json";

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

            string url = Endpoint
                + "?engine=google"
                + "&q=" + Uri.EscapeDataString(cinema.EffectiveQuery)
                + "&location=" + Uri.EscapeDataString(cinema.Location ?? string.Empty)
                + "&gl=" + Uri.EscapeDataString(string.IsNullOrEmpty(cinema.Gl) ? "us" : cinema.Gl)
                + "&hl=" + Uri.EscapeDataString(string.IsNullOrEmpty(cinema.Hl) ? "en" : cinema.Hl)
                + "&api_key=" + Uri.EscapeDataString(apiKey);

            string json;
            using (WebClient client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                client.Headers.Add("User-Agent", "ShowTimes-MP1/0.1");
                json = client.DownloadString(url);
            }

            return Parse(json, cinema);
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

            foreach (JObject dayToken in days)
            {
                JArray movies = dayToken["movies"] as JArray;
                if (movies == null || movies.Count == 0)
                {
                    continue;
                }

                ShowtimeDay day = new ShowtimeDay();
                day.Day = (string)dayToken["day"];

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
