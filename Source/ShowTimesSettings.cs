using System;
using System.Collections.Generic;
using System.Globalization;
using MediaPortal.GUI.Library;
using MediaPortal.Profile;
using Newtonsoft.Json;

namespace ShowTimes
{
    public sealed class ShowTimesSettings
    {
        private const string Section = "ShowTimes";
        private const string ApiKeyName = "apiKey";
        private const string TmdbKeyName = "tmdbApiKey";
        private const string OmdbKeyName = "omdbApiKey";
        private const string FanartKeyName = "fanartApiKey";
        private const string ProviderKeysName = "providerKeys";
        private const string CinemasName = "cinemas";
        private const string RefreshName = "refreshMinutes";
        private const string FilterTodayName = "filterToday";
        private const string FilterFromNowName = "filterFromNow";
        private const string FilterFavoritesName = "filterFavorites";
        private const string FavoritesName = "favoriteMovies";
        private const string TrailerPlayerName = "trailerPlayer";

        public string ApiKey { get; set; }
        public string TmdbApiKey { get; set; }
        public string OmdbApiKey { get; set; }
        public string FanartApiKey { get; set; }
        public int RefreshMinutes { get; set; }
        public List<CinemaConfig> Cinemas { get; set; }
        public Dictionary<string, string> ProviderKeys { get; set; }
        public bool FilterToday { get; set; }
        public bool FilterFromNow { get; set; }
        public bool FilterFavorites { get; set; }
        public List<string> FavoriteMovies { get; set; }
        public string TrailerPlayer { get; set; }

        public ShowTimesSettings()
        {
            ApiKey = string.Empty;
            TmdbApiKey = string.Empty;
            OmdbApiKey = string.Empty;
            FanartApiKey = string.Empty;
            RefreshMinutes = 720;
            Cinemas = new List<CinemaConfig>();
            ProviderKeys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            FavoriteMovies = new List<string>();
            TrailerPlayer = TrailerPlayback.IsTrailersInstalled()
                ? TrailerPlayback.Trailers : TrailerPlayback.Browser;
        }

        public static ShowTimesSettings Load()
        {
            ShowTimesSettings settings = new ShowTimesSettings();
            bool migrate = false;
            try
            {
                using (Settings reader = new MPSettings())
                {
                    string rawApiKey = reader.GetValueAsString(Section, ApiKeyName, string.Empty);
                    string rawTmdbKey = reader.GetValueAsString(Section, TmdbKeyName, string.Empty);
                    string rawOmdbKey = reader.GetValueAsString(Section, OmdbKeyName, string.Empty);
                    string rawFanartKey = reader.GetValueAsString(Section, FanartKeyName, string.Empty);
                    settings.ApiKey = KeyProtector.Unprotect(rawApiKey);
                    settings.TmdbApiKey = KeyProtector.Unprotect(rawTmdbKey);
                    settings.OmdbApiKey = KeyProtector.Unprotect(rawOmdbKey);
                    settings.FanartApiKey = KeyProtector.Unprotect(rawFanartKey);
                    if (!string.IsNullOrEmpty(rawApiKey) && !KeyProtector.IsProtected(rawApiKey))
                    {
                        migrate = true;
                    }
                    if (!string.IsNullOrEmpty(rawTmdbKey) && !KeyProtector.IsProtected(rawTmdbKey))
                    {
                        migrate = true;
                    }
                    if (!string.IsNullOrEmpty(rawOmdbKey) && !KeyProtector.IsProtected(rawOmdbKey))
                    {
                        migrate = true;
                    }
                    if (!string.IsNullOrEmpty(rawFanartKey) && !KeyProtector.IsProtected(rawFanartKey))
                    {
                        migrate = true;
                    }

                    string rawProviderKeys = reader.GetValueAsString(Section, ProviderKeysName, string.Empty);
                    if (!string.IsNullOrEmpty(rawProviderKeys))
                    {
                        Dictionary<string, string> keys =
                            JsonConvert.DeserializeObject<Dictionary<string, string>>(rawProviderKeys);
                        if (keys != null)
                        {
                            foreach (KeyValuePair<string, string> pair in keys)
                            {
                                string plain = KeyProtector.Unprotect(pair.Value);
                                settings.ProviderKeys[pair.Key] = plain;
                                if (!string.IsNullOrEmpty(pair.Value) && !KeyProtector.IsProtected(pair.Value))
                                {
                                    migrate = true;
                                }
                            }
                        }
                    }

                    settings.RefreshMinutes = reader.GetValueAsInt(Section, RefreshName, 720);
                    settings.FilterToday = reader.GetValueAsBool(Section, FilterTodayName, false);
                    settings.FilterFromNow = reader.GetValueAsBool(Section, FilterFromNowName, false);
                    settings.FilterFavorites = reader.GetValueAsBool(Section, FilterFavoritesName, false);
                    settings.TrailerPlayer = TrailerPlayback.Normalize(
                        reader.GetValueAsString(Section, TrailerPlayerName, TrailerPlayback.Browser));

                    string favoritesJson = reader.GetValueAsString(Section, FavoritesName, string.Empty);
                    if (!string.IsNullOrEmpty(favoritesJson))
                    {
                        List<string> favorites = JsonConvert.DeserializeObject<List<string>>(favoritesJson);
                        if (favorites != null)
                        {
                            settings.FavoriteMovies = favorites;
                        }
                    }

                    string json = reader.GetValueAsString(Section, CinemasName, string.Empty);
                    if (!string.IsNullOrEmpty(json))
                    {
                        List<CinemaConfig> cinemas = JsonConvert.DeserializeObject<List<CinemaConfig>>(json);
                        if (cinemas != null)
                        {
                            settings.Cinemas = cinemas;
                        }
                    }
                }
            }
            catch
            {
            }
            settings.Normalize();
            if (!string.IsNullOrEmpty(settings.ApiKey) &&
                !settings.ProviderKeys.ContainsKey(ShowtimeProviders.SerpApi))
            {
                settings.ProviderKeys[ShowtimeProviders.SerpApi] = settings.ApiKey;
                migrate = true;
            }
            if (migrate)
            {
                Log.Info("ShowTimes: migrating plain-text API keys to DPAPI");
                settings.Save();
            }
            return settings;
        }

