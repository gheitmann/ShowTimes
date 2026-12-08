# ShowTimes

Clean-room MediaPortal 1 ShowTimes plugin using SerpApi Google Showtimes,
API Cinéma or Showtimes API. It does not use the old Micropolis/Nephilim
binaries or the retired MTSA executable.

## Providers

- **SerpApi Google Showtimes** (default, tested)
- **API Cinéma** for DE/FR/GB/US/AU/NL (implemented, requires an API key)
- **Showtimes API** for GB/IE/NL/BE/LU/US/CA (implemented, requires a token)

Each cinema can use a different provider. Every provider needs the user's own
key; no shared key is included.

Release:
<https://github.com/gheitmann/ShowTimes/releases/tag/v1.2.1>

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
SerpApi and TMDB keys and the cinema list, a schedule list, a detail pane and
the old `#st_*` properties. See `docs/PROTOTYPE.md` and `SKINNING.md`.

The plugin was opened in the x64 client and fetched the Berlin schedule
live. Cinema switching, refresh, context menu, filters/favorites, setup dialog
and TMDB poster/fanart/streaming/trailer were tested in the running client.
An MPE1 is built and verified structurally, installed and uninstalled in an
isolated target.

F9/MENU opens a ShowTimes menu with Refresh, Select cinema, Play trailer, Setup
and, on legacy skins, Change view / Box office info. The main labels and status
texts are localized for German and English. The new layout was tested on
DefaultWideHD, the generic fallback on Titan, and Apollo. Apollo-specific files
are installed into the skin root and the Darkness/default/Fanart themes, so the
theme override no longer forces the old facade layout. Old facade skins render the facade list, poster, genre,
theater, showtimes, plot and rating; some old facade layouts still overlap.
Schedules are cached in memory and under the user temp folder, so a restart
does not spend another SerpApi search while the cache is fresh. If a refresh
fails, an older cached schedule is shown with a warning instead of an empty
screen; HTTP requests time out after 20 seconds. If SerpApi rejects a local
location name, the query is retried without the location parameter; the setup
dialog offers a location drop-down and normalizes common local country names.
Both API keys are protected with Windows DPAPI; the values are per Windows user,
so re-enter them after moving the config to another user or machine.

## Next step

- live-test API Cinéma and Showtimes API with user keys;
- polish the old facade layouts and test Show Box Office interactively;
- add more UI tests on Titan/Apollo/PureVisionHD.

## Documentation

- `docs/USER-GUIDE.md` – installation, setup, navigation, cache
- `docs/FAQ.md` – common errors and fixes
- `docs/CHANGELOG.md` – version history
- `SKINNING.md` – controls, properties and skin notes
- `docs/PROTOTYPE.md` – verification and open items

## Licence

The proof of concept is a clean-room implementation. No old ShowTimes or MTSA
code or binaries are used.
