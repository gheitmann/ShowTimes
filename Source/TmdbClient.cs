using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;

namespace ShowTimes
{
    public sealed class TmdbClient
    {
        private const string ApiRoot = "https://api.themoviedb.org/3";

        public string LastError { get; private set; }

        public static string ImageCacheFolder
        {
            get { return Path.Combine(Path.GetTempPath(), "ShowTimes", "tmdb"); }
        }
        private const string PosterRoot = "https://image.tmdb.org/t/p/w500";
        private const string BackdropRoot = "https://image.tmdb.org/t/p/w1280";

        public TmdbMovieInfo Resolve(string movieName, string language, string apiKey, string region = null)
        {
            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(movieName))
            {
                return null;
            }

            string lang = string.IsNullOrEmpty(language) ? "en-US" : language;
            string searchUrl = ApiRoot + "/search/movie"
                + "?api_key=" + Uri.EscapeDataString(apiKey)
                + "&language=" + Uri.EscapeDataString(lang)
                + "&include_adult=false"
                + "&query=" + Uri.EscapeDataString(movieName);

            string json = DownloadString(searchUrl);
            if (json == null)
            {
                return null;
            }

            TmdbMovieInfo info = ParseSearch(json);
            if (info == null)
            {
                return null;
            }

            LoadDetails(info, lang, apiKey, region);
            return info;
        }

        public TmdbMovieInfo ParseSearch(string json)
        {
            try
            {
                JObject root = JObject.Parse(json);
                JArray results = root["results"] as JArray;
                if (results == null || results.Count == 0)
                {
                    LastError = "no search results";
                    return null;
                }

                JObject best = null;
                foreach (JObject candidate in results)
                {
                    if (candidate["poster_path"] != null && candidate["poster_path"].Type != JTokenType.Null)
                    {
                        best = candidate;
                        break;
                    }
                    if (best == null)
                    {
                        best = candidate;
                    }
                }
                if (best == null)
                {
                    return null;
                }

                TmdbMovieInfo info = new TmdbMovieInfo();
                info.Id = (int)best["id"];
                info.Title = (string)best["title"];
                info.OriginalTitle = (string)best["original_title"];
                info.Overview = (string)best["overview"];
                info.ReleaseDate = (string)best["release_date"];
                info.PosterPath = (string)best["poster_path"];
                info.BackdropPath = (string)best["backdrop_path"];
                JToken vote = best["vote_average"];
                if (vote != null && vote.Type != JTokenType.Null)
                {
                    info.VoteAverage = (double)vote;
                }
                return info;
            }
            catch (Exception ex)
            {
                LastError = "parse " + ex.GetType().Name;
                return null;
            }
        }

        public string DownloadImage(string url, string cacheKey)
        {
            if (string.IsNullOrEmpty(url))
            {
                return string.Empty;
            }

            try
            {
                LastError = string.Empty;
                string folder = ImageCacheFolder;
                Directory.CreateDirectory(folder);
                string extension = Path.GetExtension(url);
                if (string.IsNullOrEmpty(extension) || extension.Length > 5)
                {
                    extension = ".jpg";
                }
                string fileName = Hash(cacheKey + "|" + url) + extension;
                string path = Path.Combine(folder, fileName);
                if (File.Exists(path) && new FileInfo(path).Length > 0)
                {
                    return path;
                }

                string temp = path + ".tmp";
                DownloadFile(url, temp);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                File.Move(temp, path);
                return path;
            }
            catch (Exception ex)
            {
                LastError = "image " + Describe(ex);
                return string.Empty;
            }
        }

        public string PosterUrl(TmdbMovieInfo info)
        {
            if (info == null)
            {
                return string.Empty;
            }
            if (!string.IsNullOrEmpty(info.PosterDirectUrl))
            {
                return info.PosterDirectUrl;
            }
            if (string.IsNullOrEmpty(info.PosterPath))
            {
                return string.Empty;
            }
            return PosterRoot + info.PosterPath;
        }

