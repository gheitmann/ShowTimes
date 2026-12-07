# Notice and provenance

This repository contains a clean-room MediaPortal 1 ShowTimes prototype.

- No old ShowTimes or MTSA code or binaries are used.
- Showtime data is retrieved through the SerpApi Google Showtimes result type.
  Users need their own SerpApi key and must follow SerpApi's and Google's terms.
- Optional movie metadata and images come from TMDB. Users need their own TMDB
  key and must follow TMDB's terms. This product uses the TMDB API but is not
  endorsed or certified by TMDB.
- The Google result also links to third-party movie pages. The plugin does not
  redistribute those pages.
- No API key is stored in this repository. The prototype stores both keys in
  `MediaPortal.xml`, protected with Windows DPAPI for the current user. Existing
  plain-text values are migrated when the plugin loads.
- The skin layouts are original layouts for this plugin. DefaultWideHD is the
  primary skin; Backdrop support is optional.

Licence: GNU GPL v3. See `LICENSE`.
