using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;
using MediaPortal.Configuration;
using MediaPortal.Player;

namespace ShowTimes
{
    [PluginIcons("ShowTimes.PluginIcon.png", "ShowTimes.PluginIconDisabled.png")]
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
        [SkinControl(23)] protected GUIImage legacyPosterBorder = null;
        [SkinControl(46)] protected GUIFadeLabel legacyShowtimesLabel = null;
        [SkinControl(40)] protected GUIButtonControl legacyShowTimesButton = null;
        [SkinControl(41)] protected GUIButtonControl legacyPlayTrailerButton = null;
        [SkinControl(42)] protected GUIButtonControl legacyNextMovieButton = null;
        [SkinControl(43)] protected GUIButtonControl legacyPreviousMovieButton = null;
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

        private sealed class PosterJob
        {
            public string Key;
            public string Name;
        }

        private sealed class PosterResult
        {
            public string Key;
            public string PosterFile;
        }

        private ShowTimesSettings settings;
        private CinemaSchedule lastSchedule;
        private List<MovieEntry> entries;
        private int activeCinemaIndex;
        private volatile bool loading;
        private volatile bool scheduleReady;
        private CinemaSchedule pendingSchedule;
        private volatile int scheduleRequest;
        private volatile int pendingScheduleRequest;
        private System.Windows.Forms.Timer uiTimer;
        private System.Windows.Forms.Timer refreshTimer;
        private readonly Dictionary<string, CinemaSchedule> cache = new Dictionary<string, CinemaSchedule>();
        private readonly Dictionary<string, TmdbMovieInfo> metadataCache = new Dictionary<string, TmdbMovieInfo>();
        private readonly HashSet<string> metadataInFlight = new HashSet<string>();
        private volatile bool metadataReady;
        private MetadataResult pendingMetadata;
        private volatile string pendingMetadataSource = string.Empty;
        private volatile bool usageReady;
        private string pendingUsage = string.Empty;
        private int metadataRequest;
        private int currentIndex = -1;
        private bool legacyDetails;
        // Legacy skins show the schedule in a facade; the layouts there need
        // thumbnails on the list items (posters resolved in the background).
        private readonly Dictionary<int, GUIListItem> entryItems = new Dictionary<int, GUIListItem>();
        private readonly Dictionary<int, int> itemPositions = new Dictionary<int, int>();
        private readonly Dictionary<string, string> posterFiles = new Dictionary<string, string>();
        private readonly HashSet<string> posterRequested = new HashSet<string>();
        private readonly ConcurrentQueue<PosterResult> posterResults = new ConcurrentQueue<PosterResult>();
        private volatile int posterGeneration;
        private volatile int posterWorker;
        private volatile int posterRestart;
        private bool itemPostersChanged;
        private volatile int pendingSelectionIndex = -1;
        private volatile bool buildingSchedule;
        private string currentTrailerUrl = string.Empty;
        private string currentTrailerTitle = string.Empty;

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
            return Load(GUIGraphicsContext.Skin + @"\ShowTimesGUI.xml");
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            settings = ShowTimesSettings.Load();
            Log.Info("ShowTimes: controls list={0} facade={1} details={2} legacyDetails={3} legacyPoster={4}",
                scheduleList != null, legacySchedule != null, detailsText != null, legacyDetailsText != null, legacyPosterImage != null);
            Log.Info("ShowTimes: keys serp={0} tmdb={1}",
                !string.IsNullOrEmpty(settings.ApiKey), !string.IsNullOrEmpty(settings.TmdbApiKey));
            legacyDetails = false;
            if (IsLegacySkin)
            {
                // Old skins start in the facade view; the details view is
                // opened with OK on a movie and closed again from there.
                ApplyLegacyDetails(false, false);
            }
            activeCinemaIndex = 0;
            entries = new List<MovieEntry>();
            currentIndex = -1;
            metadataRequest++;
            if (headerLabel != null)
            {
                headerLabel.Label = "ShowTimes";
            }
            Set("st_theater", "ShowTimes");
            Set("ShowTimes.Refresh", Localization.Refresh);
            Set("ShowTimes.PreviousCinema", Localization.PreviousCinema);
            Set("ShowTimes.NextCinema", Localization.NextCinema);
            Set("ShowTimes.NextUpdateLabel", Localization.NextUpdate);
            Set("ShowTimes.LastUpdateLabel", Localization.LastUpdate);
            Set("ShowTimes.MoviesLabel", Localization.Movies);
            Set("ShowTimes.RatedLabel", Localization.Rated);
            Set("ShowTimes.OriginalTitleLabel", Localization.OriginalTitle);
            Set("st_filter", string.Empty);
            Set("st_movie_favorite", "false");
            Set("st_streaming", string.Empty);
            Set("st_showtime_count", "0");
            Set("st_showtime_total", "0");
            Set("st_item_index", string.Empty);
            Set("st_item_count", "0");
            Set("st_movie_certification", string.Empty);
            Set("st_movie_studio", string.Empty);
            Set("st_movie_country", string.Empty);
            Set("st_movie_language", string.Empty);
            Set("st_movie_releasedate", string.Empty);
            Set("st_movie_writer", string.Empty);
            Set("st_movie_originaltitle", string.Empty);
            Set("st_api_usage", string.Empty);
            Set("st_last_error", string.Empty);
            Set("st_provider", string.Empty);
            Set("st_metadata_source", string.Empty);
            Set("st_genre", string.Empty);
            Set("st_director", string.Empty);
            Set("st_starring", string.Empty);
            Set("st_runtime", string.Empty);
            Set("st_userrating", string.Empty);
            Set("st_plot", string.Empty);
            Set("st_rating", string.Empty);
            Set("st_extra", string.Empty);
            Set("showtimes_nextupdate", "--");
            Set("showtimes_lastupdate", "--");
            Set("ShowTimes.View", string.Empty);
            if (IsLegacySkin)
            {
                PublishLegacyLayout();
            }

