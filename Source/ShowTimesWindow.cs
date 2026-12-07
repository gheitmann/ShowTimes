using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;

namespace ShowTimes
{
    public class ShowTimesWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 7111992;

        [SkinControl(50)] protected GUIControl scheduleControl = null;
        [SkinControl(51)] protected GUILabelControl headerLabel = null;
        [SkinControl(52)] protected GUITextScrollUpControl detailsText = null;
        [SkinControl(53)] protected GUILabelControl statusLabel = null;
        [SkinControl(55)] protected GUIImage posterImage = null;
        [SkinControl(56)] protected GUIImage fanartImage = null;
        [SkinControl(34)] protected GUITextScrollUpControl legacyDetailsText = null;
        [SkinControl(24)] protected GUIImage legacyPosterImage = null;
        [SkinControl(2)] protected GUIButtonControl refreshButton = null;
        [SkinControl(3)] protected GUIButtonControl previousButton = null;
        [SkinControl(4)] protected GUIButtonControl nextButton = null;

        private sealed class MovieEntry
        {
            public ShowtimeDay Day;
            public ShowtimeMovie Movie;
        }

        private sealed class MetadataResult
        {
            public int Index;
            public int Request;
            public string Key;
            public TmdbMovieInfo Info;
        }

        private ShowTimesSettings settings;
        private CinemaSchedule lastSchedule;
        private List<MovieEntry> entries;
        private int activeCinemaIndex;
        private volatile bool loading;
        private volatile bool scheduleReady;
        private CinemaSchedule pendingSchedule;
        private System.Windows.Forms.Timer uiTimer;
        private System.Windows.Forms.Timer refreshTimer;
        private readonly Dictionary<string, CinemaSchedule> cache = new Dictionary<string, CinemaSchedule>();
        private readonly Dictionary<string, TmdbMovieInfo> metadataCache = new Dictionary<string, TmdbMovieInfo>();
        private volatile bool metadataReady;
        private MetadataResult pendingMetadata;
        private int metadataRequest;
        private int currentIndex = -1;

        public ShowTimesWindow()
        {
            GetID = WindowId;
        }

        public override int GetID
        {
            get { return WindowId; }
            set { }
        }

        public override bool Init()
        {
            bool loaded = Load(GUIGraphicsContext.Skin + @"\ShowTimesGUI.xml");
            Log.Info("ShowTimes: skin controls list={0} facade={1} details={2} legacyDetails={3} legacyPoster={4}",
                scheduleControl is GUIListControl, scheduleControl is GUIFacadeControl,
                detailsText != null, legacyDetailsText != null, legacyPosterImage != null);
            return loaded;
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            settings = ShowTimesSettings.Load();
            activeCinemaIndex = 0;
            entries = new List<MovieEntry>();
            currentIndex = -1;
            metadataRequest++;
            if (headerLabel != null)
            {
                headerLabel.Label = "ShowTimes";
            }
            Set("st_theater", "ShowTimes");
            Set("st_genre", string.Empty);
            Set("st_director", string.Empty);
            Set("st_starring", string.Empty);
            Set("st_runtime", string.Empty);
            Set("st_userrating", string.Empty);
            Set("st_plot", string.Empty);
            Set("st_rating", string.Empty);

            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 500;
            uiTimer.Tick += delegate { ApplyPending(); };
            uiTimer.Start();

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = Math.Max(15, settings.RefreshMinutes) * 60000;
            refreshTimer.Tick += delegate { BeginLoad(true); };
            refreshTimer.Start();

            if (settings.Cinemas.Count == 0)
            {
                SetStatus("No cinemas configured. Press MENU or use the plugin setup.");
                return;
            }
            if (string.IsNullOrEmpty(settings.ApiKey))
            {
                SetStatus("SerpApi key is missing. Press MENU or use the plugin setup.");
                return;
            }
            BeginLoad();
        }

        protected override void OnPageDestroy(int newWindowId)
        {
            if (uiTimer != null)
            {
                uiTimer.Stop();
                uiTimer.Dispose();
                uiTimer = null;
            }
            if (refreshTimer != null)
            {
                refreshTimer.Stop();
                refreshTimer.Dispose();
                refreshTimer = null;
            }
            metadataRequest++;
            base.OnPageDestroy(newWindowId);
        }

        private void BeginLoad()
        {
            BeginLoad(false);
        }

