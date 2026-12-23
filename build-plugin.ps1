param(
    [string]$MediaPortalPath = "C:\Program Files\Team MediaPortal\MediaPortal",
    [string]$Output = "dist"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$source = Join-Path $root "Source"
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$core = Join-Path $MediaPortalPath "Core.dll"
$utils = Join-Path $MediaPortalPath "Utils.dll"
$commonUtils = Join-Path $MediaPortalPath "Common.Utils.dll"
$dialogs = Join-Path $MediaPortalPath "plugins\Windows\Dialogs.dll"
$newtonsoft = Join-Path $MediaPortalPath "Newtonsoft.Json.dll"

foreach ($file in @($csc, $core, $utils, $commonUtils, $dialogs, $newtonsoft)) {
    if (-not (Test-Path $file)) { throw "Required file not found: $file" }
}
if (-not [System.IO.Path]::IsPathRooted($Output)) { $Output = Join-Path $root $Output }
if (-not (Test-Path $Output)) { New-Item -ItemType Directory -Path $Output | Out-Null }
$Output = (Resolve-Path $Output).Path
$dll = Join-Path $Output "ShowTimes.dll"

& $csc /nologo /target:library /platform:anycpu /optimize+ /warn:0 "/out:$dll" `
    "/reference:$core" "/reference:$utils" "/reference:$commonUtils" "/reference:$dialogs" "/reference:$newtonsoft" `
    /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll `
    /reference:System.Windows.Forms.dll /reference:System.Xml.dll /reference:System.Security.dll `
    "/resource:$root\Resources\PluginIcon.png,ShowTimes.PluginIcon.png" `
    "/resource:$root\Resources\PluginIconDisabled.png,ShowTimes.PluginIconDisabled.png" `
    (Join-Path $source "ShowTimesModels.cs") `
    (Join-Path $source "TrailerPlayback.cs") `
    (Join-Path $source "KeyProtector.cs") `
    (Join-Path $source "Localization.cs") `
    (Join-Path $source "ApiUsageInfo.cs") `
    (Join-Path $source "CacheMaintenance.cs") `
    (Join-Path $source "ScheduleStore.cs") `
    (Join-Path $source "ShowTimesSettings.cs") `
    (Join-Path $source "IShowtimeProvider.cs") `
    (Join-Path $source "ShowtimeProviders.cs") `
    (Join-Path $source "ProviderHttp.cs") `
    (Join-Path $source "SerpApiClient.cs") `
    (Join-Path $source "ApiCinemaClient.cs") `
    (Join-Path $source "ShowtimesApiClient.cs") `
    (Join-Path $source "TmdbClient.cs") `
    (Join-Path $source "FanartClient.cs") `
    (Join-Path $source "OmdbClient.cs") `
    (Join-Path $source "CinemaFinder.cs") `
    (Join-Path $source "CinemaSearchForm.cs") `
    (Join-Path $source "ShowTimesSetupForm.cs") `
    (Join-Path $source "ShowTimesWindow.cs") `
    (Join-Path $source "Properties\AssemblyInfo.cs")
if ($LASTEXITCODE -ne 0) { throw "Compilation failed." }

$assembly = [Reflection.AssemblyName]::GetAssemblyName($dll)
Write-Host ("Built {0} {1} {2}" -f $assembly.Name, $assembly.Version, $assembly.ProcessorArchitecture)

$stage = Join-Path $Output "package"
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Path (Join-Path $stage "Plugins\Windows") -Force | Out-Null
Copy-Item $dll (Join-Path $stage "Plugins\Windows\ShowTimes.dll")
Copy-Item (Join-Path $root "Skins") $stage -Recurse -Force
Copy-Item (Join-Path $root "README.md") $stage
Copy-Item (Join-Path $root "SKINNING.md") $stage
Copy-Item (Join-Path $root "NOTICE.md") $stage
Copy-Item (Join-Path $root "LICENSE") $stage
Copy-Item (Join-Path $root "docs") $stage -Recurse
$zip = Join-Path $Output "ShowTimes-1.5.15-Prototype.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $stage "*") -DestinationPath $zip -CompressionLevel Optimal
Write-Host "Packaged $zip"

$mpe1 = Join-Path $Output "ShowTimes-1.5.15.mpe1"
python (Join-Path $root "tools\build_mpe1.py") --config (Join-Path $root "packaging\mpe1.json") --output $mpe1
if ($LASTEXITCODE -ne 0) { throw "MPE1 build failed." }
python (Join-Path $root "tools\verify_mpe1.py") $mpe1
if ($LASTEXITCODE -ne 0) { throw "MPE1 verification failed." }
