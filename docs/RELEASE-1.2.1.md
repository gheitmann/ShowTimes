# ShowTimes 1.2.1

Follow-up to 1.2.0. Adds cinema discovery, API usage and diagnostics without
changing the existing provider, filter or skin behaviour.

## New features

- **Find cinema** in setup: searches OpenStreetMap/Nominatim, shows a result
  list and fills cinema name, SerpApi query and location.
- **SerpApi usage**: setup shows the remaining searches after a successful
  test; the window exposes `#st_api_usage`.
- **Diagnostics properties**: `#st_provider` and `#st_last_error`.
- Usage parser handles `total_searches_left`, `plan_searches_left` and the
  legacy `searches_left` key.

## Verified

- `ShowTimes.dll` 1.2.1.0, MSIL/AnyCPU.
- Live Nominatim lookup: `CinemaxX Berlin` + `Berlin, Germany` returned
  `CinemaxX | Berlin | Deutschland`.
- Live SerpApi account lookup: `Free Plan: 231/250 searches left`, usage 19.
- x64 client with a cached schedule shows `SerpApi (Google Showtimes)` and
  `Free Plan: 231/250 searches left` from `#st_provider` / `#st_api_usage`
  without triggering a new showtime search.
- Provider tests: factories, country mapping, day labels, error extraction,
  usage parsing and summary, Nominatim parsing.
- SerpApi, TMDB (fixture + live), DPAPI, schedule cache, cache maintenance and
  setup-form tests: PASS.
- MPE1: 9/9 files, isolated install and uninstall PASS.

## Limitations

- Nominatim discovery needs network access and uses its public usage policy.
  It finds places by name, not by the provider's cinema ID.
- API Cinéma and Showtimes API remain implemented but not live-tested here
  because no keys are available.
- `#st_api_usage` is SerpApi-only; other providers leave it empty.
- DPAPI is per Windows user.

## Install

Use `ShowTimes-1.2.1.mpe1` or the ZIP. Back up MediaPortal before installing.
