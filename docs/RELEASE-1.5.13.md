# ShowTimes 1.5.13

Fix for the age rating property and a per-list counter for the movie list.

## Fixed

- `#st_movie_certification` stayed empty because TMDB returns
  `release_dates.results` as an array of `{ iso_3166_1, release_dates[] }`
  objects, while the parser expected an object keyed by country code. The
  array form is parsed now; theatrical releases (type 2/3) are preferred, the
  first non-empty certification is the fallback. German numeric values are
  still shown as `FSK n`.
- The old object shape is still accepted, so older fixtures keep working.

## Added

- `#st_item_index`: 1-based position of the selected movie in the filtered
  list for the active cinema.
- `#st_item_count`: number of visible list entries (same value as
  `#st_showtime_count`).
- `extras/DefaultWideHD`: header line shows `Filme: <index>/<count>`, e.g.
  `Filme: 3/10`.

## Skin note

The certification property is plain display text for the cinema country
(`FSK 12`, `PG-13`, `R`, `12A`, ...). No length or country switch is needed in
the skin: use `!string.equals(#st_movie_certification,)` for visibility and a
fixed label width; the optional label `#ShowTimes.RatedLabel:` is neutral.

## Verification

- Compiled against the MediaPortal 1.39 assemblies without warnings.
- `TestTmdb` with the TMDB array fixture: DE returns `FSK 12`, US returns
  `PG-13`; legacy object fixture still returns `FSK 12`.
- Reflection probe on the built DLL: `Certification`, `FindCertification`,
  `#st_item_index` and `#st_item_count` present.

## Assets

- `ShowTimes-1.5.13.mpe1` - installer package
- `ShowTimes-1.5.13-Prototype.zip` - portable files
- both with `.sha256` checksums
