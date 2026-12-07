# ShowTimes 1.0.0

ShowTimes is a clean-room MediaPortal 1 cinema showtimes plugin using the
SerpApi Google Showtimes result type and optional TMDB metadata.

## Features

- MediaPortal 1 window plugin with the old ShowTimes window ID **7111992**
- Setup dialog for the SerpApi key, optional TMDB key, cinema list and refresh
  interval
- Google Showtimes result type through SerpApi
- Threaded fetch, in-memory and on-disk cache, refresh timer and retry/backoff
- Schedule list and detail pane with localized titles and showtime types
- Poster, fanart, overview, runtime, genres, director, cast and trailer
- German/English localization for the main labels, status texts and context
  menu
- Trailer playback from the context menu and the remote Play action
- DefaultWideHD, Backdrop, Apollo and generic skin layouts
- Apollo layouts installed into the Darkness/default/Fanart themes
- Compatibility path for old facade skins
- DPAPI-protected API keys
- Location selection menu and HTTP 400 location fallback
- Skin-independent context menu on F9/MENU
- User guide, FAQ and changelog

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key. The free plan includes 250 searches/month; one search per
  cinema returns several days.
- Optional: a TMDB API key for poster, fanart, credits and trailer.

No API key is included. Each user needs their own keys.

## Verification

- `ShowTimes.dll` 1.0.0.0, MSIL/AnyCPU
- x64 MediaPortal 1.39 client: window 7111992, Berlin schedule, cinema switch,
  refresh, context menu, German/English labels and trailer action
- DefaultWideHD, Backdrop, Titan and Apollo layouts
- SerpApi live test: Berlin 4 days / 76 movies
- KINOPOLIS Main-Taunus / Deutschland: 3 days / 39 movies
- TMDB live test: metadata, poster and trailer
- DPAPI migration, cache maintenance, stale-cache fallback and setup-form
  tests
- MPE1 install/uninstall isolated target: 9/9 files

## Known limitations

- A real installation/upgrade round on a user machine is still recommended.
- A custom Apollo theme folder would need a manual copy.
- Some old facade layouts still overlap; per-skin polish may be needed.
- The old facade skin's own action group is replaced by the ShowTimes context
  menu.
- DPAPI is per Windows user. Re-enter keys after moving the configuration to
  another user or machine.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-1.0.0.mpe1`. The ZIP is for manual installation and source
review. Back up your MediaPortal installation before installing.
