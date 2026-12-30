# Changelog

## 1.5.20

- Skin-ownership migration: the package now ships only `%Plugins%\Windows\ShowTimes.dll`;
  all `%Skin%` FileItems were removed. The 26 per-skin layouts are maintained in their
  skin repositories. See [release notes](RELEASE-1.5.20.md).
- 1.5.19 (tag `v1.5.19`) added the 26 per-skin layouts to the plugin package; no
  separate `RELEASE-1.5.19.md` was published and no link to one exists in README.md.

## 1.5.18

- The status line no longer ends with a period: `12 Filmeinträge von Cineplex`
  instead of `12 Filmeinträge von Cineplex.` (English: `12 movie entries from
  Cineplex`).

## 1.5.17

- `#st_movie_writer` now includes the credit job in parentheses for each TMDB
  writer, for example `Suzanne Collins (Screenplay), Michael Arndt
  (Screenplay)`. A person listed for several jobs appears once with the most
  specific job (`Screenplay` before `Writer`, `Story`, `Author`). The OMDb
  fallback still returns plain names.
- New localized label property `#ShowTimes.OriginalTitleLabel` for the
  original title row, translated for the MediaPortal languages (for example
  `Originaltitel` in German, `Original title` in English).

## 1.5.16

- New property `#st_movie_originaltitle`: original title of the selected
  movie from TMDB (`original_title` from search and details). The OMDb
  fallback uses its `Title`, because OMDb has no separate original title.
  Empty while no metadata is loaded.

## 1.5.15

- New property `#st_movie_writer`: writers from the TMDB credits (`Writer`,
  `Screenplay`, `Story`, `Author`), comma separated and deduplicated up to six
  names; the OMDb fallback reads the `Writer` field.
- `#st_movie_releasedate` now uses the current culture's short date format
  (for example `18.11.2026` on a German system) instead of `yyyy-MM-dd`.
  `#st_releasedate` stays ISO for the Trailers plugin.
- New property `#showtimes_lastupdate` (time of the last schedule update,
  `--` while no schedule is loaded) and localized label
  `#ShowTimes.LastUpdateLabel`.

## 1.5.14

- New properties for the selected movie: `#st_movie_studio` (production
  companies, comma separated), `#st_movie_country` (production countries),
  `#st_movie_language` (spoken languages, `original_language` when the list is
  empty) and `#st_movie_releasedate` (release date, `yyyy-MM-dd`). Values come
  from the existing TMDB details call; the OMDb fallback fills them from
  `Production`, `Country`, `Language` and `Released`. All properties are empty
  while no metadata is loaded.
- OMDb fallback: `ReleaseDate` uses the `Released` field (`dd MMM yyyy` ->
  `yyyy-MM-dd`) and falls back to the year when the date cannot be parsed.

## 1.5.13

- Fixed `#st_movie_certification`: TMDB returns `release_dates.results` as an
  array (`iso_3166_1` / `release_dates`), so the previous object lookup never
  matched and the property stayed empty. The array form is parsed now, with
  theatrical releases preferred; the old object shape is kept as a fallback.
- Added `#st_item_index` (1-based position of the selected movie in the
  filtered list) and `#st_item_count` (visible entry count, same value as
  `#st_showtime_count`). `extras/DefaultWideHD` header shows `Filme: 1/10`.

## 1.5.12

- `#st_movie_certification`: age rating of the selected movie for the cinema
  country. TMDB `release_dates` is requested with the existing movie details
  call; German numeric values are shown as `FSK n`. The OMDb fallback reads
  the `Rated` field.
- `#ShowTimes.MoviesLabel` and `#ShowTimes.RatedLabel`: localized labels for
  skins. `#st_showtime_count` was already published and stays the visible
  entry count; the window init now also resets it to `0`.
- `extras/DefaultWideHD`: header line shows the entry count, details view
  shows the age rating next to the release date when available.
- Legacy details text lists the age rating after year and rating.

## 1.5.11

- Legacy list view: the plugin publishes `#facadeview.layout` at window load,
  so the `facadeview.list` skin conditions work from the first frame and the
  list background, poster and info labels are visible.
- `#ShowTimes.View` carries the localized name of the current facade layout
  for the Change view button; updated on every layout change.
- `#st_userrating` is a culture-neutral integer 0-10 (rounded TMDB rating)
  instead of the percent value, so the star imagelist fills correctly.
- Context menu: removed Box office info and Settings (the WinForms setup
  form does not work inside MediaPortal; settings stay in MediaPortal
  Configuration). Unused box-office handler on legacy button 4 removed.

## 1.5.10

