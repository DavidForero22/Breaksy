# Local development

[⬅️ Back to README](../../README.md)

🌐 **English** | [Español](../es/local-development.md)

Everything you need to build, run, debug and publish Breaksy on your own.

## Table of contents

- [Requirements](#requirements)
- [Getting the code](#getting-the-code)
- [Building](#building)
- [Running](#running)
- [Debugging](#debugging)
- [Local data used by the application](#local-data-used-by-the-application)
- [Creating a standalone build](#creating-a-standalone-build)
- [Generating the installer](#generating-the-installer)
- [Publishing a release](#publishing-a-release)
- [How the installed application updates](#how-the-installed-application-updates)
- [Adding or changing built-in assets](#adding-or-changing-built-in-assets)
- [Adding or changing interface texts](#adding-or-changing-interface-texts)
- [Project conventions](#project-conventions)
- [Troubleshooting](#troubleshooting)

## Requirements

| Tool | Purpose | Required |
|---|---|---|
| Windows 10 or 11 | The application uses WPF, WinForms and `user32.dll`. | Yes |
| [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | Building and running. | Yes |
| Git | Cloning the repository. | Yes |
| Visual Studio 2026 with *.NET desktop development*, or JetBrains Rider | Graphical debugging and XAML designer. | No |
| [GitHub CLI](https://cli.github.com) (`gh`) | Publishing releases on GitHub Releases. | Only to publish |
| PowerShell 5.1+ | Running `scripts/release.ps1`. | Only for the installer/publishing |

The [Velopack](https://velopack.io) `vpk` tool is not installed by hand: it is declared as a local tool in `.config/dotnet-tools.json` and the release script restores it.

Check the SDK with:

```powershell
dotnet --list-sdks
```

## Getting the code

```powershell
git clone https://github.com/DavidForero22/Breaksy.git
```

```powershell
cd Breaksy
```

The main branch is `master`.

## Building

From the repository root:

```powershell
dotnet build Breaksy.sln
```

In Release mode:

```powershell
dotnet build Breaksy.sln -c Release
```

The executable ends up in `src/bin/<Configuration>/net10.0-windows/Breaksy.exe`. The build copies next to it:

- The whole `assets/` folder (`Content` rule in `src/Breaksy.csproj`).
- The PDF `docs/Guía de Personalización Breaksy.pdf`, opened by the **Open guide (PDF)** button in the settings.

## Running

With the .NET CLI:

```powershell
dotnet run --project src/Breaksy.csproj
```

Or the already built executable:

```powershell
.\src\bin\Debug\net10.0-windows\Breaksy.exe
```

From Visual Studio or Rider, open `Breaksy.sln` and press **F5** (with debugging) or **Ctrl+F5** (without debugging).

> When running from source, update checks are disabled (they only work in the version installed with Velopack) and the version is shown as *development*.

## Debugging

### Shortening the timings

You don't need to wait 20 minutes to reach a block:

- **Settings → Application → Durations**: change the work minutes, warning minutes and break seconds. They are saved in `settings.json`, so remember to restore them (20 min / 1 min / 40 s).
- **Settings → Developer → Force state**: jump straight to any state. It ignores the normal transition rules (see [State machine](state-machine.md#forcing-a-state)).

> If you force `Blocked1`, `Blocked2` or `Sleeping` with the Intermediate or Strict level, **the keyboard is really locked**, including for the debugger. Get out with the **Rest** button using the mouse, or lower the level to **Light** before testing.

### Logging

`LogService` keeps the last 1000 lines in memory and also writes them to the debug output (`System.Diagnostics.Debug`). To see them:

- **Settings → Developer → Debug console → Open**: a window with the full history, filters by source and by errors, and copying of the selected lines (Ctrl+C) or all of them.
- The **Output** window in Visual Studio/Rider while debugging.

No log file is written to disk.

### Keyboard lock while debugging

The keyboard hook runs on the UI thread. If you stop execution at a breakpoint while the keyboard is locked, Windows may remove the hook once its timeout is exceeded, or the system may notice keyboard lag. Avoid putting breakpoints in `KeyboardHookService.HookCallback` and use the **Light** level when stepping through blocks.

## Local data used by the application

| Path | Contents | How to reset it |
|---|---|---|
| `%AppData%\Breaksy\settings.json` | User preferences (language, level, durations, mutes...). | Delete the file with the app closed. |
| `%AppData%\Breaksy\assets\` | Images, audio and texts customized by the user. | Delete the folder, or use **Defaults** in the character editor. |
| `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, value `Breaksy` | Start with Windows. | Turn off **Start with Windows** in the settings. |
| `%LocalAppData%\Breaksy\` | Velopack installation (installed version only). | Uninstall from **Windows Settings → Apps**. |

These paths are shared between the development version and the installed one: if you have both on the same computer, they share settings and customization.

## Creating a standalone build

To get a folder that works on another computer without .NET installed:

```powershell
dotnet publish src/Breaksy.csproj -c Release -r win-x64 --self-contained true -o publish
```

The result is placed in `publish/` (ignored by Git). Just copy the folder and run `Breaksy.exe`. This build does not update itself; use the installer for that.

## Generating the installer

```powershell
powershell -ExecutionPolicy Bypass -File ./scripts/release.ps1
```

By default it uses the `<Version>` in `src/Breaksy.csproj`. To specify another one:

```powershell
powershell -ExecutionPolicy Bypass -File ./scripts/release.ps1 -Version 0.3.0
```

The script:

1. Restores `vpk` (`dotnet tool restore`).
2. Publishes the app *self-contained* for `win-x64` into `publish/`.
3. Downloads the latest GitHub release to generate *delta* updates (if there is none, it continues without deltas).
4. Packages with `vpk pack` into `Releases/`.
5. Zips the installer into `Breaksy-win-Setup.zip`.
6. Builds the Linux AppImage into `Releases/linux/` with `scripts/package-linux.ps1` (Velopack cross-compiles it from Windows).

Output in `Releases/` (ignored by Git):

| File | Use |
|---|---|
| `Breaksy-win-Setup.exe` / `Breaksy-win-Setup.zip` | Installer (creates desktop and Start menu shortcuts). |
| `Breaksy-win-Portable.zip` | Portable version, no installation. |
| `linux/Breaksy.AppImage` | Linux version (x86-64). |
| `*.nupkg`, `releases.*.json`, `RELEASES*` | Packages and metadata for the update system. |

## Publishing a release

1. Bump `<Version>` in `src/Breaksy.csproj` following [SemVer](https://semver.org) (`0.2.0` → `0.2.1` for fixes, `0.3.0` for new features).
2. Add the version, the date and the list of changes to `version.json`. The application doesn't use this file: it is the release history that the project's public website will consume.
3. Commit and push the changes to `master`.
4. Sign in to GitHub CLI if you haven't already:

   ```powershell
   gh auth login
   ```

5. Build and publish:

   ```powershell
   powershell -ExecutionPolicy Bypass -File ./scripts/release.ps1 -Upload
   ```

With `-Upload`, in addition to the above, the script:

- Creates the `vX.Y.Z` release on GitHub with the Velopack packages (`vpk upload github`).
- Adds the AppImage and its updates to the same release (`linux` channel). The Linux download links point to the latest release, so every release must carry it.
- Uploads `Breaksy-win-Setup.zip` and removes the loose `.exe` from the release.
- Adds the contents of `scripts/release-notes.md` as release notes, replacing `{{VERSION}}`.

The token is taken from the `GITHUB_TOKEN` environment variable if it exists (useful in CI); otherwise, from `gh auth token`.

> Existing installations detect the new version as soon as the release is published. Test the installer locally before using `-Upload`.

The README download link points to `releases/latest/download/...`, so it doesn't need changing for each release.

## How the installed application updates

- `Program.Main` runs `VelopackApp.Build().Run()` before anything else; it handles the install, update and uninstall events. On uninstall, the start-with-Windows entry is removed.
- `UpdateService` queries GitHub Releases at startup and every 6 hours, without authentication (the repository must be public).
- If there is a new version, a tray notification is shown, along with the **Update to version X** option in the tray menu and in **Settings → General**.
- Installing the update restarts the application (even in the middle of a block).

## Adding or changing built-in assets

The files in `assets/` are the ones shipped with the application. They are copied at build time and fully replaced on every update. The structure and priority rules are in [Architecture](architecture.md#asset-resolution) and the list of folders per state in [State machine](state-machine.md#images-and-audio-per-state).

- **Default image for a state**: `assets/character/fallback/<state>.png`. Currently no built-in per-state images are shipped, only these templates.
- **Audio for an event**: `assets/audio/<state>/<event>/`. No event ships with sounds: the only built-in sound is `assets/audio/system/wakeup_alarm.wav`. `assets/audio/system/fallback.mp3` only plays with **Settings → Developer → Enable default sound**, handy for checking when each event fires.
- **New audio folder**: besides creating it, add it to `SoundService`, `AssetPaths.CustomizableFolders` and the editor (`CharacterEditorViewModel`).

## Adding or changing interface texts

Texts live in `assets/lang/en.json` and `assets/lang/es.json`. XAML uses them with `{local:Loc key}` and code with `LocalizationService.Get("key")` or `LocalizationService.Format("key", args)`.

- Add every new key **to both files**. If it is missing in a language, the English one is shown; if it is missing there too, the key itself is shown.
- To add a new language, create `assets/lang/<code>.json` and register it in `LocalizationService.Languages`.

## Project conventions

| Item | Language | Notes |
|---|---|---|
| Commit messages | Spanish | *Conventional Commits*-style prefixes: `feat:`, `fix:`, `refactor:`, `docs:`. E.g. `feat: Agregar soporte multi-idioma`. |
| Code comments | Preferably English | |
| `README.md` | English | `README.es.md` is the Spanish version. |
| Additional documentation | `docs/en/` and `docs/es/` | Same file name in both folders, in English and *kebab-case*. |

Every document starts with a link back to the README (except the README itself), the language selector below it and a table of contents.

## Troubleshooting

**`dotnet` can't find the SDK or builds with another version.**
Install the .NET 10 SDK and check the list with `dotnet --list-sdks`.

**`release.ps1` can't run because of the execution policy.**
Launch it with `powershell -ExecutionPolicy Bypass -File ...` as in the examples.

**`vpk pack` fails.**
The script deletes `Releases/` before packaging; if it still fails, close any `Breaksy.exe` running from `publish/` and try again.

**`-Upload` fails with "No hay sesión en GitHub CLI" (no GitHub CLI session).**
Run `gh auth login`, or set `GITHUB_TOKEN` to a token with write permissions on the repository. The script's console messages are in Spanish.

**The keyboard is stuck locked.**
Click **Rest** with the mouse. If the application doesn't respond, press `Ctrl + Alt + Del` (Windows doesn't allow blocking it), open Task Manager and end `Breaksy.exe`: when the process ends, Windows removes the hook.

**The keyboard isn't locked with Visual Studio in the foreground.**
If Visual Studio runs as administrator, Windows prevents a non-elevated process from intercepting its keystrokes. Run Breaksy as administrator too, or test with another window in the foreground.
