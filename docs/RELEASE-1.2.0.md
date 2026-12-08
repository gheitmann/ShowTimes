# ShowTimes 1.2.0

ShowTimes 1.2.0 combines the 1.1.0 provider foundation and the 1.2.0 provider
expansion.

## Providers

- **SerpApi Google Showtimes** – default, tested.
- **API Cinéma** – DE, FR, GB, US, AU, NL. Requires an API Cinéma key.
- **Showtimes API** – GB, IE, NL, BE, LU, US, CA. Requires a token.

Each cinema has its own provider. Provider keys are stored per provider and
protected with Windows DPAPI. The setup dialog has a **Test cinema** button.

## New features

- Filters: **Today only**, **From now**, **Favorites only**.
- Favorites persist across restarts.
- TMDB watch providers / streaming info in the details (`#st_streaming`).
- New properties: `#st_filter`, `#st_movie_favorite`, `#st_showtime_total`.
- Provider-aware memory and disk cache keys.
- Context menu: filters, favorite toggle, trailer, setup.

## Verified

- `ShowTimes.dll` 1.2.0.0, MSIL/AnyCPU.
- SerpApi live test: Berlin 4 days / 76 movies.
- x64 client: SerpApi provider, filters and favorites; "Today only" reduced
  51 entries to 25; favorite filter worked.
- Graceful exit persisted `providerKeys`, `filterToday`, `filterFavorites` and
  the favorite movie.
- Setup form with four key fields, provider combo and test button rendered.
- Provider factory test: SerpApi, API Cinéma, Showtimes API, country mapping,
  day labels and error extraction.
- TMDB fixture: streaming providers parsed.
- MPE1 install/uninstall isolated target: 9/9 files.

## Limitations

- API Cinéma and Showtimes API are implemented against their public schemas
  but were not live-tested here because no keys are available.
- Old facade layouts still overlap; the context menu replaces their action
  group.
- A custom Apollo theme folder still needs a manual copy.
- DPAPI is per Windows user.
- Provider coverage and day count vary by country/cinema.
- No shared API key is included. Provider terms apply.

## Install

Use `ShowTimes-1.2.0.mpe1` or the ZIP. Back up MediaPortal before installing.
