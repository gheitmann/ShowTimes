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
        public static string BoxOfficeInfo { get { return IsGerman ? "Box-Office-Info" : "Box office info"; } }
        public static string Setup { get { return IsGerman ? "Einstellungen" : "Setup"; } }
        public static string PlayTrailer { get { return IsGerman ? "Trailer abspielen" : "Play trailer"; } }
        public static string PreviousCinema { get { return IsGerman ? "Vorheriges Kino" : "Previous cinema"; } }
        public static string NextCinema { get { return IsGerman ? "Nächstes Kino" : "Next cinema"; } }
        public static string NextUpdate { get { return IsGerman ? "Nächste Aktualisierung" : "Next update"; } }
        public static string Loading { get { return IsGerman ? "Lade" : "Loading"; } }
        public static string NoCinemas { get { return IsGerman ? "Keine Kinos konfiguriert. MENU drücken oder das Plugin-Setup verwenden." : "No cinemas configured. Press MENU or use the plugin setup."; } }
        public static string MissingKey { get { return IsGerman ? "SerpApi-Key fehlt. MENU drücken oder das Plugin-Setup verwenden." : "SerpApi key is missing. Press MENU or use the plugin setup."; } }
        public static string Error { get { return IsGerman ? "Fehler" : "Error"; } }
        public static string NoShowtimes { get { return IsGerman ? "Keine Vorstellungen gefunden für" : "No showtimes found for"; } }
        public static string MovieEntries { get { return IsGerman ? "Filmeinträge von" : "movie entries from"; } }
        public static string CachedData { get { return IsGerman ? "Cache-Daten; Aktualisierung fehlgeschlagen" : "Cached data; refresh failed"; } }
        public static string BoxOfficeUnavailable { get { return IsGerman ? "Box-Office-Daten sind in diesem Prototyp nicht verfügbar." : "Box office data is not available in this prototype."; } }
        public static string TrailerFailed { get { return IsGerman ? "Trailer konnte nicht geöffnet werden." : "Could not open the trailer."; } }
        public static string Cinema { get { return IsGerman ? "Kino" : "Cinema"; } }
    }
}
