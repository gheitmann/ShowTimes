using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ShowTimesPoc
{
    public class Cinema
    {
        public string Label { get; set; }
        public string Name { get; set; }
        public string Query { get; set; }
        public string Location { get; set; }
        public string Gl { get; set; }
        public string Hl { get; set; }
    }

    public class Config
    {
        public List<Cinema> Cinemas { get; set; }

        public Config()
        {
            Cinemas = new List<Cinema>();
        }
    }

    internal static class Program
    {
        private static int Main(string[] args)
        {
            try { Console.OutputEncoding = Encoding.UTF8; } catch { }
            string configPath = "config/cinemas.sample.json";
            string fixturePath = null;
            string outputPath = null;
            string keyFile = null;

            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--config" && i + 1 < args.Length) configPath = args[++i];
                else if (args[i] == "--fixture" && i + 1 < args.Length) fixturePath = args[++i];
                else if (args[i] == "--out" && i + 1 < args.Length) outputPath = args[++i];
                else if (args[i] == "--key-file" && i + 1 < args.Length) keyFile = args[++i];
            }

            string apiKey = Environment.GetEnvironmentVariable("SERPAPI_KEY");
            if (string.IsNullOrEmpty(apiKey) && !string.IsNullOrEmpty(keyFile) && File.Exists(keyFile))
            {
                apiKey = File.ReadAllText(keyFile).Trim();
            }

            if (string.IsNullOrEmpty(fixturePath) && string.IsNullOrEmpty(apiKey))
            {
                Console.Error.WriteLine("No API key. Set SERPAPI_KEY or pass --key-file <path>.");
                Console.Error.WriteLine("Use --fixture <json> to test the parser without network access.");
                return 2;
            }

            if (!File.Exists(configPath))
            {
                Console.Error.WriteLine("Config not found: " + configPath);
                return 2;
            }

            Config config = JsonConvert.DeserializeObject<Config>(File.ReadAllText(configPath, Encoding.UTF8));
            if (config == null || config.Cinemas == null || config.Cinemas.Count == 0)
            {
                Console.Error.WriteLine("Config has no cinemas: " + configPath);
                return 2;
            }

            JArray results = new JArray();
            int errors = 0;

            foreach (Cinema cinema in config.Cinemas)
            {
                Console.WriteLine("=== " + (cinema.Label ?? cinema.Name) + " | " + cinema.Name + " ===");
                try
                {
                    JObject root;
                    if (!string.IsNullOrEmpty(fixturePath))
                    {
                        root = JObject.Parse(File.ReadAllText(fixturePath, Encoding.UTF8));
                    }
                    else
                    {
                        root = Fetch(cinema, apiKey);
                    }

                    JToken errorToken = root["error"];
                    if (errorToken != null && errorToken.Type != JTokenType.Null)
                    {
                        Console.Error.WriteLine("  API error: " + errorToken.ToString());
                        errors++;
                        continue;
                    }

                    JToken metadata = root["search_metadata"];
                    string status = metadata == null ? null : (string)metadata["status"];
                    if (!string.IsNullOrEmpty(status) && status != "Success")
                    {
                        Console.Error.WriteLine("  API status: " + status);
                        errors++;
                        continue;
                    }

                    JArray days = root["showtimes"] as JArray;
                    if (days == null || days.Count == 0)
                    {
                        Console.Error.WriteLine("  No showtimes in response.");
                        errors++;
                        continue;
                    }

                    JObject result = new JObject();
                    result["label"] = cinema.Label;
                    result["cinema"] = cinema.Name;
                    result["days"] = new JArray();

                    int dayCount = 0;
                    int movieCount = 0;

                    foreach (JObject day in days)
                    {
                        JArray movies = day["movies"] as JArray;
                        if (movies == null || movies.Count == 0)
                        {
                            continue;
                        }

                        dayCount++;
                        Console.WriteLine("  " + (string)day["day"] + ":");

                        JObject dayResult = new JObject();
                        dayResult["day"] = (string)day["day"];
                        dayResult["movies"] = new JArray();

                        foreach (JObject movie in movies)
                        {
                            movieCount++;
                            Console.WriteLine("    " + (string)movie["name"]);

                            JObject movieResult = new JObject();
                            movieResult["name"] = (string)movie["name"];
                            movieResult["link"] = (string)movie["link"];
                            movieResult["showings"] = new JArray();

                            JArray showings = movie["showing"] as JArray;
                            if (showings != null)
                            {
                                foreach (JObject showing in showings)
                                {
                                    string type = (string)showing["type"];
                                    List<string> times = new List<string>();
                                    JArray timeArray = showing["time"] as JArray;
                                    if (timeArray != null)
                                    {
                                        foreach (JToken time in timeArray)
                                        {
                                            times.Add((string)time);
                                        }
                                    }

                                    Console.WriteLine("      " + type + ": " + string.Join(", ", times.ToArray()));

                                    JObject showingResult = new JObject();
                                    showingResult["type"] = type;
                                    showingResult["times"] = new JArray(times.ToArray());
                                    ((JArray)movieResult["showings"]).Add(showingResult);
                                }
                            }

                            ((JArray)dayResult["movies"]).Add(movieResult);
                        }

                        ((JArray)result["days"]).Add(dayResult);
                    }

                    Console.WriteLine("  (" + dayCount + " days, " + movieCount + " movie entries)");
                    results.Add(result);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine("  ERROR: " + ex.Message);
                    errors++;
                }
            }

            if (!string.IsNullOrEmpty(outputPath))
            {
                File.WriteAllText(outputPath, results.ToString(Formatting.Indented), new UTF8Encoding(false));
                Console.WriteLine("Wrote " + outputPath);
            }

            Console.WriteLine("Summary: " + config.Cinemas.Count + " cinemas, " + errors + " errors.");
            return errors == 0 ? 0 : 1;
        }

        private static JObject Fetch(Cinema cinema, string apiKey)
        {
            string query = string.IsNullOrEmpty(cinema.Query) ? cinema.Name + " showtimes" : cinema.Query;
            string url = "https://serpapi.com/search.json"
                + "?engine=google"
                + "&q=" + Uri.EscapeDataString(query)
                + "&location=" + Uri.EscapeDataString(cinema.Location)
                + "&gl=" + Uri.EscapeDataString(cinema.Gl)
                + "&hl=" + Uri.EscapeDataString(cinema.Hl)
                + "&api_key=" + Uri.EscapeDataString(apiKey);

            using (WebClient client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                client.Headers.Add("User-Agent", "ShowTimes-PoC/0.1");
                string json = client.DownloadString(url);
                return JObject.Parse(json);
            }
        }
    }
}
