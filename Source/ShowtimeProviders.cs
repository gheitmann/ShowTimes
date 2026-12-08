using System;

namespace ShowTimes
{
    public static class ShowtimeProviders
    {
        public const string SerpApi = "serpapi";
        public const string ApiCinema = "apicinema";
        public const string ShowtimesApi = "showtimesapi";

        public static string[] Ids
        {
            get { return new[] { SerpApi, ApiCinema, ShowtimesApi }; }
        }

        public static string DisplayName(string id)
        {
            switch ((id ?? string.Empty).ToLowerInvariant())
            {
                case ApiCinema:
                    return "API Cinéma";
                case ShowtimesApi:
                    return "Showtimes API";
                default:
                    return "SerpApi (Google Showtimes)";
            }
        }

        public static bool IsKnown(string id)
        {
            string value = (id ?? string.Empty).ToLowerInvariant();
            return value == SerpApi || value == ApiCinema || value == ShowtimesApi;
        }

        public static string Normalize(string id)
        {
            string value = (id ?? string.Empty).ToLowerInvariant();
            return IsKnown(value) ? value : SerpApi;
        }

        public static IShowtimeProvider Create(string id)
        {
            switch (Normalize(id))
            {
                case ApiCinema:
                    return new ApiCinemaClient();
                case ShowtimesApi:
                    return new ShowtimesApiClient();
                default:
                    return new SerpApiClient();
            }
        }

        public static string DefaultKeyName(string id)
        {
            return Normalize(id);
        }

        public static string CountryCode(string gl)
        {
            string value = (gl ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(value))
            {
                return "US";
            }
            return value == "UK" ? "GB" : value;
        }
    }
}