        public string BackdropUrl(TmdbMovieInfo info)
        {
            if (info == null)
            {
                return string.Empty;
            }
            if (!string.IsNullOrEmpty(info.BackdropDirectUrl))
            {
                return info.BackdropDirectUrl;
            }
            if (string.IsNullOrEmpty(info.BackdropPath))
            {
                return string.Empty;
            }
            return BackdropRoot + info.BackdropPath;
        }

        public TmdbMovieInfo ParseDetails(string json, TmdbMovieInfo info, string region = null)
        {
            if (info == null || string.IsNullOrEmpty(json))
            {
                return info;
            }
            try
            {
                JObject root = JObject.Parse(json);

                string imdbId = (string)root["imdb_id"];
                if (!string.IsNullOrEmpty(imdbId))
                {
                    info.ImdbId = imdbId;
                }

                string originalTitle = (string)root["original_title"];
                if (!string.IsNullOrEmpty(originalTitle))
                {
                    info.OriginalTitle = originalTitle;
                }

                JToken runtime = root["runtime"];
                if (runtime != null && runtime.Type != JTokenType.Null)
                {
                    info.Runtime = (int)runtime;
                }

                string releaseDate = (string)root["release_date"];
                if (!string.IsNullOrEmpty(releaseDate))
                {
                    info.ReleaseDate = releaseDate;
                }

                string studio = JoinNames(root["production_companies"] as JArray);
                if (studio.Length > 0)
                {
                    info.Studio = studio;
                }
                string country = JoinNames(root["production_countries"] as JArray);
                if (country.Length > 0)
                {
                    info.Country = country;
                }
                string spoken = JoinNames(root["spoken_languages"] as JArray);
                if (spoken.Length > 0)
                {
                    info.Language = spoken;
                }
                else
                {
                    string originalLanguage = (string)root["original_language"];
                    if (!string.IsNullOrEmpty(originalLanguage))
                    {
                        info.Language = originalLanguage;
                    }
                }

                JArray genres = root["genres"] as JArray;
                if (genres != null)
                {
                    StringBuilder genreText = new StringBuilder();
                    foreach (JObject genre in genres)
                    {
                        string name = (string)genre["name"];
                        if (string.IsNullOrEmpty(name))
                        {
                            continue;
                        }
                        if (genreText.Length > 0)
                        {
                            genreText.Append(", ");
                        }
                        genreText.Append(name);
                    }
                    info.Genres = genreText.ToString();
                }

                JToken credits = root["credits"];
                if (credits != null)
                {
                    JArray crew = credits["crew"] as JArray;
                    if (crew != null)
                    {
                        List<string> writers = new List<string>();
                        Dictionary<string, string> writerJobs =
                            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (JObject member in crew)
                        {
                            string job = (string)member["job"];
                            string name = ((string)member["name"] ?? string.Empty).Trim();
                            if (string.IsNullOrEmpty(name))
                            {
                                continue;
                            }
                            if (string.Equals(job, "Director", StringComparison.OrdinalIgnoreCase))
                            {
                                if (string.IsNullOrEmpty(info.Director))
                                {
                                    info.Director = name;
                                }
                            }
                            else if (IsWriterJob(job))
                            {
                                string trimmedJob = (job ?? string.Empty).Trim();
                                string existingJob;
                                if (!writerJobs.TryGetValue(name, out existingJob))
                                {
                                    if (writers.Count < 6)
                                    {
                                        writers.Add(name);
                                        writerJobs[name] = trimmedJob;
                                    }
                                }
                                else if (WriterJobRank(trimmedJob) < WriterJobRank(existingJob))
                                {
                                    writerJobs[name] = trimmedJob;
                                }
                            }
                        }
                        if (writers.Count > 0)
                        {
                            StringBuilder writerText = new StringBuilder();
                            foreach (string writer in writers)
                            {
                                if (writerText.Length > 0)
                                {
                                    writerText.Append(", ");
                                }
                                writerText.Append(writer);
                                string writerJob = writerJobs[writer];
                                if (!string.IsNullOrEmpty(writerJob))
                                {
                                    writerText.Append(" (").Append(writerJob).Append(")");
                                }
                            }
                            info.Writer = writerText.ToString();
                        }
                    }

                    JArray cast = credits["cast"] as JArray;
                    if (cast != null)
                    {
                        StringBuilder castText = new StringBuilder();
                        int count = 0;
                        foreach (JObject member in cast)
                        {
                            if (count >= 6)
                            {
                                break;
                            }
                            string name = (string)member["name"];
                            if (string.IsNullOrEmpty(name))
                            {
                                continue;
                            }
                            if (castText.Length > 0)
                            {
                                castText.Append(", ");
                            }
                            castText.Append(name);
                            count++;
                        }
                        info.Cast = castText.ToString();
                    }
                }

                if (!string.IsNullOrEmpty(region))
                {
                    JToken watch = root["watch/providers"];
                    JObject watchResults = watch == null ? null : watch["results"] as JObject;
                    JObject regionToken = watchResults == null ? null : watchResults[region.ToUpperInvariant()] as JObject;
                    if (regionToken != null)
                    {
                        List<string> providers = new List<string>();
                        AddProviders(regionToken["flatrate"] as JArray, providers);
                        AddProviders(regionToken["rent"] as JArray, providers);
                        AddProviders(regionToken["buy"] as JArray, providers);
                        info.Streaming = string.Join(", ", providers.ToArray());
                    }
                }

                JToken releaseDates = root["release_dates"];
                if (releaseDates != null)
                {
                    string regionCode = string.IsNullOrEmpty(region) ? "US" : region.ToUpperInvariant();
                    string certification = FindCertification(releaseDates["results"], regionCode);
                    if (!string.IsNullOrEmpty(certification) &&
                        string.Equals(regionCode, "DE", StringComparison.OrdinalIgnoreCase))
                    {
                        int numeric;
                        if (int.TryParse(certification, System.Globalization.NumberStyles.Integer,
                            System.Globalization.CultureInfo.InvariantCulture, out numeric))
                        {
                            certification = "FSK " + numeric.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                    info.Certification = certification;
                }

                JToken videos = root["videos"];
                JArray results = videos == null ? null : videos["results"] as JArray;
                if (results != null)
                {
                    foreach (JObject video in results)
                    {
                        string site = (string)video["site"];
                        string type = (string)video["type"];
                        string key = (string)video["key"];
                        if (!string.IsNullOrEmpty(key) &&
                            string.Equals(site, "YouTube", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(type, "Trailer", StringComparison.OrdinalIgnoreCase))
                        {
                            info.TrailerKey = key;
                            break;
                        }
                    }
                }
            }
            catch
            {
            }
            return info;
        }

        private void LoadDetails(TmdbMovieInfo info, string language, string apiKey, string region)
        {
            string url = ApiRoot + "/movie/" + info.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + "?api_key=" + Uri.EscapeDataString(apiKey)
                + "&language=" + Uri.EscapeDataString(language)
                + "&append_to_response=videos,credits,watch/providers,release_dates";
            string json = DownloadString(url);
            if (json != null)
            {
                ParseDetails(json, info, region);
            }
        }

        private static bool IsWriterJob(string job)
        {
            return string.Equals(job, "Writer", StringComparison.OrdinalIgnoreCase)
                || string.Equals(job, "Screenplay", StringComparison.OrdinalIgnoreCase)
                || string.Equals(job, "Story", StringComparison.OrdinalIgnoreCase)
                || string.Equals(job, "Author", StringComparison.OrdinalIgnoreCase);
        }

        private static int WriterJobRank(string job)
        {
            if (string.Equals(job, "Screenplay", StringComparison.OrdinalIgnoreCase))
            {
                return 0;
            }
            if (string.Equals(job, "Writer", StringComparison.OrdinalIgnoreCase))
            {
                return 1;
            }
            if (string.Equals(job, "Story", StringComparison.OrdinalIgnoreCase))
            {
                return 2;
            }
            return 3;
        }

        private static string JoinNames(JArray items)
        {
            if (items == null)
            {
                return string.Empty;
            }
            StringBuilder text = new StringBuilder();
            foreach (JObject item in items)
            {
                string name = ((string)item["name"] ?? string.Empty).Trim();
                if (name.Length == 0)
                {
                    continue;
                }
                if (text.Length > 0)
                {
                    text.Append(", ");
                }
                text.Append(name);
            }
            return text.ToString();
        }

        private static string FindCertification(JToken results, string regionCode)
        {
            if (results == null || string.IsNullOrEmpty(regionCode))
            {
                return string.Empty;
            }
            string code = regionCode.ToUpperInvariant();
            // TMDB returns release_dates.results as an array of
            // { iso_3166_1, release_dates[] }. The older object form is kept
            // as a fallback for cached or fixture data.
            JArray countries = results as JArray;
            if (countries != null)
            {
                string fallback = string.Empty;
                foreach (JObject country in countries)
                {
                    if (!string.Equals((string)country["iso_3166_1"], code, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    JArray releases = country["release_dates"] as JArray;
                    if (releases == null)
                    {
                        continue;
                    }
                    foreach (JObject release in releases)
                    {
                        string certification = ((string)release["certification"] ?? string.Empty).Trim();
                        if (certification.Length == 0)
                        {
                            continue;
                        }
                        int type = 0;
                        JToken typeToken = release["type"];
                        if (typeToken != null && typeToken.Type != JTokenType.Null)
                        {
                            int.TryParse(typeToken.ToString(), out type);
                        }
                        // Prefer the theatrical release (2 = limited, 3 = theatrical).
                        if (type == 3 || type == 2)
                        {
                            return certification;
                        }
                        if (fallback.Length == 0)
                        {
                            fallback = certification;
                        }
                    }
                }
                return fallback;
            }
            JObject resultsObject = results as JObject;
            if (resultsObject == null)
            {
                return string.Empty;
            }
            JObject legacyCountry = resultsObject[code] as JObject;
            if (legacyCountry == null)
            {
                return string.Empty;
            }
            JArray legacyReleases = legacyCountry["releases"] as JArray;
            if (legacyReleases == null)
            {
                return string.Empty;
            }
            foreach (JObject release in legacyReleases)
            {
                string certification = ((string)release["certification"] ?? string.Empty).Trim();
                if (certification.Length > 0)
                {
                    return certification;
                }
            }
            return string.Empty;
        }

        private static void AddProviders(JArray items, List<string> providers)
        {
            if (items == null)
            {
                return;
            }
            foreach (JObject item in items)
            {
                string name = (string)item["provider_name"];
                if (string.IsNullOrEmpty(name))
                {
                    continue;
                }
                bool exists = false;
                foreach (string provider in providers)
                {
                    if (string.Equals(provider, name, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    providers.Add(name);
                }
            }
        }

        private string DownloadString(string url)
        {
            try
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
            catch (Exception ex)
            {
                LastError = "request " + Describe(ex);
                return null;
            }
        }

        private static void DownloadFile(string url, string path)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "ShowTimes-MP1/0.1";
            request.Timeout = 20000;
            request.ReadWriteTimeout = 20000;
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream input = response.GetResponseStream())
            using (FileStream output = File.Create(path))
            {
                input.CopyTo(output);
            }
        }

        private static string Describe(Exception ex)
        {
            WebException web = ex as WebException;
            if (web != null)
            {
                HttpWebResponse response = web.Response as HttpWebResponse;
                if (response != null)
                {
                    return ((int)response.StatusCode).ToString(System.Globalization.CultureInfo.InvariantCulture)
                        + " " + response.StatusDescription;
                }
                return web.Status.ToString();
            }
            return ex.GetType().Name;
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

        public static string LanguageCode(string gl, string hl)
        {
            string language = string.IsNullOrEmpty(hl) ? "en" : hl.ToLowerInvariant();
            string country = string.IsNullOrEmpty(gl) ? "us" : gl.ToUpperInvariant();
            if (language == "de" && country == "DE")
            {
                return "de-DE";
            }
            if (language == "fr" && country == "FR")
            {
                return "fr-FR";
            }
            if (language == "es" && country == "ES")
            {
                return "es-ES";
            }
            if (language == "it" && country == "IT")
            {
                return "it-IT";
            }
            if (language == "pt" && country == "BR")
            {
                return "pt-BR";
            }
            if (language == "en" && country == "GB")
            {
                return "en-GB";
            }
            if (language == "en")
            {
                return "en-US";
            }
            return language + "-" + country;
        }
    }
}
