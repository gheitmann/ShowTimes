# ShowTimes 1.4.2

Adds a reproducible 4K simulation for the bundled skins. No runtime code
changed.

## 4K simulation

`Tests\simulate-4k.py` reads the real skin XML files, scales the 1920x1080
design to 3840x2160 and renders sample content for:

- DefaultWideHD
- Backdrop
- Apollo
- Generic

It checks that visible controls stay inside 3840x2160 and that the header and
status texts do not collide with the provider/usage labels.

## Verified

```text
PASS: DefaultWideHD 3840x2160
PASS: Backdrop 3840x2160
PASS: Apollo 3840x2160
PASS: Generic 3840x2160
PASS: 4K simulation
```

Generated screenshots show the full schedule list, poster, details, provider,
usage, buttons and next-update label at 4K pixel dimensions.

## Caveat

This is a **simulation**, not MediaPortal rendering on a 4K panel. MediaPortal
is DPI-aware, so the physical layout at 4K stays the same at 100%, 150% and
200% scaling; the simulation validates geometry and text placement. A final
sign-off still needs a real 3840x2160 display for font rasterization and
readability.

## Other status

- OMDb remains fixture-tested only.
- MPEI signing and online update still need a certificate and feed URL.
- API Cinéma and Showtimes API still need user keys.

## Install

Use `ShowTimes-1.4.2.mpe1` or the ZIP. No upgrade is required for the
simulation; it only affects the repository tests and documentation.
