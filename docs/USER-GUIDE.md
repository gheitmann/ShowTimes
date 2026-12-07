# ShowTimes user guide

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key (free plan: 250 searches/month)
- Optional: a TMDB API key for posters, fanart, credits and trailers

No API key is included. Each user needs their own keys.

## Install

Use `ShowTimes-<version>.mpe1` from the release page, or copy the files from
the prototype ZIP manually.

The package contains:

- `ShowTimes.dll`
- DefaultWideHD, Backdrop and Apollo layouts
- a generic fallback for other skins

## First setup

1. Open **MediaPortal Configuration**.
2. Open the **ShowTimes** plugin setup.
3. Enter the **SerpApi key**.
4. Optionally enter the **TMDB key**.
5. Add at least one cinema:
   - **Label**: a short name, for example `Berlin`
   - **Cinema name**: the cinema name used by Google, for example
     `CinemaxX Berlin Potsdamer Platz`
   - **SerpApi query**: usually `<cinema name> showtimes`
   - **Location**: choose an English place from the list, for example
     `Germany` or `Berlin, Germany`
   - **Country (gl)**: `de`, `us`, `fr`, ...
   - **Language (hl)**: `de`, `en`, `fr`, ...
6. Save and open the ShowTimes window from the MediaPortal menu.

## Cinema query

The query must name the cinema. Broad queries such as `movies`, `theaters` or
`Kino Berlin` do not return showtimes.

Examples:

- `CinemaxX Berlin Potsdamer Platz showtimes`
- `Odeon Leicester Square showtimes`
- `UGC Ciné Cité Les Halles showtimes`

## Location

SerpApi expects English place names. The setup dialog offers a list, but you
can type your own. Common local country names are normalized on save
(`Deutschland` becomes `Germany`). If SerpApi still rejects a location, the
plugin retries once without the location parameter.

## Navigation

- **F3 / Refresh button / remote record**: force a new search
- **Previous / Next cinema buttons**: switch cinema
- **Channel up/down**: switch cinema
- **F9 / MENU**: ShowTimes menu
  - Refresh
  - Select cinema
  - Play trailer (when TMDB has one)
  - Setup
  - Change view / Box office info on legacy skins
- **Play** on the remote opens the trailer when one is available.

The main labels and status texts follow the MediaPortal language (German or
English).

## Cache

Schedules are cached in memory and on disk:

- `%TEMP%\ShowTimes\cache` – one JSON file per cinema
- `%TEMP%\ShowTimes\tmdb` – downloaded posters and fanart

A fresh cache avoids a new SerpApi search after a restart. Manual refresh
ignores the cache. Files older than 30 days are cleaned up when the window
opens. If a refresh fails, an older cached schedule is shown with a
`Cached data; refresh failed: ...` status.

## API keys

Both keys are protected with Windows DPAPI for the current user and stored in
`MediaPortal.xml` with a `dpapi:` prefix. Copying the configuration to another
Windows user or machine invalidates the stored keys; re-enter them in the
setup dialog.

## Skins

Included layouts:

- DefaultWideHD
- Backdrop
- Apollo (also installed into the Darkness, default and Fanart themes)
- generic fallback

Old ShowTimes facade skins use a compatibility path. Their own action menu is
replaced by the ShowTimes context menu.

## Troubleshooting

See `FAQ.md`.
