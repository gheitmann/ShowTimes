# ShowTimes 0.1.15 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.14

- Added cache maintenance:
  - schedule JSON files older than 30 days are removed
  - TMDB image files older than 30 days are removed
  - leftover `*.tmp` files are removed
- In-flight schedule requests are invalidated when the window closes, so a
  late response cannot update a closed window.
- Added user documentation:
  - `docs/USER-GUIDE.md`
  - `docs/FAQ.md`
  - `docs/CHANGELOG.md`
- The ZIP now includes the `docs` folder.
- Added `Tests/run-cache-maintenance-test.ps1` and a CI step.

## Features

- MediaPortal 1 window plugin with the old ShowTimes window ID **7111992**
- Setup dialog for the SerpApi key, optional TMDB key, cinema list and refresh
  interval
- Google Showtimes result type through SerpApi
- Threaded fetch, in-memory and on-disk cache, refresh timer and retry/backoff
- Schedule list and detail pane with localized titles and showtime types
- Poster, fanart, overview, runtime, genres, director, cast and trailer
- DefaultWideHD, Backdrop, Apollo and generic skin layouts
- Compatibility path for old facade skins
- DPAPI-protected API keys
- Location selection menu and HTTP 400 location fallback
- Skin-independent context menu on F9/MENU

## Verification

- `ShowTimes.dll` 0.1.15.0, MSIL/AnyCPU
- Cache-maintenance test: old JSON/tmp removed, fresh file kept
- Setup form with settings, null settings and ShowPlugin path: PASS
- Context menu, cinema switching and refresh previously verified in the x64
  client
- Apollo/Darkness new layout previously verified in the x64 client
- KINOPOLIS Main-Taunus / Deutschland: 3 days, 39 movies
- SerpApi, TMDB, DPAPI and schedule-cache tests pass
- MPE1 install/uninstall isolated target: 9/9 files

## Limitations

- A real installation/upgrade round on a user machine is still pending.
- A custom Apollo theme folder would still need a manual copy.
- Some old facade layouts still overlap; per-skin polish may be needed.
- The old facade skin's own action group is replaced by the ShowTimes context
  menu.
- DPAPI is per Windows user.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.15.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
