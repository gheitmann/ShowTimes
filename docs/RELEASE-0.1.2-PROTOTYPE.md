# ShowTimes 0.1.2 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.1

- Basic compatibility with old ShowTimes facade skins.
- Control 50 now accepts a `listcontrol` or a legacy `facadeview`.
- Legacy id 34 detail textbox and id 24 cover image are used when the new
  detail/poster controls are absent.
- Legacy metadata properties `#st_plot` and `#st_rating` are populated from
  TMDB; `#st_genre`, `#st_director`, `#st_starring`, `#st_runtime` and
  `#st_userrating` are set to empty instead of showing literal property names.
- The old facade skin was loaded in the x64 client and rendered live Berlin
  data in the facade list, detail textbox and cover image.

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
- Compatibility path for old facade skins

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key. The free plan includes 250 searches/month; one search per
  cinema returns several days.
- Optional: a TMDB API key for poster, fanart and trailer. No key is required
  for the schedule itself.

## Verification

- `ShowTimes.dll` 0.1.2.0, MSIL/AnyCPU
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
- Legacy facade skin loaded in the running client with live facade list, detail
  text and cover image
- MPE1 install into isolated target: 5/5 files, dependency True, installed
- MPE1 uninstall: DLL and skin file removed
- CI validates skin XML and runs the SerpApi/TMDB parser fixtures

## Limitations

- The old facade tabs and Change View/Theaters/Box Office buttons are not
  remapped; old skins may need per-skin polish.
- Both keys are stored as plain text in `MediaPortal.xml`; a release build
  should use DPAPI.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.2.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
