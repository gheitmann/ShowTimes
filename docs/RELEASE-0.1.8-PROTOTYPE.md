# ShowTimes 0.1.8 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.7

- Layout fix: the separate right-aligned `Heute` column overlapped long movie
  titles in the list.
- The localized day is now part of the row text (`Heute - Movie`), so every
  row stays on one line and long titles no longer collide with a day column.
- Label 2/3 are no longer required for the new layouts.
- Verified visually in the Backdrop layout; the selected row, details pane,
  poster, fanart, plot and showtimes remain in sync.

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

- `ShowTimes.dll` 0.1.8.0, MSIL/AnyCPU
- Setup form construction with settings and with `null`: PASS
- DefaultWideHD, Titan and Apollo/Darkness loaded in the x64 client
- Backdrop layout checked after the list-row change
- Berlin 76 entries; disk cache reused on the second start
- SerpApi, TMDB, DPAPI and schedule-cache tests pass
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

Use `ShowTimes-0.1.8.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
