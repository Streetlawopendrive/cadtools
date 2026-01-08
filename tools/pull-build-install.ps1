# pull-build-install.ps1 - One-shot update: git pull + build + install
# Run from repo root: .\tools\pull-build-install.ps1

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "╔══════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║       OpenDriveCADPack - One-Shot Update                 ║" -ForegroundColor Cyan
Write-Host "╚══════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $scriptDir

# Change to repo root for git operations
Push-Location $repoRoot

try {
    # Step 1: Git Pull
    Write-Host "Step 1/3: Pulling latest changes..." -ForegroundColor Yellow
    Write-Host "─────────────────────────────────────" -ForegroundColor Gray
    git pull

    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "GIT PULL FAILED" -ForegroundColor Red
        exit 1
    }
    Write-Host ""

    # Step 2: Build
    Write-Host "Step 2/3: Building..." -ForegroundColor Yellow
    Write-Host "─────────────────────────────────────" -ForegroundColor Gray
    & "$scriptDir\build.ps1"

    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "BUILD FAILED" -ForegroundColor Red
        exit 1
    }

    # Step 3: Install
    Write-Host "Step 3/3: Installing..." -ForegroundColor Yellow
    Write-Host "─────────────────────────────────────" -ForegroundColor Gray
    & "$scriptDir\install.ps1"

    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "INSTALL FAILED" -ForegroundColor Red
        exit 1
    }

    Write-Host ""
    Write-Host "╔══════════════════════════════════════════════════════════╗" -ForegroundColor Green
    Write-Host "║       UPDATE COMPLETE                                    ║" -ForegroundColor Green
    Write-Host "╚══════════════════════════════════════════════════════════╝" -ForegroundColor Green
    Write-Host ""
    Write-Host "  - Pulled latest from git" -ForegroundColor White
    Write-Host "  - Built Release configuration" -ForegroundColor White
    Write-Host "  - Installed to ApplicationPlugins" -ForegroundColor White
    Write-Host ""
    Write-Host "Run .\tools\run-acad.ps1 to launch AutoCAD" -ForegroundColor Yellow
    Write-Host ""

} finally {
    Pop-Location
}
