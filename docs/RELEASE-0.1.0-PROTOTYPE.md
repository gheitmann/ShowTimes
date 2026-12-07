# ShowTimes 0.1.0 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Features

- MediaPortal 1 window plugin with the old ShowTimes window ID **7111992**
- Setup dialog for the SerpApi key, cinema list and refresh interval
- Google Showtimes result type through SerpApi
- Threaded fetch, in-memory cache, refresh timer and retry/backoff
- Schedule list and detail pane with localized titles and showtime types
- Old `#st_*` properties populated
- DefaultWideHD, Backdrop and generic skin layouts

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key. The free plan includes 250 searches/month; one search per
  cinema returns several days.

## Verification

- `ShowTimes.dll` 0.1.0.0, MSIL/AnyCPU
- Plugin loaded in the x64 MediaPortal 1.39 client
- Window 7111992 opened; Berlin schedule loaded with 76 entries
- Cinema switch to Paris loaded 71 entries
- Setup dialog opened in the running client
- SerpApi client live test: Berlin 4 days / 76 movies; fixture test passes
- MPE1 install into isolated target: 5/5 files, dependency True, installed
- MPE1 uninstall: DLL and skin file removed

## Limitations

- Manual refresh from the running client is not yet verified.
- TMDB posters/fanart/trailers are not included.
- The old ShowTimes facade skins are not fully compatible with the new
  `listcontrol` layout.
- The SerpApi key is stored as plain text in `MediaPortal.xml`; a release
  build should use DPAPI.
- SerpApi/Google coverage and day count vary by cinema and country.
- Google/SerpApi terms apply; no shared API key is provided.

## Install

Use `ShowTimes-0.1.0.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
