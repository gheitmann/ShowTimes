# ShowTimes 1.5.14

Additional movie metadata for the selected movie: studio, country, language
and release date.

## Added

- `#st_movie_studio`: production companies from TMDB
  `production_companies`, comma separated (for example
  `Beispiel Studios, Zweite Film GmbH`).
- `#st_movie_country`: production countries from TMDB
  `production_countries` in the active language.
- `#st_movie_language`: spoken languages from TMDB `spoken_languages`; when the
  list is empty the `original_language` code is used.
- `#st_movie_releasedate`: the movie release date (`yyyy-MM-dd`), independent
  of `#st_releasedate`, which still carries the schedule day before metadata
  is loaded (used by the Trailers plugin).
- The OMDb fallback fills the same properties from `Production`, `Country`,
  `Language`; its `ReleaseDate` now uses the `Released` field (`yyyy-MM-dd`)
  instead of the year when the date parses.

All four properties are empty until metadata is loaded and are cleared when
another movie is selected. No new API call is needed: the fields come with the
existing `/movie/{id}` details request.

## Skin note

Labels use the same pattern as `#st_movie_certification`: hide the row with
`!string.equals(#st_movie_studio,)` and similar when a movie has no value.
`#st_movie_releasedate` is an ISO date (`2026-11-18`); `#st_movie_year` stays
the year only.

## Verification

- Compiled against the MediaPortal 1.39 assemblies without new warnings.
- `TestTmdb`: fixture returns `Beispiel Studios, Zweite Film GmbH`,
  `Vereinigte Staaten`, `English, Deutsch`, `2026-11-18`; empty
  `spoken_languages` falls back to `original_language`; empty production lists
  stay empty.
- `TestMetadataFallbacks`: OMDb fixture returns `Lionsgate`,
  `United States`, `English`, `2026-11-20`.

## Assets

- `ShowTimes-1.5.14.mpe1` - installer package
- `ShowTimes-1.5.14-Prototype.zip` - portable files
- both with `.sha256` checksums
