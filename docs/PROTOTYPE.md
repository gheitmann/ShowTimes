# MP1 prototype status

Date: 2026-12-07

This is the first MP1 plugin prototype, not a release. It lives in its own
repository and does not add anything to the Backdrop skin repository.

## Implemented

- MP1 `GUIWindow` plugin with window ID **7111992** (the old ShowTimes ID).
- `ISetupForm` setup dialog for the SerpApi key, optional TMDB key, cinema
  list and refresh interval. The dialog also works when Configuration opens it
  without a loaded window (null settings are handled).
- Location is an editable combo box with common SerpApi-supported English
  places. Local country names such as `Deutschland` are normalized to
  `Germany` on save.
- Provider abstraction (`IShowtimeProvider`) with:
  - `SerpApiClient` (Google Showtimes, default)
  - `ApiCinemaClient` (API Cinéma, DE/FR/GB/US/AU/NL)
  - `ShowtimesApiClient` (Showtimes API, GB/IE/NL/BE/LU/US/CA)
- Per-cinema provider selection and provider-specific DPAPI keys.
- Setup "Test cinema" button that validates the selected provider/cinema and,
  for SerpApi, shows the remaining monthly searches.
- Setup "Find cinema" search through OpenStreetMap/Nominatim with a result
  dialog; fills name, query and location.
- Diagnostic properties `#st_provider`, `#st_api_usage` and `#st_last_error`.
- Filters: today only, from now, favorites only; favorites persist.
- TMDB watch providers in the detail pane (`#st_streaming`).
- Provider-aware memory/disk cache keys.
- `TmdbClient` for localized title, year, rating, overview, runtime, genres,
  director, cast, poster, fanart and YouTube trailer. Images are cached under
  the user temp folder.
- `OmdbClient` fallback when TMDB is missing or fails (title, year, IMDb
  rating, runtime, genres, director, cast, plot, poster; no trailer).
- `FanartClient` fills missing poster/backdrop by IMDb or TMDB id and
  supplements TMDB when one image is missing.
- `#st_metadata_source` reports `TMDB`, `OMDb`, `OMDb+Fanart`, ...
- Both API keys are protected with Windows DPAPI (`CurrentUser`) and stored
  with a `dpapi:` prefix. Existing plain-text values are migrated on load and
  written back on the next normal settings save.
- Threaded fetch with a timer-based UI update; no network call on the render
  thread.
- In-memory and on-disk cache per cinema, valid for the configured refresh
  interval, plus a refresh timer; manual refresh forces a new search. The disk
  cache lives under the user temp folder and avoids a new SerpApi search after
  a client restart.
- Retry/backoff for `Checking browser...`, HTTP 429 and 5xx responses.
- If SerpApi rejects the `location` with HTTP 400 (`Unsupported ... location`),
  the request is retried once without the location parameter. This fixes local
  country names such as `Deutschland`.
- On an error the next-update property is set to `--` instead of leaving the
  literal `#showtimes_nextupdate` in the skin.
- HTTP requests use a 20-second timeout so a dead connection cannot hang the
  worker thread.
- Cache maintenance removes schedule/TMDB files older than 30 days and leftover
  `*.tmp` files when the window opens.
- In-flight schedule requests are invalidated when the window closes, so a late
  response cannot update a closed window.
- If a refresh fails and an older disk cache exists, the plugin shows the
  cached schedule with a `Cached data; refresh failed: ...` status instead of
  an empty screen.
- `listcontrol` schedule with one row per movie; the localized day is part of
  the row text (`Heute - Movie`), so it cannot collide with long titles.
- The schedule control also accepts a legacy `facadeview` on id 50, so old
  ShowTimes skins can render the same items.
- Legacy id 24 (cover image) and id 46 (hidden showtimes label) are used as
  fallbacks when the new controls are absent. The old Summary/Details tabs keep
  working through their skin focus conditions and the old property set.
- Legacy buttons: Change View cycles the facade layout, Show Theaters opens a
  cinema selector and Show Box Office shows a not-available notice.
- Detail pane with localized metadata, overview, trailer link, showtime types
  and times.
- Poster and fanart image controls with a dark content panel for readability.
- Manual refresh with F3, the remote record action, the Refresh button or the
  context menu; channel up/down also switch cinemas.
