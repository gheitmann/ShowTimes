# ShowTimes user guide

## Requirements

- MediaPortal 1.39 x64
- A SerpApi key (free plan: 250 searches/month), or an API Cinéma key or
  Showtimes API token
- Optional: a TMDB API key for posters, fanart, credits, streaming and trailers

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
4. Optionally enter the **TMDB key**, the **OMDb key**, the **Fanart.tv key**
   and choose **Trailer playback**.
5. Add at least one cinema:
   - **Label**: a short name, for example `Berlin`
   - **Cinema name**: the cinema name used by the provider
   - **Provider**: SerpApi, API Cinéma or Showtimes API
   - **Provider query / ID**: SerpApi query (`<cinema> showtimes`), or an
     optional API Cinéma slug / Showtimes API cinema ID
   - **Location**: choose an English place from the list (SerpApi)
   - **Country (gl)**: `de`, `us`, `fr`, ...
   - **Language (hl)**: `de`, `en`, `fr`, ...
6. Use **Find cinema** to look up a cinema through OpenStreetMap/Nominatim and
   fill name, query and location from the result.
7. Use **Test cinema** to check the provider and cinema before saving. For
   SerpApi the result also shows the remaining searches of the current month.
8. Save and open the ShowTimes window from the MediaPortal menu.

## Providers

- **SerpApi** – default, tested; one search per cinema returns several days.
- **API Cinéma** - DE/FR/GB/US/AU/NL; needs an API Cinéma key. Live-tested
  with a Berlin cinema. The free plan allows 100 requests per week and is
  non-commercial; each refresh needs about 2–3 requests, so keep the refresh
  interval at 12 hours or more with several cinemas.
- **Showtimes API** - GB/IE/NL/BE/LU/US/CA; needs a Showtimes API token.
  Live-tested with a London cinema. Free keys allow 200 requests per week and
  one request per second; ShowTimes throttles and retries HTTP 429
  automatically.

Keys are stored per provider, protected with DPAPI.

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
  - Today only / From now / Favorites only
  - Add/remove favorite
  - Play trailer (when TMDB has one)
  - Setup
  - Change view / Box office info on legacy skins
- **Play** on the remote opens the trailer when one is available.

The main labels and status texts follow the MediaPortal language (German or
English).

## Metadata fallbacks

TMDB is used first when a TMDB key is configured.

- **OMDb** is used when TMDB has no key or returns no match. It supplies title,
  year, rating, runtime, genres, director, cast, plot and a poster.
- **Fanart.tv** fills missing posters/backdrops and can supplement TMDB images.
  It uses the IMDb id when available, otherwise the TMDB id. Personal keys
  (`client_key`) and project keys (`api_key`) are both accepted; ShowTimes
  tries both automatically.
- OMDb does not provide trailers; without TMDB there is no trailer entry.
- `#st_metadata_source` shows `TMDB`, `OMDb`, `OMDb+Fanart` or similar.

Both keys are optional and need their own free registration.

## Trailer playback

In the setup dialog, **Trailer playback** selects what happens for a trailer:

- **Browser** (default): opens the TMDB YouTube URL in the default browser.
- **OnlineVideos**: opens the installed OnlineVideos YouTube search for the
  movie and plays the selected trailer inside MediaPortal. Direct video URLs
  (`.mp4`, `.m3u8`, ...) play in the MediaPortal player instead. If
  OnlineVideos is not installed, the trailer opens in the browser and a notice
  is shown.

OnlineVideos is optional; the plugin works without it.

## Streaming info

TMDB watch providers are shown in the detail pane when TMDB has data for the
cinema country. The property is `#st_streaming`.

## Diagnostics

The window exposes three diagnostic properties for skins:

- `#st_provider` – display name of the active provider
- `#st_api_usage` – SerpApi plan and remaining searches (empty for other
  providers)
- `#st_last_error` – last fetch error, cleared after a successful refresh

`Find cinema` uses OpenStreetMap/Nominatim. It only needs network access; no
extra key is required.

## Cache

Schedules are cached in memory and on disk:

- `%TEMP%\ShowTimes\cache` – one JSON file per cinema
- `%TEMP%\ShowTimes\tmdb` – downloaded posters and fanart

A fresh cache avoids a new SerpApi search after a restart. Manual refresh
ignores the cache. Files older than 30 days are cleaned up when the window
opens. If a refresh fails, an older cached schedule is shown with a
`Cached data; refresh failed: ...` status.

## API keys

All provider keys and the TMDB key are protected with Windows DPAPI for the
current user and stored in `MediaPortal.xml` with a `dpapi:` prefix or in the
protected `providerKeys` map. Copying the configuration to another Windows user
or machine invalidates the stored keys; re-enter them in the setup dialog.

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
