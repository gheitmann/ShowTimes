# ShowTimes skinning

Window ID: **7111992**

| Control | Type | Purpose |
|---:|---|---|
| 50 | listcontrol | Movie/schedule list; row text is `Day - Movie` |
| 51 | label | Cinema header |
| 52 | textboxscrollup | Selected movie details and showtimes |
| 53 | label | Status/error line |
| 54 | label | Next update |
| 55 | image | TMDB poster (must use id 55, not id 0) |
| 56 | image | TMDB fanart background |
| 57 | image | Dark content panel behind list/details |
| 2 | button | Refresh |
| 3 | button | Previous cinema |
| 4 | button | Next cinema |
| 34 | textboxscrollup | Legacy detail textbox (old summary keeps `#st_plot`) |
| 24 | image | Legacy cover/poster fallback |
| 46 | fadelabel | Hidden legacy showtimes marker |

Control 50 may be a `listcontrol` (new layout) or a `facadeview` (old
ShowTimes layout). Both accept the same item list.

## Installation strategy

The MPE1 installs polished files for Backdrop, Titan and Apollo, per-skin
layouts for all 26 selectable MediaPortal 1.39 skins (scaled from the generic
layout to the skin reference resolution), and a generic fallback via
`GenericSkinFile` into every other installed skin. Stock files on DefaultWideHD,
LCARS, PureVisionHD 1080 and PureVisionHD 1080 XMAS 2026 are protected with
`NeverOverwrite`; aMPed imports `aMPed.settings.xml`.

## Properties

- `#st_theater`
- `#st_status`
- `#st_movie_title`
- `#st_moviedate`
- `#st_showtimes`
- `#st_movie_link`
- `#st_showtime_count`
- `#st_item_index`, `#st_item_count`
- `#showtimes_nextupdate`
- `#st_streaming`
- `#st_filter`
- `#st_movie_favorite`
- `#st_showtime_total`
- `#st_api_usage`
- `#st_last_error`
- `#st_provider`
- `#st_metadata_source`
- `#st_movie_poster`
- `#st_movie_fanart`
- `#st_movie_overview`
- `#st_movie_year`
- `#st_movie_rating`
- `#st_movie_certification`
- `#st_movie_studio`, `#st_movie_country`, `#st_movie_language`,
  `#st_movie_releasedate` (formatted with the current culture, e.g. `18.11.2026`
  on a German system), `#st_movie_writer`, `#st_movie_originaltitle`
- `#showtimes_lastupdate` (time of the last schedule update; `--` while no
  schedule is loaded), `#ShowTimes.LastUpdateLabel`
- `#st_tmdb_id`
- `#st_trailer`
- `#st_plot`
- `#st_rating`
- `#st_genre`, `#st_director`, `#st_starring`, `#st_runtime`,
  `#st_userrating`
- `#st_extra` (cleared placeholder used by some old skins)
- `#ShowTimes.Refresh`, `#ShowTimes.PreviousCinema`, `#ShowTimes.NextCinema`,
  `#ShowTimes.NextUpdateLabel`, `#ShowTimes.MoviesLabel`, `#ShowTimes.RatedLabel`,
  `#ShowTimes.OriginalTitleLabel` (localized UI labels)
- `#ShowTimes.View` (localized current facade layout name on legacy skins)

The poster and fanart properties contain local cached file paths, not remote
URLs. `#st_trailer` is a YouTube watch URL. `#st_streaming` lists TMDB watch
providers for the cinema country. `#st_filter` is a comma-separated description
of the active filters; `#st_movie_favorite` is `true` or `false`. `#st_provider`
is the active provider name, `#st_api_usage` the SerpApi quota summary,
`#st_last_error` the last fetch error and `#st_metadata_source` the metadata
source (`TMDB`, `OMDb`, `OMDb+Fanart`, ...). The poster and
fanart image controls are hidden when no TMDB file is available, so a
placeholder texture is not left visible.

Cinemas can use SerpApi, API Cinéma or Showtimes API; the skin is independent of
the provider.

## Navigation

- Left/right move focus between the list and the buttons/details.
- The Previous/Next cinema buttons change the cinema.
- The Refresh button, F3 or the remote record action force a new search.
- Channel up/down also switch cinemas.
- F9/MENU opens the ShowTimes context menu: Refresh, Select cinema, Play
  trailer and, on legacy skins, Change view. Plugin settings are in MediaPortal
  Configuration (Plugins -> ShowTimes -> Setup), not in the in-client menu.
- Remote Play opens the trailer when one is available.

## Notes

- The window ID is the old MP1 ShowTimes window ID so existing menu entries and
  property-based skins can be reused.
- The prototype uses a `listcontrol`; the old ShowTimes skin used a facade.
  A skin can style the list and text box without changing the control IDs.
- DefaultWideHD is the primary layout. Backdrop and a generic fallback are
  included in the plugin repository, not in the Backdrop skin repository.
- The new layouts set `<disabletopbar>yes</disabletopbar>` so the header is not
  covered by the standard top bar.
