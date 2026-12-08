# Real 4K and DPI validation

Status: **partially validated**. The layout is checked at the 1920x1080 design
size, in 1080p windowed mode and fullscreen at 3440x1440. A native 3840x2160
run and high-DPI scaling run are still required.

## Already verified

- `Tests\run-skin-matrix.ps1`: DefaultWideHD, Backdrop, Apollo and Generic,
  17 controls each, valid XML, unique/required ids, 1920x1080 bounds and the
  `#st_provider` / `#st_api_usage` labels.
- Fullscreen 3440x1440: Backdrop layout rendered without overlap.
- 1080p windowed: Backdrop layout rendered without overlap.
- MediaPortal logs `Original skin size: 1920x1080` and scales the skin.

The test machine has a 3440x1440 display and MediaPortal clamps windowed mode
to about 1080p, so 4K cannot be produced here.

## Simulated 4K render (available now)

`Tests\simulate-4k.py` renders every bundled skin from its real XML at
3840x2160 (2x the 1920x1080 design), with sample content, and checks:

- every visible control stays inside 3840x2160,
- the header text does not collide with the provider label,
- the status text does not collide with the usage label,
- list, poster and details keep their designed areas.

Run:

```powershell
python .\Tests\simulate-4k.py
```

Result in this environment:

```text
PASS: DefaultWideHD 3840x2160 -> ...\showtimes-4k-DefaultWideHD.png
PASS: Backdrop 3840x2160 -> ...\showtimes-4k-Backdrop.png
PASS: Apollo 3840x2160 -> ...\showtimes-4k-Apollo.png
PASS: Generic 3840x2160 -> ...\showtimes-4k-Generic.png
PASS: 4K simulation
```

This is a **simulation**, not a MediaPortal render on a 4K panel. It proves the
skin geometry and text placement scale to 3840x2160; the final sign-off still
needs a real 4K display.

DPI note: MediaPortal calls `SetProcessDPIAware`, so at 100%, 150% or 200%
Windows scaling on a 4K panel the physical skin layout stays 3840x2160 and the
skin scales from its 1920x1080 design. The simulated 4K render is therefore the
relevant geometry check; only font rasterization/readability still needs a
physical 4K/DPI run.

## Inputs needed from the user

1. A **3840x2160 display** (or a virtual display driver that exposes 3840x2160
   to MediaPortal).
2. Access to set Windows display scaling to **100%** and **150% or 200%**
   (a logoff may be required for a DPI change).
3. Confirmation of the target skins to test. The bundled layouts are
   DefaultWideHD, Backdrop, Apollo and the generic fallback; Titan or
   PureVisionHD would need to be installed separately.

## Procedure

```powershell
# 3840x2160, 100% scaling, MediaPortal fullscreen
powershell -NoProfile -ExecutionPolicy Bypass -File .\build-plugin.ps1 `
  -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
# copy dist\ShowTimes.dll and Skins\Backdrop\ShowTimesGUI.xml into the client
# start MediaPortal fullscreen and open ShowTimes
```

Repeat at 150%/200% scaling and, if available, with Titan/PureVisionHD.

Capture screenshots of:

- the schedule list and poster/detail pane,
- the header with provider, usage and metadata source,
- the bottom buttons and the next-update label,
- the setup dialog,
- the context menu.

## Acceptance criteria

- No clipped labels, posters or buttons at 3840x2160.
- Text remains readable at 150%/200% DPI.
- The list scrolls and the detail text does not overlap the poster.
- The provider/usage labels stay inside the header.
- Setup dialog controls remain reachable.
