# ShowTimes 0.1.10 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.9

- HTTP requests in `SerpApiClient` and `TmdbClient` now use `HttpWebRequest`
  with a 20-second timeout instead of `WebClient`, which could wait for the
  default timeout when a request stalled.
- If a refresh fails and an older disk cache exists, the plugin now shows the
  cached schedule with `Cached data; refresh failed: ...` instead of an empty
  screen.
- `ScheduleStore.TryLoadAny` added for the stale fallback; `TryLoadFresh`
  still enforces the configured age.
- On legacy facade skins, the context-menu action is passed to the skin action
  menu instead of opening the setup dialog.
- Verified stale fallback with an invalid SerpApi key: `HTTP 401 Unauthorized`,
  then `using stale cache after error`, 76 entries shown.
- Live SerpApi and TMDB tests pass with the new request code.

## Features

- MediaPortal 1 window plugin with the old ShowTimes window ID **7111992**
- Setup dialog for the SerpApi key, optional TMDB key, cinema list and refresh
  interval
- Google Showtimes result type through SerpApi
- Threaded fetch, in-memory and on-disk cache, refresh timer and retry/backoff
- Schedule list and detail pane with localized titles and showtime types
- Poster, fanart, overview, runtime, genres, director, cast and trailer
- Old `#st_*` properties populated, plus TMDB properties
- DefaultWideHD, Backdrop and generic skin layouts
- Compatibility path for old facade skins
- DPAPI-protected API keys

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key. The free plan includes 250 searches/month; one search per
  cinema returns several days.
- Optional: a TMDB API key for poster, fanart, credits and trailer.

## Verification

- `ShowTimes.dll` 0.1.10.0, MSIL/AnyCPU
- Setup form construction with settings and with `null`: PASS
- DefaultWideHD and Backdrop layouts checked
- Berlin 76 entries; disk cache reused on the second start
- Invalid-key test: HTTP 401 then stale cache with 76 entries
- SerpApi live test: 4 days / 76 movies
- TMDB live test: metadata and poster download
- DPAPI and schedule-cache tests pass
- MPE1 install into isolated target: 5/5 files, dependency True, installed
- MPE1 uninstall: DLL and skin file removed
- CI validates skin XML and runs the SerpApi, TMDB, DPAPI and cache tests

## Limitations

- Some old facade layouts still overlap; per-skin polish may be needed.
- Apollo theme folders can override a generic file in the skin root.
- The legacy Change View / Show Theaters / Show Box Office buttons are wired,
  but not all were clicked through.
- DPAPI is per Windows user.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.10.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
