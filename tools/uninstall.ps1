# uninstall.ps1 - Uninstall OpenDriveCADPack from AutoCAD
# Run from repo root: .\tools\uninstall.ps1

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Uninstalling OpenDriveCADPack" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$appPlugins = "$env:APPDATA\Autodesk\ApplicationPlugins"
$destBundle = Join-Path $appPlugins "OpenDriveCADPack.bundle"

if (Test-Path $destBundle) {
    Write-Host "Removing bundle..." -ForegroundColor Yellow
    Remove-Item -Path $destBundle -Recurse -Force

    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  UNINSTALL SUCCESSFUL" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Removed: $destBundle" -ForegroundColor Gray
    Write-Host ""
} else {
    Write-Host "OpenDriveCADPack is not installed." -ForegroundColor Yellow
    Write-Host "Path not found: $destBundle" -ForegroundColor Gray
    Write-Host ""
}
