# SPDX-License-Identifier: GPL-3.0-only
# Copyright (C) 2026 DavidForero22
# Additional term under GPL section 7(b): see NOTICE.

<#
.SYNOPSIS
    Builds the Windows installer and the Linux AppImage with Velopack and, optionally, publishes both
    in the same GitHub release.

.EXAMPLE
    ./scripts/release.ps1
    Builds both with the version defined in src/Breaksy.csproj (local only).

.EXAMPLE
    ./scripts/release.ps1 -Version 0.2.0 -Upload
    Builds version 0.2.0 and publishes it on GitHub Releases, where existing installations will see it.
#>
param(
    # SemVer version (e.g. 0.2.0). Defaults to <Version> in src/Breaksy.csproj.
    [string]$Version,
    # Publish on GitHub Releases. Uses the GitHub CLI session (gh auth login).
    [switch]$Upload
)

$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'src/Breaksy.csproj'
$publishDir = Join-Path $root 'publish'
$releasesDir = Join-Path $root 'Releases'
# Each system keeps its own files; the names don't collide inside a release
$linuxDir = Join-Path $releasesDir 'linux'
$icon = Join-Path $root 'assets/icon/icon.ico'
$repoUrl = 'https://github.com/DavidForero22/Breaksy'

if (-not $Version) {
    $Version = ([xml](Get-Content $project)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
}
if (-not $Version) { throw 'No se ha indicado -Version y no hay <Version> en src/Breaksy.csproj.' }

# The token is only needed to upload the release; it is taken from the GitHub CLI session
# (or from GITHUB_TOKEN if defined, e.g. in CI).
if ($Upload -and -not (Get-Command gh -ErrorAction SilentlyContinue)) {
    throw 'Para -Upload hace falta GitHub CLI (gh): https://cli.github.com'
}
$token = $env:GITHUB_TOKEN
if ($Upload -and -not $token) {
    $token = gh auth token
    if ($LASTEXITCODE -or -not $token) { throw 'No hay sesión en GitHub CLI. Ejecuta "gh auth login" primero.' }
}

Push-Location $root
try {
    # The tag points to the code that is built, whatever the default branch has. It must be pushed.
    $commit = git rev-parse HEAD
    Write-Host "==> Restaurando herramientas (vpk)" -ForegroundColor Cyan
    dotnet tool restore
    if ($LASTEXITCODE) { throw 'dotnet tool restore falló.' }

    Write-Host "==> Publicando Breaksy $Version (self-contained, win-x64)" -ForegroundColor Cyan
    if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
    dotnet publish $project -c Release -r win-x64 --self-contained true -p:Version=$Version -o $publishDir
    if ($LASTEXITCODE) { throw 'dotnet publish falló.' }

    # Start from a clean folder: leftovers from previous runs would make vpk pack fail
    if (Test-Path $releasesDir) { Remove-Item $releasesDir -Recurse -Force }

    # Download the latest published version to generate delta (smaller) updates.
    # If there is no release yet, continue without deltas.
    Write-Host "==> Descargando la última release (para deltas)" -ForegroundColor Cyan
    dotnet vpk download github --repoUrl $repoUrl -o $releasesDir
    if ($LASTEXITCODE) { Write-Warning 'No se pudo descargar la release anterior; se generará sin deltas.' }

    Write-Host "==> Empaquetando instalador" -ForegroundColor Cyan
    dotnet vpk pack `
        --packId Breaksy `
        --runtime win-x64 `
        --packVersion $Version `
        --packTitle Breaksy `
        --packDir $publishDir `
        --mainExe Breaksy.exe `
        --icon $icon `
        --outputDir $releasesDir
    if ($LASTEXITCODE) { throw 'vpk pack falló.' }

    # Zipped installer, to clearly tell it apart from the portable .zip on the release page
    $setupExe = Join-Path $releasesDir 'Breaksy-win-Setup.exe'
    $setupZip = Join-Path $releasesDir 'Breaksy-win-Setup.zip'
    Write-Host "==> Comprimiendo instalador en Breaksy-win-Setup.zip" -ForegroundColor Cyan
    Compress-Archive -Path $setupExe -DestinationPath $setupZip -Force

    # The Linux download links point to the latest release, so every release carries the AppImage
    Write-Host "==> Descargando la última release de Linux (para deltas)" -ForegroundColor Cyan
    dotnet vpk download github --repoUrl $repoUrl --channel linux -o $linuxDir
    if ($LASTEXITCODE) { Write-Warning 'No hay release anterior de Linux; se generará sin deltas.' }

    & (Join-Path $PSScriptRoot 'package-linux.ps1') -Version $Version -OutputDir $linuxDir

    if ($Upload) {
        Write-Host "==> Publicando v$Version en GitHub Releases" -ForegroundColor Cyan
        dotnet vpk upload github `
            --repoUrl $repoUrl `
            --token $token `
            --publish `
            --releaseName "Breaksy $Version" `
            --tag "v$Version" `
            --targetCommitish $commit `
            --outputDir $releasesDir
        if ($LASTEXITCODE) { throw 'vpk upload falló.' }

        Write-Host "==> Añadiendo el AppImage de Linux a la release" -ForegroundColor Cyan
        dotnet vpk upload github `
            --repoUrl $repoUrl `
            --token $token `
            --channel linux `
            --merge `
            --publish `
            --releaseName "Breaksy $Version" `
            --tag "v$Version" `
            --targetCommitish $commit `
            --outputDir $linuxDir
        if ($LASTEXITCODE) { throw 'vpk upload de Linux falló.' }

        # vpk only uploads its own files; the installer .zip is added with GitHub CLI
        Write-Host "==> Añadiendo Breaksy-win-Setup.zip a la release" -ForegroundColor Cyan
        $env:GH_TOKEN = $token
        gh release upload "v$Version" $setupZip --repo $repoUrl --clobber
        if ($LASTEXITCODE) { throw 'No se pudo subir Breaksy-win-Setup.zip a la release.' }

        # The loose .exe duplicates the .zip and is confusing on the release page
        Write-Host "==> Quitando Breaksy-win-Setup.exe suelto de la release" -ForegroundColor Cyan
        gh release delete-asset "v$Version" 'Breaksy-win-Setup.exe' --repo $repoUrl --yes
        if ($LASTEXITCODE) { Write-Warning 'No se pudo quitar Breaksy-win-Setup.exe de la release.' }

        # Notes with the download links, built from the scripts/release-notes.md template
        Write-Host "==> Añadiendo notas de descarga a la release" -ForegroundColor Cyan
        $notes = (Get-Content (Join-Path $PSScriptRoot 'release-notes.md') -Raw -Encoding UTF8).Replace('{{VERSION}}', $Version)
        $notesFile = Join-Path $releasesDir 'release-notes.md'
        [IO.File]::WriteAllText($notesFile, $notes, [Text.UTF8Encoding]::new($false))
        gh release edit "v$Version" --repo $repoUrl --notes-file $notesFile
        if ($LASTEXITCODE) { Write-Warning 'No se pudieron añadir las notas a la release.' }
    }

    Write-Host ""
    Write-Host "Listo. Instalador: $setupZip | Portable: $(Join-Path $releasesDir 'Breaksy-win-Portable.zip') | Linux: $(Join-Path $linuxDir 'Breaksy.AppImage')" -ForegroundColor Green
}
finally {
    Pop-Location
}
