# ShowTimes 1.5.1

Small legacy-facade fix. No provider or metadata behaviour changed.

## Fix

Old ShowTimes facade skins gate the summary, rating and poster frame on
`Control.IsVisible(24)`. ShowTimes hid control 24 whenever TMDB/OMDb had no
poster, which removed the whole detail block on those skins.

Control 24 now stays visible on legacy skins even without an image. The modern
poster control (id 55) is still hidden when empty.

## Verified

- `ShowTimes.dll` 1.5.1.0, MSIL/AnyCPU.
- Provider, metadata, cache, setup, trailer, skin-matrix and 4K-simulation
  tests PASS.
- MPE1: 9/9 files, isolated install and uninstall PASS.

## Install

Use `ShowTimes-1.5.1.mpe1` or the ZIP. Back up MediaPortal before installing.
