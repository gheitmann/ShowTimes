$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$newtonsoft = Join-Path $root "dist\Newtonsoft.Json.dll"
if (-not (Test-Path $newtonsoft)) {
    $newtonsoft = "C:\Program Files\Team MediaPortal\MediaPortal\Newtonsoft.Json.dll"
}
$outDir = Join-Path $root "Tests\bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "TestClient.exe"
& $csc /nologo /target:exe /platform:anycpu /out:$exe `
    "/reference:$newtonsoft" /reference:System.dll /reference:System.Core.dll `
    (Join-Path $root "Source\ShowTimesModels.cs") `
    (Join-Path $root "Source\ApiUsageInfo.cs") `
    (Join-Path $root "Source\IShowtimeProvider.cs") `
    (Join-Path $root "Source\ShowtimeProviders.cs") `
    (Join-Path $root "Source\ProviderHttp.cs") `
    (Join-Path $root "Source\SerpApiClient.cs") `
    (Join-Path $root "Source\ApiCinemaClient.cs") `
    (Join-Path $root "Source\ShowtimesApiClient.cs") `
    (Join-Path $root "Tests\TestClient.cs")
if ($LASTEXITCODE -ne 0) { throw "Test compilation failed." }
Copy-Item $newtonsoft (Join-Path $outDir "Newtonsoft.Json.dll") -Force
& $exe (Join-Path $root "Tests\fixtures\sample-us.json")
if ($LASTEXITCODE -ne 0) { throw "Fixture test failed." }
Write-Host "PASS: SerpApiClient fixture"
