# ShowTimes 0.1.11 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Fix reported in the forum

`KINOPOLIS Main-Taunus` with `Location = Deutschland` produced:

```
Error HTTP 400 Bad Request
```

SerpApi answered:

```json
{ "error": "Unsupported `Deutschland` location - location parameter." }
```

The client now detects HTTP 400 responses whose body mentions `location` or
`unsupported` and retries the same query once **without** the location
parameter. The next-update property is also set to `--` on errors, so skins no
longer show the literal `#showtimes_nextupdate`.

## Verified

- Direct SerpApi test with `KINOPOLIS Main-Taunus` / `Deutschland`:
  retry without location, 3 days, 39 movies.
- x64 MediaPortal client with the same cinema: 39 entries, no error, real
  next-update time.
- Existing Berlin live test: 4 days, 76 movies.
- HTTP timeout, stale-cache, TMDB, DPAPI and setup-form tests still pass.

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

Use `ShowTimes-0.1.11.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
