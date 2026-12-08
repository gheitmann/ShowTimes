param(
    [Parameter(Mandatory = $true)][string]$KeyFile,
    [string]$CinemaName = "CinemaxX Potsdamer Platz",
    [string]$Query = "",
    [string]$NewtonsoftPath = "C:\Program Files\Team MediaPortal\MediaPortal\Newtonsoft.Json.dll"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $NewtonsoftPath)) { $NewtonsoftPath = Join-Path $root "dist\Newtonsoft.Json.dll" }
if (-not (Test-Path $KeyFile)) { throw "Key file not found: $KeyFile" }
$outDir = Join-Path $root "Tests\bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "TestApiCinemaLive.exe"
& $csc /nologo /target:exe /platform:anycpu /out:$exe `
    "/reference:$NewtonsoftPath" /reference:System.dll /reference:System.Core.dll /reference:System.Net.dll `
    (Join-Path $root "Source\ShowTimesModels.cs") `
    (Join-Path $root "Source\IShowtimeProvider.cs") `
    (Join-Path $root "Source\ShowtimeProviders.cs") `
    (Join-Path $root "Source\ProviderHttp.cs") `
    (Join-Path $root "Source\ApiCinemaClient.cs") `
    (Join-Path $root "Source\ShowtimesApiClient.cs") `
    (Join-Path $root "Source\SerpApiClient.cs") `
    (Join-Path $root "Source\ApiUsageInfo.cs") `
    (Join-Path $root "Source\CinemaFinder.cs") `
    (Join-Path $root "Tests\TestApiCinemaLive.cs")
if ($LASTEXITCODE -ne 0) { throw "Test compilation failed." }
Copy-Item $NewtonsoftPath (Join-Path $outDir "Newtonsoft.Json.dll") -Force
& $exe $KeyFile $CinemaName $Query
exit $LASTEXITCODE