        private void BeginLoad(bool force)
        {
            if (loading || settings == null || settings.Cinemas.Count == 0)
            {
                return;
            }
            CinemaConfig cinema = settings.Cinemas[activeCinemaIndex];
            CinemaSchedule cached;
            if (!force && cache.TryGetValue(cinema.Name ?? string.Empty, out cached))
            {
                TimeSpan age = DateTime.Now - cached.FetchedAt;
                if (age.TotalMinutes < Math.Max(15, settings.RefreshMinutes) && string.IsNullOrEmpty(cached.Error))
                {
                    ApplySchedule(cached);
                    return;
                }
            }
            string apiKey = settings.ApiKey;
            loading = true;
            scheduleReady = false;
            SetStatus("Loading " + cinema.DisplayName + "...");
            Log.Info("ShowTimes: loading {0}", cinema.DisplayName);

            ThreadPool.QueueUserWorkItem(delegate
            {
                CinemaSchedule schedule;
                try
                {
                    schedule = new SerpApiClient().Fetch(cinema, apiKey);
                }
                catch (Exception ex)
                {
                    schedule = new CinemaSchedule();
                    schedule.Cinema = cinema;
                    schedule.Error = ex.Message;
                }
                pendingSchedule = schedule;
                scheduleReady = true;
                loading = false;
            });
        }

        private void ApplyPending()
        {
            if (scheduleReady)
            {
                scheduleReady = false;
                CinemaSchedule schedule = pendingSchedule;
                if (schedule != null)
                {
                    ApplySchedule(schedule);
                }
            }
            if (metadataReady)
            {
                metadataReady = false;
                MetadataResult result = pendingMetadata;
                pendingMetadata = null;
                if (result != null && result.Request == metadataRequest && result.Index == currentIndex)
                {
                    if (result.Info == null)
                    {
                        ClearMetadata();
                    }
                    else
                    {
                        metadataCache[result.Key] = result.Info;
                        ApplyMetadata(result.Info);
                    }
                }
            }
        }

        private void ApplySchedule(CinemaSchedule schedule)
        {
            lastSchedule = schedule;
            if (schedule.Cinema != null && !string.IsNullOrEmpty(schedule.Cinema.Name) && string.IsNullOrEmpty(schedule.Error))
            {
                cache[schedule.Cinema.Name] = schedule;
            }
            ClearSchedule();
            if (ActiveDetails != null)
            {
                ActiveDetails.Label = string.Empty;
            }

            if (schedule.Cinema != null && headerLabel != null)
            {
                headerLabel.Label = schedule.Cinema.DisplayName;
            }

            if (!string.IsNullOrEmpty(schedule.Error))
            {
                SetStatus("Error: " + schedule.Error);
                Set("st_showtime_count", "0");
                return;
            }

            entries = new List<MovieEntry>();
            foreach (ShowtimeDay day in schedule.Days)
            {
                foreach (ShowtimeMovie movie in day.Movies)
                {
                    MovieEntry entry = new MovieEntry();
                    entry.Day = day;
                    entry.Movie = movie;
                    entries.Add(entry);

                    GUIListItem item = new GUIListItem(movie.Name);
                    item.ItemId = entries.Count - 1;
                    item.Label2 = day.Day;
                    item.Label3 = string.Empty;
                    item.OnItemSelected += OnItemSelected;
                    AddScheduleItem(item);
                }
            }

            Log.Info("ShowTimes: {0} entries, error={1}", entries.Count, schedule.Error ?? string.Empty);
            Set("st_showtime_count", entries.Count.ToString(CultureInfo.InvariantCulture));
            Set("st_theater", schedule.Cinema == null ? string.Empty : schedule.Cinema.Name);
            Set("showtimes_nextupdate", DateTime.Now.AddMinutes(settings.RefreshMinutes).ToString("dd.MM. HH:mm", CultureInfo.InvariantCulture));

            if (entries.Count == 0)
            {
                SetStatus("No showtimes found for " + (schedule.Cinema == null ? "this cinema" : schedule.Cinema.Name) + ".");
                return;
            }

            SetStatus(entries.Count + " movie entries from " + (schedule.Cinema == null ? "the cinema" : schedule.Cinema.Name) + ".");
            SelectFirstScheduleItem();
            DisplayEntry(0);
        }

        private GUIListControl scheduleList
        {
            get { return scheduleControl as GUIListControl; }
        }

        private GUIFacadeControl legacySchedule
        {
            get { return scheduleControl as GUIFacadeControl; }
        }

        private GUITextScrollUpControl ActiveDetails
        {
            get { return detailsText != null ? detailsText : legacyDetailsText; }
        }

        private GUIImage ActivePoster
        {
            get { return posterImage != null ? posterImage : legacyPosterImage; }
        }

        private void ClearSchedule()
        {
            if (legacyDetailsText != null && legacySchedule != null)
            {
                legacySchedule.Clear();
                return;
            }
            if (scheduleList != null)
            {
                scheduleList.Clear();
            }
            else if (legacySchedule != null)
            {
                legacySchedule.Clear();
            }
        }

