# SPDX-License-Identifier: GPL-3.0-only
# Copyright (C) 2026 DavidForero22
# Additional term under GPL section 7(b): see NOTICE.

<#
.SYNOPSIS
    Builds the Linux AppImage and its update files with Velopack. Publishes nothing.

.EXAMPLE
    ./scripts/package-linux.ps1
    Builds the version defined in desktop/Breaksy.Desktop.csproj into publish/linux-releases.

.EXAMPLE
    ./scripts/package-linux.ps1 -Version 1.0.1
    Builds another version in the same folder, so that an installed 1.0.0 can update to it.
#>
param(
    # SemVer version. Defaults to <Version> in desktop/Breaksy.Desktop.csproj.
    [string]$Version,
    [string]$OutputDir
)

$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'desktop/Breaksy.Desktop.csproj'
$publishDir = Join-Path $root 'publish/linux-app'
if (-not $OutputDir) { $OutputDir = Join-Path $root 'publish/linux-releases' }

if (-not $Version) {
    $Version = ([xml](Get-Content $project)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
}
if (-not $Version) { throw 'No se ha indicado -Version y no hay <Version> en desktop/Breaksy.Desktop.csproj.' }

Push-Location $root
try {
    dotnet tool restore
    if ($LASTEXITCODE) { throw 'dotnet tool restore falló.' }

    Write-Host "==> Publicando Breaksy $Version (self-contained, linux-x64)" -ForegroundColor Cyan
    if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
    dotnet publish $project -c Release -r linux-x64 --self-contained true -p:Version=$Version -o $publishDir
    if ($LASTEXITCODE) { throw 'dotnet publish falló.' }

    Write-Host "==> Empaquetando el AppImage" -ForegroundColor Cyan
    dotnet vpk '[linux]' pack `
        --packId Breaksy `
        --runtime linux-x64 `
        --packVersion $Version `
        --packTitle Breaksy `
        --packDir $publishDir `
        --mainExe Breaksy.Desktop `
        --icon (Join-Path $root 'assets/icon/icon.png') `
        --categories Utility `
        --outputDir $OutputDir
    if ($LASTEXITCODE) { throw 'vpk pack falló.' }

    Write-Host "Listo: $OutputDir" -ForegroundColor Green
}
finally {
    Pop-Location
}
