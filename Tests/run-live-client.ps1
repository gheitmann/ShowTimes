param(
    [Parameter(Mandatory = $true)]
    [string]$KeyFile,
    [string]$CinemaName,
    [string]$Location
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$newtonsoft = "C:\Program Files\Team MediaPortal\MediaPortal\Newtonsoft.Json.dll"
if (-not (Test-Path $newtonsoft)) { throw "Newtonsoft.Json.dll not found: $newtonsoft" }
$outDir = Join-Path $root "Tests\bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "TestLiveClient.exe"
& $csc /nologo /target:exe /platform:anycpu /out:$exe `
    "/reference:$newtonsoft" /reference:System.dll /reference:System.Core.dll `
    (Join-Path $root "Source\ShowTimesModels.cs") `
    (Join-Path $root "Source\SerpApiClient.cs") `
    (Join-Path $root "Tests\TestLiveClient.cs")
if ($LASTEXITCODE -ne 0) { throw "Test compilation failed." }
Copy-Item $newtonsoft (Join-Path $outDir "Newtonsoft.Json.dll") -Force
if ($CinemaName) {
    if ($Location) {
        & $exe (Resolve-Path $KeyFile).Path $CinemaName $Location
    } else {
        & $exe (Resolve-Path $KeyFile).Path $CinemaName
    }
} else {
    & $exe (Resolve-Path $KeyFile).Path
}
exit $LASTEXITCODE