        public void Save()
        {
            Normalize();
            using (Settings writer = new MPSettings())
            {
                writer.SetValue(Section, ApiKeyName, KeyProtector.Protect(GetProviderKey(ShowtimeProviders.SerpApi)));
                writer.SetValue(Section, TmdbKeyName, KeyProtector.Protect(TmdbApiKey));
                writer.SetValue(Section, OmdbKeyName, KeyProtector.Protect(OmdbApiKey));
                writer.SetValue(Section, FanartKeyName, KeyProtector.Protect(FanartApiKey));
                Dictionary<string, string> protectedKeys =
                    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (KeyValuePair<string, string> pair in ProviderKeys)
                {
                    protectedKeys[pair.Key] = KeyProtector.Protect(pair.Value);
                }
                writer.SetValue(Section, ProviderKeysName, JsonConvert.SerializeObject(protectedKeys));
                writer.SetValue(Section, RefreshName, RefreshMinutes.ToString(CultureInfo.InvariantCulture));
                writer.SetValue(Section, FilterTodayName, FilterToday ? "yes" : "no");
                writer.SetValue(Section, FilterFromNowName, FilterFromNow ? "yes" : "no");
                writer.SetValue(Section, FilterFavoritesName, FilterFavorites ? "yes" : "no");
                writer.SetValue(Section, TrailerPlayerName, TrailerPlayback.Normalize(TrailerPlayer));
                writer.SetValue(Section, FavoritesName, JsonConvert.SerializeObject(FavoriteMovies));
                writer.SetValue(Section, CinemasName, JsonConvert.SerializeObject(Cinemas));
            }
        }

        public string GetProviderKey(string providerId)
        {
            string id = ShowtimeProviders.Normalize(providerId);
            string key;
            if (ProviderKeys.TryGetValue(id, out key))
            {
                return key ?? string.Empty;
            }
            if (id == ShowtimeProviders.SerpApi)
            {
                return ApiKey ?? string.Empty;
            }
            return string.Empty;
        }

        public void SetProviderKey(string providerId, string value)
        {
            string id = ShowtimeProviders.Normalize(providerId);
            ProviderKeys[id] = value ?? string.Empty;
            if (id == ShowtimeProviders.SerpApi)
            {
                ApiKey = value ?? string.Empty;
            }
        }

        public bool IsFavorite(string movieName)
        {
            if (string.IsNullOrEmpty(movieName) || FavoriteMovies == null)
            {
                return false;
            }
            foreach (string favorite in FavoriteMovies)
            {
                if (string.Equals(favorite, movieName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public bool ToggleFavorite(string movieName)
        {
            if (string.IsNullOrEmpty(movieName))
            {
                return false;
            }
            if (FavoriteMovies == null)
            {
                FavoriteMovies = new List<string>();
            }
            for (int i = 0; i < FavoriteMovies.Count; i++)
            {
                if (string.Equals(FavoriteMovies[i], movieName, StringComparison.OrdinalIgnoreCase))
                {
                    FavoriteMovies.RemoveAt(i);
                    return false;
                }
            }
            FavoriteMovies.Add(movieName);
            return true;
        }

        public void Normalize()
        {
            if (Cinemas == null)
            {
                Cinemas = new List<CinemaConfig>();
            }
            if (ProviderKeys == null)
            {
                ProviderKeys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
            if (FavoriteMovies == null)
            {
                FavoriteMovies = new List<string>();
            }
            if (RefreshMinutes < 15)
            {
                RefreshMinutes = 15;
            }
            for (int i = Cinemas.Count - 1; i >= 0; i--)
            {
                if (Cinemas[i] == null || string.IsNullOrEmpty(Cinemas[i].Name))
                {
                    Cinemas.RemoveAt(i);
                }
                else
                {
                    Cinemas[i].Provider = ShowtimeProviders.Normalize(Cinemas[i].Provider);
                }
            }
        }

        public CinemaConfig ActiveCinema(int index)
        {
            Normalize();
            if (index < 0 || index >= Cinemas.Count)
            {
                return null;
            }
            return Cinemas[index];
        }
    }
}
