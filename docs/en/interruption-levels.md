# Interruption levels

[⬅️ Back to README](../../README.md)

🌐 **English** | [Español](../es/interruption-levels.md)

What Breaksy does when work time is up depending on the chosen level, and how each mechanism is implemented.

## Table of contents

- [Summary](#summary)
- [Comparison](#comparison)
- [Light](#light)
- [Intermediate](#intermediate)
- [Strict](#strict)
- [The Avalonia app](#the-avalonia-app-desktop)
- [What all levels have in common](#what-all-levels-have-in-common)
- [Implementation](#implementation)
- [Keyboard lock](#keyboard-lock)
- [If the keyboard lock is not available](#if-the-keyboard-lock-is-not-available)
- [Limitations](#limitations)
- [Adding or changing a level](#adding-or-changing-a-level)

## Summary

The interruption level is chosen in **Settings → Application → Interruption level** and saved in `settings.json` (`InterruptionLevel`). The values are in `core/Models/InterruptionLevel.cs` and are cumulative: each level adds one mechanism to the previous one.

| Level | Value | Idea |
|---|---|---|
| **Light** | `Light` | Just warn. |
| **Intermediate** | `Intermediate` | Warn and lock the keyboard. **Default value.** |
| **Strict** | `Strict` | Warn, lock the keyboard and show a warning in the center of the screen. |

No level locks the mouse: it is needed to click **Rest** or **+5 minutes**.

## Comparison

| Mechanism | States | Light | Intermediate | Strict |
|---|---|---|---|---|
| Image change and sounds | All | ✅ | ✅ | ✅ |
| Options window next to the character | `Warning`, `SeriousWarning`, `Blocked1`, `Blocked2` | ✅ | ✅ | ✅ |
| Keyboard locked | `Blocked1`, `Blocked2`, `Sleeping` | ❌ | ✅ | ✅ |
| Warning in the center of the screen | `Blocked1`, `Blocked2` | ❌ | ❌ | ✅ |

During the warnings (`Warning`, `SeriousWarning`) the keyboard is never locked, at any level.

## Light

The character changes its image and warns with sounds. When the warning arrives, the options window appears next to the character, but the user can keep working normally: the block is only "visual". Meant for those who want a reminder without interruptions, or for debugging.

## Intermediate

Everything in the Light level and, in addition, the keyboard is locked system-wide (in every application, not just Breaksy) during `Blocked1`, `Blocked2` and `Sleeping`. The user can only interact with the mouse, normally to click **Rest** or **+5 minutes**.

The lock continues during the break to prevent typing while the eyes are supposed to be resting. It is released when moving to `Waiting`.

## Strict

Everything in the Intermediate level and, in addition, during `Blocked1` and `Blocked2` a warning window appears in the center of the screen (`TimeUpWindow`) with the title **Time's up!** and a message that changes depending on whether the extension is still available (`timeup.can_extend` / `timeup.no_extend`).

The window:

- Is *topmost*, borderless, doesn't appear in the taskbar and doesn't steal focus (`ShowActivated="False"`).
- Has no buttons: it only informs. The actions are still in the options window next to the character.
- Doesn't cover the whole screen or prevent using the mouse in other applications; its purpose is to make the block impossible to ignore.
- Closes on its own when the block ends (when clicking **Rest** or **+5 minutes**).

## The Avalonia app (`desktop/`)

The app being built for Windows and Linux applies the same levels, with two differences:

| Level | Windows | Linux |
|---|---|---|
| Light | Card in the corner | Same |
| Intermediate | Card in the corner and keyboard locked | **Same as Strict** |
| Strict | The break covers every screen and locks the keyboard | The break covers every screen and grabs the keyboard |

- **Strict** covers the screen instead of showing the centered `TimeUpWindow`, so that it really interrupts.
- **On Linux, Intermediate is the same as Strict because of a system limitation.** The keyboard can only be grabbed for a window that has the focus. Showing just the card, as on Windows, was tried on Ubuntu (GNOME on Wayland): clicking on another program was enough to keep typing. Covering the screens prevents that click.
- The Linux lock is soft: it depends on the desktop honouring the X11 grab.

## What all levels have in common

- The images and audio of each state are the same at every level (see [State machine](state-machine.md#images-and-audio-per-state)).
- The options window (`BlockWindow`) appears at every level from the first warning, so you can rest before reaching the block. The **+5 minutes** button is only visible in `Blocked1`.
- The state machine rules don't change: during `Blocked1`, `Blocked2` and `Sleeping` you can't pause or deactivate, whatever the level.

## Implementation

All the level-dependent logic is in `MainWindow.OnStateChanged` (`src/Views/MainWindow.xaml.cs`), which runs on every state change:

```csharp
var level = _settingsService.InterruptionLevel;
bool isBlocked = e.NewState is BreaksyState.Blocked1 or BreaksyState.Blocked2;

// Keyboard: Intermediate or higher, during blocks and the break
bool requiresKeyboardBlock = level >= InterruptionLevel.Intermediate
    && (isBlocked || e.NewState == BreaksyState.Sleeping);

// Central warning: Strict only, during blocks
bool requiresTimeUpWindow = level == InterruptionLevel.Strict && isBlocked;

// Options window: any level, during warnings and blocks
bool requiresBlockWindow = isBlocked
    || e.NewState is BreaksyState.Warning or BreaksyState.SeriousWarning;
```

Key points:

- The `level >= InterruptionLevel.Intermediate` comparison depends on the **order** of the enum values. Don't reorder them.
- The level is evaluated **on every state change**. If the user changes the level in the middle of a block, the change applies on the next transition (for example, when moving to `Sleeping`).
- `TimeUpWindow` is created before `BlockWindow` so the options window stays on top.
- Both windows are single-instance: they are created when entering a state that requires them and closed when leaving it.

| File | Role |
|---|---|
| `core/Models/InterruptionLevel.cs` | Level definitions. |
| `src/Views/MainWindow.xaml.cs` | Decides which mechanisms to activate in each state. |
| `src/Services/KeyboardHookService.cs` | Installs the keyboard hook and suppresses keystrokes. |
| `src/Native/KeyboardHookNative.cs` | P/Invoke declarations for `user32.dll` and `kernel32.dll`. |
| `src/Views/BlockWindow.xaml` + `src/ViewModels/BlockViewModel.cs` | Options window (**Rest** / **+5 minutes**). |
| `src/Views/TimeUpWindow.xaml` | Central warning for the Strict level. |
| `src/ViewModels/SettingsViewModel.cs` | List of levels with translated name and description (`level.*`). |

## Keyboard lock

`KeyboardHookService` registers a low-level global hook with `SetWindowsHookEx(WH_KEYBOARD_LL, ...)`. It needs neither administrator rights nor code injection into other processes: Windows calls the callback on Breaksy's thread before delivering each keystroke.

- **Activation**: `MainWindow` sets `SuppressKeys = true` and calls `TryStart()`. The hook is only installed while needed; outside blocks `Stop()` is called.
- **Suppression**: with `SuppressKeys` on, `HookCallback` returns `1` for key messages (`WM_KEYDOWN`, `WM_KEYUP`, `WM_SYSKEYDOWN`, `WM_SYSKEYUP`) **without** calling `CallNextHookEx`, so the key never reaches any application.
- **Delegate reference**: the callback is stored in a field (`_proc`) so the garbage collector doesn't free it while the hook is installed.
- **Lightweight callback**: Windows silently removes a hook that takes too long to respond (the `LowLevelHooksTimeout` registry value). The callback must not do heavy work and the UI thread must not be blocked.

## If the keyboard lock is not available

1. **At startup**, `MainWindow.CheckKeyboardHook()` calls `KeyboardHookService.CheckAvailability()`, which installs and removes the hook to check that Windows allows it.
2. If it fails, `SettingsService.IsKeyboardBlockAvailable` becomes `false` (not saved to disk) and a message with the reason is shown (`keyboard.message`).
3. If it fails **during a block**, a tray notification is shown (`tray.keyboard_*`) and the cycle continues without the keyboard locked.
4. While it is unavailable, the **Application** tab shows a warning (`app.keyboard_warning`) and the Intermediate and Strict levels behave like Light as far as the keyboard is concerned. The Strict level's central warning still appears.

## Limitations

- **Elevated windows**: because of Windows privilege isolation (UIPI), a non-elevated process can't intercept keystrokes sent to a window running as administrator. Windows returns no error, so Breaksy can't detect it. Solution: run Breaksy as administrator too.
- **Reserved combinations**: `Ctrl + Alt + Del` and `Win + L` are handled by Windows before any hook and can't be blocked.
- **The mouse is not locked**, by design. During a block the mouse can still be used in other applications.
- **Ending the process**: closing Breaksy from Task Manager removes the hook instantly. It can also be closed with **Close Breaksy** from the menu in any state.

## Adding or changing a level

1. Add the value to `InterruptionLevel`, keeping the order from lowest to highest intensity.
2. Add the option in `SettingsViewModel.BuildInterruptionLevels()` with its name and description keys.
3. Add the `level.<name>` and `level.<name>_desc` keys to `assets/lang/en.json` and `assets/lang/es.json`.
4. Adjust the conditions in `MainWindow.OnStateChanged`.
5. Update this document and the levels section of the [User guide](user-guide.md#choosing-how-strict-breaksy-is).
