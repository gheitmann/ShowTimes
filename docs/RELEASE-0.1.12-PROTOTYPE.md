# ShowTimes 0.1.12 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.11

- The setup dialog now uses an editable **location combo box** with common
  SerpApi-supported English places (`Germany`, `Berlin, Germany`,
  `London, United Kingdom`, ...).
- Users can still type any other place; the list is a convenience, not a hard
  restriction.
- Common local country names are normalized on save:
  `Deutschland` -> `Germany`, `Frankreich` -> `France`,
  `Österreich` -> `Austria`, `Schweiz` -> `Switzerland`, and similar.
- The hint explains that local country names such as `Deutschland` are not
  supported by SerpApi.
- The HTTP 400 location fallback from 0.1.11 remains as a safety net.

## Verified

- Setup form rendered with the new combo box; current value `Deutschland` is
  shown and the list contains the English places.
- `KINOPOLIS Main-Taunus` with `Deutschland` still resolves through the
  fallback: 3 days, 39 movies.
- Existing SerpApi, TMDB, DPAPI, cache and setup-form tests pass.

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

Use `ShowTimes-0.1.12.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
