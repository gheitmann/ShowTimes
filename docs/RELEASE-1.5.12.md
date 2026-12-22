# ShowTimes 1.5.12

Entry count in the list header and age rating in the details view, requested
for DefaultWideHD.

## Added

- `#st_movie_certification`: age rating of the selected movie for the cinema
  country. TMDB `release_dates` is appended to the existing movie details
  request (no extra HTTP call) and the releases of the cinema's `gl` region
  are read; German numeric values are shown as `FSK n`. When the metadata
  comes from OMDb, the `Rated` field is used. The property is empty when the
  cinema country has no rating.
- `#ShowTimes.MoviesLabel` and `#ShowTimes.RatedLabel`: localized UI labels
  (German: "Filme", "Alterseinstufung"; English: "Movies", "Rated").
- `extras/DefaultWideHD`: the header line shows `Filme: <n>` with
  `#st_showtime_count` (visible list entries after the active filter), the
  details view shows the age rating next to the release date when available.
  The legacy details text lists the age rating after year and rating.

## Result

- `#st_showtime_count` itself was already published; the window init now also
  resets it to `0` so the label never shows a stale count on open.

## Verification

- Compiled against the MediaPortal 1.39 assemblies without warnings.
- `TestTmdb` fixture with `release_dates`: DE returns `FSK 12`, US returns
  `PG-13`; `TestMetadataFallbacks` OMDb fixture returns `PG-13`.
- Reflection probe on the built DLL: `Certification` property, `FindCertification`
  helper and the new property names are present.

## Assets

- `ShowTimes-1.5.12.mpe1` - installer package
- `ShowTimes-1.5.12-Prototype.zip` - portable files
- both with `.sha256` checksums
