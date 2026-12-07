# ShowTimes 0.1.6 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.5

- DefaultWideHD: the standard top bar is disabled in the new layout, so the
  header and status line are no longer covered.
- Fixed list/detail desync: selection handlers are attached after the schedule
  is built, so a queued add event cannot move the detail pane away from the
  highlighted row.
- Cleared the old `#st_extra` property instead of showing the literal text in
  some legacy skins.
- Multi-skin verification:
  - DefaultWideHD new layout: header, status, selection, poster, fanart, plot
    and trailer.
  - Titan generic fallback: same data and poster.
  - Apollo/Darkness installed legacy theme: facade list, poster, menu, stars,
    plot, runtime, genre and cast through the compatibility path.

## Features

- MediaPortal 1 window plugin with the old ShowTimes window ID **7111992**
- Setup dialog for the SerpApi key, optional TMDB key, cinema list and refresh
  interval
- Google Showtimes result type through SerpApi
- Threaded fetch, in-memory cache, refresh timer and retry/backoff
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

- `ShowTimes.dll` 0.1.6.0, MSIL/AnyCPU
- Setup form construction with settings and with `null`: PASS
- DefaultWideHD: new layout loaded in the x64 client, Berlin 76 entries
- Titan: generic fallback loaded in the x64 client, Berlin 76 entries
- Apollo/Darkness: installed legacy theme loaded in the x64 client
- Selection change issues exactly one TMDB request and applies matching data
- SerpApi, TMDB and DPAPI tests pass
- MPE1 install into isolated target: 5/5 files, dependency True, installed
- MPE1 uninstall: DLL and skin file removed
- CI validates skin XML and runs the SerpApi, TMDB and DPAPI tests

## Limitations

- Some old facade layouts still overlap; per-skin polish may be needed.
- Apollo theme folders can override a generic file in the skin root. The
  installed legacy theme works, but no theme-specific new layout is shipped.
- The legacy Change View / Show Theaters / Show Box Office buttons are wired,
  but not all were clicked through.
- DPAPI is per Windows user.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.6.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