- The list uses label 1 for `Day - Movie`; label 2/3 are not required and can
  stay empty. This avoids a separate day column overlapping long titles.
- DefaultWideHD/Backdrop use `font11` for the list so long titles fit; the
  generic fallback keeps `font12`. The next-update label is placed under the
  detail pane (x=1220, width=620) to avoid the cinema buttons.
- Tested: DefaultWideHD (new layout), Titan (generic fallback), Apollo (new
  layout installed into the theme folders, plus the legacy facade path).
- Schedule data is cached in memory and in `%TEMP%\ShowTimes\cache`; skins do
  not need to handle that.
- The fanart image is drawn behind a dark panel so text stays readable on bright
  artwork. A skin may remove control 56/57 if it supplies its own backdrop.
- Old facade skins get a compatibility path: control 50 may be a `facadeview`,
  control 24 for the poster and control 46 as a hidden showtimes marker. The
  old Summary/Details tabs work through their `Control.HasFocus` conditions.
- Old skins use `Control.IsVisible(24)` as their details view switch, so
  control 24, the poster border (23) and the detail buttons (40-43) stay
  hidden until the details view is opened; the facade view is the start view.
  OK on a facade item opens the details view, button 40 (`ShowTimes`) and Back
  return to the facade. Buttons 42/43 step to the next/previous movie, button
  41 plays the trailer.
- Legacy marker controls (23, 24, 46, 47) must be direct children of
  `<window><controls>`. MediaPortal only reads `control` and `import` children
  at that level and ignores a nested `<controls>` element, so control 24 would
  not exist and the details view would show only the buttons.
- `extras/DefaultWideHD` contains the optional legacy facade layout for
  DefaultWideHD. It is not part of the MPE1 package.
- On legacy skins, button 2 cycles the facade layout (List, SmallIcons,
  LargeIcons, Filmstrip, CoverFlow; layouts the skin does not provide are
  skipped), button 3 opens the cinema selector. `#ShowTimes.View` carries the
  localized name of the current layout (for the button label), and the plugin
  publishes `#facadeview.layout` at window load so `facadeview.list` and the
  other layout conditions work from the first frame.
- `#st_userrating` is an integer 0-10 (rounded TMDB rating), the value
  MediaPortal's `imagelist` percentage expects (it multiplies by 10). The
  one-decimal value is in `#st_rating`.
- `#st_showtime_count` is the number of entries left in the list after the
  active filter; `#st_showtime_total` is the number of all entries in the
  schedule. `#st_item_index` is the 1-based position of the selected movie in
  the filtered list, `#st_item_count` equals `#st_showtime_count`; together
  they give a `1/10` counter per cinema list. `extras/DefaultWideHD` uses
  `#st_item_index/#st_showtime_count` in the header line.
- `#st_movie_certification` is the age rating of the selected movie for the
  cinema country: TMDB `release_dates` of the cinema's `gl` region (German
  numeric values are shown as `FSK n`), or OMDb `Rated` when the metadata came
  from OMDb. The property is empty when no rating is available.
- `#st_movie_studio`, `#st_movie_country`, `#st_movie_language` and
  `#st_movie_releasedate` describe the selected movie: production companies,
  production countries and spoken languages from TMDB (country and language
  names follow the cinema language; an empty spoken-language list falls back to
  `original_language`), and the release date as `yyyy-MM-dd`. The OMDb fallback
  fills them from `Production`, `Country`, `Language` and `Released`. All four
  are empty until metadata is loaded. Use `!string.equals(#st_movie_studio,)`
  and similar for row visibility. `#st_releasedate` is unchanged and stays
  compatible with the Trailers plugin.
- `#st_movie_originaltitle` is the original title of the selected movie from
  TMDB (`original_title`, also updated from the details call). The OMDb
  fallback uses its `Title`, because OMDb has no separate original title.
  Empty until metadata is loaded.
- `#st_movie_writer` is the list of writers from the TMDB credits (`Writer`,
  `Screenplay`, `Story`, `Author`), comma separated, at most six names. Each
  name carries its credit job in parentheses, for example
  `Suzanne Collins (Screenplay), Michael Arndt (Screenplay)`; a person listed
  for several jobs appears once with the most specific job
  (`Screenplay` before `Writer`, `Story`, `Author`). The OMDb fallback reads
  the `Writer` field and has no job information. Empty until metadata is
  loaded.
- `#ShowTimes.OriginalTitleLabel` is the localized caption for the original
  title row (`Originaltitel` in German, `Original title` in English and the
  MediaPortal languages). Use it next to `#st_movie_originaltitle` so the
  caption follows the MediaPortal language selection.

## Included layouts

- `Skins\DefaultWideHD\ShowTimesGUI.xml`
- `Skins\Backdrop\ShowTimesGUI.xml`
- `Skins\Apollo\ShowTimesGUI.xml` (also installed into the Darkness/default/Fanart themes)
- `Skins\Generic\ShowTimesGUI.xml`
