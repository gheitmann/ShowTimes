# ShowTimes 1.5.4

catavolt asked for `Heute: Titel des Films` instead of `Heute  -  Titel` in the
schedule list.

## Change

- The list item label is now built as `<day label>: <movie title>`; the
  separator is a colon, not the old `"  -  "` string with two spaces on each
  side.
- If a provider delivers no day label, the item shows the movie title alone
  (no leading colon).

Everything else (facade, details pane, trailer hand-off, `st_*` properties for
the Trailers plugin) is unchanged.

## Verification

- `ShowTimes.dll` 1.5.4.0, AnyCPU, compiled with `csc.exe` (no errors).
- Binary check: the string `"  -  "` is gone from the assembly, the new
  separator is present, version resource reads 1.5.4.0.
- `ShowTimes-1.5.4.mpe1` built from `packaging/mpe1.json`, `verify_mpe1.py`
  reports 11 payload entries, `OK`.
- SHA256:
  - `ShowTimes-1.5.4.mpe1` `14a827e290a5939415404d2036f0d15223a21eacd5c7a42506a5fbc06a0abb2e`
  - `ShowTimes-1.5.4-Prototype.zip` `0c159ea0842dd30135138bbc030131ab5e07aaf2b1c333244e671f622d8bd945`
- No client run for this build: the change is a single label string, the code
  path around it is untouched.
