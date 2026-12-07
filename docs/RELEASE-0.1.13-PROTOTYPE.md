# ShowTimes 0.1.13 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.12

- Added a ShowTimes context menu on F9/MENU:
  - Refresh
  - Select cinema
  - Setup
  - On legacy skins: Change view and Box office info
- This replaces the old facade action menu, which was not reachable through
  the legacy skin's action group in the test client.
- The menu is skin-independent and works with the new list layout and old
  facade layouts.
- Verified in the x64 client:
  - F9 opened Refresh / Select cinema / Setup.
  - Select cinema loaded Paris (71 entries).
  - Refresh reloaded Berlin.
- The Configuration `ShowPlugin()` path is now covered by
  `Tests/run-setup-form-test.ps1` as well.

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
- Location selection menu and HTTP 400 location fallback

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key. The free plan includes 250 searches/month; one search per
  cinema returns several days.
- Optional: a TMDB API key for poster, fanart, credits and trailer.

## Verification

- `ShowTimes.dll` 0.1.13.0, MSIL/AnyCPU
- Context menu: Refresh, Select cinema and Setup rendered and used in the
  x64 client
- Select cinema: Berlin -> Paris, 71 entries
- Refresh: reloaded Berlin
- Setup form with settings, null settings and ShowPlugin path: PASS
- KINOPOLIS Main-Taunus / Deutschland: 3 days, 39 movies
- SerpApi, TMDB, DPAPI and cache tests pass
- MPE1 install/uninstall isolated target: 5/5 files

## Limitations

- The old facade skin's own Change View / Show Theaters / Show Box Office
  buttons remain unreachable through its action group; the context menu
  provides the equivalent actions.
- Some old facade layouts still overlap; per-skin polish may be needed.
- Apollo theme folders can override a generic file in the skin root.
- DPAPI is per Windows user.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.13.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