- Context menu (F9/MENU): Refresh, Select cinema, Play trailer, Setup and, on
  legacy skins, Change view and Box office info. This replaces the old facade
  action menu.
- Main window labels and status texts are localized (German/English) through
  `#ShowTimes.*` properties and `Localization`.
- Trailer playback is configurable: `Browser` (default) or `OnlineVideos`.
  OnlineVideos mode activates window 4755 with
  `site:YouTube|search:<movie> trailer`; direct video URLs use
  `g_Player.Play`. Missing OnlineVideos falls back to the browser with a
  notice. Invoked from the context menu or the remote Play action.
- Old property names are populated: `#st_movie_title`, `#st_moviedate`,
  `#st_showtimes`, `#st_movie_link`, `#st_theater`, `#st_showtime_count`,
  `#showtimes_nextupdate`.
- TMDB properties: `#st_movie_poster`, `#st_movie_fanart`,
  `#st_movie_overview`, `#st_movie_year`, `#st_movie_rating`,
  `#st_tmdb_id`, `#st_trailer`.
- Legacy metadata properties from TMDB: `#st_plot`, `#st_rating`,
  `#st_userrating`, `#st_runtime`, `#st_genre`, `#st_director` and
  `#st_starring`; `#st_extra` and the other unused old properties are cleared.
- The new skins disable the standard top bar so the header/status line is not
  covered in DefaultWideHD.
- List item selection handlers are attached after the schedule is built, so the
  details pane cannot jump to a different movie than the highlighted row.
- Duplicate TMDB lookups are suppressed per movie/language, and selection
  events are marshalled to the UI thread before the detail pane changes.
- DefaultWideHD, Backdrop, Apollo and generic skin layouts.
- Apollo-specific layout is installed to the skin root and the `Darkness`,
  `default` and `Fanart` theme folders, so the theme override no longer forces
  the old facade layout.
- POC and plugin parser fixture tests.

## Verification

- `build-plugin.ps1`: DLL `ShowTimes 0.1.0.0`, `MSIL`.
- x64 MediaPortal 1.39 client log:
  `PluginManager: '...\ShowTimes.dll' file version: 0.1.0.0`.
- Skin-engine probe: `INIT=True ID=7111992`.
- `Tests/run-client-fixture.ps1`: PASS; 2 days, 3 movie entries parsed.
- Live SerpApi tests: US, DE, FR, UK, ES and AU returned real showtimes.
- Live client test: `Tests/run-live-client.ps1` fetched Berlin: 4 days,
  76 movie entries, no error.
- Interactive x64 client test: window 7111992 opened, loaded the Berlin
  schedule and logged `ShowTimes: 76 entries, error=`. The list/detail layout
  was corrected so long showtime text no longer runs into the detail pane.
- Setup dialog opened from the running client (F9/MENU); the Berlin cinema,
  SerpApi key, TMDB key, refresh interval and Save/Cancel buttons render
  correctly.
- Cinema switch in the running client: the Next cinema button changed from
  Berlin to Paris and loaded 71 entries.
- Manual refresh from the running client: F3 and the Refresh button both
  triggered a new Berlin search and reloaded 76 entries.
- TMDB live test: search and details for the Berlin movie returned id, year,
  rating, poster, backdrop and German YouTube trailer; poster download OK.
- TMDB in the running client: poster, dimmed fanart, localized overview,
  year/rating and trailer link rendered in the detail pane.
- TMDB watch-provider fixture: `Netflix, Amazon Prime Video, Apple TV`.
- Provider factory test: SerpApi/API Cinéma/Showtimes API creation, country
  mapping, day labels, error extraction, SerpApi usage parsing and Nominatim
  parsing.
- Live Nominatim lookup: `CinemaxX Berlin` returned `CinemaxX | Berlin |
  Deutschland`.
- Live SerpApi account lookup: `Free Plan: 231/250 searches left`.
- x64 client: cached schedule still shows `SerpApi (Google Showtimes)` and
  `Free Plan: 231/250 searches left`; the usage call does not trigger a new
  showtime search.
- Setup form with four key fields, provider combo and "Test cinema" rendered.
- Filters in the x64 client: "Today only" reduced 51 entries to 25; favorite
  filter showed the selected movie on both days.
