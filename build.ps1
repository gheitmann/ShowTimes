param(
    [string]$MediaPortalPath = "C:\Program Files\Team MediaPortal\MediaPortal",
    [string]$Output = "dist"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$newtonsoft = Join-Path $MediaPortalPath "Newtonsoft.Json.dll"

foreach ($file in @($csc, $newtonsoft)) {
    if (-not (Test-Path $file)) { throw "Required file not found: $file" }
}

if (-not [System.IO.Path]::IsPathRooted($Output)) { $Output = Join-Path $root $Output }
if (-not (Test-Path $Output)) { New-Item -ItemType Directory -Path $Output | Out-Null }
$Output = (Resolve-Path $Output).Path
$exe = Join-Path $Output "ShowTimesPoc.exe"

& $csc /nologo /target:exe /platform:anycpu /optimize+ /warn:0 "/out:$exe" `
    "/reference:$newtonsoft" `
    /reference:System.dll /reference:System.Core.dll `
    (Join-Path $root "Source\Program.cs")
if ($LASTEXITCODE -ne 0) { throw "Compilation failed." }
Copy-Item $newtonsoft (Join-Path $Output "Newtonsoft.Json.dll") -Force

Write-Host "Built $exe"