- Legacy details view: the facade list is now hidden properly. The plugin
  sends the hide/show message to the facade control, which forwards it to the
  active layout; setting `Visible` alone only changed the skin conditions and
  left the list visible over the details block.
- Legacy thumbnail, filmstrip and coverflow layouts show the movie posters:
  the plugin resolves the TMDB posters of the listed movies one after the other
  in the background and sets them as the item thumbnail.

## 1.5.9

- Legacy facade skins start in the facade view again. Control 24 (poster) is
  no longer forced visible: old skins use `Control.IsVisible(24)` as their
  details view switch, so a permanently visible poster hid the facade view,
  its backgrounds and the hidden side menu, and the facade layouts could not
  be reached any more.
- OK on a facade item opens the old details view (controls 23, 24 and 40-43
  appear, the facade is hidden and focus moves to the detail buttons). Button
  40 (`ShowTimes`) and Back return to the facade.
- Buttons 42/43 step to the next/previous movie in the details view, button 41
  plays the trailer.
- Change view cycles List, SmallIcons, LargeIcons, Filmstrip and CoverFlow and
  skips layouts the skin does not provide.

## 1.5.8

- TMDB attribution notice added to the plugin description (IPlugin.Description,
  assembly description, MPE1 manifest and README).

## 1.5.2

- Runtime provider switch verified: API Cinéma 54 entries, Showtimes API 15
  entries in the x64 client.
- API Cinéma hides the `UNKNOWN` version marker in type labels.
- Documented the free-plan quotas (API Cinéma 100/week, Showtimes API
  200/week, 1 request/second, non-commercial).

## 1.5.1

- Legacy facade fix: control 24 stays visible without a poster, so old skins
  keep showing `#st_plot`, rating and the poster frame.
- Documented the legacy `Control.IsVisible(24)` dependency.

## 1.5.0

- API Cinéma live-tested: CinemaxX Potsdamer Platz, 3 days, 54 movies.
- Showtimes API live-tested: London West End, 6 days, 15 movies.
- Showtimes API: 1 request/second throttle, HTTP 429 retry, paginated film
  lookup.
- API Cinéma: prefer `bookingLink`, fall back to `bookingUrl`; neutral room
  labels.
- New live test scripts for both providers.

## 1.4.3

- OMDb live-tested after key activation: Fight Club (1999), IMDb id, rating,
  runtime, genres, director, cast, plot and poster.
- End-to-end fallback chain live-tested: no TMDB key -> OMDb -> Fanart.tv
  backdrop -> poster download.
- `Tests\run-omdb-live.ps1` and `Tests\run-metadata-live.ps1` added; keys are
  read from files outside the repository.

## 1.4.2

- Added `Tests\simulate-4k.py`: renders all four bundled skins at 3840x2160
  from the real XML and checks bounds and label collisions.
- Simulated 4K run: 4/4 skins PASS; outputs are generated PNGs.
- Documented that this is a geometry simulation, not a native MediaPortal 4K
  render; DPI note added.

## 1.4.1

- Fanart.tv accepts personal keys (`client_key`) and project keys (`api_key`);
  the client tries both.
- Live Fanart.tv test with a real key: poster, backdrop and IMDb id resolved
  for TMDB id 1300968.
- URL-builder tests for both key styles.

## 1.4.0

- Optional OMDb metadata fallback (title, year, rating, runtime, genres,
  director, cast, plot, poster) when TMDB is missing or fails.
- Optional Fanart.tv poster/backdrop fallback and gap filler by IMDb or TMDB id.
- New setup key fields for OMDb and Fanart.tv, DPAPI-protected.
- `#st_metadata_source` diagnostic property.
- Fixture tests for OMDb/Fanart parsing, direct image URLs and merge rules.
- `docs/SIGNING.md` and `docs/4K-VALIDATION.md` document the exact remaining
  user inputs.

## 1.3.0

- Configurable trailer playback: Browser (default) or OnlineVideos.
- OnlineVideos integration opens the YouTube trailer search for the current
  movie; direct video URLs play in the MediaPortal player.
- Defined fallback to the browser when OnlineVideos is missing.
- Tests for mode normalization, direct-URL detection and load parameters.
- Skin-matrix validation for DefaultWideHD, Backdrop, Apollo and Generic,
  including bounds, ids and diagnostic labels.
- Fullscreen 3440x1440 layout check; real 4K remains hardware-dependent.

## 1.2.1

- Cinema discovery through OpenStreetMap/Nominatim ("Find cinema").
- SerpApi API usage in setup and window (`#st_api_usage`).
- Diagnostics properties `#st_provider` and `#st_last_error`.
- Usage parser accepts `total_searches_left`, `plan_searches_left` and the
  legacy `searches_left` field.
