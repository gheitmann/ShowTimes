# ShowTimes skinning

Window ID: **7111992**

| Control | Type | Purpose |
|---:|---|---|
| 50 | listcontrol | Movie/schedule list |
| 51 | label | Cinema header |
| 52 | textboxscrollup | Selected movie details and showtimes |
| 53 | label | Status/error line |
| 54 | label | Next update |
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

## Notes

- The window ID is the old MP1 ShowTimes window ID so existing menu entries and
  property-based skins can be reused.
- The prototype uses a `listcontrol`; the old ShowTimes skin used a facade.
  A skin can style the list and text box without changing the control IDs.
- DefaultWideHD is the primary layout. Backdrop and a generic fallback are
  included in the plugin repository, not in the Backdrop skin repository.

## Included layouts

- `Skins\DefaultWideHD\ShowTimesGUI.xml`
- `Skins\Backdrop\ShowTimesGUI.xml`
- `Skins\Generic\ShowTimesGUI.xml`
