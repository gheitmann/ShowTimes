# ShowTimes proof of concept

Console proof of concept for a clean-room MediaPortal 1 ShowTimes replacement.
It uses the SerpApi Google Showtimes result type and does not use the old
Micropolis/Nephilim binaries or the retired MTSA executable.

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

## Next step

If the proof of concept is accepted, the next step is an MP1 window plugin:

- reuse the old ShowTimes window ID `7111992` and key `#st_*` properties for
  skin compatibility;
- DefaultWideHD skin first, generic fallback, optional Backdrop skin in the
  plugin repository;
- SerpApi key and cinema list in the plugin settings;
- cache schedules for 6-12 hours;
- TMDB for posters, fanart and trailers;
- handle `Checking browser...`, rate limits and invalid keys.

## Licence

The proof of concept is a clean-room implementation. No old ShowTimes or MTSA
code or binaries are used.