- Tests for usage parsing and Nominatim parsing; live Nominatim and SerpApi
  account calls verified.

## 1.2.0

- Added API Cinéma provider (DE/FR/GB/US/AU/NL).
- Added Showtimes API provider (GB/IE/NL/BE/LU/US/CA).
- Per-cinema provider selection and provider-specific DPAPI keys.
- Provider-aware cache keys.
- Setup "Test cinema" button.
- Provider factory and parser helper tests; live use needs user keys.

## 1.1.0

- Provider abstraction (`IShowtimeProvider`) with SerpApi as default.
- Filters: today only, from now, favorites only.
- Favorites persist across restarts.
- TMDB watch providers/streaming info (`#st_streaming`).
- New skin properties `#st_filter`, `#st_movie_favorite`, `#st_showtime_total`.
- Provider-key migration and DPAPI storage.

## 1.0.1

- Fixed poster binding for custom skins: poster control must use id 55, not
  id 0 with a comment.
- Poster and fanart controls are hidden when no TMDB file is available.

## 1.0.0

- First full release.
- German/English localization for the main window labels, status texts and
  context menu.
- Trailer playback from the context menu and the remote Play action.
- `#ShowTimes.*` skin label properties.
- All 0.1.15 stability, cache, DPAPI, skin and documentation work included.

## 0.1.15 (prototype)

- Added cache maintenance: schedule and TMDB image files older than 30 days
  are removed when the window opens.
- In-flight schedule requests are invalidated when the window closes, so a
  late response cannot update a closed window.
- Added `docs/USER-GUIDE.md`, `docs/FAQ.md` and this changelog.
- Added a cache-maintenance test and CI step.

## 0.1.14 (prototype)

- Added an Apollo-specific new layout and installed it into the Apollo root and
  the Darkness/default/Fanart themes.
- Apollo list uses font10 and no scroll label.
- MPE1 now contains 9 files including the Apollo theme files.

## 0.1.13 (prototype)

- Added a skin-independent context menu on F9/MENU:
  Refresh, Select cinema, Setup, and legacy Change view / Box office info.
- Covered the Configuration `ShowPlugin()` path in the setup-form test.

## 0.1.12 (prototype)

- Added the editable location combo box with English place suggestions.
- Local country names are normalized on save (`Deutschland` -> `Germany`).
- The HTTP 400 location fallback remains as a safety net.

## 0.1.11 (prototype)

- Retry without `location` when SerpApi returns HTTP 400
  (`Unsupported ... location`).
- Set `#showtimes_nextupdate` to `--` on errors.
- Verified KINOPOLIS Main-Taunus / Deutschland: 3 days, 39 movies.

## 0.1.10 (prototype)

- Replaced `WebClient` with `HttpWebRequest` and a 20-second timeout.
- Added stale-cache fallback when a refresh fails.
- Added `ScheduleStore.TryLoadAny` and tests.

## 0.1.9 (prototype)

- DefaultWideHD/Backdrop list uses font11 for long titles.
- Next-update label moved under the detail pane.

## 0.1.8 (prototype)

- Day is part of the list row text (`Heute - Movie`) instead of a separate
  column.

## 0.1.7 (prototype)

- Added the on-disk schedule cache under `%TEMP%\ShowTimes\cache`.
- A fresh cache avoids a new SerpApi search after a client restart.

## 0.1.6 (prototype)

- Disabled the top bar in the new layout.
- Fixed list/detail desync by attaching selection handlers after the list is
  built.
- Cleared `#st_extra` and other old placeholders.
- Tested DefaultWideHD, Titan and Apollo.

## 0.1.5 (prototype)

- Fixed the MediaPortal Configuration NullReferenceException in the setup
  dialog.
- Added the null-settings construction test.

## 0.1.4 (prototype)

- Added TMDB runtime, genres, director and cast.
- Legacy facade poster, genre, theater, showtimes, plot and rating.
- Fixed duplicate TMDB lookups.

## 0.1.3 (prototype)

- DPAPI protection and plain-text migration for both API keys.

## 0.1.2 (prototype)

- Basic compatibility with old ShowTimes facade skins.

## 0.1.1 (prototype)

- Optional TMDB metadata: poster, fanart, overview and trailer.
- Verified manual refresh and cinema switching.

## 0.1.0 (prototype)

- First MP1 window plugin with SerpApi Google Showtimes.
- Setup dialog, schedule list, detail pane, cache and MPE1.
