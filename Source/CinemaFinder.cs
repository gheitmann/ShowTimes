using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;

namespace ShowTimes
{
    public sealed class CinemaCandidate
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string DisplayName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public CinemaCandidate()
        {
            Name = string.Empty;
            Address = string.Empty;
            City = string.Empty;
            Country = string.Empty;
            DisplayName = string.Empty;
        }

        public string Description
        {
            get
            {
                if (!string.IsNullOrEmpty(Address) && !string.IsNullOrEmpty(Name) &&
                    !Address.StartsWith(Name, StringComparison.OrdinalIgnoreCase))
                {
                    return Name + " — " + Address;
                }
                return string.IsNullOrEmpty(DisplayName) ? Name : DisplayName;
            }
        }
    }

    public static class CinemaFinder
    {
        private const string Endpoint = "https://nominatim.openstreetmap.org/search";

        public static List<CinemaCandidate> Search(string query, string location)
        {
            string text = ((query ?? string.Empty).Trim() + " " + (location ?? string.Empty).Trim()).Trim();
            if (string.IsNullOrEmpty(text))
            {
                return new List<CinemaCandidate>();
            }
            string url = Endpoint + "?format=jsonv2&addressdetails=1&limit=10&q="
                + Uri.EscapeDataString(text);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "ShowTimes-MP1/1.2 (MediaPortal plugin)";
            request.Timeout = 20000;
            request.ReadWriteTimeout = 20000;
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                return Parse(reader.ReadToEnd());
            }
        }

        public static List<CinemaCandidate> Parse(string json)
        {
            List<CinemaCandidate> result = new List<CinemaCandidate>();
            try
            {
                JArray array = JArray.Parse(json);
                foreach (JObject item in array)
                {
                    string name = (string)item["name"];
                    string display = (string)item["display_name"];
                    string address = display;
                    JObject addressToken = item["address"] as JObject;
                    string city = string.Empty;
                    string country = string.Empty;
                    if (addressToken != null)
                    {
                        city = (string)addressToken["city"];
                        if (string.IsNullOrEmpty(city))
                        {
                            city = (string)addressToken["town"];
                        }
                        if (string.IsNullOrEmpty(city))
                        {
                            city = (string)addressToken["village"];
                        }
                        country = (string)addressToken["country"];
                    }
                    if (string.IsNullOrEmpty(name))
                    {
                        name = display;
                        if (!string.IsNullOrEmpty(name) && name.IndexOf(',') > 0)
                        {
                            name = name.Substring(0, name.IndexOf(',')).Trim();
                        }
                    }
                    if (string.IsNullOrEmpty(name))
                    {
                        continue;
                    }
                    CinemaCandidate candidate = new CinemaCandidate();
                    candidate.Name = name;
                    candidate.Address = address ?? string.Empty;
                    candidate.DisplayName = display ?? name;
                    candidate.City = city ?? string.Empty;
                    candidate.Country = country ?? string.Empty;
                    double lat;
                    double lon;
                    if (double.TryParse((string)item["lat"], NumberStyles.Float,
                        CultureInfo.InvariantCulture, out lat))
                    {
                        candidate.Latitude = lat;
                    }
                    if (double.TryParse((string)item["lon"], NumberStyles.Float,
                        CultureInfo.InvariantCulture, out lon))
                    {
                        candidate.Longitude = lon;
                    }
                    result.Add(candidate);
                }
            }
            catch
            {
            }
            return result;
        }
    }
}
