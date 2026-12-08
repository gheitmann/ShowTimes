param(
    [string]$Root = (Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path))
)

$ErrorActionPreference = "Stop"
$files = @(
    "Skins\DefaultWideHD\ShowTimesGUI.xml",
    "Skins\Backdrop\ShowTimesGUI.xml",
    "Skins\Apollo\ShowTimesGUI.xml",
    "Skins\Generic\ShowTimesGUI.xml"
)
$required = @(2, 3, 4, 50, 51, 52, 53, 55, 56, 57, 58, 59)
$failures = 0

function Fail([string]$message) {
    Write-Host "FAIL: $message"
    $script:failures++
}

foreach ($relative in $files) {
    $path = Join-Path $Root $relative
    if (-not (Test-Path $path)) {
        Fail "$relative is missing"
        continue
    }
    try {
        [xml]$xml = Get-Content $path -Raw
    } catch {
        Fail "$relative is not valid XML: $($_.Exception.Message)"
        continue
    }
    if ($xml.window.id -ne "7111992") {
        Fail "$relative has window id $($xml.window.id)"
        continue
    }

    $controls = @($xml.window.controls.control)
    $ids = @{}
    $boundsOk = $true
    foreach ($control in $controls) {
        $id = [int]$control.id
        if ($ids.ContainsKey($id)) {
            Fail "$relative has duplicate control id $id"
        } else {
            $ids[$id] = $true
        }
        if ([string]$control.visible -eq "no") {
            continue
        }
        $x = [int]$control.posX
        $y = [int]$control.posY
        $w = [int]$control.width
        $h = [int]$control.height
        if ($x -lt 0 -or $y -lt 0 -or $w -le 0 -or $h -le 0) {
            Fail "$relative control $id has invalid position or size"
            $boundsOk = $false
        } elseif ($x + $w -gt 1920 -or $y + $h -gt 1080) {
            Fail "$relative control $id exceeds the 1920x1080 design ($x,$y ${w}x${h})"
            $boundsOk = $false
        }
    }
    foreach ($id in $required) {
        if (-not $ids.ContainsKey($id)) {
            Fail "$relative is missing required control id $id"
        }
    }
    $labels = @($controls | ForEach-Object { $_.label } | Where-Object { $_ })
    if ($labels -notcontains "#st_provider") {
        Fail "$relative is missing the #st_provider label"
    }
    if ($labels -notcontains "#st_api_usage") {
        Fail "$relative is missing the #st_api_usage label"
    }
    if ($boundsOk) {
        Write-Host "PASS: $relative ($($controls.Count) controls, 1920x1080)"
    }
}

if ($failures -eq 0) {
    Write-Host "PASS: SkinMatrix"
    exit 0
}
Write-Host "FAIL: SkinMatrix ($failures failures)"
exit 1
