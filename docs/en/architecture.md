# Architecture

🌐 **English** | [Español](../es/architecture.md)

[← Back to README](../../README.md)

An overview of Breaksy's code: which pieces it is made of, how they communicate and where it stores its data. Meant to help you get your bearings quickly before making a change.

## Table of contents

- [Stack and technical decisions](#stack-and-technical-decisions)
- [Folder structure](#folder-structure)
- [Application startup](#application-startup)
- [Components](#components)
- [Event flow](#event-flow)
- [Windows](#windows)
- [Persistent settings](#persistent-settings)
- [Asset resolution](#asset-resolution)
- [Localization](#localization)
- [Logging and errors](#logging-and-errors)
- [Updates](#updates)
- [Where to change things](#where-to-change-things)

## Stack and technical decisions

| Piece | Choice | Reason |
|---|---|---|
| Language and runtime | C# / .NET 8 (LTS) | Direct access to the Windows API via P/Invoke. |
| User interface | WPF with the MVVM pattern | Borderless, transparent and *topmost* windows made easy. |
| System tray | WinForms `NotifyIcon` | WPF has no native equivalent. This is the only use of WinForms. |
| Keyboard lock | `WH_KEYBOARD_LL` hook | Suppresses keystrokes system-wide without administrator rights. |
| Audio | WPF `MediaPlayer` | Plays `.mp3` and `.wav` with no external dependencies. |
| Installer and updates | Velopack (the only NuGet dependency) | Installer with no .NET prerequisite, delta updates from GitHub Releases. |

There is no dependency injection container or MVVM library: `MainWindow` creates the services and passes them through constructors, and the ViewModels implement `INotifyPropertyChanged` by hand (with a custom `RelayCommand` in `MainViewModel.cs`). There is no automated test project either.

`src/Breaksy.csproj` removes the implicit `using` directives for `System.Windows.Forms` and `System.Drawing` to avoid ambiguities with WPF types (`Application`, `MessageBox`, `Color`...). If you need a WinForms type, fully qualify it.

## Folder structure

```
src/
├── Program.cs                 # Entry point: Velopack and WPF startup
├── App.xaml(.cs)              # Global resources and unhandled error capture
├── app.manifest               # asInvoker: runs non-elevated
├── Models/                    # Enums without logic
│   ├── BreaksyState.cs
│   ├── InterruptionLevel.cs
│   └── AudioType.cs
├── Native/                    # P/Invoke
│   ├── KeyboardHookNative.cs      # SetWindowsHookEx and friends
│   └── WindowAnimationHelper.cs   # Restores minimize animations on borderless windows
├── Services/                  # Logic without UI
├── ViewModels/                # State and commands for each view
├── Views/                     # XAML and code-behind
└── Themes/Nocturne.xaml       # Global dark theme (loaded in App.xaml)
```

## Application startup

1. `Program.Main` runs `VelopackApp.Build().Run()`. On install, update or uninstall events Velopack may end the process here. On uninstall the start-with-Windows entry is removed.
2. `App` is created and `MainWindow` is opened (set as `StartupUri` in `App.xaml`).
3. The `MainWindow` constructor acts as the *composition root*: it creates `BreaksyStateMachine`, `KeyboardHookService`, `SettingsService`, `VoiceService`, `MainViewModel`, `TrayIconService` and `UpdateService`, and applies the saved durations.
4. When loaded, the window is placed in the bottom-right corner of the work area.
5. After the first render, it checks that the keyboard hook can be registered and starts the periodic update checks.
6. The character stays in `Idle` waiting for the first click.

When `MainWindow` closes, all services are disposed and the remaining windows are closed.

## Components

### Services (`src/Services/`)

| Class | Responsibility |
|---|---|
| `BreaksyStateMachine` | States, transitions and timer. See [State machine](state-machine.md). |
| `BreaksyStateChangedEventArgs` | Arguments of the `StateChanged` event (`OldState`, `NewState`). |
| `SettingsService` | User preferences and their persistence in `settings.json`. Notifies changes through `INotifyPropertyChanged` and saves on every change. |
| `VoiceService` | Plays voices, sounds and the alarm based on the state and the time. |
| `AudioCatalog` | Built-in type (voice or sound) of each audio event. |
| `CharacterImageService` | Picks the image for the current state. |
| `AssetPaths` | Resolves files between the user folder and the built-in one. |
| `KeyboardHookService` | Installs, removes and uses the keyboard hook. See [Interruption levels](interruption-levels.md#keyboard-lock). |
| `KeyboardKeyEventArgs` | Arguments of the hook's `KeyPressed` event. |
| `LocalizationService` | Translated texts from `assets/lang/*.json`. |
| `TrayIconService` | Tray icon and menu; notifications. |
| `UpdateService` | Checking, downloading and installing updates with Velopack. |
| `StartupService` | Start with Windows (`Run` key in the user's registry). |
| `LogService` | In-memory log with timestamps. |

### ViewModels (`src/ViewModels/`)

| Class | View | Responsibility |
|---|---|---|
| `MainViewModel` | `MainWindow`, `CharacterContextMenu` | Image, status and time texts, character commands. Also contains `RelayCommand`. |
| `BlockViewModel` | `BlockWindow` | **Rest** and **+5 minutes** commands. |
| `SettingsViewModel` | `SettingsWindow` | Options for the General and Application tabs; groups the other two settings ViewModels. |
| `TestMenuViewModel` | `SettingsWindow` | Durations (Application tab) and force state (Developer tab). |
| `CharacterEditorViewModel` | `CharacterEditorView` | Character editor: image and audio lists per state, type and mute of each event, restoring defaults. Also defines `ObservableBase`. |

## Event flow

```mermaid
flowchart LR
    User([User]) -->|click / menu| MVM[MainViewModel]
    User -->|Rest / +5 min| BVM[BlockViewModel]
    MVM --> SM[BreaksyStateMachine]
    BVM --> SM
    SM -- StateChanged / Tick --> MVM
    SM -- StateChanged / Tick --> VS[VoiceService]
    SM -- StateChanged --> MW[MainWindow]
    SM -- StateChanged --> BVM
    MW --> KH[KeyboardHookService]
    MW --> Win[BlockWindow / TimeUpWindow]
    Settings[SettingsService] -- PropertyChanged --> MVM
    Settings -- PropertyChanged --> VS
    Settings -- PropertyChanged --> MW
```

- The state machine is the **single source of truth** for the cycle. Nothing else changes the state: the ViewModels call its public methods and react to its events.
- `SettingsService` is the source of truth for preferences. Changes made in the settings propagate through `PropertyChanged` and are saved to disk automatically.
- Everything happens on the UI thread (the timers are `DispatcherTimer`). The exceptions are `MainViewModel`'s `FileSystemWatcher` and `LogService.EntryAdded`, which can arrive from other threads and are marshalled to the `Dispatcher`.

## Windows

| Window | When it exists | Characteristics |
|---|---|---|
| `MainWindow` | Always | The character. Borderless, transparent, *topmost*, bottom-right corner. Left-click: main action; right-click: `CharacterContextMenu`. |
| `BlockWindow` | `Warning`, `SeriousWarning`, `Blocked1`, `Blocked2` | **Rest** and **+5 minutes** buttons, above the character. Doesn't steal focus. |
| `TimeUpWindow` | `Blocked1`, `Blocked2` at the Strict level | Centered warning, no buttons. |
| `SettingsWindow` | On demand | Modeless, single instance, no owner (with an `Owner` it would always stay above the character). Four tabs: General, Application, Customization, Developer. |
| `DebugConsoleWindow` | With **Debug console** turned on | Shows the `LogService` history. Closing it turns the option off. |

`PathToImageConverter` loads images into memory (without keeping the file open) so the editor can delete or replace a file while it is being displayed. `LocExtension` is the `{local:Loc key}` markup extension that translates texts in XAML and refreshes them when the language changes.

## Persistent settings

| Data | Where | Managed by |
|---|---|---|
| Preferences | `%AppData%\Breaksy\settings.json` | `SettingsService` |
| Customization | `%AppData%\Breaksy\assets\` | `AssetPaths`, character editor |
| Start with Windows | `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, value `Breaksy` | `StartupService` |

`settings.json` fields:

| Field | Type | Default | Description |
|---|---|---|---|
| `Language` | `string` | `"en"` | Interface language (`en`, `es`). |
| `IsMuted` | `bool` | `false` | Voices muted (shown inverted in the UI: **Play voices**). |
| `IsSoundMuted` | `bool` | `false` | Sounds muted (**Play sounds**). |
| `ShowState` | `bool` | `true` | Show the status below the character. |
| `ShowTimer` | `bool` | `true` | Show the remaining time below the character. |
| `InterruptionLevel` | `int` | `1` (`Intermediate`) | Interruption level. Stored as a number. |
| `IsDebugConsoleEnabled` | `bool` | `false` | Debug console open. |
| `AwakenMinutes` | `int` | `20` | Work duration (minimum 1). |
| `WarningMinutes` | `int` | `1` | Duration of each warning (minimum 1). |
| `SleepSeconds` | `int` | `40` | Break duration (minimum 1). |
| `AudioTypes` | `{ key: int }` | `{}` | Only the events whose type differs from the built-in one (`0` voice, `1` sound). |
| `MutedAudio` | `string[]` | `[]` | Individually muted events. |

Rules:

- **Don't rename fields**: users would lose their settings. `PersistedSettings` is the contract with the disk.
- A corrupt file is ignored (the error is logged) and overwritten on the next save.
- `IsKeyboardBlockAvailable` lives in `SettingsService` so the UI can react to it, but it is not a preference and is not saved.
- Start with Windows is not in `settings.json` because the Velopack installer manages it too and both must use the same registry entry.

## Asset resolution

There are two roots:

| Root | Path | Contents |
|---|---|---|
| User (`AssetPaths.UserRoot`) | `%AppData%\Breaksy\assets\` | Customization. Untouched by updates. |
| Built-in (`AssetPaths.BundledRoot`) | `<executable folder>\assets\` | Copy of the repository's `assets/`. Replaced on every update. |

`AssetPaths.FindFiles(relativeDir, pattern, filter)` returns the files in the user folder **if there is any valid one**; otherwise, the built-in ones. It never mixes both roots, so customizing a state fully replaces the original files. The specific rules for images and audio (including the fallbacks) are in [State machine](state-machine.md#how-the-file-is-chosen).

`AssetPaths.EnsureUserFolders()` creates the empty structure of the user folder when **Open folder** is clicked. The folder list is in `CustomizableFolders`.

Built-in contents of `assets/`:

```
assets/
├── audio/
│   ├── system/                # fallback.mp3, wakeup_alarm.wav
│   ├── awaken/from_*/         # Voices when starting work
│   ├── warning/step_*/        # Warning voices
│   ├── serious_warning/step_*/
│   ├── blocked_1/{enter,1_min,5_min}/
│   └── blocked_2/{enter,1_min,5_min}/
├── character/fallback/        # <state>.png: default image for each state
├── icon/                      # icon.ico (application and tray), icon.svg
└── lang/                      # en.json, es.json
```

## Localization

- `LocalizationService` loads `lang/<language>.json` through `AssetPaths.FindFiles`, so a user language file replaces the built-in one.
- English is the default language and the fallback: if a key is missing in the current language, the English one is used; if it is missing there too, the key itself is returned.
- The available languages are fixed in `LocalizationService.Languages`.
- To refresh texts generated in code when the language changes, use `LocalizationService.Subscribe(owner, handler)`, which keeps a weak reference to the owner.
- Some error messages in `App.xaml.cs` and `SettingsViewModel` are still hard-coded in Spanish.

## Logging and errors

- `LogService.Log(message)` adds a timestamped line to a 1000-entry in-memory buffer and to the debug output. By convention, each line starts with the class name in brackets: `[VoiceService] ...`.
- No log file is written.
- `App` catches unhandled exceptions on the UI thread, logs them and shows a message without closing the application. Those on other threads are only logged before the process ends.

## Updates

`UpdateService` uses Velopack's `UpdateManager` with a `GithubSource` pointing at the public repository. It only works if the application was installed with Velopack (`IsInstalled`). The publishing process is in [Local development](local-development.md#publishing-a-release).

## Where to change things

| I want to... | Files |
|---|---|
| Change a default duration | `BreaksyStateMachine` and `SettingsService` (`PersistedSettings` and the private field). |
| Add a state | `BreaksyState`, `BreaksyStateMachine`, `CharacterImageService.GetStateKey`, `AssetPaths.CustomizableFolders`, `CharacterEditorViewModel`, `assets/lang/*.json` (`state.*`), `assets/character/fallback/`. |
| Add an audio event | `VoiceService`, `AssetPaths.CustomizableFolders`, `CharacterEditorViewModel`, `assets/lang/*.json` (`event.*`) and, if it is a sound, `AudioCatalog`. |
| Add a setting | `SettingsService` (property and `PersistedSettings`), `SettingsViewModel`, `SettingsWindow.xaml`, `assets/lang/*.json`. |
| Change what an interruption level does | `MainWindow.OnStateChanged`. See [Interruption levels](interruption-levels.md). |
| Change texts | `assets/lang/en.json` and `assets/lang/es.json`. |
| Change the character menu | `CharacterContextMenu.xaml` and `MainViewModel`. |
| Change the tray menu | `TrayIconService`. |
