# ShowTimes 0.1.1 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.0

- Optional TMDB metadata: localized title, year, rating, overview, poster,
  fanart and YouTube trailer.
- Poster and fanart controls (55/56) plus a dark content panel (57) for
  readability on bright artwork.
- TMDB lookup and image download run on a worker thread and are cached.
- Manual refresh verified with F3 and the Refresh button; channel up/down also
  switch cinemas.
- Cinema switching, refresh and the setup dialog with both key fields verified
  in the running x64 client.
- New TMDB properties documented in `SKINNING.md`.
- TMDB parser, live lookup and poster-download tests.
- CI validates the skin XML and runs the SerpApi/TMDB parser fixtures.

## Features

- MediaPortal 1 window plugin with the old ShowTimes window ID **7111992**
- Setup dialog for the SerpApi key, optional TMDB key, cinema list and refresh
  interval
- Google Showtimes result type through SerpApi
- Threaded fetch, in-memory cache, refresh timer and retry/backoff
- Schedule list and detail pane with localized titles and showtime types
- Poster, fanart, overview and trailer in the detail pane
- Old `#st_*` properties populated, plus TMDB properties
- DefaultWideHD, Backdrop and generic skin layouts

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key. The free plan includes 250 searches/month; one search per
  cinema returns several days.
- Optional: a TMDB API key for poster, fanart and trailer. No key is required
  for the schedule itself.

## Verification

- `ShowTimes.dll` 0.1.1.0, MSIL/AnyCPU
- Plugin loaded in the x64 MediaPortal 1.39 client
- Window 7111992 opened; Berlin schedule loaded with 76 entries
- Next cinema button switched to Paris and loaded 71 entries
- F3 and the Refresh button each forced a new Berlin search and reloaded 76
  entries
- Setup dialog opened in the running client with SerpApi key, TMDB key, cinema
  fields and refresh interval
- SerpApi client live test: Berlin 4 days / 76 movies; fixture test passes
- TMDB client live test: id/year/rating/poster/backdrop/German trailer and
  poster download
- TMDB metadata rendered in the running client (poster, dimmed fanart,
  overview, year/rating, trailer link)
- MPE1 install into isolated target: 5/5 files, dependency True, installed
- MPE1 uninstall: DLL and skin file removed

## Limitations

- The old ShowTimes facade skins are not fully compatible with the new
  `listcontrol` layout.
- Both keys are stored as plain text in `MediaPortal.xml`; a release build
  should use DPAPI.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.1.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