        private void AddScheduleItem(GUIListItem item)
        {
            if (legacyDetailsText != null && legacySchedule != null)
            {
                legacySchedule.Add(item);
                return;
            }
            if (scheduleList != null)
            {
                scheduleList.Add(item);
            }
            else if (legacySchedule != null)
            {
                legacySchedule.Add(item);
            }
        }

        private void SelectFirstScheduleItem()
        {
            if (legacyDetailsText != null && legacySchedule != null)
            {
                legacySchedule.SelectedListItemIndex = 0;
                return;
            }
            if (scheduleList != null)
            {
                scheduleList.SelectedListItemIndex = 0;
            }
            else if (legacySchedule != null)
            {
                legacySchedule.SelectedListItemIndex = 0;
            }
        }

        private void SetPoster(string path)
        {
            GUIImage image = ActivePoster;
            if (image != null)
            {
                image.SetFileName(string.IsNullOrEmpty(path) ? string.Empty : path);
            }
        }

        private void OnItemSelected(GUIListItem item, GUIControl parent)
        {
            if (item != null)
            {
                DisplayEntry(item.ItemId);
            }
        }

        private void DisplayEntry(int index)
        {
            if (entries == null || index < 0 || index >= entries.Count)
            {
                return;
            }
            currentIndex = index;
            MovieEntry entry = entries[index];
            ShowtimeMovie movie = entry.Movie;

            Set("st_movie_title", movie.Name);
            Set("st_moviedate", entry.Day.Day);
            Set("st_showtimes", movie.TimesText);
            Set("st_movie_link", movie.Link);

            CinemaConfig cinema = settings == null ? null : settings.ActiveCinema(activeCinemaIndex);
            string language = TmdbClient.LanguageCode(
                cinema == null ? "us" : cinema.Gl,
                cinema == null ? "en" : cinema.Hl);
            string key = (movie.Name ?? string.Empty) + "|" + language;
            TmdbMovieInfo info;
            if (metadataCache.TryGetValue(key, out info))
            {
                ApplyMetadata(info);
                return;
            }

            ClearMetadata();
            RenderDetails(entry, null);
            string tmdbKey = settings == null ? string.Empty : settings.TmdbApiKey;
            if (string.IsNullOrEmpty(tmdbKey))
            {
                return;
            }
            BeginMetadata(index, movie.Name, key, language, tmdbKey);
        }

        private void BeginMetadata(int index, string movieName, string key, string language, string apiKey)
        {
            metadataRequest++;
            int request = metadataRequest;
            ThreadPool.QueueUserWorkItem(delegate
            {
                TmdbClient client = new TmdbClient();
                TmdbMovieInfo info = client.Resolve(movieName, language, apiKey);
                if (info != null)
                {
                    info.PosterFile = client.DownloadImage(client.PosterUrl(info), "poster-" + info.Id.ToString(CultureInfo.InvariantCulture));
                    info.BackdropFile = client.DownloadImage(client.BackdropUrl(info), "backdrop-" + info.Id.ToString(CultureInfo.InvariantCulture));
                }
                if (info == null)
                {
                    Log.Info("ShowTimes: TMDB lookup failed for {0}: {1}", movieName, client.LastError ?? "unknown");
                }
                MetadataResult result = new MetadataResult();
                result.Index = index;
                result.Request = request;
                result.Key = key;
                result.Info = info;
                pendingMetadata = result;
                metadataReady = true;
            });
        }

        private void ApplyMetadata(TmdbMovieInfo info)
        {
            if (info == null)
            {
                ClearMetadata();
                return;
            }

            if (currentIndex >= 0 && entries != null && currentIndex < entries.Count)
            {
                RenderDetails(entries[currentIndex], info);
            }

            Set("st_movie_poster", string.IsNullOrEmpty(info.PosterFile) ? string.Empty : info.PosterFile);
            Set("st_movie_fanart", string.IsNullOrEmpty(info.BackdropFile) ? string.Empty : info.BackdropFile);
            Set("st_movie_overview", info.Overview);
            Set("st_movie_year", info.Year);
            Set("st_movie_rating", info.VoteAverage > 0 ? info.VoteAverage.ToString("0.0", CultureInfo.InvariantCulture) : string.Empty);
            Set("st_rating", info.VoteAverage > 0 ? info.VoteAverage.ToString("0.0", CultureInfo.InvariantCulture) : string.Empty);
            Set("st_plot", info.Overview);
            Set("st_tmdb_id", info.Id.ToString(CultureInfo.InvariantCulture));
            Set("st_trailer", info.TrailerUrl);
            SetPoster(info.PosterFile);
            if (fanartImage != null)
            {
                fanartImage.SetFileName(string.IsNullOrEmpty(info.BackdropFile) ? string.Empty : info.BackdropFile);
            }
        }

