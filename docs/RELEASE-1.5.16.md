# ShowTimes 1.5.16

Original title property.

## Added

- `#st_movie_originaltitle`: original title of the selected movie from TMDB
  (`original_title`, taken from the search result and refreshed from the
  details call). The OMDb fallback uses its `Title`, because OMDb has no
  separate original title field. Empty while no metadata is loaded.

## Skin note

Hide the row with `!string.equals(#st_movie_originaltitle,)` like the other
metadata rows.

## Verification

- Compiled against the MediaPortal 1.39 assemblies.
- `TestTmdb`: search fixture returns `The Hunger Games: Sunrise on the
  Reaping`; details response updates the original title.
- `TestMetadataFallbacks`: OMDb fixture uses its `Title` as original title.

## Assets

- `ShowTimes-1.5.16.mpe1` - installer package
- `ShowTimes-1.5.16-Prototype.zip` - portable files
- both with `.sha256` checksums
