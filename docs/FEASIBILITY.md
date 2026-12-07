# SerpApi feasibility test

Date: 2026-12-07

A free SerpApi account was created for testing. The API key was used only in
the test environment and is not stored in this repository.

## Account

- Plan: Free
- Searches per month: 250
- Usage after the tests: 9 searches, 241 remaining
- Results: all six tested countries returned HTTP 200 and `search_metadata.status = Success`

## Results

| Country | Cinema | Days returned | Days with movies | Example |
|---|---|---:|---:|---|
| USA | Alamo Drafthouse Cinema South Lamar, Austin | 7 | 7 | Today: The Hunger Games; 10:50am, 11:30am, 3:30pm; Standard/Barco |
| Germany | CinemaxX Berlin Potsdamer Platz | 6 | 4 | Heute: Die Tribute von Panem; 14:00, 16:50, 20:15; EPIC Large Format |
| France | UGC Ciné Cité Les Halles, Paris | 7 | 7 | Aujourd'hui: Astérix; 09:00, 11:05, 13:10; Standard |
| United Kingdom | Odeon Leicester Square, London | 7 | 7 | Today: Focker In-Law; 12:30, 15:10, 17:50; Standard |
| Spain | Cinesa Proyecciones, Madrid | 4 | 4 | Hoy: Los juegos del hambre; 19:15; Standard |
| Australia | Event Cinemas George Street, Sydney | 7 | 7 | Today: Focker In-Law; 9:15pm; Standard |

## Observations

- One search per cinema returns several days, not only today.
- Day count and completeness vary by cinema and country (4-7 days in the test).
- The query must contain the cinema name and usually the word `showtimes`.
  Broad queries (`movies`, `theaters`, `Kino Berlin`) returned no showtimes.
- Localization works through `gl` and `hl`; titles and day names are localized.
- The response includes showtime types such as `Standard`, `Barco`,
  `EPIC Large Format` and `IMAX` where Google provides them.
- The anonymous Playground showed `Checking browser...` after repeated
  queries. With the real key, the six country queries succeeded. A production
  plugin still needs retry/backoff and a clear error message for this state.

## Free-plan math

- One search per cinema per refresh.
- Three cinemas refreshed once per day: about 90 searches/month.
- Five cinemas refreshed once per day: about 150 searches/month.
- Eight cinemas refreshed once per day: about 240 searches/month.
- A 6-12 hour cache is required. More cinemas or more frequent refreshes need
  the paid plan ($25/month for 1,000 searches).

## Decision

**Conditional Go.** A global-ish MP1 ShowTimes replacement is feasible with a
user-supplied SerpApi key. It is not a free shared-key service and not a
guaranteed global API: coverage and day count vary, and Google/SerpApi terms
must be respected.

## Open questions before the MP1 plugin

1. Reuse window ID `7111992` and `#st_*` properties, or define a new window?
2. Manual cinema list only, or add a cinema search/discovery flow?
3. TMDB key: user-supplied, or a project key with attribution?
4. Is the free plan acceptable for the target users, or should the plugin
   require a paid key for more than five cinemas?
5. How should the UI handle days with no movies (hide vs. show as empty)?
