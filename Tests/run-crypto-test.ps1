$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$outDir = Join-Path $root "Tests\bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "TestKeyProtector.exe"
& $csc /nologo /target:exe /platform:anycpu /out:$exe `
    /reference:System.dll /reference:System.Core.dll /reference:System.Security.dll `
    (Join-Path $root "Source\KeyProtector.cs") `
    (Join-Path $root "Tests\TestKeyProtector.cs")
if ($LASTEXITCODE -ne 0) { throw "Test compilation failed." }
& $exe
exit $LASTEXITCODE
