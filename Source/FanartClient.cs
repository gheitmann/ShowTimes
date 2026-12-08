using System;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;

namespace ShowTimes
{
    public sealed class FanartClient
    {
        private const string Endpoint = "https://webservice.fanart.tv/v3/movies/";

        public string LastError { get; private set; }

        public bool Apply(TmdbMovieInfo info, string apiKey)
        {
            if (info == null || string.IsNullOrEmpty(apiKey))
            {
                return false;
            }
            string id = !string.IsNullOrEmpty(info.ImdbId) ? info.ImdbId
                : info.Id > 0 ? info.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            if (string.IsNullOrEmpty(id))
            {
                LastError = "no id";
                return false;
            }
            string json = DownloadString(BuildUrl(id, "api_key", apiKey));
            if (json == null)
            {
                json = DownloadString(BuildUrl(id, "client_key", apiKey));
            }
            if (json == null)
            {
                return false;
            }
            return ApplyJson(info, json);
        }

        public bool ApplyJson(TmdbMovieInfo info, string json)
        {
            bool changed = false;
            try
            {
                JObject root = JObject.Parse(json);
                bool hasPoster = !string.IsNullOrEmpty(info.PosterDirectUrl) ||
                    !string.IsNullOrEmpty(info.PosterPath);
                if (!hasPoster)
                {
                    string poster = BestUrl(root["movieposter"] as JArray);
                    if (!string.IsNullOrEmpty(poster))
                    {
                        info.PosterDirectUrl = poster;
                        changed = true;
                    }
                }
                bool hasBackdrop = !string.IsNullOrEmpty(info.BackdropDirectUrl) ||
                    !string.IsNullOrEmpty(info.BackdropPath);
                if (!hasBackdrop)
                {
                    string backdrop = BestUrl(root["moviebackground"] as JArray);
                    if (!string.IsNullOrEmpty(backdrop))
                    {
                        info.BackdropDirectUrl = backdrop;
                        changed = true;
                    }
                }
                if (string.IsNullOrEmpty(info.ImdbId))
                {
                    string imdb = (string)root["imdb_id"];
                    if (!string.IsNullOrEmpty(imdb))
                    {
                        info.ImdbId = imdb;
                        changed = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LastError = "parse " + ex.GetType().Name;
            }
            return changed;
        }

        public static string BuildUrl(string id, string keyName, string apiKey)
        {
            return Endpoint + Uri.EscapeDataString(id ?? string.Empty)
                + "?" + keyName + "=" + Uri.EscapeDataString(apiKey ?? string.Empty);
        }

        public static string BestUrl(JArray items)
        {
            if (items == null || items.Count == 0)
            {
                return string.Empty;
            }
            JObject best = null;
            int bestLikes = -1;
            foreach (JObject item in items)
            {
                string url = (string)item["url"];
                if (string.IsNullOrEmpty(url))
                {
                    continue;
                }
                string language = (string)item["lang"];
                int likes;
                int.TryParse((string)item["likes"], out likes);
                if (string.Equals(language, "en", StringComparison.OrdinalIgnoreCase))
                {
                    likes += 1000;
                }
                else if (string.IsNullOrEmpty(language) || language == "00")
                {
                    likes += 500;
                }
                if (likes > bestLikes)
                {
                    bestLikes = likes;
                    best = item;
                }
            }
            return best == null ? string.Empty : (string)best["url"] ?? string.Empty;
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
