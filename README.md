# ShowTimes

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/movies/showtimes-plugin-suite-v3
- Original author(s): Nephilim
- Licence: No original code or binaries are used; this clean-room prototype is licensed under GNU GPL v3 (see LICENSE).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

The maintained MediaPortal 1.39 skins own their ShowTimesGUI.xml layouts; the package ships only the plugin DLL.

Clean-room MediaPortal 1 ShowTimes plugin using SerpApi Google Showtimes,
API Cinéma or Showtimes API. It does not use the old Micropolis/Nephilim
binaries or the retired MTSA executable.

## Providers

- **SerpApi Google Showtimes** (default, tested)
- **API Cinéma** for DE/FR/GB/US/AU/NL (live-tested in DE, requires an API key)
- **Showtimes API** for GB/IE/NL/BE/LU/US/CA (live-tested in GB, requires a token)

Each cinema can use a different provider. Every provider needs the user's own
key; no shared key is included. Free plans are limited: API Cinéma allows 100
requests/week, Showtimes API 200/week at one request/second; both are
non-commercial. Keep the refresh interval at 12 hours or more with several
cinemas on one free key.

Release:
<https://github.com/gheitmann/ShowTimes/releases/tag/v1.5.20>

## What it proves

- A single SerpApi search per cinema returns a multi-day schedule.
- The result contains day names, movie titles, showtime types and times.
- The same query shape works in several countries and languages.
- A user-supplied SerpApi key is enough; no shared key is required.
- Cinema discovery through OpenStreetMap/Nominatim works without a key.
- The SerpApi account endpoint reports the remaining monthly searches.

## Requirements

- Windows with .NET Framework 4.x
- MediaPortal 1.39 installed (for `Newtonsoft.Json.dll`) or another copy of
  `Newtonsoft.Json.dll`
- A SerpApi key with the free plan (250 searches/month) or a paid plan
- Optional: API Cinéma or Showtimes API key for those providers
- Optional: a TMDB key for posters, credits, streaming info and trailers
- Optional: OMDb key for text metadata when TMDB is unavailable
- Optional: Fanart.tv key for poster/backdrop fallback images

## TMDB attribution

This product uses the TMDB API but is not endorsed or certified by TMDB.
See <https://www.themoviedb.org>.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

## Run against SerpApi

Set the key only in the environment; do not commit it:

```powershell
$env:SERPAPI_KEY = "your-key"
.\dist\ShowTimesPoc.exe --config config\cinemas.sample.json --out dist\schedule.json
```

Each cinema in the config is one search. The sample has six cinemas, so a run
uses six searches. For the free plan, remove cinemas or run less often.

Example config entry:

```json
{
  "label": "Berlin",
  "name": "CinemaxX Berlin Potsdamer Platz",
  "query": "CinemaxX Berlin Potsdamer Platz showtimes",
  "location": "Berlin, Germany",
  "gl": "de",
  "hl": "de"
}
```

The query must name the cinema. Broad queries such as `movies`, `theaters` or
`Kino Berlin` do not return showtimes.

## Run without network

```powershell
.\build.ps1
.\dist\ShowTimesPoc.exe --config config\cinemas.sample.json --fixture Tests\fixtures\sample-us.json
```

The fixture test exercises the parser and needs no API key.

## MP1 plugin

The MP1 window plugin is included:

```powershell
.\build-plugin.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

It builds `dist\ShowTimes.dll` with window ID `7111992`, a setup dialog for the
provider/TMDB keys, cinema discovery and the cinema list, a schedule list, a
detail pane and the old `#st_*` properties. See `docs/PROTOTYPE.md` and
`SKINNING.md`.

Metadata comes from TMDB when a TMDB key is set. If TMDB fails or has no key,
an **OMDb** key enables title, year, rating, runtime, genres, director, cast,
plot and poster metadata. A **Fanart.tv** key fills missing posters and
backdrops (by IMDb or TMDB id) and supplements TMDB results. The active source
is exposed as `#st_metadata_source`. All keys are optional.

Trailer playback is configurable: **Browser** (default) opens the YouTube URL,
**OnlineVideos** activates the installed OnlineVideos YouTube search for the
movie and plays the chosen trailer there; direct video URLs play in the
MediaPortal player. Without OnlineVideos the plugin falls back to the browser.

The plugin was opened in the x64 client and fetched the Berlin schedule
live. Cinema switching, refresh, context menu, filters/favorites, setup dialog
and TMDB poster/fanart/streaming/trailer were tested in the running client.
An MPE1 is built and verified structurally, installed and uninstalled in an
isolated target.

F9/MENU opens a ShowTimes menu with Refresh, Select cinema, filters, favorites,
Play trailer, Setup and, on legacy skins, Change view / Box office info. The
main labels and status texts are localized for German and English. Three
reference layouts (Backdrop, Apollo and the generic fallback) in `Skins/` are
checked by `Tests\run-skin-matrix.ps1` against the 1920x1080 design; they are
design references, not bundled in the package (which ships only the plugin DLL).
Old facade skins render the facade list, poster, genre,
theater, showtimes, plot and rating; some old facade layouts still overlap.
Schedules are cached in memory and under the user temp folder, so a restart
does not spend another SerpApi search while the cache is fresh. If a refresh
fails, an older cached schedule is shown with a warning instead of an empty
screen; HTTP requests time out after 20 seconds. If SerpApi rejects a local
location name, the query is retried without the location parameter; the setup
dialog offers a location drop-down and normalizes common local country names.
All provider keys, TMDB, OMDb and Fanart.tv keys are protected with Windows
DPAPI; the values are per Windows user, so re-enter them after moving the config
to another user or machine.

Signing and real-4K validation need inputs that are not part of this
repository; see `docs\SIGNING.md` and `docs\4K-VALIDATION.md`.

## Next step

- polish the old facade layouts and test Show Box Office interactively;
- optionally run native 4K/DPI and MPEI signing when hardware/certificate are
  available (see `docs/4K-VALIDATION.md` and `docs/SIGNING.md`).

## Documentation

- `docs/USER-GUIDE.md` – installation, setup, navigation, cache
- `docs/FAQ.md` – common errors and fixes
- `docs/CHANGELOG.md` – version history
- `SKINNING.md` – controls, properties and skin notes
- `docs/PROTOTYPE.md` – verification and open items

## Licence

The proof of concept is a clean-room implementation. No old ShowTimes or MTSA
code or binaries are used.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (ShowTimes, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![ShowTimes - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![ShowTimes - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![ShowTimes - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![ShowTimes - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