- Graceful client exit wrote `providerKeys`, `filterToday=yes`,
  `filterFavorites=no` and the favorite movie to `MediaPortal.xml`.
- Provider-specific keys are stored protected in the `providerKeys` JSON.
- Legacy facade skin: the old `ShowTimesGUI.xml` and
  `common.facade.showtimes.xml` were loaded in the x64 client; the facade list,
  poster, genre, theater, showtimes, plot and star rating rendered the live
  Berlin data. The old Summary/Details tabs use the skin's focus conditions.
- TMDB detail test now covers runtime, genres, director and cast.
- Selection change: moving from movie 0 to movie 1 issued exactly one TMDB
  request and applied the matching metadata; duplicate requests are gone.
- Disk cache: first client start wrote one cache file and fetched the schedule;
  a second start logged `using disk cache` and loaded the same 76 entries
  without a new SerpApi search.
- Stale fallback: with an invalid SerpApi key and an aged cache, the client
  logged `HTTP 401 Unauthorized`, then `using stale cache after error` and
  still showed 76 entries with the cached-data status.
- HTTP timeout rewrite: live SerpApi and TMDB tests still pass.
- KINOPOLIS Main-Taunus with `location=Deutschland`: SerpApi returned HTTP 400
  (`Unsupported 'Deutschland' location`), the client retried without location
  and loaded 3 days / 39 movies. In the x64 client the same cinema loaded 39
  entries with no error and a real next-update time.
- Setup form rendered with the new location combo box; `Deutschland` is shown
  as the current value and the list offers `Germany`, `Berlin, Germany` and
  other English places.
- Context menu in the x64 client: F9 opened Refresh / Select cinema / Setup;
  Select cinema loaded Paris (71 entries), Refresh reloaded Berlin.
- German language: button labels showed `Aktualisieren`, `Vorheriges Kino`,
  `Nächstes Kino`, `Nächste Aktualisierung`; the context menu showed
  `Aktualisieren`, `Kino auswählen`, `Trailer abspielen`, `Einstellungen`.
- Trailer playback was invoked from the context menu without an error log.
- OnlineVideos mode in the x64 client: ShowTimes logged
  `opening OnlineVideos trailer search: Die Tribute von Panem: Sunrise on the
  Reaping trailer`, switched to window 4755 and showed YouTube trailer results.
- Direct-URL classification, mode normalization and load-parameter building
  are covered by `Tests\run-trailer-test.ps1`.
- OMDb/Fanart.tv fixtures: `Tests\run-metadata-test.ps1` 26 checks PASS
  (fields, error response, direct image URLs, language preference, merge
  rules, both Fanart key styles).
- OMDb/Fanart.tv live: `Tests\run-metadata-live.ps1` PASS (OMDb -> Fanart
  backdrop -> poster download).
- API Cinéma live: `Tests\run-api-cinema-live.ps1` PASS.
- Showtimes API live: `Tests\run-showtimes-api-live.ps1` PASS after adding
  throttling and pagination.
- Runtime provider switch: API Cinéma showed 54 entries, Showtimes API showed
  15 entries in the x64 client; no error log.
- API Cinéma hides the `UNKNOWN` version marker in showtime type labels.
- Setup form with OMDb/Fanart key fields and trailer selector rendered.
- User skin XML from the forum: the poster control used `id 0` with a comment
  `<!-- ID 55 -->`; the plugin cannot bind it that way. `id 55` is required.
  The poster/fanart controls are now hidden when no TMDB file exists, so a
  white placeholder is not left visible.
- `Tests/run-schedule-cache-test.ps1`: PASS; fresh load, day/movie/time,
  expiry, error schedules not cached and missing cache.
- `Tests/run-cache-maintenance-test.ps1`: PASS; old JSON/tmp removed, fresh
  file kept, missing folder handled.
- User documentation added: `docs/USER-GUIDE.md`, `docs/FAQ.md`,
  `docs/CHANGELOG.md`.
- Layout check: the separate right-aligned `Heute` column overlapped long
  titles; the day is now part of the row text and the list is clean in the
  Backdrop layout. DefaultWideHD/Backdrop use `font11` for the list so long
  titles still fit, and the next-update label sits under the detail pane
  instead of next to the buttons.
