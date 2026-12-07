param(
    [string]$MediaPortalPath = "C:\Program Files\Team MediaPortal\MediaPortal"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$outDir = Join-Path $root "Tests\bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "TestSetupForm.exe"
Copy-Item (Join-Path $root "dist\ShowTimes.dll") (Join-Path $outDir "ShowTimes.dll") -Force
& $csc /nologo /target:exe /platform:anycpu /out:$exe `
    "/reference:$MediaPortalPath\Core.dll" `
    "/reference:$MediaPortalPath\Utils.dll" `
    "/reference:$MediaPortalPath\Common.Utils.dll" `
    "/reference:$MediaPortalPath\plugins\Windows\Dialogs.dll" `
    "/reference:$MediaPortalPath\Newtonsoft.Json.dll" `
    "/reference:$outDir\ShowTimes.dll" `
    /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll `
    /reference:System.Windows.Forms.dll /reference:System.Xml.dll /reference:System.Security.dll `
    (Join-Path $root "Tests\TestSetupForm.cs")
if ($LASTEXITCODE -ne 0) { throw "Test compilation failed." }
& $exe
exit $LASTEXITCODE