            int removed = CacheMaintenance.Cleanup(ScheduleStore.DefaultFolder, "*.json", 30)
                + CacheMaintenance.Cleanup(TmdbClient.ImageCacheFolder, "*.*", 30);
            if (removed > 0)
            {
                Log.Info("ShowTimes: cache cleanup removed {0} files", removed);
            }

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
                SetStatus(Localization.NoCinemas);
                return;
            }
            CinemaConfig firstCinema = settings.ActiveCinema(0);
            if (firstCinema != null &&
                string.IsNullOrEmpty(settings.GetProviderKey(firstCinema.Provider)))
            {
                SetStatus(Localization.MissingProviderKey + " " +
                    ShowtimeProviders.DisplayName(firstCinema.Provider) + ".");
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
            scheduleRequest++;
            posterGeneration++;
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
            IShowtimeProvider provider = ShowtimeProviders.Create(cinema.Provider);
            string apiKey = settings.GetProviderKey(cinema.Provider ?? ShowtimeProviders.SerpApi);
            Set("st_provider", provider.DisplayName);
            int maxAge = Math.Max(15, settings.RefreshMinutes);
            string cacheKey = CacheKey(cinema);
            CinemaSchedule cached;
            if (!force && cache.TryGetValue(cacheKey, out cached))
            {
                TimeSpan age = DateTime.Now - cached.FetchedAt;
                if (age.TotalMinutes < maxAge && string.IsNullOrEmpty(cached.Error))
                {
                    QueueUsage(provider, apiKey);
                    ApplySchedule(cached);
                    return;
                }
            }
            CinemaSchedule diskCached;
            if (!force && ScheduleStore.TryLoadFresh(cinema, maxAge, ScheduleStore.DefaultFolder, out diskCached))
            {
                Log.Info("ShowTimes: using disk cache for {0}", cinema.DisplayName);
                cache[cacheKey] = diskCached;
                QueueUsage(provider, apiKey);
                ApplySchedule(diskCached);
                return;
            }
            if (string.IsNullOrEmpty(apiKey))
            {
                SetStatus(Localization.MissingProviderKey + " " + provider.DisplayName + ".");
                Set("st_last_error", Localization.MissingProviderKey + " " + provider.DisplayName);
                return;
            }
            int request = ++scheduleRequest;
            loading = true;
            scheduleReady = false;
            SetStatus(Localization.Loading + " " + cinema.DisplayName + "...");
            Log.Info("ShowTimes: loading {0} via {1}", cinema.DisplayName, provider.DisplayName);

            ThreadPool.QueueUserWorkItem(delegate
            {
                CinemaSchedule schedule;
                try
                {
                    schedule = provider.Fetch(cinema, apiKey);
                }
                catch (Exception ex)
                {
                    schedule = new CinemaSchedule();
                    schedule.Cinema = cinema;
                    schedule.Error = ex.Message;
                }
                if (provider.Id == ShowtimeProviders.SerpApi)
                {
                    ApiUsageInfo usage = new SerpApiClient().GetUsage(apiKey);
                    pendingUsage = usage.Summary;
                    usageReady = true;
                }
                pendingSchedule = schedule;
                pendingScheduleRequest = request;
                scheduleReady = true;
                loading = false;
            });
        }

        private void QueueUsage(IShowtimeProvider provider, string apiKey)
        {
            if (provider == null || provider.Id != ShowtimeProviders.SerpApi ||
                string.IsNullOrEmpty(apiKey))
            {
                return;
            }
            ThreadPool.QueueUserWorkItem(delegate
            {
                ApiUsageInfo usage = new SerpApiClient().GetUsage(apiKey);
                pendingUsage = usage.Summary;
                usageReady = true;
            });
        }

        private void ApplyPending()
        {
            int pending = pendingSelectionIndex;
            if (pending >= 0)
            {
                pendingSelectionIndex = -1;
                if (entries != null && pending < entries.Count && pending != currentIndex)
                {
                    DisplayEntry(pending);
                }
            }
            if (scheduleReady)
            {
                scheduleReady = false;
                CinemaSchedule schedule = pendingSchedule;
                if (pendingScheduleRequest == scheduleRequest && schedule != null)
                {
                    ApplySchedule(schedule);
                }
            }
            if (usageReady)
            {
                usageReady = false;
                Set("st_api_usage", pendingUsage);
            }
            if (metadataReady)
            {
                metadataReady = false;
                MetadataResult result = pendingMetadata;
                pendingMetadata = null;
                if (result != null)
                {
                    metadataInFlight.Remove(result.Key);
                    if (result.Info != null)
                    {
                        metadataCache[result.Key] = result.Info;
                        if (!string.IsNullOrEmpty(result.Info.PosterFile))
                        {
                            posterFiles[result.Key] = result.Info.PosterFile;
                            ApplyItemPoster(result.Key, result.Info.PosterFile);
                        }
                    }
                    if (result.Request != metadataRequest || result.Index != currentIndex)
                    {
                        Log.Debug("ShowTimes: TMDB result dropped request={0}/{1} index={2}/{3}",
                            result.Request, metadataRequest, result.Index, currentIndex);
                    }
                    else if (result.Info == null)
                    {
                        ClearMetadata();
                    }
                    else
                    {
                        Set("st_metadata_source", pendingMetadataSource);
                        ApplyMetadata(result.Info);
                    }
                }
            }
            PosterResult poster;
            while (posterResults.TryDequeue(out poster))
            {
                if (poster == null || string.IsNullOrEmpty(poster.Key))
                {
                    continue;
                }
                posterFiles[poster.Key] = poster.PosterFile ?? string.Empty;
                if (!string.IsNullOrEmpty(poster.PosterFile))
                {
                    ApplyItemPoster(poster.Key, poster.PosterFile);
                }
            }
            if (itemPostersChanged)
            {
                itemPostersChanged = false;
                if (legacySchedule != null)
                {
                    legacySchedule.RefreshCoverArt();
                }
            }
            if (posterRestart != 0)
            {
                posterRestart = 0;
                StartPosterPrefetch();
            }
        }

        private void ApplySchedule(CinemaSchedule schedule)
        {
            if (!string.IsNullOrEmpty(schedule.Error) && schedule.Cinema != null)
            {
                CinemaSchedule stale;
                if (ScheduleStore.TryLoadAny(schedule.Cinema, ScheduleStore.DefaultFolder, out stale))
                {
                    Log.Info("ShowTimes: using stale cache after error: {0}", schedule.Error);
                    ApplySchedule(stale);
                    SetStatus(Localization.CachedData + ": " + schedule.Error);
                    return;
                }
            }
            lastSchedule = schedule;
            if (schedule.Cinema != null && !string.IsNullOrEmpty(schedule.Cinema.Name) && string.IsNullOrEmpty(schedule.Error))
            {
                cache[CacheKey(schedule.Cinema)] = schedule;
                ScheduleStore.Save(schedule, ScheduleStore.DefaultFolder);
            }
            buildingSchedule = true;
            pendingSelectionIndex = -1;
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
                buildingSchedule = false;
                SetStatus(Localization.Error + ": " + schedule.Error);
                Set("st_showtime_count", "0");
                Set("st_item_index", string.Empty);
                Set("st_item_count", "0");
                Set("st_last_error", schedule.Error);
                Set("showtimes_nextupdate", "--");
                Set("showtimes_lastupdate", "--");
                return;
            }
            Set("st_last_error", string.Empty);

            entries = new List<MovieEntry>();
            foreach (ShowtimeDay day in schedule.Days)
            {
                foreach (ShowtimeMovie movie in day.Movies)
                {
                    MovieEntry entry = new MovieEntry();
                    entry.Day = day;
                    entry.Movie = movie;
                    entries.Add(entry);
                }
            }

            Log.Info("ShowTimes: {0} entries, error={1}", entries.Count, schedule.Error ?? string.Empty);
            Set("st_showtime_total", entries.Count.ToString(CultureInfo.InvariantCulture));
            Set("st_theater", schedule.Cinema == null ? string.Empty : schedule.Cinema.Name);
            Set("showtimes_nextupdate", DateTime.Now.AddMinutes(settings.RefreshMinutes).ToString("dd.MM. HH:mm", CultureInfo.InvariantCulture));
            DateTime fetchedAt = schedule.FetchedAt == DateTime.MinValue ? DateTime.Now : schedule.FetchedAt;
            Set("showtimes_lastupdate", fetchedAt.ToString("g", CultureInfo.CurrentCulture));
            RebuildList();
        }

        private void RebuildList()
        {
            buildingSchedule = true;
            pendingSelectionIndex = -1;
            entryItems.Clear();
            itemPositions.Clear();
            ClearSchedule();
            if (ActiveDetails != null)
            {
                ActiveDetails.Label = string.Empty;
            }

            List<GUIListItem> addedItems = new List<GUIListItem>();
            int firstEntry = -1;
            for (int i = 0; i < entries.Count; i++)
            {
                MovieEntry entry = entries[i];
                if (!MatchesFilter(entry))
                {
                    continue;
                }
                string dayLabel = entry.Day.Day ?? string.Empty;
                GUIListItem item = new GUIListItem(string.IsNullOrEmpty(dayLabel)
                    ? entry.Movie.Name
                    : dayLabel + ": " + entry.Movie.Name);
                item.ItemId = i;
                item.Label2 = string.Empty;
                item.Label3 = string.Empty;
                AddScheduleItem(item);
                addedItems.Add(item);
                entryItems[i] = item;
                itemPositions[i] = addedItems.Count;
                string key = MetadataKey(entry.Movie.Name);
                string posterFile;
                if (posterFiles.TryGetValue(key, out posterFile))
                {
                    SetItemPoster(item, posterFile);
                }
                if (firstEntry < 0)
                {
                    firstEntry = i;
                }
            }

            Set("st_showtime_count", addedItems.Count.ToString(CultureInfo.InvariantCulture));
            Set("st_item_count", addedItems.Count.ToString(CultureInfo.InvariantCulture));
            Set("st_item_index", string.Empty);
            Set("st_filter", FilterDescription());
            if (addedItems.Count == 0)
            {
                buildingSchedule = false;
                if (entries.Count == 0)
                {
                    SetStatus(Localization.NoShowtimes + " " +
                        (lastSchedule == null || lastSchedule.Cinema == null ? "this cinema" : lastSchedule.Cinema.Name) + ".");
                }
                else
                {
                    SetStatus(Localization.NoFilterMatches);
                }
                return;
            }

            SetStatus(addedItems.Count + " " + Localization.MovieEntries + " " +
                (lastSchedule == null || lastSchedule.Cinema == null ? "the cinema" : lastSchedule.Cinema.Name) + ".");
            SelectFirstScheduleItem();
            DisplayEntry(firstEntry);
            foreach (GUIListItem item in addedItems)
            {
                item.OnItemSelected += OnItemSelected;
            }
            buildingSchedule = false;
            StartPosterPrefetch();
        }

        private bool MatchesFilter(MovieEntry entry)
        {
            if (settings == null)
            {
                return true;
            }
            if (settings.FilterFavorites && !settings.IsFavorite(entry.Movie.Name))
            {
                return false;
            }
            if (entry.Day.Date == DateTime.MinValue)
            {
                return true;
            }
            if (settings.FilterToday && entry.Day.Date.Date != DateTime.Today)
            {
                return false;
            }
            if (settings.FilterFromNow)
            {
                if (entry.Day.Date.Date < DateTime.Today)
                {
                    return false;
                }
                if (entry.Day.Date.Date == DateTime.Today && !HasFutureTime(entry.Movie))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool HasFutureTime(ShowtimeMovie movie)
        {
            DateTime now = DateTime.Now;
            foreach (ShowtimeShowing showing in movie.Showings)
            {
                foreach (string time in showing.Times)
                {
                    DateTime parsed;
                    if (DateTime.TryParse(time, out parsed))
                    {
                        if (parsed.TimeOfDay >= now.TimeOfDay)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private string FilterDescription()
        {
            if (settings == null || (!settings.FilterToday && !settings.FilterFromNow && !settings.FilterFavorites))
            {
                return string.Empty;
            }
            List<string> parts = new List<string>();
            if (settings.FilterToday)
            {
                parts.Add(Localization.TodayOnly);
            }
            if (settings.FilterFromNow)
            {
                parts.Add(Localization.FromNow);
            }
            if (settings.FilterFavorites)
            {
                parts.Add(Localization.FavoritesOnly);
            }
            return string.Join(", ", parts.ToArray());
        }

        private static string CacheKey(CinemaConfig cinema)
        {
            if (cinema == null)
            {
                return string.Empty;
            }
            return (cinema.Provider ?? string.Empty) + "|"
                + (cinema.Name ?? string.Empty) + "|"
                + (cinema.Location ?? string.Empty) + "|"
                + (cinema.EffectiveQuery ?? string.Empty);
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
            get { return detailsText; }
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
                // Old facade skins use control 24 visibility as their details
                // view switch: everything of the list view is gated on
                // !Control.IsVisible(24). The file is kept here, the view
                // state decides whether the control is visible.
                bool legacy = posterImage == null && legacyPosterImage != null;
                image.SetFileName(string.IsNullOrEmpty(path) ? string.Empty : path);
                if (legacy)
                {
                    image.Visible = legacyDetails;
                }
                else
                {
                    image.Visible = !string.IsNullOrEmpty(path);
                }
            }
        }

        private string MetadataKey(string movieName)
        {
            CinemaConfig cinema = settings == null ? null : settings.ActiveCinema(activeCinemaIndex);
            string language = TmdbClient.LanguageCode(
                cinema == null ? "us" : cinema.Gl,
                cinema == null ? "en" : cinema.Hl);
            string region = cinema == null ? string.Empty : cinema.Gl;
            return (movieName ?? string.Empty) + "|" + language + "|" + region;
        }

        private void ApplyItemPoster(string key, string posterFile)
        {
            if (entries == null || string.IsNullOrEmpty(key) || string.IsNullOrEmpty(posterFile))
            {
                return;
            }
            for (int i = 0; i < entries.Count; i++)
            {
                if (MetadataKey(entries[i].Movie.Name) != key)
                {
                    continue;
                }
                GUIListItem item;
                if (entryItems.TryGetValue(i, out item))
                {
                    SetItemPoster(item, posterFile);
                    itemPostersChanged = true;
                }
            }
        }

        private static void SetItemPoster(GUIListItem item, string posterFile)
        {
            if (item == null || string.IsNullOrEmpty(posterFile))
            {
                return;
            }
            // Thumbnail panel, filmstrip and coverflow draw the item thumbnail.
            item.ThumbnailImage = posterFile;
        }

        // Old facade skins show thumbnails, filmstrip and coverflow layouts. The
        // list items need poster images for those layouts, so resolve the TMDB
        // posters of the listed movies one after the other in the background.
        private void StartPosterPrefetch()
        {
            if (!IsLegacySkin || settings == null || entries == null || entries.Count == 0)
            {
                return;
            }
            string apiKey = settings.TmdbApiKey;
            if (string.IsNullOrEmpty(apiKey))
            {
                return;
            }
            if (Interlocked.CompareExchange(ref posterWorker, 1, 0) != 0)
            {
                posterRestart = 1;
                return;
            }
            CinemaConfig cinema = settings.ActiveCinema(activeCinemaIndex);
            string language = TmdbClient.LanguageCode(
                cinema == null ? "us" : cinema.Gl,
                cinema == null ? "en" : cinema.Hl);
            string region = cinema == null ? string.Empty : cinema.Gl;
            List<PosterJob> jobs = new List<PosterJob>();
            for (int i = 0; i < entries.Count; i++)
            {
                MovieEntry entry = entries[i];
                if (!MatchesFilter(entry))
                {
                    continue;
                }
                string key = MetadataKey(entry.Movie.Name);
                if (posterFiles.ContainsKey(key) || !posterRequested.Add(key))
                {
                    continue;
                }
                PosterJob job = new PosterJob();
                job.Key = key;
                job.Name = entry.Movie.Name;
                jobs.Add(job);
            }
            if (jobs.Count == 0)
            {
                Interlocked.Exchange(ref posterWorker, 0);
                return;
            }
            int generation = ++posterGeneration;
            Log.Info("ShowTimes: legacy poster lookup for {0} movies", jobs.Count);
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    foreach (PosterJob job in jobs)
                    {
                        if (generation != posterGeneration)
                        {
                            break;
                        }
                        TmdbClient client = new TmdbClient();
                        TmdbMovieInfo info = client.Resolve(job.Name, language, apiKey, region);
                        string poster = string.Empty;
                        if (info != null)
                        {
                            poster = client.DownloadImage(client.PosterUrl(info),
                                "poster-" + info.Id.ToString(CultureInfo.InvariantCulture));
                        }
                        PosterResult result = new PosterResult();
                        result.Key = job.Key;
                        result.PosterFile = poster ?? string.Empty;
                        posterResults.Enqueue(result);
                        Thread.Sleep(50);
                    }
                }
                catch (Exception ex)
                {
                    Log.Info("ShowTimes: poster lookup failed: {0}", ex.GetType().Name);
                }
                finally
                {
                    Interlocked.Exchange(ref posterWorker, 0);
                    posterRestart = 1;
                }
            });
        }

        private void OnItemSelected(GUIListItem item, GUIControl parent)
        {
            if (item != null && !buildingSchedule)
            {
                pendingSelectionIndex = item.ItemId;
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
            int position;
            Set("st_item_index", itemPositions.TryGetValue(index, out position)
                ? position.ToString(CultureInfo.InvariantCulture)
                : string.Empty);

            Set("st_movie_title", movie.Name);
            // Fallbacks before TMDB answers, so the Trailers plugin always has a
            // title and the schedule date.
            Set("st_title", movie.Name);
            Set("st_releasedate", entry.Day.Day);
            Set("st_moviedate", entry.Day.Day);
            Set("st_showtimes", movie.TimesText);
            Set("st_movie_link", movie.Link);
            Set("st_movie_favorite", settings != null && settings.IsFavorite(movie.Name) ? "true" : "false");
            if (legacyShowtimesLabel != null)
            {
                legacyShowtimesLabel.Label = movie.TimesText;
            }

            CinemaConfig cinema = settings == null ? null : settings.ActiveCinema(activeCinemaIndex);
            string language = TmdbClient.LanguageCode(
                cinema == null ? "us" : cinema.Gl,
                cinema == null ? "en" : cinema.Hl);
            string region = cinema == null ? string.Empty : cinema.Gl;
            string key = (movie.Name ?? string.Empty) + "|" + language + "|" + region;
            TmdbMovieInfo info;
            if (metadataCache.TryGetValue(key, out info))
            {
                ApplyMetadata(info);
                return;
            }

            ClearMetadata();
            Set("st_plot", movie.TimesText);
            RenderDetails(entry, null);
            string tmdbKey = settings == null ? string.Empty : settings.TmdbApiKey;
            if (string.IsNullOrEmpty(tmdbKey) || metadataInFlight.Contains(key))
            {
                return;
            }
            BeginMetadata(index, movie.Name, key, language, tmdbKey);
        }

        private void BeginMetadata(int index, string movieName, string key, string language, string apiKey)
        {
            metadataRequest++;
            int request = metadataRequest;
            metadataInFlight.Add(key);
            Log.Debug("ShowTimes: TMDB request {0} index={1} movie={2}", request, index, movieName);
            ThreadPool.QueueUserWorkItem(delegate
            {
                TmdbClient client = new TmdbClient();
                CinemaConfig regionCinema = settings == null ? null : settings.ActiveCinema(activeCinemaIndex);
                string region = regionCinema == null ? null : regionCinema.Gl;
                TmdbMovieInfo info = null;
                string source = string.Empty;
                if (!string.IsNullOrEmpty(apiKey))
                {
                    info = client.Resolve(movieName, language, apiKey, region);
                    if (info != null)
                    {
                        source = "TMDB";
                    }
                }
                if (info == null && settings != null &&
                    !string.IsNullOrEmpty(settings.OmdbApiKey))
                {
                    OmdbClient omdb = new OmdbClient();
                    info = omdb.Resolve(movieName, null, settings.OmdbApiKey);
                    if (info != null)
                    {
                        source = "OMDb";
                        Log.Info("ShowTimes: metadata fallback OMDb for {0}", movieName);
                    }
                    else
                    {
                        Log.Info("ShowTimes: OMDb lookup failed for {0}: {1}",
                            movieName, omdb.LastError ?? "unknown");
                    }
                }
                if (info != null && settings != null &&
                    !string.IsNullOrEmpty(settings.FanartApiKey))
                {
                    FanartClient fanart = new FanartClient();
                    if (fanart.Apply(info, settings.FanartApiKey))
                    {
                        source += "+Fanart";
                    }
                    else if (!string.IsNullOrEmpty(fanart.LastError))
                    {
                        Log.Debug("ShowTimes: Fanart.tv fallback failed: {0}", fanart.LastError);
                    }
                }
                if (info != null)
                {
                    info.PosterFile = client.DownloadImage(client.PosterUrl(info), "poster-" + info.Id.ToString(CultureInfo.InvariantCulture));
                    info.BackdropFile = client.DownloadImage(client.BackdropUrl(info), "backdrop-" + info.Id.ToString(CultureInfo.InvariantCulture));
                }
                if (info == null)
                {
                    Log.Info("ShowTimes: metadata lookup failed for {0}: {1}", movieName, client.LastError ?? "unknown");
                }
                else
                {
                    Log.Debug("ShowTimes: metadata source {0} for {1}", source, movieName);
                }
                MetadataResult result = new MetadataResult();
                result.Index = index;
                result.Request = request;
                result.Key = key;
                result.Info = info;
                pendingMetadataSource = source;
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

            Log.Debug("ShowTimes: TMDB applied id={0} title={1}", info.Id, info.Title);
            if (currentIndex >= 0 && entries != null && currentIndex < entries.Count)
            {
                RenderDetails(entries[currentIndex], info);
            }

            Set("st_movie_poster", string.IsNullOrEmpty(info.PosterFile) ? string.Empty : info.PosterFile);
            Set("st_movie_fanart", string.IsNullOrEmpty(info.BackdropFile) ? string.Empty : info.BackdropFile);
            Set("st_movie_overview", info.Overview);
            Set("st_movie_year", info.Year);
            Set("st_movie_rating", info.VoteAverage > 0 ? info.VoteAverage.ToString("0.0", CultureInfo.InvariantCulture) : string.Empty);
            Set("st_movie_certification", info.Certification ?? string.Empty);
            Set("st_movie_studio", info.Studio ?? string.Empty);
            Set("st_movie_country", info.Country ?? string.Empty);
            Set("st_movie_language", info.Language ?? string.Empty);
            Set("st_movie_releasedate", FormatLocalDate(info.ReleaseDate));
            Set("st_movie_writer", info.Writer ?? string.Empty);
            Set("st_movie_originaltitle", info.OriginalTitle ?? string.Empty);
            Set("st_rating", info.VoteAverage > 0 ? info.VoteAverage.ToString("0.0", CultureInfo.InvariantCulture) : string.Empty);
            // MediaPortal's imagelist percentage parses its tag with the
            // thread culture and multiplies by 10, so the value has to be a
            // culture-neutral integer 0-10 (as Moving Pictures exposes
            // score.rounded). A decimal string such as 6.8 is read as 68 on
            // a German system and fills all stars.
            Set("st_userrating", info.VoteAverage > 0
                ? ((int)(info.VoteAverage + 0.5)).ToString(CultureInfo.InvariantCulture)
                : string.Empty);
            Set("st_plot", info.Overview);
            Set("st_runtime", info.Runtime > 0 ? info.Runtime.ToString(CultureInfo.InvariantCulture) + " min" : string.Empty);
            Set("st_genre", info.Genres);
            Set("st_director", info.Director);
            Set("st_starring", info.Cast);
            Set("st_tmdb_id", info.Id.ToString(CultureInfo.InvariantCulture));
            // Properties the Trailers plugin reads from ShowTimes
            // (Trailers/PluginHandlers/ShowTimesHandler.cs).
            Set("st_title", string.IsNullOrEmpty(info.Title) ? info.OriginalTitle : info.Title);
            Set("st_releasedate", info.ReleaseDate);
            Set("st_tmdb", info.Id.ToString(CultureInfo.InvariantCulture));
            Set("st_imdb", info.ImdbId);
            Set("st_poster", info.PosterFile);
            Set("st_trailer", info.TrailerUrl);
            Set("st_streaming", info.Streaming);
            currentTrailerUrl = info.TrailerUrl ?? string.Empty;
            currentTrailerTitle = string.IsNullOrEmpty(info.Title) ? info.OriginalTitle : info.Title;
            SetPoster(info.PosterFile);
            if (fanartImage != null)
            {
                fanartImage.Visible = !string.IsNullOrEmpty(info.BackdropFile);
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
            Set("st_movie_certification", string.Empty);
            Set("st_movie_studio", string.Empty);
            Set("st_movie_country", string.Empty);
            Set("st_movie_language", string.Empty);
            Set("st_movie_releasedate", string.Empty);
            Set("st_movie_writer", string.Empty);
            Set("st_movie_originaltitle", string.Empty);
            Set("st_rating", string.Empty);
            Set("st_userrating", string.Empty);
            Set("st_plot", string.Empty);
            Set("st_runtime", string.Empty);
            Set("st_genre", string.Empty);
            Set("st_director", string.Empty);
            Set("st_starring", string.Empty);
            Set("st_tmdb_id", string.Empty);
            Set("st_title", string.Empty);
            Set("st_releasedate", string.Empty);
            Set("st_tmdb", string.Empty);
            Set("st_imdb", string.Empty);
            Set("st_poster", string.Empty);
            Set("st_trailer", string.Empty);
            Set("st_streaming", string.Empty);
            Set("st_metadata_source", string.Empty);
            Set("st_extra", string.Empty);
            currentTrailerUrl = string.Empty;
            currentTrailerTitle = string.Empty;
            SetPoster(string.Empty);
            if (fanartImage != null)
            {
                fanartImage.Visible = false;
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
                if (!string.IsNullOrEmpty(info.Year) || info.VoteAverage > 0 ||
                    !string.IsNullOrEmpty(info.Certification))
                {
                    string rating = info.VoteAverage > 0
                        ? info.VoteAverage.ToString("0.0", CultureInfo.InvariantCulture) + "/10"
                        : string.Empty;
                    text.AppendLine((info.Year + "   " + rating + "   " + info.Certification).Trim());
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
                if (!string.IsNullOrEmpty(info.Streaming))
                {
                    text.AppendLine();
                    text.AppendLine(Localization.Streaming + ": " + info.Streaming);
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

        private static string FormatLocalDate(string isoDate)
        {
            if (string.IsNullOrEmpty(isoDate))
            {
                return string.Empty;
            }
            DateTime date;
            if (DateTime.TryParseExact(isoDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date))
            {
                return date.ToString("d", CultureInfo.CurrentCulture);
            }
            return isoDate;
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

        private bool IsLegacySkin
        {
            get { return legacySchedule != null && detailsText == null; }
        }

        private void CycleLegacyLayout()
        {
            if (legacySchedule == null)
            {
                return;
            }
            try
            {
                GUIFacadeControl.Layout[] layouts = new GUIFacadeControl.Layout[]
                {
                    GUIFacadeControl.Layout.List,
                    GUIFacadeControl.Layout.SmallIcons,
                    GUIFacadeControl.Layout.LargeIcons,
                    GUIFacadeControl.Layout.Filmstrip,
                    GUIFacadeControl.Layout.CoverFlow
                };
                GUIFacadeControl.Layout current = legacySchedule.CurrentLayout;
                for (int step = 1; step <= layouts.Length; step++)
                {
                    GUIFacadeControl.Layout next = layouts[(Array.IndexOf(layouts, current) + step) % layouts.Length];
                    if (legacySchedule.IsNullLayout(next))
                    {
                        continue;
                    }
                    legacySchedule.CurrentLayout = next;
                    if (legacyDetails)
                    {
                        // The layout setter makes the new layout control
                        // visible; keep it hidden while the details view is
                        // open.
                        GUIControl.HideControl(GetID, legacySchedule.GetID);
                    }
                    UpdateLegacyViewProperty();
                    Log.Info("ShowTimes: legacy facade layout {0}", next);
                    return;
                }
            }
            catch (Exception ex)
            {
                Log.Info("ShowTimes: could not change facade layout: {0}", ex.GetType().Name);
            }
        }

        private void PublishLegacyLayout()
        {
            if (legacySchedule == null)
            {
                return;
            }
            // GUIFacadeControl sets #facadeview.layout only from the
            // CurrentLayout setter and the window init clears the property.
            // Without it the skin conditions (facadeview.list, ...) stay
            // false and the legacy list view keeps its background, poster
            // and info labels hidden.
            legacySchedule.CurrentLayout = legacySchedule.CurrentLayout;
            UpdateLegacyViewProperty();
        }

        private void UpdateLegacyViewProperty()
        {
            if (legacySchedule == null)
            {
                return;
            }
            Set("ShowTimes.View", GUIFacadeControl.GetLayoutLocalizedName(legacySchedule.CurrentLayout));
        }

        private void ApplyLegacyDetails(bool show, bool moveFocus)
        {
            if (legacySchedule == null)
            {
                return;
            }
            legacyDetails = show;
            if (legacyPosterBorder != null)
            {
                legacyPosterBorder.Visible = show;
            }
            if (legacyShowTimesButton != null)
            {
                legacyShowTimesButton.Visible = show;
            }
            if (legacyPlayTrailerButton != null)
            {
                legacyPlayTrailerButton.Visible = show;
            }
            if (legacyNextMovieButton != null)
            {
                legacyNextMovieButton.Visible = show;
            }
            if (legacyPreviousMovieButton != null)
            {
                legacyPreviousMovieButton.Visible = show;
            }
            if (legacyPosterImage != null)
            {
                legacyPosterImage.Visible = show;
            }
            legacySchedule.Visible = !show;
            legacySchedule.Disabled = show;
            // GUIFacadeControl renders its layout on its own, so the Visible flag
            // alone only feeds the skin conditions. The hidden/visible message is
            // forwarded to the active layout control, which hides the list.
            if (show)
            {
                GUIControl.HideControl(GetID, legacySchedule.GetID);
            }
            else
            {
                GUIControl.ShowControl(GetID, legacySchedule.GetID);
            }
            if (moveFocus)
            {
                if (show && legacyPreviousMovieButton != null)
                {
                    GUIControl.FocusControl(GetID, legacyPreviousMovieButton.GetID);
                }
                else if (!show)
                {
                    GUIControl.FocusControl(GetID, legacySchedule.GetID);
                }
            }
            Log.Info("ShowTimes: legacy details view {0}", show ? "on" : "off");
        }

        private void StepLegacySelection(int delta)
        {
            if (legacySchedule == null || legacySchedule.Count == 0)
            {
                return;
            }
            int index = legacySchedule.SelectedListItemIndex + delta;
            if (index < 0)
            {
                index = legacySchedule.Count - 1;
            }
            if (index >= legacySchedule.Count)
            {
                index = 0;
            }
            legacySchedule.SelectedListItemIndex = index;
            GUIListItem item = legacySchedule[index];
            if (item != null)
            {
                pendingSelectionIndex = item.ItemId;
            }
        }

        private void SelectCinema()
        {
            if (settings == null || settings.Cinemas.Count == 0)
            {
                return;
            }
            GUIDialogSelect dialog = (GUIDialogSelect)GUIWindowManager.GetWindow(
                (int)GUIWindow.Window.WINDOW_DIALOG_SELECT);
            if (dialog == null)
            {
                return;
            }
            dialog.Reset();
            dialog.SetHeading(Localization.Cinema);
            foreach (CinemaConfig cinema in settings.Cinemas)
            {
                dialog.Add(cinema.DisplayName);
            }
            dialog.EnableButton(true);
            dialog.DoModal(GetID);
            string selected = dialog.SelectedLabelText;
            if (string.IsNullOrEmpty(selected))
            {
                return;
            }
            for (int i = 0; i < settings.Cinemas.Count; i++)
            {
                if (settings.Cinemas[i].DisplayName == selected)
                {
                    activeCinemaIndex = i;
                    BeginLoad();
                    return;
                }
            }
        }

        // The Trailers plugin adds its own play button to the source window and
        // handles the click in GUIWindowManager.Receivers: any control id in
        // 11899..11901 starts a trailer search for the current item. Sending that
        // click is the supported way to hand a movie over to the plugin.
        private bool TryPlayWithTrailersPlugin()
        {
            const int trailerButtonId = 11899;
            try
            {
                if (!TrailerPlayback.IsTrailersInstalled())
                {
                    return false;
                }
                if (GUIWindowManager.GetWindow(TrailerPlayback.TrailersWindowId) == null)
                {
                    return false;
                }
                GUIMessage message = new GUIMessage(
                    GUIMessage.MessageType.GUI_MSG_CLICKED, GetID, 0, trailerButtonId, 0, 0, null);
                message.SenderControlId = trailerButtonId;
                GUIGraphicsContext.SendMessage(message);
                Log.Info("ShowTimes: handed the trailer to the Trailers plugin");
                return true;
            }
            catch (Exception error)
            {
                Log.Info("ShowTimes: Trailers plugin call failed: {0}", error.GetType().Name);
                return false;
            }
        }

        private void OpenTrailer()
        {
            string mode = TrailerPlayback.Normalize(settings == null
                ? TrailerPlayback.Browser : settings.TrailerPlayer);
            if (mode == TrailerPlayback.Trailers)
            {
                if (TryPlayWithTrailersPlugin())
                {
                    return;
                }
                ShowMessage(Localization.ShowTimes, Localization.TrailersMissing);
                return;
            }
            if (string.IsNullOrEmpty(currentTrailerUrl))
            {
                return;
            }
            if (mode == TrailerPlayback.OnlineVideos)
            {
                if (TrailerPlayback.IsDirectVideoUrl(currentTrailerUrl))
                {
                    try
                    {
                        Log.Info("ShowTimes: playing direct trailer URL in MediaPortal");
                        g_Player.Play(currentTrailerUrl, g_Player.MediaType.Video);
                        return;
                    }
                    catch (Exception ex)
                    {
                        Log.Info("ShowTimes: internal trailer playback failed: {0}", ex.GetType().Name);
                    }
                }
                if (TrailerPlayback.IsOnlineVideosInstalled() &&
                    GUIWindowManager.GetWindow(TrailerPlayback.OnlineVideosWindowId) != null)
                {
                    try
                    {
                        string search = string.IsNullOrEmpty(currentTrailerTitle)
                            ? "movie trailer" : currentTrailerTitle + " trailer";
                        Log.Info("ShowTimes: opening OnlineVideos trailer search: {0}", search);
                        GUIWindowManager.ActivateWindow(TrailerPlayback.OnlineVideosWindowId,
                            TrailerPlayback.BuildOnlineVideosParameter(search));
                        return;
                    }
                    catch (Exception ex)
                    {
                        Log.Info("ShowTimes: OnlineVideos activation failed: {0}", ex.GetType().Name);
                    }
                }
                ShowMessage(Localization.ShowTimes, Localization.OnlineVideosMissing);
            }
            try
            {
                System.Diagnostics.Process.Start(currentTrailerUrl);
            }
            catch (Exception ex)
            {
                Log.Info("ShowTimes: could not open trailer: {0}", ex.GetType().Name);
                ShowMessage(Localization.ShowTimes, Localization.TrailerFailed);
            }
        }

        private void ShowMessage(string heading, string line)
        {
            GUIDialogOK dialog = (GUIDialogOK)GUIWindowManager.GetWindow(
                (int)GUIWindow.Window.WINDOW_DIALOG_OK);
            if (dialog == null)
            {
                return;
            }
            dialog.SetHeading(heading);
            dialog.SetLine(1, line);
            dialog.DoModal(GetID);
        }

        protected override void OnShowContextMenu()
        {
            GUIDialogMenu menu = (GUIDialogMenu)GUIWindowManager.GetWindow(
                (int)GUIWindow.Window.WINDOW_DIALOG_MENU);
            if (menu == null)
            {
                return;
            }
            string todayItem = (settings != null && settings.FilterToday ? "[x] " : "[ ] ") + Localization.TodayOnly;
            string fromNowItem = (settings != null && settings.FilterFromNow ? "[x] " : "[ ] ") + Localization.FromNow;
            string favoritesItem = (settings != null && settings.FilterFavorites ? "[x] " : "[ ] ") + Localization.FavoritesOnly;
            bool favorite = false;
            if (entries != null && currentIndex >= 0 && currentIndex < entries.Count)
            {
                favorite = settings != null && settings.IsFavorite(entries[currentIndex].Movie.Name);
            }
            string favoriteItem = favorite ? Localization.RemoveFavorite : Localization.AddFavorite;

            menu.Reset();
            menu.SetHeading(Localization.ShowTimes);
            menu.Add(Localization.Refresh);
            menu.Add(Localization.SelectCinema);
            menu.Add(todayItem);
            menu.Add(fromNowItem);
            menu.Add(favoritesItem);
            menu.Add(favoriteItem);
            if (!string.IsNullOrEmpty(currentTrailerUrl))
            {
                menu.Add(Localization.PlayTrailer);
            }
            if (IsLegacySkin)
            {
                menu.Add(Localization.ChangeView);
            }
            menu.DoModal(GetID);

            string selected = menu.SelectedLabelText;
            if (string.IsNullOrEmpty(selected))
            {
                return;
            }
            if (selected == Localization.Refresh)
            {
                BeginLoad(true);
            }
            else if (selected == Localization.SelectCinema)
            {
                SelectCinema();
            }
            else if (selected == todayItem)
            {
                settings.FilterToday = !settings.FilterToday;
                settings.Save();
                RebuildList();
            }
            else if (selected == fromNowItem)
            {
                settings.FilterFromNow = !settings.FilterFromNow;
                settings.Save();
                RebuildList();
            }
            else if (selected == favoritesItem)
            {
                settings.FilterFavorites = !settings.FilterFavorites;
                settings.Save();
                RebuildList();
            }
            else if (selected == favoriteItem)
            {
                if (entries != null && currentIndex >= 0 && currentIndex < entries.Count)
                {
                    settings.ToggleFavorite(entries[currentIndex].Movie.Name);
                    settings.Save();
                    DisplayEntry(currentIndex);
                    RebuildList();
                }
            }
            else if (selected == Localization.PlayTrailer)
            {
                OpenTrailer();
            }
            else if (selected == Localization.ChangeView)
            {
                CycleLegacyLayout();
            }
        }

        private void ShowSetup()
        {
            ShowTimesSettings current = settings ?? ShowTimesSettings.Load();
            using (ShowTimesSetupForm form = new ShowTimesSetupForm(current))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    settings = ShowTimesSettings.Load();
                    activeCinemaIndex = 0;
                    cache.Clear();
                    if (scheduleControl != null)
                    {
                        BeginLoad(true);
                    }
                }
            }
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                if (IsLegacySkin && legacyDetails)
                {
                    ApplyLegacyDetails(false, true);
                    return;
                }
                GUIWindowManager.ShowPreviousWindow();
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_RECORD ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
            {
                BeginLoad(true);
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PLAY)
            {
                OpenTrailer();
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_ACTIONMENU)
            {
                OnShowContextMenu();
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
            if (IsLegacySkin)
            {
                if (controlId == 50 && !legacyDetails)
                {
                    ApplyLegacyDetails(true, true);
                    return;
                }
                if (controlId == 40)
                {
                    ApplyLegacyDetails(false, true);
                    return;
                }
                if (controlId == 41)
                {
                    OpenTrailer();
                    return;
                }
                if (controlId == 42)
                {
                    StepLegacySelection(1);
                    return;
                }
                if (controlId == 43)
                {
                    StepLegacySelection(-1);
                    return;
                }
            }
            if (controlId == 2)
            {
                if (IsLegacySkin)
                {
                    CycleLegacyLayout();
                }
                else
                {
                    BeginLoad(true);
                }
                return;
            }
            if (controlId == 3)
            {
                if (IsLegacySkin)
                {
                    SelectCinema();
                }
                else
                {
                    ChangeCinema(-1);
                }
                return;
            }
            if (controlId == 4)
            {
                if (!IsLegacySkin)
                {
                    ChangeCinema(1);
                }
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
            return "Cinema showtimes via SerpApi. This product uses the TMDB API but is not endorsed or certified by TMDB (https://www.themoviedb.org).";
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
