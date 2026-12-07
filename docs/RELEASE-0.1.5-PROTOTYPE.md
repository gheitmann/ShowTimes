# ShowTimes 0.1.5 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Fix

The MediaPortal Configuration crash reported in the forum is fixed:

```
System.NullReferenceException
at ShowTimes.ShowTimesSetupForm..ctor(ShowTimesSettings settings)
at ShowTimes.ShowTimesWindow.ShowPlugin()
```

Configuration calls the plugin setup without a loaded window, so the window's
`settings` field was still `null`. The setup path now loads the settings first,
and the setup form itself also accepts `null` and creates defaults.

## Changes since 0.1.4

- `ShowTimesSetupForm` handles `null` settings.
- `ShowTimesWindow.ShowSetup` loads settings when the window was never loaded
  and only starts a refresh when a window control is bound.
- New `Tests/run-setup-form-test.ps1` constructs the form with settings and
  with `null`, covering the reported stack.
- `ShowPlugin` from Configuration no longer throws the NullReferenceException.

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

- `ShowTimes.dll` 0.1.5.0, MSIL/AnyCPU
- Setup form construction with settings: PASS
- Setup form construction with `null` settings: PASS
- Plugin loaded in the x64 MediaPortal 1.39 client
- Berlin schedule loaded with 76 entries
- F3 and the Refresh button refresh; Next cinema switches Berlin -> Paris
- SerpApi and TMDB fixture/live tests pass
- DPAPI migration verified across two starts
- MPE1 install into isolated target: 5/5 files, dependency True, installed
- MPE1 uninstall: DLL and skin file removed
- CI validates skin XML and runs the SerpApi, TMDB and DPAPI tests

## Limitations

- The full Configuration dialog was not re-run interactively in this
  environment; the exact failing constructor path is covered by the test.
- Some old facade layouts still overlap; per-skin polish may be needed.
- DPAPI is per Windows user. Copying `MediaPortal.xml` to another user or
  machine invalidates the stored keys; re-enter them in the setup dialog.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.5.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
