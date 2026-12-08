# ShowTimes 1.5.2

Small polish after the provider smoke test. No provider behaviour changed.

## Fixes / polish

- API Cinéma no longer shows `UNKNOWN` as a version prefix in the showtime
  type; the room/format label starts with the format.
- Documented the free-plan limits:
  - API Cinéma Free: 100 requests/week, non-commercial.
  - Showtimes API Free: 200 requests/week, 1 request/second, non-commercial.
  - Keep the refresh interval at 12 hours or more when several cinemas use one
    free key.

## Runtime provider smoke test

- API Cinéma: `loading Berlin - CinemaxX Potsdamer Platz via API Cinéma`,
  54 entries, no error.
- Showtimes API: `loading Berlin - London West End via Showtimes API`,
  15 entries, no error.

The header label in the test was still the configured label “Berlin”; the
cinema name itself was correct.

## Verified

- `ShowTimes.dll` 1.5.2.0, MSIL/AnyCPU.
- Provider, metadata, cache, setup, trailer, skin-matrix and 4K-simulation
  tests PASS.
- MPE1: 9/9 files, isolated install and uninstall PASS.

## Install

Use `ShowTimes-1.5.2.mpe1` or the ZIP. Back up MediaPortal before installing.
