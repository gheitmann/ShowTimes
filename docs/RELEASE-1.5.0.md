# ShowTimes 1.5.0

Live verification of the two remaining showtime providers. With this release
all three providers are tested against their real APIs.

## API Cinéma

Live test with `CinemaxX Potsdamer Platz`, Berlin:

```text
error=
days=3
movies=54
cinema=CinemaxX Potsdamer Platz
day=2026-12-08 label=Heute movies=27
  Asterix und das Königreich Nubien | DUB 2D - Kino 01:14:00 | ...
```

Changes:

- uses `bookingLink` first and falls back to `bookingUrl`;
- neutral room label (`DUB 2D - Kino 01`) instead of a German-only separator.

## Showtimes API

Live test with `London West End`, GB:

```text
error=
days=6
movies=15
day=2026-12-08 label=Heute movies=2
  The Hunger Games: Sunrise on the Reaping | Standard - 1:14:00 | ...
```

Changes:

- enforces the Free plan's one request per second with a shared throttle;
- retries HTTP 429 using `Retry-After` (up to three attempts);
- follows `meta.next_cursor` when loading films, so titles are not lost on
  larger programmes.

## New test tools

- `Tests\run-api-cinema-live.ps1 -KeyFile <file> [-CinemaName ...]`
- `Tests\run-showtimes-api-live.ps1 -KeyFile <file> [-CinemaName ...]`

Keys are read from files outside the repository. No key is committed.

## Verified

- `ShowTimes.dll` 1.5.0.0, MSIL/AnyCPU.
- API Cinéma live: PASS (3 days, 54 movies).
- Showtimes API live: PASS (6 days, 15 movies).
- Provider fixture tests, OMDb/Fanart live chain, SerpApi, TMDB, DPAPI, cache,
  setup, trailer, skin matrix and 4K simulation: PASS.
- MPE1: 9/9 files, isolated install and uninstall PASS.

## Scope decisions

- Trakt is dropped; TMDB already covers metadata and streaming.
- Native 4K/DPI and MPEI signing are not blockers for this release. The 4K
  simulation is in 1.4.2 and the required inputs are documented in
  `docs/4K-VALIDATION.md` and `docs/SIGNING.md`.

## Install

Use `ShowTimes-1.5.0.mpe1` or the ZIP. Back up MediaPortal before installing.