        private void ClearMetadata()
        {
            Set("st_movie_poster", string.Empty);
            Set("st_movie_fanart", string.Empty);
            Set("st_movie_overview", string.Empty);
            Set("st_movie_year", string.Empty);
            Set("st_movie_rating", string.Empty);
            Set("st_rating", string.Empty);
            Set("st_plot", string.Empty);
            Set("st_tmdb_id", string.Empty);
            Set("st_trailer", string.Empty);
            SetPoster(string.Empty);
            if (fanartImage != null)
            {
                fanartImage.SetFileName(string.Empty);
            }
        }

        private void RenderDetails(MovieEntry entry, TmdbMovieInfo info)
        {
            GUITextScrollUpControl target = ActiveDetails;
            if (target == null || entry == null)
            {
                return;
            }
            ShowtimeMovie movie = entry.Movie;
            System.Text.StringBuilder text = new System.Text.StringBuilder();
            text.AppendLine(movie.Name);
            text.AppendLine(entry.Day.Day);
            if (info != null)
            {
                if (!string.IsNullOrEmpty(info.Year) || info.VoteAverage > 0)
                {
                    string rating = info.VoteAverage > 0
                        ? info.VoteAverage.ToString("0.0", CultureInfo.InvariantCulture) + "/10"
                        : string.Empty;
                    text.AppendLine((info.Year + "   " + rating).Trim());
                }
                if (!string.IsNullOrEmpty(info.Overview))
                {
                    text.AppendLine();
                    text.AppendLine(info.Overview);
                }
                if (!string.IsNullOrEmpty(info.TrailerUrl))
                {
                    text.AppendLine();
                    text.AppendLine("Trailer: " + info.TrailerUrl);
                }
            }
            text.AppendLine();
            foreach (ShowtimeShowing showing in movie.Showings)
            {
                if (showing.Times.Count == 0)
                {
                    continue;
                }
                text.Append(showing.Type);
                text.Append(": ");
                text.AppendLine(string.Join(", ", showing.Times.ToArray()));
            }
            target.Label = text.ToString();
        }

        private void SetStatus(string text)
        {
            if (statusLabel != null)
            {
                statusLabel.Label = text;
            }
            Set("st_status", text);
        }

        private static void Set(string name, string value)
        {
            GUIPropertyManager.SetProperty("#" + name, value ?? string.Empty);
        }

        private void ChangeCinema(int delta)
        {
            if (settings == null || settings.Cinemas.Count == 0 || loading)
            {
                return;
            }
            activeCinemaIndex += delta;
            if (activeCinemaIndex < 0)
            {
                activeCinemaIndex = settings.Cinemas.Count - 1;
            }
            if (activeCinemaIndex >= settings.Cinemas.Count)
            {
                activeCinemaIndex = 0;
            }
            BeginLoad();
        }

        private void ShowSetup()
        {
            using (ShowTimesSetupForm form = new ShowTimesSetupForm(settings))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    settings = ShowTimesSettings.Load();
                    activeCinemaIndex = 0;
                    cache.Clear();
                    BeginLoad(true);
                }
            }
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_RECORD ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
            {
                BeginLoad(true);
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_ACTIONMENU)
            {
                ShowSetup();
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREV_CHANNEL)
            {
                ChangeCinema(-1);
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_NEXT_CHANNEL)
            {
                ChangeCinema(1);
                return;
            }
            base.OnAction(action);
        }

        protected override void OnClicked(int controlId, GUIControl control, MediaPortal.GUI.Library.Action.ActionType actionType)
        {
            if (controlId == 2)
            {
                BeginLoad(true);
                return;
            }
            if (controlId == 3)
            {
                ChangeCinema(-1);
                return;
            }
            if (controlId == 4)
            {
                ChangeCinema(1);
                return;
            }
            base.OnClicked(controlId, control, actionType);
        }

        public string PluginName()
        {
            return "ShowTimes";
        }

        public string Description()
        {
            return "Cinema showtimes via SerpApi";
        }

        public string Author()
        {
            return "gheitmann";
        }

        public void ShowPlugin()
        {
            ShowSetup();
        }

        public bool CanEnable()
        {
            return true;
        }

        public int GetWindowId()
        {
            return WindowId;
        }

        public bool DefaultEnabled()
        {
            return true;
        }

        public bool HasSetup()
        {
            return true;
        }

        public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText = "ShowTimes";
            strButtonImage = string.Empty;
            strButtonImageFocus = string.Empty;
            strPictureImage = string.Empty;
            return true;
        }
    }
}
