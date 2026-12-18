# ShowTimes 1.5.11

Fix release for old facade skins (Avalon and other skins with the old
`ShowTimesGUI.xml`).

## Fixed

- The list view of old facade skins gets its background, poster and info
  labels. `GUIFacadeControl` publishes `#facadeview.layout` only from its
  `CurrentLayout` setter and the window init clears the property, so all
  `facadeview.*` skin conditions stayed false until the first layout change.
  The plugin now sets the current layout at window load.
- Change view: the skin button text no longer stays at one static label. The
  plugin sets `#ShowTimes.View` to the localized name of the current facade
  layout (List, SmallIcons, LargeIcons, Filmstrip, CoverFlow) and updates it
  on every change. The Avalon 1.5.3.1 skin uses it for the button label.
- Rating: `#st_userrating` is now a culture-neutral integer 0-10 (for
  example 7 for a TMDB rating of 6.8) instead of the percent value 68.
  MediaPortal's `imagelist` percentage parses its tag with the thread culture
  and multiplies by 10; with 68 all ten stars were drawn as filled. The
  one-decimal value remains in `#st_rating`.
- The context menu no longer lists Box office info (never implemented) and
  Settings. Settings opened the WinForms setup form from inside MediaPortal,
  which does not work there and left the remote keys dead; plugin settings
  stay in MediaPortal Configuration. The unused box-office handler on legacy
  button 4 is removed.
- Changing the view while the legacy details view is open keeps the facade
  layout hidden.

## Verification

- Compiled against the MediaPortal 1.39 assemblies without warnings.
- Reflection probe on the built DLL: `PublishLegacyLayout` and
  `UpdateLegacyViewProperty` exist and are called from `OnPageLoad` and
  `CycleLegacyLayout`; `#st_userrating` is produced as a rounded integer;
  the context menu no longer adds box-office or setup entries.
- Behaviour derived from the MediaPortal 1.39 source: `GUIWindow` clears
  `#facadeview.layout` in `GUI_MSG_WINDOW_INIT` before `OnPageLoad`,
  `GUIFacadeControl.CurrentLayout` sets the property and calls
  `UpdateLayout`, `GUIInfoManager` evaluates `facadeview.*` from that
  property, and `GUIImageList` parses its `percentage` tag with
  `Double.TryParse` (current culture) and multiplies the value by 10.
- Not verified at the screen: Avalon is not installed in the build
  environment.

## Assets

- `ShowTimes-1.5.11.mpe1` - installer package
- `ShowTimes-1.5.11-Prototype.zip` - portable files
- both with `.sha256` checksums
