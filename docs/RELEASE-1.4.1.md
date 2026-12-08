# ShowTimes 1.4.1

Small follow-up to 1.4.0: Fanart.tv authentication now supports both key
styles, and the client was live-tested with a real key.

## Changes

- Fanart.tv requests try `api_key` (project key) first and fall back to
  `client_key` (personal key).
- Live test against `webservice.fanart.tv/v3/movies/1300968`:
  - 10 posters and 2 backgrounds returned,
  - poster and backdrop selected,
  - IMDb id `tt32558705` filled.
- URL-builder tests cover both parameter styles.

## Verified

- `ShowTimes.dll` 1.4.1.0, MSIL/AnyCPU.
- `Tests\run-metadata-test.ps1`: 26 checks PASS.
- Live Fanart.tv lookup: `changed=True`, poster + backdrop + IMDb id.
- Existing SerpApi, TMDB, DPAPI, cache, provider, setup, trailer and
  skin-matrix tests PASS.
- MPE1: 9/9 files, isolated install and uninstall PASS.

## Limitations

- OMDb is still fixture-tested only; no OMDb key was available.
- The test key is not part of the repository or release; each user enters
  their own key in the setup.
- Real 4K and MPEI signing remain blocked on user hardware/certificate; see
  `docs/4K-VALIDATION.md` and `docs/SIGNING.md`.

## Install

Use `ShowTimes-1.4.1.mpe1` or the ZIP. Back up MediaPortal before installing.
