$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
& (Join-Path $root "build.ps1") | Out-Host
$exe = Join-Path $root "dist\ShowTimesPoc.exe"
$config = Join-Path $root "config\cinemas.sample.json"
$fixture = Join-Path $root "Tests\fixtures\sample-us.json"
$stdout = & $exe --config $config --fixture $fixture 2>&1
$stdout | Out-Host
if ($LASTEXITCODE -ne 0) { throw "PoC failed with exit code $LASTEXITCODE" }
$text = ($stdout | Out-String)
foreach ($expected in @("The Hunger Games", "10:50am", "Violent Night 2", "2 days, 3 movie entries")) {
    if ($text -notmatch [regex]::Escape($expected)) {
        throw "Missing expected output: $expected"
    }
}
Write-Host "PASS: fixture parsing"
