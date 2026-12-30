# ShowTimes 1.5.20

Applies to ShowTimes **1.5.20** (tag `v1.5.20`). The comparison baseline is
1.5.19 (tag `v1.5.19`), which added the per-skin layouts to the plugin package
and had no dedicated `docs/RELEASE-1.5.19.md` release-notes file.

Skin-ownership migration release for MediaPortal 1.39 (x86 and x64).

## Changes compared with 1.5.19

- All `%Skin%` FileItems removed from the package (55 entries: the 26 per-skin
  `ShowTimesGUI.xml` layouts, their `Media\ShowTimes_background.png` and the
  Generic fallback). The package ships only `%Plugins%\Windows\ShowTimes.dll`
  (1 payload file, 66,657 bytes) and no longer overwrites skin layouts.
- The 19 skins whose layouts lacked the controls the plugin binds now ship the
  plugin's per-skin `ShowTimesGUI.xml` layouts in their own skin packages:
  aMPed, Apollo, Ares, Athena, Avallanche, Avalon, Backdrop, Black Glass, CLR,
  Fidelity 1.4, Frames, Maya, MayaHD, mustayaluca, Reflex, StreamedMP, Xface,
  XFactor, Xtreme. Apollo and Backdrop also carry the five invisible legacy
  placeholder controls (23, 40-43) from the plugin's Generic layout. DefaultWideHD
  adopted its layout in `MediaPortal-1` (`titan-overhaul`); Titan and
  Black & White 1080 already carried complete layouts.
- Plugin identity unchanged (ID `7f3e2a1c-9b4d-4e6a-8c2f-5d1a3b7e9c40`,
  author gheitmann); DLL bytes unchanged (`11094ee1...`).

## Verification

- `tools/verify_mpe1.py`: 1 file, 1 unique entry, AnyCPU, OK.
- `preflight_mpe1.py` against both portable 1.39 clients: PASS (1 package file
  per target).
- Installed into the portable x64 and x86 clients: only `ShowTimes.dll` is
  managed, 0 skin files written.
- P4 sweep after installing the 19 rebuilt skin packages and the clean 1.5.20
  package: ShowTimes window 7111992 opens on all 21 selectable skins x64 and x86
  (19 released skins, Titan, DefaultWideHD), 0 missing controls, 0 skin errors.
