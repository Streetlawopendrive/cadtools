# run-acad.ps1 - Launch AutoCAD 2026 with startup script
# Run from repo root: .\tools\run-acad.ps1

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Launching AutoCAD 2026" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# AutoCAD 2026 path
$acadPath = "C:\Program Files\Autodesk\AutoCAD 2026\acad.exe"

# Alternative paths to check
$altPaths = @(
    "C:\Program Files\Autodesk\AutoCAD 2026\acad.exe",
    "C:\Program Files\Autodesk\AutoCAD 2025\acad.exe",
    "C:\Program Files\Autodesk\AutoCAD 2024\acad.exe"
)

# Find AutoCAD
$foundPath = $null
foreach ($path in $altPaths) {
    if (Test-Path $path) {
        $foundPath = $path
        break
    }
}

if (-not $foundPath) {
    Write-Host "ERROR: AutoCAD not found at any of these locations:" -ForegroundColor Red
    foreach ($path in $altPaths) {
        Write-Host "  $path" -ForegroundColor Gray
    }
    Write-Host ""
    Write-Host "Please install AutoCAD 2026 or update the path in this script." -ForegroundColor Yellow
    exit 1
}

# Get startup script path
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $scriptDir
$startupScript = Join-Path $repoRoot "bundle\OpenDriveCADPack.bundle\Contents\scripts\startup.scr"

if (-not (Test-Path $startupScript)) {
    Write-Host "WARNING: Startup script not found, launching without script" -ForegroundColor Yellow
    Write-Host "Path: $startupScript" -ForegroundColor Gray
    Write-Host ""

    Start-Process -FilePath $foundPath
} else {
    Write-Host "AutoCAD: $foundPath" -ForegroundColor Gray
    Write-Host "Script:  $startupScript" -ForegroundColor Gray
    Write-Host ""
    Write-Host "Launching..." -ForegroundColor Yellow

    # Launch with /b flag to run script at startup
    Start-Process -FilePath $foundPath -ArgumentList "/b", "`"$startupScript`""
}

Write-Host ""
Write-Host "AutoCAD is starting. The plugin will load automatically." -ForegroundColor Green
Write-Host ""
