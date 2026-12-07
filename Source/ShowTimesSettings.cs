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
        private const string CinemasName = "cinemas";
        private const string RefreshName = "refreshMinutes";

        public string ApiKey { get; set; }
        public string TmdbApiKey { get; set; }
        public int RefreshMinutes { get; set; }
        public List<CinemaConfig> Cinemas { get; set; }

        public ShowTimesSettings()
        {
            ApiKey = string.Empty;
            TmdbApiKey = string.Empty;
            RefreshMinutes = 720;
            Cinemas = new List<CinemaConfig>();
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
                    settings.ApiKey = KeyProtector.Unprotect(rawApiKey);
                    settings.TmdbApiKey = KeyProtector.Unprotect(rawTmdbKey);
                    if (!string.IsNullOrEmpty(rawApiKey) && !KeyProtector.IsProtected(rawApiKey))
                    {
                        migrate = true;
                    }
                    if (!string.IsNullOrEmpty(rawTmdbKey) && !KeyProtector.IsProtected(rawTmdbKey))
                    {
                        migrate = true;
                    }
                    settings.RefreshMinutes = reader.GetValueAsInt(Section, RefreshName, 720);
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
                writer.SetValue(Section, ApiKeyName, KeyProtector.Protect(ApiKey));
                writer.SetValue(Section, TmdbKeyName, KeyProtector.Protect(TmdbApiKey));
                writer.SetValue(Section, RefreshName, RefreshMinutes.ToString(CultureInfo.InvariantCulture));
                writer.SetValue(Section, CinemasName, JsonConvert.SerializeObject(Cinemas));
            }
        }

        public void Normalize()
        {
            if (Cinemas == null)
            {
                Cinemas = new List<CinemaConfig>();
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
