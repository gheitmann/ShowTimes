# ShowTimes skinning

Window ID: **7111992**

| Control | Type | Purpose |
|---:|---|---|
| 50 | listcontrol | Movie/schedule list |
| 51 | label | Cinema header |
| 52 | textboxscrollup | Selected movie details and showtimes |
| 53 | label | Status/error line |
| 54 | label | Next update |
| 55 | image | TMDB poster |
| 56 | image | TMDB fanart background |
| 57 | image | Dark content panel behind list/details |
| 2 | button | Refresh |
| 3 | button | Previous cinema |
| 4 | button | Next cinema |

## Properties

- `#st_theater`
- `#st_status`
- `#st_movie_title`
- `#st_moviedate`
- `#st_showtimes`
- `#st_movie_link`
- `#st_showtime_count`
- `#showtimes_nextupdate`
- `#st_movie_poster`
- `#st_movie_fanart`
- `#st_movie_overview`
- `#st_movie_year`
- `#st_movie_rating`
- `#st_tmdb_id`
- `#st_trailer`

The poster and fanart properties contain local cached file paths, not remote
URLs. `#st_trailer` is a YouTube watch URL.

## Navigation

- Left/right move focus between the list and the buttons/details.
- The Previous/Next cinema buttons change the cinema.
- The Refresh button, F3 or the remote record action force a new search.
- Channel up/down also switch cinemas.

## Notes

- The window ID is the old MP1 ShowTimes window ID so existing menu entries and
  property-based skins can be reused.
- The prototype uses a `listcontrol`; the old ShowTimes skin used a facade.
  A skin can style the list and text box without changing the control IDs.
- DefaultWideHD is the primary layout. Backdrop and a generic fallback are
  included in the plugin repository, not in the Backdrop skin repository.
- The fanart image is drawn behind a dark panel so text stays readable on bright
  artwork. A skin may remove control 56/57 if it supplies its own backdrop.

## Included layouts

- `Skins\DefaultWideHD\ShowTimesGUI.xml`
- `Skins\Backdrop\ShowTimesGUI.xml`
- `Skins\Generic\ShowTimesGUI.xml`
