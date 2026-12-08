param(
    [string]$NewtonsoftPath = "C:\Program Files\Team MediaPortal\MediaPortal\Newtonsoft.Json.dll"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $NewtonsoftPath)) { $NewtonsoftPath = Join-Path $root "dist\Newtonsoft.Json.dll" }
if (-not (Test-Path $NewtonsoftPath)) { throw "Newtonsoft.Json.dll not found." }
$outDir = Join-Path $root "Tests\bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "TestMetadataFallbacks.exe"
& $csc /nologo /target:exe /platform:anycpu /out:$exe `
    "/reference:$NewtonsoftPath" /reference:System.dll /reference:System.Core.dll /reference:System.Net.dll `
    (Join-Path $root "Source\ShowTimesModels.cs") `
    (Join-Path $root "Source\TmdbClient.cs") `
    (Join-Path $root "Source\OmdbClient.cs") `
    (Join-Path $root "Source\FanartClient.cs") `
    (Join-Path $root "Tests\TestMetadataFallbacks.cs")
if ($LASTEXITCODE -ne 0) { throw "Test compilation failed." }
Copy-Item $NewtonsoftPath (Join-Path $outDir "Newtonsoft.Json.dll") -Force
& $exe (Join-Path $root "Tests\fixtures\omdb.json") (Join-Path $root "Tests\fixtures\fanart.json")
exit $LASTEXITCODE
