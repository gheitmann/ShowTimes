# ShowTimes 1.0.1

This is a maintenance release for the user skin XML posted in the forum.

## Fix

The poster control in the custom skin used:

```xml
<control>
  <description>poster</description>
  <type>image</type>
  <id>0</id>
  <!-- ID 55 -->
</control>
```

A comment is not a control ID. The plugin binds the poster via `[SkinControl(55)]`,
so the poster must use:

```xml
<id>55</id>
```

Without that, TMDB could not fill the poster and the skin kept its white
placeholder.

## Also changed

- Poster and fanart image controls are now hidden when no TMDB file is
  available, so a placeholder texture is not left visible.
- `SKINNING.md` documents that poster id 55 is required and that the controls
  are hidden without metadata.
- Documentation updated with the forum finding.

## Verified

- `ShowTimes.dll` 1.0.1.0, MSIL/AnyCPU
- Poster/fanart hide and show behavior compiled and checked in the new layouts
- SerpApi, TMDB, DPAPI, cache and setup tests pass
- MPE1 install/uninstall isolated target: 9/9 files

## Install

Use `ShowTimes-1.0.1.mpe1`. Back up your MediaPortal installation first.
