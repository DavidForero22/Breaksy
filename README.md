# Breaksy

🌐 **English** | [Español](README.es.md)

A desktop application for Windows (and for Linux, in testing) that makes you take regular eye breaks while you work at the computer. A character lives in a corner of the screen, counts your work time and, when it's time for a break, warns you, gets impatient and, if you ignore it, locks the keyboard until you rest.

## Table of contents

- [The problem](#the-problem)
- [The idea](#the-idea)
- [The 20-20-20 rule and why 40 seconds](#the-20-20-20-rule-and-why-40-seconds)
- [Features](#features)
- [Download](#download)
- [Getting started](#getting-started)
- [Building from source](#building-from-source)
- [Tech stack](#tech-stack)
- [Project structure](#project-structure)
- [Technical documentation](#technical-documentation)
- [License](#license)

## The problem

It is easy to lose track of time while working and spend several hours in a row in front of the screen without resting your eyes. Manual timers (phone, one-off alarms) fail because they depend on the user's discipline to restart them after every break, and that habit is easily abandoned.

## The idea

A character (mascot) anchored to the bottom-right corner of the screen, always visible on top of every other window. While the timer runs, you can see its status at a glance. When work time is up, the character starts showing signs of impatience and, if you ignore it, ends up locking the keyboard until you consciously decide to rest or ask for a 5-minute extension.

When you choose to rest, the character sleeps for 40 seconds with the keyboard locked. Afterwards an alarm rings and the character waits for you to click it to start a new cycle, so no work time is consumed if you are away from the computer.

## The 20-20-20 rule and why 40 seconds

Breaksy is inspired by the **20-20-20** rule: every 20 minutes of work, look at something 20 feet (about 6 meters) away for 20 seconds.

Breaksy keeps the 20 minutes of work, but the default break is **40 seconds**. In practice, the first seconds of a break are spent looking away from the screen, standing up or finding a distant point to focus on; doubling the time ensures your eyes really rest for at least the 20 seconds the rule recommends.

All three durations (work, warnings and break) can be changed in **Settings → Application**.

## Features

- **Always-visible character** showing its status and the remaining time.
- **Progressive warnings**: image changes and sounds that escalate as the block approaches.
- **Three interruption levels**: *Light* (warnings only), *Intermediate* (locks the keyboard) and *Strict* (locks the keyboard and shows a warning in the center of the screen).
- **One extension per cycle** ("+5 minutes").
- **Full customization** of images and sounds (voice lines, effects... whatever you prefer), from a built-in editor or by copying files into a folder.
- **English and Spanish interface**.
- **System tray icon** with quick access to the main actions.
- Optional **start with Windows**.
- **Automatic updates** from GitHub Releases.

## Download

**[⬇ Download Breaksy for Windows](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy-win-Setup.zip)** (latest version)

Unzip the `.zip` and run `Breaksy-win-Setup.exe`. The application updates itself when a new version is published.

Rather not install anything? Download the [portable version](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy-win-Portable.zip) (it also updates automatically).

> Windows may show *"Windows protected your PC"* because the installer is not signed: click **More info → Run anyway**.

### Linux (in testing)

**[⬇ Download the AppImage](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy.AppImage)** (x86-64)

There is nothing to install: make it executable and open it. Keep the file in a fixed folder, because autostart and updates use that file.

```bash
chmod +x Breaksy.AppImage
./Breaksy.AppImage
```

If you get an error about `libfuse.so.2`, install FUSE 2 (on Ubuntu 24.04 or later, `sudo apt install libfuse2t64`).

The Linux version has only been tested in an Ubuntu virtual machine with GNOME, and differs from the Windows one as follows:

- The *Intermediate* level works like *Strict*: the break covers the screen.
- In *Strict*, the break covers the whole screen instead of showing a window in the middle.
- The keyboard lock depends on the desktop, which may not honour it.

If something fails, [open an issue](https://github.com/DavidForero22/Breaksy/issues) with your distribution and desktop.

## Getting started

1. Open Breaksy: the character appears in the bottom-right corner.
2. **Left-click** it to start counting work time.
3. **Right-click** it to pause, deactivate, open the settings or close the application.

To learn how to use it in detail, see the [User guide](docs/en/user-guide.md). To change the character's images and sounds, see the [Customization guide](docs/en/customization-guide.md).

## Building from source

Requirements: Windows 10 or 11 and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
dotnet run --project src/Breaksy.csproj
```

The [Local development](docs/en/local-development.md) guide explains every command: building, debugging, generating the installer and publishing a release.

## Tech stack

- **Language and framework**: C# on .NET 10 (LTS), WPF user interface. WinForms is used only for the system tray icon.
- **Keyboard lock**: Windows low-level global hook (`WH_KEYBOARD_LL`) via P/Invoke; no administrator rights required.
- **Audio**: WPF `MediaPlayer` (`.mp3` and `.wav` files).
- **Installer and updates**: [Velopack](https://velopack.io), published on GitHub Releases.
- **Linux**: the app in `desktop/`, built with [Avalonia](https://avaloniaui.net), shares its logic (`core/`) with the Windows one.
- **Platform**: Windows 10 and 11; Linux x86-64 in testing.

## Project structure

```
Breaksy/
├── .config/dotnet-tools.json   # Local vpk tool (Velopack)
├── assets/                     # Built-in files copied next to the executable
│   ├── audio/system/           # Wake-up alarm and default sound
│   ├── character/fallback/     # Default image for each state
│   ├── icon/                   # Application icon
│   └── lang/                   # Interface texts (en.json, es.json)
├── docs/
│   ├── en/                     # English documentation
│   └── es/                     # Spanish documentation
├── scripts/
│   ├── release.ps1             # Builds the installer and the AppImage, and publishes versions
│   ├── package-linux.ps1       # Builds the Linux AppImage
│   └── release-notes.md        # Release notes template
├── core/                       # Logic without interface (Breaksy.Core)
│   ├── Models/                 # Enums: states, levels
│   └── Services/               # State machine, settings, packs, languages...
├── src/                        # Windows application (WPF, Breaksy.csproj)
│   ├── Native/                 # Windows API interop
│   ├── Services/               # Audio, keyboard, tray, updates...
│   ├── Themes/                 # Interface styles
│   ├── ViewModels/             # Presentation logic (MVVM)
│   └── Views/                  # XAML windows and controls
├── desktop/                    # Avalonia application, the one used on Linux
├── Breaksy.sln
├── version.json                # Release history for the public website
└── web/                        # Public website (React + Vite, Bun, Vercel)
```

Each piece is described in [Architecture](docs/en/architecture.md).

## Technical documentation

| Document | Contents |
|---|---|
| [Local development](docs/en/local-development.md) | Requirements, building, running, debugging, generating the installer and publishing releases. |
| [Architecture](docs/en/architecture.md) | Components, event flow, data files and asset resolution. |
| [State machine](docs/en/state-machine.md) | Character states, transitions, timers, and the images and sounds of each state. |
| [Interruption levels](docs/en/interruption-levels.md) | What the Light, Intermediate and Strict levels do and how they are implemented. |

## License

- **Code**: [GNU GPL 3.0](LICENSE). If you distribute a modified version, publish its source under the same license and keep the attribution described in [NOTICE](NOTICE).
- **Drawings and sounds**: [CC BY-SA 4.0](assets/LICENSE.md).
- **Fonts**: SIL Open Font License (`src/Fonts/OFL-*.txt`).

Contributions are accepted under these same licenses.
