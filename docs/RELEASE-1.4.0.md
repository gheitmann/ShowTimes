# ShowTimes 1.4.0

Adds optional OMDb and Fanart.tv metadata fallbacks. TMDB remains the primary
source; the fallbacks only run when needed and only if a key is configured.

## Metadata order

1. **TMDB** (if key) – localized metadata, credits, streaming, trailer, images.
2. **OMDb** (if key and TMDB had no result) – title, year, IMDb rating, runtime,
   genres, director, cast, plot and poster. No trailer.
3. **Fanart.tv** (if key) – fills missing poster/backdrop, using the IMDb id
   when available, otherwise the TMDB id. Also supplements TMDB when only one
   image is missing.

The active source is exposed as `#st_metadata_source` (`TMDB`, `OMDb`,
`OMDb+Fanart`, `TMDB+Fanart`).

## Setup

New optional password fields: **OMDb key** and **Fanart.tv key**. Both are
stored with Windows DPAPI like the existing keys and migrated from plain text
on load.

## Verified

- `ShowTimes.dll` 1.4.0.0, MSIL/AnyCPU.
- `Tests\run-metadata-test.ps1`: 24 checks PASS – OMDb fields, year range,
  runtime, rating, error response, direct poster URL, Fanart language
  preference, merge rules and empty input.
- Existing SerpApi, TMDB (fixture + live), DPAPI, cache, provider, setup,
  trailer and skin-matrix tests PASS.
- Setup dialog renders the two new key fields and the trailer selector without
  overlap.
- MPE1: 9/9 files, isolated install and uninstall PASS.

## Limitations

- OMDb and Fanart.tv are **not live-tested** here because no keys are
  available. Their parsers and merge behaviour are fixture-tested.
- OMDb only returns English text; it has no trailer, streaming or localized
  overview.
- Fanart.tv image selection prefers English, then neutral artwork.
- API Cinéma and Showtimes API remain live-untested without user keys.
- Real 4K and MPEI signing need user-provided hardware/certificate; see
  `docs/4K-VALIDATION.md` and `docs/SIGNING.md`.

## Install

Use `ShowTimes-1.4.0.mpe1` or the ZIP. Back up MediaPortal before installing.
