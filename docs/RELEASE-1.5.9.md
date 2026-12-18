# ShowTimes 1.5.9

Fix release for old facade skins (Avalon, Ares, Mustayaluca, Avallanche and
other skins that still ship the old `ShowTimesGUI.xml`).

## Fixed

- Old facade skins start in the facade view again. Since 1.5.1 the plugin kept
  control 24 (the legacy poster) visible even without a poster, because old
  skins gate their detail block on `Control.IsVisible(24)`. Those skins use the
  same control as their details view switch, and the facade view, its
  backgrounds, the list information and the hidden side menu (Change view,
  Show theaters) are gated on `!Control.IsVisible(24)`. With the poster always
  visible the window started in the details view and the other facade layouts
  could not be reached.
- The legacy details view is now opened the same way as in the old plugin:
  OK on a facade item shows control 23 (poster border), 24 (poster) and the
  detail buttons 40-43, hides the facade and focuses the previous/next movie
  buttons. Button 40 ("ShowTimes") and Back return to the facade view.
- Buttons 42/43 step to the next/previous movie, button 41 plays the trailer.
- Change view cycles List, SmallIcons, LargeIcons, Filmstrip and CoverFlow and
  skips layouts the skin does not provide.

## Verification

- Compiled against the MediaPortal 1.39 assemblies without warnings.
- Reflection probe on the built DLL: controls 23, 24 and 40-43 are bound from
  the skin, the legacy details state and the new helper methods are present in
  `ShowTimesWindow`.
- The skin conditions that drive the switch were read from the old skins:
  Avalon and Avallanche gate the facade view on `!Control.IsVisible(24)` and
  the details block on `Control.IsVisible(24)`; Ares uses the same switch with
  control 42 visible. The flow follows the old `ShowTimesGUI.dll` (3.4.3):
  facade `ACTION_SELECT_ITEM` opens the detail controls, button 40 returns.
- Not verified at the screen: the visual result inside Avalon, because the
  skin and a configured cinema are not available in the build environment.

## Assets

- `ShowTimes-1.5.9.mpe1` — installer package
- `ShowTimes-1.5.9-Prototype.zip` — portable files
- both with `.sha256` checksums
