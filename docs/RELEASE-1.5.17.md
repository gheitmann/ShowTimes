# ShowTimes 1.5.17

Writer credit jobs and localized original title label.

## Changed

- `#st_movie_writer` now adds the TMDB credit job to each name in
  parentheses: `Suzanne Collins (Screenplay), Michael Arndt (Screenplay)`.
  Comma separated, at most six names, one entry per person. A person listed for several jobs
  appears once with the most specific job (`Screenplay` before `Writer`,
  `Story`, `Author`). The OMDb fallback reads the `Writer` field and has no
  job information.

## Added

- `#ShowTimes.OriginalTitleLabel`: localized caption for the original title
  row, translated for the MediaPortal languages (`Originaltitel` in German,
  `Original title` in English, `Titre original` in French, and so on). The
  caption follows the MediaPortal language selection; unknown languages fall
  back to English.

## Skin note

Use `#ShowTimes.OriginalTitleLabel` next to `#st_movie_originaltitle` in the
metadata rows so the caption is localized, for example
`#ShowTimes.OriginalTitleLabel: #st_movie_originaltitle`. Hide the row with
`!string.equals(#st_movie_originaltitle,)`.

`#st_movie_studio` shows the production company names from TMDB. A value such
as `about:blank` is not an error: about:blank is a production company founded
by Francis Lawrence (The Hunger Games films).

## Verification

- Compiled against the MediaPortal 1.39 assemblies.
- `TestTmdb`: fixture returns writer `Autor Test (Writer)`; `Screenplay` and
  `Writer` entries for the same name collapse to `A (Screenplay)`, with `B
  (Story)`.
- `TestMetadataFallbacks`: OMDb fixture still returns
  `Suzanne Collins, Michael Arndt`.
- `TestLocalization`: label table resolves `de`, `en-GB`, `pt-BR`, `zh-CN`,
  `fr` and falls back to English for unknown cultures.

## Assets

- `ShowTimes-1.5.17.mpe1` - installer package
- `ShowTimes-1.5.17-Prototype.zip` - portable files
- both with `.sha256` checksums
