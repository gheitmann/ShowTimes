# ShowTimes 1.5.10

Fix release for old facade skins (Avalon and other skins with the old
`ShowTimesGUI.xml`).

## Fixed

- The facade list stays hidden in the details view. Since 1.5.9 the plugin set
  `Visible = false` on the facade control, but `GUIFacadeControl` renders its
  layout control on its own and the `Visible` flag only feeds the skin
  conditions. The plugin now sends the hide/show message (`GUIControl.HideControl`
  / `ShowControl`) to the facade, which forwards it to the active layout, so the
  list no longer covers the details block.
- Thumbnail, filmstrip and coverflow layouts show the movie posters. The
  schedule entries had no item images. The plugin now resolves the TMDB posters
  of the listed movies in a background worker (one after the other, cached in
  the existing image cache) and sets them as `ThumbnailImage` on the facade
  items; the metadata path of the selected movie is unchanged.

## Verification

- Compiled against the MediaPortal 1.39 assemblies without warnings.
- Reflection probe on the built DLL: controls 23, 24, 40-43 and the facade
  control are bound from the skin, the new poster helpers and fields are
  present, `SetItemPoster` sets `ThumbnailImage` on a `GUIListItem`.
- Behaviour derived from the MediaPortal 1.39 source: `GUIFacadeControl.Render`
  draws `LayoutControl` regardless of its own `Visible` state, the layout
  controls (`GUIListControl`, `GUIThumbnailPanel`, `GUIFilmstripControl`,
  `GUICoverFlow`) check their own `IsVisible` in `Render` and `HitTest`, and
  `GUI_MSG_HIDDEN` is forwarded to the layout by `GUIFacadeControl.OnMessage`.
  The thumbnail layouts build their images from `GUIListItem.ThumbnailImage`
  (`GUIFilmstripControl`, `GUICoverFlow`, `GUIThumbnailPanel`).
- Not verified at the screen: the visual result inside Avalon, because the
  skin and a configured cinema are not available in the build environment.

## Assets

- `ShowTimes-1.5.10.mpe1` — installer package
- `ShowTimes-1.5.10-Prototype.zip` — portable files
- both with `.sha256` checksums
