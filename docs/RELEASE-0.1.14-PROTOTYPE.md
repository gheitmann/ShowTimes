# ShowTimes 0.1.14 prototype

This is a **pre-release prototype**, not a stable replacement for the old
ShowTimes plugin.

## Changes since 0.1.13

- Added an Apollo-specific new layout (`Skins/Apollo/ShowTimesGUI.xml`).
- The MPE1 installs it into:
  - `%Skin%\Apollo\ShowTimesGUI.xml`
  - `%Skin%\Apollo\Themes\Darkness\ShowTimesGUI.xml`
  - `%Skin%\Apollo\Themes\default\ShowTimesGUI.xml`
  - `%Skin%\Apollo\Themes\Fanart\ShowTimesGUI.xml`
- This stops Apollo theme folders from forcing the old facade layout.
- Apollo list uses `font10` and `enableScrollLabel=no`, so long titles stay on
  one line without sideways scrolling.
- The generic fallback no longer targets Apollo, because Apollo now has its own
  layout.
- Verified in the x64 client with Apollo/Darkness: new list layout, poster,
  fanart, plot and showtimes; Berlin 70 entries from the disk cache.
- MPE1 now contains 9 files and installs/uninstalls the Apollo theme files.

## Features

- MediaPortal 1 window plugin with the old ShowTimes window ID **7111992**
- Setup dialog for the SerpApi key, optional TMDB key, cinema list and refresh
  interval
- Google Showtimes result type through SerpApi
- Threaded fetch, in-memory and on-disk cache, refresh timer and retry/backoff
- Schedule list and detail pane with localized titles and showtime types
- Poster, fanart, overview, runtime, genres, director, cast and trailer
- DefaultWideHD, Backdrop, Apollo and generic skin layouts
- Compatibility path for old facade skins
- DPAPI-protected API keys
- Location selection menu and HTTP 400 location fallback
- Skin-independent context menu on F9/MENU

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key. The free plan includes 250 searches/month; one search per
  cinema returns several days.
- Optional: a TMDB API key for poster, fanart, credits and trailer.

## Verification

- `ShowTimes.dll` 0.1.14.0, MSIL/AnyCPU
- Apollo/Darkness new layout loaded in the x64 client
- DefaultWideHD and Backdrop layouts previously checked
- Titan generic fallback previously checked
- Context menu: Refresh / Select cinema / Setup tested
- KINOPOLIS Main-Taunus / Deutschland: 3 days, 39 movies
- Setup form with settings, null settings and ShowPlugin path: PASS
- SerpApi, TMDB, DPAPI and cache tests pass
- MPE1 install/uninstall isolated target: 9/9 files, dependency True

## Limitations

- A custom Apollo theme folder would still need a manual copy.
- Some old facade layouts still overlap; per-skin polish may be needed.
- The old facade skin's own action group is replaced by the ShowTimes context
  menu.
- DPAPI is per Windows user.
- SerpApi/Google coverage and day count vary by cinema and country.
- TMDB coverage, language and artwork vary by movie and region.
- Google/SerpApi and TMDB terms apply; no shared API key is provided.
- This product uses the TMDB API but is not endorsed or certified by TMDB.

## Install

Use `ShowTimes-0.1.14.mpe1`. The ZIP is for manual installation and source
review. Back up your installation first; this is a prototype.
