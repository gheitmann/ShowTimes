# ShowTimes 1.5.15

Writer and last update properties, locale-aware release date.

## Added

- `#st_movie_writer`: writers of the selected movie from the TMDB credits
  (`Writer`, `Screenplay`, `Story`, `Author`), comma separated, duplicates
  removed, at most six names. The OMDb fallback reads the `Writer` field.
  Empty while no metadata is loaded.
- `#showtimes_lastupdate`: date and time of the last schedule update
  (`schedule.FetchedAt`), formatted with the current culture; `--` while no
  schedule is loaded. `#ShowTimes.LastUpdateLabel` is the matching localized
  label (`Letzte Aktualisierung` / `Last update`).

## Changed

- `#st_movie_releasedate` is formatted with the current culture's short date
  pattern instead of `yyyy-MM-dd` (for example `18.11.2026` on a German
  system, `11/18/2026` on an English one). `#st_releasedate` keeps the ISO
  date for the Trailers plugin.

TMDB and OMDb have no per-movie "last update" field, so the last schedule
update time is published for that value.

## Skin note

Hide the writer row with `!string.equals(#st_movie_writer,)` like the other
metadata rows. `#showtimes_lastupdate` can be shown together with
`#ShowTimes.LastUpdateLabel` next to the existing next-update line.

## Verification

- Compiled against the MediaPortal 1.39 assemblies.
- `TestTmdb`: fixture returns writer `Autor Test`; `Screenplay`/`Writer`
  entries for the same name are combined to `A, B` with `Story`.
- `TestMetadataFallbacks`: OMDb fixture returns
  `Suzanne Collins, Michael Arndt`.

## Assets

- `ShowTimes-1.5.15.mpe1` - installer package
- `ShowTimes-1.5.15-Prototype.zip` - portable files
- both with `.sha256` checksums
