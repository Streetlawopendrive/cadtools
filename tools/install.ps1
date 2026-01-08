# install.ps1 - Install OpenDriveCADPack to AutoCAD
# Run from repo root: .\tools\install.ps1

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Installing OpenDriveCADPack" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Get paths
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $scriptDir
$sourceBundle = Join-Path $repoRoot "bundle\OpenDriveCADPack.bundle"
$appPlugins = "$env:APPDATA\Autodesk\ApplicationPlugins"
$destBundle = Join-Path $appPlugins "OpenDriveCADPack.bundle"

# Check if source bundle exists
if (-not (Test-Path $sourceBundle)) {
    Write-Host "ERROR: Bundle not found at $sourceBundle" -ForegroundColor Red
    Write-Host "Run .\tools\build.ps1 first" -ForegroundColor Yellow
    exit 1
}

# Check if DLL exists in bundle
$dllPath = Join-Path $sourceBundle "Contents\OpenDriveCADPack.dll"
if (-not (Test-Path $dllPath)) {
    Write-Host "ERROR: DLL not found in bundle" -ForegroundColor Red
    Write-Host "Run .\tools\build.ps1 first" -ForegroundColor Yellow
    exit 1
}

# Create ApplicationPlugins folder if needed
if (-not (Test-Path $appPlugins)) {
    Write-Host "Creating ApplicationPlugins folder..." -ForegroundColor Yellow
    New-Item -ItemType Directory -Path $appPlugins -Force | Out-Null
}

# Remove existing installation
if (Test-Path $destBundle) {
    Write-Host "Removing previous installation..." -ForegroundColor Yellow
    Remove-Item -Path $destBundle -Recurse -Force
}

# Copy bundle
Write-Host "Copying bundle to ApplicationPlugins..." -ForegroundColor Yellow
Copy-Item -Path $sourceBundle -Destination $destBundle -Recurse -Force

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  INSTALLATION SUCCESSFUL" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Installed to: $destBundle" -ForegroundColor Gray
Write-Host ""
Write-Host "IMPORTANT: If AutoCAD blocks loading, add Trusted Location:" -ForegroundColor Yellow
Write-Host "  $appPlugins" -ForegroundColor White
Write-Host ""
Write-Host "To add trusted location in AutoCAD:" -ForegroundColor Gray
Write-Host "  1. Type OPTIONS" -ForegroundColor Gray
Write-Host "  2. Go to Files > Trusted Locations" -ForegroundColor Gray
Write-Host "  3. Add the path above" -ForegroundColor Gray
Write-Host ""
Write-Host "Next: Run .\tools\run-acad.ps1 to launch AutoCAD" -ForegroundColor Yellow
Write-Host ""
