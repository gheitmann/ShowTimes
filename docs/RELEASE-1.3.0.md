# ShowTimes 1.3.0

Adds configurable trailer playback with optional OnlineVideos integration and
finishes the skin-matrix validation for the bundled layouts.

## New features

- **Trailer playback** setting:
  - **Browser** (default) opens the TMDB YouTube URL.
  - **OnlineVideos** activates the installed OnlineVideos plugin with a YouTube
    search for the current movie trailer; the selected trailer plays inside
    MediaPortal.
  - Direct video URLs (`.mp4`, `.m3u8`, `.mkv`, ...) play in the MediaPortal
    player.
  - Without OnlineVideos the plugin shows a notice and opens the browser.
- Setup dialog shows the trailer playback choice; the value is stored as
  `trailerPlayer` in `MediaPortal.xml`.
- OnlineVideos is optional and detected at runtime; ShowTimes has no build-time
  dependency on it.

## Skin matrix

- `Tests\run-skin-matrix.ps1` validates DefaultWideHD, Backdrop, Apollo and the
  generic fallback: valid XML, window id 7111992, required control ids, unique
  ids, 1920x1080 bounds and the `#st_provider` / `#st_api_usage` labels.
- Fullscreen at 3440x1440 and 1080p windowed rendered the Backdrop layout
  without overlap.

## Verified

- `ShowTimes.dll` 1.3.0.0, MSIL/AnyCPU.
- x64 client: context menu "Play trailer" in OnlineVideos mode logged
  `opening OnlineVideos trailer search: Die Tribute von Panem: Sunrise on the
  Reaping trailer`, switched to OnlineVideos and displayed YouTube trailer
  results.
- `Tests\run-trailer-test.ps1`: 14 checks PASS (modes, direct URLs, load
  parameter, missing-installation detection).
- `Tests\run-skin-matrix.ps1`: 4 layouts PASS, 17 controls each.
- Existing SerpApi, TMDB, DPAPI, schedule cache, cache maintenance, provider
  and setup-form tests PASS.
- MPE1: 9/9 files, isolated install and uninstall PASS.

## Limitations

- OnlineVideos integration opens the YouTube trailer search; the user selects
  the trailer. Automatic playback of the exact TMDB video requires the
  OnlineVideos internals and is not used.
- No real 4K display was available. The current display is 3440x1440 and
  MediaPortal clamps windowed mode to about 1080p.
- API Cinéma and Showtimes API remain live-untested without user keys.
- DPAPI is per Windows user.

## Install

Use `ShowTimes-1.3.0.mpe1` or the ZIP. Back up MediaPortal before installing.
