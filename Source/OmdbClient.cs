using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;

namespace ShowTimes
{
    public sealed class OmdbClient
    {
        private const string Endpoint = "https://www.omdbapi.com/";

        public string LastError { get; private set; }

        public TmdbMovieInfo Resolve(string title, string year, string apiKey)
        {
            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(title))
            {
                return null;
            }
            string url = Endpoint + "?apikey=" + Uri.EscapeDataString(apiKey)
                + "&t=" + Uri.EscapeDataString(title)
                + "&plot=full&r=json";
            if (!string.IsNullOrEmpty(year))
            {
                url += "&y=" + Uri.EscapeDataString(year);
            }
            string json = DownloadString(url);
            if (json == null)
            {
                return null;
            }
            return Parse(json);
        }

        public TmdbMovieInfo Parse(string json)
        {
            try
            {
                JObject root = JObject.Parse(json);
                if (!string.Equals((string)root["Response"], "True", StringComparison.OrdinalIgnoreCase))
                {
                    LastError = (string)root["Error"] ?? "OMDb error";
                    return null;
                }
                TmdbMovieInfo info = new TmdbMovieInfo();
                info.Title = (string)root["Title"] ?? string.Empty;
                info.OriginalTitle = info.Title;
                string released = ReleasedDate((string)root["Released"]);
                info.ReleaseDate = released.Length > 0 ? released : FirstYear((string)root["Year"]);
                info.Overview = (string)root["Plot"] ?? string.Empty;
                info.Genres = (string)root["Genre"] ?? string.Empty;
                info.Director = (string)root["Director"] ?? string.Empty;
                info.Writer = KnownValue((string)root["Writer"]);
                info.Cast = (string)root["Actors"] ?? string.Empty;
                info.ImdbId = (string)root["imdbID"] ?? string.Empty;
                info.Runtime = RuntimeMinutes((string)root["Runtime"]);
                info.Studio = KnownValue((string)root["Production"]);
                info.Country = KnownValue((string)root["Country"]);
                info.Language = KnownValue((string)root["Language"]);
                string rated = (string)root["Rated"];
                if (!string.IsNullOrEmpty(rated) && rated != "N/A")
                {
                    info.Certification = rated;
                }
                double rating;
                if (double.TryParse((string)root["imdbRating"], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out rating))
                {
                    info.VoteAverage = rating;
                }
                string poster = (string)root["Poster"];
                if (!string.IsNullOrEmpty(poster) && poster != "N/A")
                {
                    info.PosterDirectUrl = poster;
                }
                return info;
            }
            catch (Exception ex)
            {
                LastError = "parse " + ex.GetType().Name;
                return null;
            }
        }

        private static string KnownValue(string value)
        {
            if (string.IsNullOrEmpty(value) || value == "N/A")
            {
                return string.Empty;
            }
            return value;
        }

        private static string ReleasedDate(string value)
        {
            if (string.IsNullOrEmpty(value) || value == "N/A")
            {
                return string.Empty;
            }
            DateTime date;
            if (DateTime.TryParseExact(value, "dd MMM yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date))
            {
                return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            return string.Empty;
        }

        private static string FirstYear(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            int index = value.IndexOfAny(new[] { '-', '\u2013', ' ' });
            string year = index > 0 ? value.Substring(0, index) : value;
            return year.Trim();
        }

        private static int RuntimeMinutes(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return 0;
            }
            int index = value.IndexOf(' ');
            string number = index > 0 ? value.Substring(0, index) : value;
            int minutes;
            return int.TryParse(number, NumberStyles.Integer, CultureInfo.InvariantCulture, out minutes)
                ? minutes : 0;
        }

        private string DownloadString(string url)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "ShowTimes-MP1/1.4";
                request.Timeout = 20000;
                request.ReadWriteTimeout = 20000;
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                LastError = "request " + ex.GetType().Name;
                return null;
            }
        }
    }
}
