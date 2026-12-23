# ShowTimes 1.5.18

Status line without trailing period.

## Changed

- `#st_status` no longer ends with a period after the cinema name:
  `12 Filmeinträge von Cineplex` instead of `12 Filmeinträge von Cineplex.`
  (English: `12 movie entries from Cineplex`).

## Verification

- Compiled against the MediaPortal 1.39 assemblies.
- Status text built in `ShowTimesWindow.RebuildList` no longer appends `"."`.

## Assets

- `ShowTimes-1.5.18.mpe1` - installer package
- `ShowTimes-1.5.18-Prototype.zip` - portable files
- both with `.sha256` checksums
