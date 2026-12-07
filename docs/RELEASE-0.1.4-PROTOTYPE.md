# ShowTimes 0.1.4 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.3

- TMDB details now include runtime, localized genres, director and cast.
- Legacy metadata properties `#st_plot`, `#st_rating`, `#st_userrating`,
  `#st_runtime`, `#st_genre`, `#st_director` and `#st_starring` are populated.
- Old facade Summary/Details tabs now show plot and credits through their
  original focus conditions.
- Old facade poster, genre, theater and showtimes labels render the live data.
- Legacy buttons are mapped: Change View cycles the facade layout, Show Theaters
  opens a cinema selector, Show Box Office shows a notice.
- Fixed duplicate TMDB lookups: selection events triggered several concurrent
  requests and the last one could be dropped. Selection is now marshalled to
  the UI thread and one lookup per movie/language is allowed.
- TMDB lookup/apply logging moved to debug level.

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

- `ShowTimes.dll` 0.1.4.0, MSIL/AnyCPU
- Plugin loaded in the x64 MediaPortal 1.39 client
- Berlin schedule loaded with 76 entries
- F3 and the Refresh button each forced a new Berlin search and reloaded 76
  entries
- Next cinema button switched to Paris and loaded 71 entries
- Setup dialog opened in the running client
- SerpApi client live test: Berlin 4 days / 76 movies; fixture test passes
- TMDB client live test: id/year/rating/poster/backdrop/German trailer and
  poster download
- TMDB detail fixture: runtime, genres, director and cast
- TMDB metadata rendered in the running client
- Selection change from movie 0 to movie 1 issued exactly one TMDB request and
  applied the matching metadata
- Legacy facade skin loaded in the running client with facade list, poster,
  genre, theater, showtimes, plot and star rating
- DPAPI migration verified in the running client across two starts
- MPE1 install into isolated target: 5/5 files, dependency True, installed
- MPE1 uninstall: DLL and skin file removed
- CI validates skin XML and runs the SerpApi, TMDB and DPAPI tests

## Limitations

- Some old facade layouts still overlap; per-skin polish may be needed.
- The legacy Change View / Show Theaters / Show Box Office buttons are wired,
  but not all were clicked through in the x64 client.
- DPAPI is per Windows user. Copying `MediaPortal.xml` to another user or
  machine invalidates the stored keys; re-enter them in the setup dialog.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.4.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
