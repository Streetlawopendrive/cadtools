# build.ps1 - Build OpenDriveCADPack
# Run from repo root: .\tools\build.ps1

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Building OpenDriveCADPack" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Get script directory and repo root
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $scriptDir
$projectPath = Join-Path $repoRoot "src\OpenDriveCADPack\OpenDriveCADPack.csproj"

# Check if project exists
if (-not (Test-Path $projectPath)) {
    Write-Host "ERROR: Project not found at $projectPath" -ForegroundColor Red
    exit 1
}

# Build
Write-Host "Building project..." -ForegroundColor Yellow
dotnet build $projectPath -c Release

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "BUILD FAILED" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  BUILD SUCCESSFUL" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "DLL copied to: bundle\OpenDriveCADPack.bundle\Contents\" -ForegroundColor Gray
Write-Host ""
Write-Host "Next: Run .\tools\install.ps1 to install to AutoCAD" -ForegroundColor Yellow
Write-Host ""
