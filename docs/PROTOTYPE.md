# MP1 prototype status

Date: 2026-12-07

This is the first MP1 plugin prototype, not a release. It lives in its own
repository and does not add anything to the Backdrop skin repository.

## Implemented

- MP1 `GUIWindow` plugin with window ID **7111992** (the old ShowTimes ID).
- `ISetupForm` setup dialog for the SerpApi key, cinema list and refresh
  interval.
- `SerpApiClient` using the verified Google Showtimes result type.
- Threaded fetch with a timer-based UI update; no network call on the render
  thread.
- In-memory cache per cinema, valid for the configured refresh interval, plus
  a refresh timer; manual refresh forces a new search.
- Retry/backoff for `Checking browser...`, HTTP 429 and 5xx responses.
- `listcontrol` schedule with day, movie and showtime columns.
- Detail pane with showtime types and times.
- Old property names are populated: `#st_movie_title`, `#st_moviedate`,
  `#st_showtimes`, `#st_movie_link`, `#st_theater`, `#st_showtime_count`,
  `#showtimes_nextupdate`.
- DefaultWideHD, Backdrop and generic skin layouts.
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
  API key field, refresh interval and Save/Cancel buttons render correctly.
- Cinema switch in the running client: the right key changed from Berlin to
  Paris and loaded 71 entries.
- MPE1 `ShowTimes-0.1.0.mpe1`: structurally verified (5 files, 5 unique,
  AnyCPU, MediaPortal 1.39 dependency) and installed into an isolated target
  with `installable=5`, `dependency=True`, `installed`; the generic fallback
  was copied to the other skins.
- MPE1 uninstall: the isolated target reports the DLL removed and
  `skin\DefaultWideHD\ShowTimesGUI.xml` removed.

## Not yet verified

- Manual refresh from the running client.
- TMDB posters/fanart/trailers.
- Skin compatibility with the old ShowTimes facade skins.
- The SerpApi key is stored as plain text in `MediaPortal.xml` in this
  prototype. A release build should protect it with DPAPI or a credential
  store.
