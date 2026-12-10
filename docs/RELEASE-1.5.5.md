# ShowTimes 1.5.5

Fix release. There is no behaviour change compared to 1.5.4.

## Fixed

- The CI job `fixtures` failed at the "Trailer playback" step. The step compiles
  `Source/TrailerPlayback.cs` on its own with the plain .NET framework compiler,
  and 1.5.4 had added MediaPortal types (`GUIWindowManager`, `GUIMessage`,
  `GUIGraphicsContext`) to that file, so the standalone build could not resolve
  them.
- The MediaPortal hand-off now lives in `ShowTimesWindow.TryPlayWithTrailersPlugin()`,
  where the Core types are available. `TrailerPlayback` is back to a pure helper
  (constants, URL checks, OnlineVideos parameter) that compiles without any
  MediaPortal reference.
- The trailer test now also covers the `trailers` mode, so the mode cannot be
  dropped without a red test.

## Verification

- `pwsh Tests/run-trailer-test.ps1` passes locally (all cases green).
- `build-plugin.ps1` produces `ShowTimes-1.5.5.mpe1` with 11 payload entries and
  version 1.5.5.0.
- CI run on this commit is green (see the Actions tab).

## Assets

- `ShowTimes-1.5.5.mpe1` — installer package
- `ShowTimes-1.5.5-Prototype.zip` — portable files
- both with `.sha256` checksums
