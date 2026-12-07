# ShowTimes 0.1.3 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.2

- SerpApi and TMDB keys are now protected with Windows DPAPI for the current
  user and stored with a `dpapi:` prefix.
- Existing plain-text keys are migrated on load and written back on the next
  normal MediaPortal settings save.
- Key round-trip, prefix, idempotence and plain-text passthrough are covered by
  `Tests/run-crypto-test.ps1` and CI.
- The migration was verified in the x64 client: plain-text keys became
  `dpapi:` values on normal exit, read back correctly on restart, and the
  Berlin schedule still loaded 76 entries.
- Removed a misleading early skin-control log line; the control probe now runs
  after the window is loaded.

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
- DPAPI-protected API keys

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key. The free plan includes 250 searches/month; one search per
  cinema returns several days.
- Optional: a TMDB API key for poster, fanart and trailer.

## Verification

- `ShowTimes.dll` 0.1.3.0, MSIL/AnyCPU
- Plugin loaded in the x64 MediaPortal 1.39 client
- Berlin schedule loaded with 76 entries
- Next cinema button switched to Paris and loaded 71 entries
- F3 and the Refresh button each forced a new Berlin search and reloaded 76
  entries
- Setup dialog opened in the running client with SerpApi key, TMDB key, cinema
  fields and refresh interval
- SerpApi client live test: Berlin 4 days / 76 movies; fixture test passes
- TMDB client live test: id/year/rating/poster/backdrop/German trailer and
  poster download
- TMDB metadata rendered in the running client
- Legacy facade skin loaded in the running client with live facade list, detail
  text and cover image
- DPAPI migration verified in the running client across two starts
- MPE1 install into isolated target: 5/5 files, dependency True, installed
- MPE1 uninstall: DLL and skin file removed
- CI validates skin XML and runs the SerpApi, TMDB and DPAPI tests

## Limitations

- The old facade tabs and Change View/Theaters/Box Office buttons are not
  remapped; old skins may need per-skin polish.
- DPAPI is per Windows user. Copying `MediaPortal.xml` to another user or
  machine invalidates the stored keys; re-enter them in the setup dialog.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.3.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
