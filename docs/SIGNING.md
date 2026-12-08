# MPEI signing and online update

Status: **not implemented**. `ShowTimes-1.4.0.mpe1` is built and install-tested
but not Authenticode-signed, and no online update feed is published.

## Inputs needed from the user

Provide these before signing can be implemented:

1. **Code-signing certificate**
   - PFX file path, or the certificate thumbprint in `Cert:\CurrentUser\My`.
   - PFX password (only through an environment variable, never in the repo).
   - Certificate subject/common name expected in the signature.
2. **Timestamp service**
   - URL, for example `http://timestamp.digicert.com` or the CA's URL.
3. **What to sign**
   - `ShowTimes.dll` only, MPE1 only, or both.
   - Whether the release ZIP should also be signed.
4. **Online update feed**
   - Stable HTTPS URL of the MPEI update XML, or the repository/host and
     credentials if ShowTimes should publish it.
   - Whether the feed points to GitHub Releases or a separate update server.

## Planned commands

Set secrets only in the environment:

```powershell
$env:SHOWTIMES_SIGN_PFX = "C:\secure\showtimes.pfx"
$env:SHOWTIMES_SIGN_PASSWORD = "..."
```

Sign the DLL before packaging and the MPE1 after packaging:

```powershell
signtool sign /f $env:SHOWTIMES_SIGN_PFX /p $env:SHOWTIMES_SIGN_PASSWORD `
  /tr http://timestamp.digicert.com /td sha256 /fd sha256 `
  .\dist\ShowTimes.dll

signtool sign /f $env:SHOWTIMES_SIGN_PFX /p $env:SHOWTIMES_SIGN_PASSWORD `
  /tr http://timestamp.digicert.com /td sha256 /fd sha256 `
  .\dist\ShowTimes-1.4.0.mpe1
```

Verify:

```powershell
signtool verify /pa /v .\dist\ShowTimes.dll
signtool verify /pa /v .\dist\ShowTimes-1.4.0.mpe1
```

The build script will get an optional `-Sign` switch only after the inputs
above are known; it will fail closed when signing is requested without a
certificate.

## Online update

MPEI online update needs a versioned XML file on a stable HTTPS URL plus the
signed MPE1. The exact schema and hosting location depend on the update source
(GitHub Releases versus a dedicated server), so the URL/credentials are
required before this can be wired into the release step.
