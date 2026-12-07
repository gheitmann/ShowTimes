$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$newtonsoft = "C:\Program Files\Team MediaPortal\MediaPortal\Newtonsoft.Json.dll"
if (-not (Test-Path $newtonsoft)) { $newtonsoft = Join-Path $root "dist\Newtonsoft.Json.dll" }
if (-not (Test-Path $newtonsoft)) { throw "Newtonsoft.Json.dll not found: $newtonsoft" }
$outDir = Join-Path $root "Tests\bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "TestScheduleStore.exe"
& $csc /nologo /target:exe /platform:anycpu /out:$exe `
    "/reference:$newtonsoft" /reference:System.dll /reference:System.Core.dll `
    (Join-Path $root "Source\ShowTimesModels.cs") `
    (Join-Path $root "Source\ScheduleStore.cs") `
    (Join-Path $root "Tests\TestScheduleStore.cs")
if ($LASTEXITCODE -ne 0) { throw "Test compilation failed." }
Copy-Item $newtonsoft (Join-Path $outDir "Newtonsoft.Json.dll") -Force
& $exe
exit $LASTEXITCODE
