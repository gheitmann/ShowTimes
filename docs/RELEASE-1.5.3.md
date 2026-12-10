# ShowTimes 1.5.3

Two points from catavolt: the trailer should be played by MediaPortal's
Trailers plugin, and his reworked PureVisionHD layout should be shipped.

## Trailer via the Trailers plugin

A trailer used to open in the external browser (or in OnlineVideos).

The Trailers plugin (window 1189) reads the selected movie from the plugin it
was started in. Its `ShowTimesHandler` expects:

| Property | Meaning |
| --- | --- |
| `#st_title` | movie title |
| `#selecteditem` | list item label |
| `#st_releasedate` | release date (the year is taken from it) |
| `#st_imdb` | IMDb id (9 characters) |
| `#st_tmdb` | TMDb id |
| `#st_poster` | poster file |
| `#st_plot` | overview |

ShowTimes now publishes all of them. `#st_title` and `#st_releasedate` come from
the schedule entry immediately, so the plugin has data before TMDb answers;
TMDb then refines title, release date, TMDb/IMDb id and poster.

The plugin reacts to clicks on its own trailer buttons (ids 11899-11901) in a
supported window. ShowTimes sends exactly that click:

- new trailer player mode `trailers`, default as soon as `Trailers.dll` is
  installed
- setup dialog offers Browser / OnlineVideos / Trailers plugin
- if the plugin is missing, a short message points to the setup instead of
  silently opening a browser

## PureVisionHD skin

catavolt's reworked layout (list left, poster and details right, buttons in the
action menu) ships for **PureVisionHD 1080** and
**PureVisionHD 1080 XMAS 2025**.

## Verification

- `ShowTimes.dll` 1.5.3.0, AnyCPU, MPE1 with 11 payload files.
- Client run with the new PVHD skin: window 7111992 opens, 155 schedule entries
  from the disk cache, list, poster, overview and showtimes render, no skin
  control error, no exception.
- Trailers plugin 1.3.5.126 installed in the isolated client: it initialises
  (`Trailers.log`: "Loading main skin window ... Trailers.xml", providers
  loaded) and `Trailers.dll` is picked up by MediaPortal.

## Not verified

- The hand-off click itself: the test client ignores a posted `P` key, so
  `OpenTrailer()` never ran there. Property set and code path are in place; the
  remaining check is a real click (context menu > Trailer abspielen).
- Cover flow and the other skins are unchanged.

## Notes

- The Trailers plugin installs only its DLL and translations; the skin has to
  ship `Trailers.xml`.
- Without the Trailers plugin nothing breaks: Browser and OnlineVideos stay
  selectable in the setup.