- Multi-skin test:
  - DefaultWideHD: new layout, header/status clear, list selection and details
    in sync, poster/fanart/plot/trailer rendered.
  - Titan: generic fallback layout rendered the same data and poster.
  - Apollo/Darkness: the installed legacy theme rendered through the
    compatibility path; the new Apollo layout was then installed into the
    root and all three theme folders and rendered the new list layout without
    the theme override.
- Apollo new layout: list font10 and scroll label disabled, so long titles stay
  on one line and do not scroll sideways.
- `Tests/run-setup-form-test.ps1`: PASS; the setup form constructs both with a
  settings object and with null settings, and `ShowPlugin()` is invoked with a
  timer that closes the modal setup form, covering the Configuration crash path
  from the forum report.
- DPAPI migration: plain-text keys in the runtime `MediaPortal.xml` were
  replaced with `dpapi:` values after a normal client exit; the next start read
  them back, loaded the Berlin schedule (76 entries) and did not migrate again.
- `Tests/run-crypto-test.ps1`: PASS; encrypt/decrypt round-trip, prefix,
  idempotence and plain-text passthrough.
- MPE1 `ShowTimes-0.1.0.mpe1`: structurally verified (5 files, 5 unique,
  AnyCPU, MediaPortal 1.39 dependency) and installed into an isolated target
  with `installable=5`, `dependency=True`, `installed`; the generic fallback
  was copied to the other skins.
- MPE1 uninstall: the isolated target reports the DLL removed and
  `skin\DefaultWideHD\ShowTimesGUI.xml` removed.
- Skin matrix: `Tests\run-skin-matrix.ps1` validates DefaultWideHD, Backdrop,
  Apollo and Generic (17 controls each) against 1920x1080, required control
  ids and the provider/usage labels.
- Fullscreen at 3440x1440 and 1080p windowed rendered the Backdrop layout
  without overlap; MediaPortal scales the 1920x1080 skin.
- Simulated 4K: `Tests\simulate-4k.py` rendered all four skins at 3840x2160
  from the real XML (2x geometry), checked bounds and header/status label
  collisions; 4/4 PASS. This is not a native MediaPortal 4K render.

## Not yet verified

- Legacy facade layout polish; the old facade positions can overlap on some
  skins.
- Apollo-specific layouts are installed for the known `Darkness`, `default`
  and `Fanart` themes. A custom Apollo theme folder would still need a manual
  copy.
- The old facade skin's own Change View / Show Theaters / Show Box Office
  buttons are not reachable through its action group in the test client; the
  new context menu provides the equivalent actions instead.
- The Configuration crash was fixed and covered by a construction test; the
  full Configuration dialog was not re-run interactively in this environment.
- The location fallback covers HTTP 400 location errors; other SerpApi 400
  reasons still show the original error.
- API Cinéma is live-tested with a Berlin cinema: 3 days, 54 movies,
  `CinemaxX Potsdamer Platz`, 27 movies on the first day.
- Showtimes API is live-tested with a London cinema: 6 days, 15 movies,
  `London West End`. Free keys allow one request per second; the client
  throttles and retries HTTP 429. Film lookup follows pagination.
- A real 4K (3840x2160) display was not available. The test display is
  3440x1440 and MediaPortal clamps windowed mode to about 1080p, so 4K and
  high-DPI scaling are covered by the 1920x1080 design checks and the
  3440x1440 fullscreen run, not by a native 4K run.
- OMDb is fixture-tested and live-tested: `Fight Club` returned IMDb id
  `tt0137523`, rating 8.8, runtime 139, genres, director, cast, plot and a
  poster. OMDb has no trailer or localized text.
- Fanart.tv is fixture-tested and live-tested with a user key: TMDB id
  1300968 returned 10 posters and 2 backgrounds; poster, backdrop and IMDb id
  were applied. The key is not committed.
- End-to-end metadata chain live-tested: no TMDB key -> OMDb text/poster ->
  Fanart.tv backdrop -> poster download (37,776 bytes).
- The TMDB test used a locally available key; no key is committed.
- DPAPI is per Windows user; copying `MediaPortal.xml` to another user or
  machine invalidates the stored keys and requires re-entering them.
