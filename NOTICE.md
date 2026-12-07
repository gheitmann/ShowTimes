# Notice and provenance

This repository contains a clean-room MediaPortal 1 ShowTimes prototype.

- No old ShowTimes or MTSA code or binaries are used.
- Showtime data is retrieved through the SerpApi Google Showtimes result type.
  Users need their own SerpApi key and must follow SerpApi's and Google's terms.
- The Google result also links to third-party movie pages. The plugin does not
  redistribute those pages.
- No API key is stored in this repository. The prototype stores the key in
  `MediaPortal.xml`; a release build should protect it with DPAPI.
- The skin layouts are original layouts for this plugin. DefaultWideHD is the
  primary skin; Backdrop support is optional.

Licence: GNU GPL v3. See `LICENSE`.
