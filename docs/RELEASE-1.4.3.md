# ShowTimes 1.4.3

Live verification of the OMDb and Fanart.tv metadata fallbacks. No runtime
behaviour changed.

## Live tests

OMDb (`Fight Club`, no TMDB key):

```text
PASS: OMDb Fight Club (1999)
imdb=tt0137523
rating=8,8
runtime=139
genres=Crime, Drama, Thriller
director=David Fincher
cast=Brad Pitt, Edward Norton, Meat Loaf
```

End-to-end fallback chain:

```text
tmdb-without-key=null
PASS: OMDb Fight Club (1999)
fanart-changed=True
fanart-backdrop=https://assets.fanart.tv/.../fight-club-...jpg
poster-file=...\ShowTimes\tmdb\....jpg
poster-bytes=37776
PASS: MetadataLive
```

## New test tools

- `Tests\run-omdb-live.ps1 -KeyFile <file> [-Title ...]`
- `Tests\run-metadata-live.ps1 -OmdbKeyFile <file> -FanartKeyFile <file>`

Both read keys from files outside the repository. No key is committed.

## Verified

- `ShowTimes.dll` 1.4.3.0, MSIL/AnyCPU.
- Fixture tests: 26/26 PASS.
- OMDb live: PASS.
- OMDb -> Fanart -> poster download: PASS.
- Existing SerpApi, TMDB, DPAPI, cache, provider, setup, trailer, skin-matrix
  and 4K-simulation checks PASS.
- MPE1: 9/9 files, isolated install and uninstall PASS.

## Remaining

- Real 4K display / high-DPI sign-off (simulation is in 1.4.2).
- MPEI signing and online update: certificate and feed URL needed.
- API Cinéma and Showtimes API live tests: keys needed.
- Trakt: OAuth decision needed.

## Install

Use `ShowTimes-1.4.3.mpe1` or the ZIP. Back up MediaPortal before installing.
