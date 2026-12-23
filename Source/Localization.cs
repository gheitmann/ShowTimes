using System;
using MediaPortal.GUI.Library;

namespace ShowTimes
{
    public static class Localization
    {
        private static bool IsGerman
        {
            get
            {
                try
                {
                    string language = GUILocalizeStrings.CurrentLanguage();
                    if (!string.IsNullOrEmpty(language) &&
                        (language.StartsWith("de", StringComparison.OrdinalIgnoreCase) ||
                         language.StartsWith("German", StringComparison.OrdinalIgnoreCase)))
                    {
                        return true;
                    }
                }
                catch
                {
                }
                return string.Equals(
                    System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName,
                    "de",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        public static string ShowTimes { get { return "ShowTimes"; } }
        public static string Refresh { get { return IsGerman ? "Aktualisieren" : "Refresh"; } }
        public static string SelectCinema { get { return IsGerman ? "Kino auswählen" : "Select cinema"; } }
        public static string ChangeView { get { return IsGerman ? "Ansicht wechseln" : "Change view"; } }
        public static string PlayTrailer { get { return IsGerman ? "Trailer abspielen" : "Play trailer"; } }
        public static string PreviousCinema { get { return IsGerman ? "Vorheriges Kino" : "Previous cinema"; } }
        public static string NextCinema { get { return IsGerman ? "Nächstes Kino" : "Next cinema"; } }
        public static string NextUpdate { get { return IsGerman ? "Nächste Aktualisierung" : "Next update"; } }
        public static string LastUpdate { get { return IsGerman ? "Letzte Aktualisierung" : "Last update"; } }
        public static string Loading { get { return IsGerman ? "Lade" : "Loading"; } }
        public static string NoCinemas { get { return IsGerman ? "Keine Kinos konfiguriert. MENU drücken oder das Plugin-Setup verwenden." : "No cinemas configured. Press MENU or use the plugin setup."; } }
        public static string MissingKey { get { return IsGerman ? "SerpApi-Key fehlt. MENU drücken oder das Plugin-Setup verwenden." : "SerpApi key is missing. Press MENU or use the plugin setup."; } }
        public static string MissingProviderKey { get { return IsGerman ? "API-Key fehlt für" : "API key is missing for"; } }
        public static string TodayOnly { get { return IsGerman ? "Nur heute" : "Today only"; } }
        public static string FromNow { get { return IsGerman ? "Ab jetzt" : "From now"; } }
        public static string FavoritesOnly { get { return IsGerman ? "Nur Favoriten" : "Favorites only"; } }
        public static string AddFavorite { get { return IsGerman ? "Zu Favoriten" : "Add to favorites"; } }
        public static string RemoveFavorite { get { return IsGerman ? "Aus Favoriten entfernen" : "Remove from favorites"; } }
        public static string NoFilterMatches { get { return IsGerman ? "Keine Einträge für den aktuellen Filter." : "No entries match the current filter."; } }
        public static string Streaming { get { return IsGerman ? "Streaming" : "Streaming"; } }
        public static string Rated { get { return IsGerman ? "Alterseinstufung" : "Rated"; } }
        public static string Movies { get { return IsGerman ? "Filme" : "Movies"; } }
        public static string Error { get { return IsGerman ? "Fehler" : "Error"; } }
        public static string NoShowtimes { get { return IsGerman ? "Keine Vorstellungen gefunden für" : "No showtimes found for"; } }
        public static string MovieEntries { get { return IsGerman ? "Filmeinträge von" : "movie entries from"; } }
        public static string CachedData { get { return IsGerman ? "Cache-Daten; Aktualisierung fehlgeschlagen" : "Cached data; refresh failed"; } }
        public static string TrailerFailed { get { return IsGerman ? "Trailer konnte nicht geöffnet werden." : "Could not open the trailer."; } }
        public static string TrailersMissing { get { return IsGerman ? "Das Trailers-Plugin ist nicht installiert. Trailer-Player im Setup umstellen." : "The Trailers plugin is not installed. Change the trailer player in the setup."; } }
        public static string Cinema { get { return IsGerman ? "Kino" : "Cinema"; } }
        public static string OnlineVideosMissing { get { return IsGerman ? "OnlineVideos ist nicht installiert; der Trailer wird im Browser ge\u00f6ffnet." : "OnlineVideos is not installed; opening the trailer in the browser."; } }

        private static readonly System.Collections.Generic.Dictionary<string, string> OriginalTitleLabels =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "bg", "\u041e\u0440\u0438\u0433\u0438\u043d\u0430\u043b\u043d\u043e \u0437\u0430\u0433\u043b\u0430\u0432\u0438\u0435" },
                { "ca", "T\u00edtol original" },
                { "cs", "Origin\u00e1ln\u00ed n\u00e1zev" },
                { "cy", "Teitl gwreiddiol" },
                { "da", "Original titel" },
                { "de", "Originaltitel" },
                { "el", "\u0391\u03c1\u03c7\u03b9\u03ba\u03cc\u03c2 \u03c4\u03af\u03c4\u03bb\u03bf\u03c2" },
                { "en", "Original title" },
                { "es", "T\u00edtulo original" },
                { "et", "Algne nimetus" },
                { "eu", "Jatorrizko izenburua" },
                { "fi", "Alkuper\u00e4inen nimi" },
                { "fo", "Upprunaheiti" },
                { "fr", "Titre original" },
                { "he", "\u05db\u05d5\u05ea\u05e8\u05ea \u05de\u05e7\u05d5\u05e8\u05d9\u05ea" },
                { "hr", "Izvorni naslov" },
                { "hu", "Eredeti c\u00edm" },
                { "id", "Judul asli" },
                { "is", "Upphaflegur titill" },
                { "it", "Titolo originale" },
                { "ko", "\uc6d0\ubcf8 \uc81c\ubaa9" },
                { "mk", "\u041e\u0440\u0438\u0433\u0438\u043d\u0430\u043b\u0435\u043d \u043d\u0430\u0441\u043b\u043e\u0432" },
                { "nl", "Oorspronkelijke titel" },
                { "no", "Original tittel" },
                { "pl", "Tytu\u0142 oryginalny" },
                { "pt", "T\u00edtulo original" },
                { "ro", "Titlu original" },
                { "ru", "\u041e\u0440\u0438\u0433\u0438\u043d\u0430\u043b\u044c\u043d\u043e\u0435 \u043d\u0430\u0437\u0432\u0430\u043d\u0438\u0435" },
                { "sk", "P\u00f4vodn\u00fd n\u00e1zov" },
                { "sl", "Izvirni naslov" },
                { "sv", "Originaltitel" },
                { "tr", "Orijinal ba\u015fl\u0131k" },
                { "uk", "\u041e\u0440\u0438\u0433\u0456\u043d\u0430\u043b\u044c\u043d\u0438\u0439 \u0437\u0430\u0433\u043e\u043b\u043e\u0432\u043e\u043a" },
                { "zh", "\u539f\u6807\u9898" }
            };

        public static string OriginalTitle { get { return TranslateOriginalTitle(CurrentLanguageCode()); } }

        public static string CurrentLanguageCode()
        {
            try
            {
                string language = GUILocalizeStrings.CurrentLanguage();
                string culture = GUILocalizeStrings.GetCultureName(language);
                if (!string.IsNullOrEmpty(culture))
                {
                    return culture;
                }
                if (!string.IsNullOrEmpty(language))
                {
                    return language;
                }
            }
            catch
            {
            }
            return System.Globalization.CultureInfo.CurrentUICulture.Name;
        }

        public static string TranslateOriginalTitle(string culture)
        {
            if (string.IsNullOrEmpty(culture))
            {
                return OriginalTitleLabels["en"];
            }
            string key = culture.Replace('_', '-').Trim();
            string primary = key;
            int dash = key.IndexOf('-');
            if (dash > 0)
            {
                primary = key.Substring(0, dash);
            }
            string value;
            if (OriginalTitleLabels.TryGetValue(key, out value))
            {
                return value;
            }
            if (OriginalTitleLabels.TryGetValue(primary, out value))
            {
                return value;
            }
            return OriginalTitleLabels["en"];
        }
    }
}
