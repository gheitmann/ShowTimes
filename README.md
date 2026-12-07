# ShowTimes proof of concept

Console proof of concept and MP1 window plugin prototype for a clean-room
MediaPortal 1 ShowTimes replacement. It uses the SerpApi Google Showtimes
result type and does not use the old Micropolis/Nephilim binaries or the
retired MTSA executable.

Prototype prerelease:
<https://github.com/gheitmann/ShowTimes/releases/tag/v0.1.2-prototype>

## What it proves

- A single SerpApi search per cinema returns a multi-day schedule.
- The result contains day names, movie titles, showtime types and times.
- The same query shape works in several countries and languages.
- A user-supplied SerpApi key is enough; no shared key is required.

## Requirements

- Windows with .NET Framework 4.x
- MediaPortal 1.39 installed (for `Newtonsoft.Json.dll`) or another copy of
  `Newtonsoft.Json.dll`
- A SerpApi key with the free plan (250 searches/month) or a paid plan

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

## MP1 prototype

The first MP1 window plugin prototype is included:

```powershell
.\build-plugin.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

It builds `dist\ShowTimes.dll` with window ID `7111992`, a setup dialog for the
SerpApi and TMDB keys and the cinema list, a schedule list, a detail pane and
the old `#st_*` properties. See `docs/PROTOTYPE.md` and `SKINNING.md`.

The prototype was opened in the x64 client and fetched the Berlin schedule
live (76 entries). Cinema switching, the refresh button, the setup dialog and
the TMDB poster/fanart/trailer lookup were tested in the running client. An
MPE1 is built and verified structurally, installed and uninstalled in an
isolated target.

Current limitations: old ShowTimes facade skins render basic data through a
compatibility path, but their legacy tabs and Change View/Theaters/Box Office
buttons are not remapped; both keys are stored as plain text in
`MediaPortal.xml`, so a release build should protect them with DPAPI.

## Next step

- map or hide the legacy facade tabs/buttons per old skin;
- protect the SerpApi and TMDB keys with DPAPI;
- add more UI tests on Titan/Apollo/PureVisionHD.

## Licence

The proof of concept is a clean-room implementation. No old ShowTimes or MTSA
code or binaries are used.
