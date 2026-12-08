# ShowTimes FAQ

## I get `HTTP 400 Bad Request`

SerpApi rejected a parameter. The most common cause is an unsupported
`location`, for example `Deutschland`. Choose an English place such as
`Germany` in the setup dialog, or leave the location empty. The plugin also
retries once without the location automatically.

If the error remains, check the cinema query. It must name the cinema, for
example `CinemaxX Berlin Potsdamer Platz showtimes`.

## I get `HTTP 401 Unauthorized`

The key for the selected provider is missing or invalid. Re-enter the SerpApi,
API Cinéma or Showtimes API key in the ShowTimes setup.

## Posters or plots are missing without a TMDB key

Add an **OMDb key** for text metadata and a **Fanart.tv key** for posters and
backdrops. OMDb provides no trailer. TMDB still wins when configured; the
fallbacks only fill gaps. `#st_metadata_source` shows which source was used.

## API Cinéma / Showtimes API returns an error

Check the provider, country and cinema name. API Cinéma covers DE/FR/GB/US/AU/NL;
Showtimes API covers GB/IE/NL/BE/LU/US/CA. The query/ID field can hold an optional
API Cinéma slug or Showtimes API cinema ID. Both providers are live-tested and
need a user key. Showtimes API free keys allow one request per second; the
plugin throttles and retries HTTP 429. Free quotas are limited (API Cinéma
100 requests/week, Showtimes API 200 requests/week); keep the refresh interval
at 12 hours or more when several cinemas share one free key.

## I get `HTTP 429` or rate-limit errors

The free SerpApi plan has a monthly and hourly limit. Wait, use the cache, or
upgrade the plan. One search per cinema returns several days.

## No showtimes are found

- The query is too broad (`movies`, `Kino Berlin`).
- The cinema name is wrong.
- The location does not match the cinema.
- SerpApi/Google has no showtimes for that cinema or country.

Try the exact cinema name from Google and add `showtimes`.

## No poster, fanart or trailer

- The TMDB key is missing or invalid.
- TMDB has no match for the localized movie title.
- The movie is new and has no artwork yet.

The schedule still works without TMDB.

## The Configuration dialog crashed

This was fixed in 0.1.5. The setup dialog now handles Configuration calling
the plugin without a loaded window. Update to the latest release.

## The old facade skin overlaps

Old ShowTimes skins were designed for a different facade layout. Use the
context menu (F9/MENU) for Refresh, Select cinema, Change view and Setup. A
newer skin layout is recommended for the best result.

## Where is the cache?

- Schedules: `%TEMP%\ShowTimes\cache`
- TMDB images: `%TEMP%\ShowTimes\tmdb`

You can delete these folders at any time. They are recreated on demand.

## Why is there no shared API key?

SerpApi, Google and TMDB have terms of use and usage limits. A shared key
would expose the owner to abuse and billing. Every user supplies their own
keys.

## Does the plugin send my keys anywhere?

The keys are sent only to SerpApi and TMDB as part of the API requests. They
are stored locally with Windows DPAPI and are not written to logs.
