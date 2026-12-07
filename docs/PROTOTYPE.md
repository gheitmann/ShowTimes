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

## Not yet verified

- Opening the window interactively in the x64 client and using the setup form.
- Live fetch inside the MP client with a configured key.
- TMDB posters/fanart/trailers.
- MPE1 packaging and install/uninstall.
- Skin compatibility with the old ShowTimes facade skins.
- The SerpApi key is stored as plain text in `MediaPortal.xml` in this
  prototype. A release build should protect it with DPAPI or a credential
  store.
