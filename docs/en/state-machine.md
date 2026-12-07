# State machine

🌐 **English** | [Español](../es/state-machine.md)

[← Back to README](../../README.md)

How Breaksy's work and break cycle works: the character's states, what makes them change, and which image and audio belong to each one.

## Table of contents

- [Overview](#overview)
- [States](#states)
- [Transition diagram](#transition-diagram)
- [Transitions](#transitions)
- [User actions and guard rules](#user-actions-and-guard-rules)
- [Timers and durations](#timers-and-durations)
- [The extension](#the-extension)
- [Images and audio per state](#images-and-audio-per-state)
- [System audio](#system-audio)
- [How the file is chosen](#how-the-file-is-chosen)
- [Windows linked to each state](#windows-linked-to-each-state)
- [Forcing a state](#forcing-a-state)
- [Behaviors to keep in mind](#behaviors-to-keep-in-mind)

## Overview

All the cycle logic lives in `src/Services/BreaksyStateMachine.cs`. The class doesn't touch the UI: it exposes the current state (`CurrentState`), the remaining time (`RemainingTime`) and whether the extension has already been used (`ExtensionUsed`), and it publishes two events:

- `StateChanged` (`BreaksyStateChangedEventArgs` with `OldState` and `NewState`): every state change.
- `Tick` (`TimeSpan`): every second while a countdown is active.

The rest of the application reacts to those events:

| Subscriber | What it does |
|---|---|
| `MainViewModel` | Changes the character's image, the status and time texts, and which menu options are enabled. |
| `VoiceService` | Plays voices and sounds based on the state and the remaining time. |
| `MainWindow` | Turns the keyboard lock on or off and opens or closes the block windows (see [Interruption levels](interruption-levels.md)). |
| `BlockViewModel` | Shows or hides the **+5 minutes** button. |

The states are defined in `src/Models/BreaksyState.cs`.

## States

| State (`BreaksyState`) | UI name (en) | Countdown | Description |
|---|---|---|---|
| `Idle` | Idle | No | Initial state when the application opens. Waits for the first click. |
| `Awaken` | Working | 20 min (or 5 min during the extension) | Work time in progress. |
| `Paused` | Paused | Frozen | Countdown stopped; the previous state and the remaining time are remembered. |
| `Warning` | Warning | 1 min | Work time is up. Last margin before the first block. |
| `SeriousWarning` | Serious warning | 1 min | The extension is up. Last margin before the final block. |
| `Blocked1` | Blocked 1 | No | First block. Options: **Rest** or **+5 minutes**. |
| `Blocked2` | Blocked 2 | No | Final block. Only option: **Rest**. |
| `Sleeping` | Sleeping | 40 s | Break in progress. |
| `Waiting` | Waiting | No | End of the break. The alarm rings until the user clicks. |
| `Disabled` | Disabled | No | Breaksy turned off manually. |

The visible names come from the `state.<State>` keys in `assets/lang/*.json`.

## Transition diagram

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Awaken: click
    Waiting --> Awaken: click
    Disabled --> Awaken: Activate

    Awaken --> Warning: 20 min elapsed (no extension)
    Awaken --> SeriousWarning: 5 min elapsed (with extension)
    Warning --> Blocked1: 1 min elapsed
    SeriousWarning --> Blocked2: 1 min elapsed

    Blocked1 --> Awaken: +5 minutes
    Warning --> Sleeping: Rest
    SeriousWarning --> Sleeping: Rest
    Blocked1 --> Sleeping: Rest
    Blocked2 --> Sleeping: Rest
    Sleeping --> Waiting: 40 s elapsed

    Awaken --> Paused: pause
    Warning --> Paused: pause
    SeriousWarning --> Paused: pause
    Paused --> Awaken: resume
    Paused --> Warning: resume
    Paused --> SeriousWarning: resume
```

Transitions to `Disabled` are omitted; they are possible from `Idle`, `Awaken`, `Paused`, `Warning`, `SeriousWarning` and `Waiting`.

## Transitions

| From | Trigger | To | Effects |
|---|---|---|---|
| `Idle`, `Waiting`, `Disabled` | `Start()` | `Awaken` | `ExtensionUsed = false`; `NormalDuration` countdown. |
| `Awaken` | Countdown ends, `ExtensionUsed == false` | `Warning` | `WarningDuration` countdown. |
| `Awaken` | Countdown ends, `ExtensionUsed == true` | `SeriousWarning` | `WarningDuration` countdown. |
| `Warning` | Countdown ends | `Blocked1` | No countdown. |
| `SeriousWarning` | Countdown ends | `Blocked2` | No countdown. |
| `Blocked1` | `RequestExtension()` | `Awaken` | `ExtensionUsed = true`; `ExtensionDuration` countdown. |
| `Warning`, `SeriousWarning`, `Blocked1`, `Blocked2` | `RequestRest()` | `Sleeping` | `SleepDuration` countdown. |
| `Sleeping` | Countdown ends | `Waiting` | `ExtensionUsed = false`. |
| `Awaken`, `Warning`, `SeriousWarning` | `Pause()` | `Paused` | The timer stops and the previous state is saved. |
| `Paused` | `Resume()` | Previous state | Resumes with the exact remaining time. |
| Any except `Blocked1`, `Blocked2`, `Sleeping` | `Disable()` | `Disabled` | The timer stops; `RemainingTime = 0`; `ExtensionUsed = false`. |

Calls that are not valid in the current state are ignored without error.

## User actions and guard rules

| Action | Method | Valid in | Where it is triggered |
|---|---|---|---|
| Start cycle | `Start()` | `Idle`, `Disabled`, `Waiting` | Left-click on the character (`Idle`, `Waiting`); **Activate** in the menu (`Disabled`). |
| Pause | `Pause()` | `Awaken`, `Warning`, `SeriousWarning` | Left-click on the character; **Pause** in the menu or tray. |
| Resume | `Resume()` | `Paused` | Left-click on the character; **Resume** in the menu or tray. |
| Deactivate | `Disable()` | All except `Blocked1`, `Blocked2`, `Sleeping` | **Deactivate** in the menu or tray. |
| Extension | `RequestExtension()` | `Blocked1` | **+5 minutes** button in the options window. |
| Rest | `RequestRest()` | `Warning`, `SeriousWarning`, `Blocked1`, `Blocked2` | **Rest** button in the options window. |

A left-click on the character (`MainViewModel.CharacterClickCommand`) depends on the state: it starts in `Idle`/`Waiting`, pauses in `Awaken`/`Warning`/`SeriousWarning`, resumes in `Paused` and does nothing in the rest.

Menu options are enabled according to the state in `MainViewModel.UpdateVisuals`: during `Blocked1`, `Blocked2` and `Sleeping` you can't pause or deactivate.

## Timers and durations

The machine uses a 1-second `DispatcherTimer` that decrements `RemainingTime` on each tick. When it reaches zero it calls `OnCountdownExpired()`, which decides the next state.

| Property | Default | Configurable | `settings.json` field |
|---|---|---|---|
| `NormalDuration` | 20 min | Yes (**Settings → Application**) | `AwakenMinutes` |
| `WarningDuration` | 1 min (`Warning` and `SeriousWarning`) | Yes | `WarningMinutes` |
| `SleepDuration` | 40 s | Yes | `SleepSeconds` |
| `ExtensionDuration` | 5 min | No | — |

Durations are read from `SettingsService` when `MainWindow` is created and updated live from `TestMenuViewModel` when the user changes them; the change affects the next countdown, not the one in progress.

**Why a 40-second break.** The application is based on the 20-20-20 rule (every 20 minutes, look 20 feet away for 20 seconds), but doubles the break: the first seconds are spent looking away and focusing on a distant point, and this guarantees that the eyes rest for at least the recommended 20 seconds.

`VoiceService` has a second `DispatcherTimer` that only runs during `Blocked1` and `Blocked2` to count how many seconds the user has been blocked (blocks have no countdown).

## The extension

- It only exists in `Blocked1` and only once per cycle.
- When requested, `ExtensionUsed` becomes `true` and the machine returns to `Awaken` with 5 minutes.
- When those 5 minutes run out, the `true` makes it go to `SeriousWarning` instead of `Warning`, and from there to `Blocked2`, where there is no extension button.
- `ExtensionUsed` goes back to `false` when the break ends (`Sleeping → Waiting`), when a cycle starts (`Start()`) or when deactivating.

## Images and audio per state

Each state has an image folder and may have several audio events. Paths are relative to the assets root (see [How the file is chosen](#how-the-file-is-chosen)). The **Type** column shows the built-in type (`AudioCatalog`); the user can change it from the character editor.

| State | Images | Audio event | Audio folder | Type | When it plays |
|---|---|---|---|---|---|
| `Idle` | `character/idle/` | — | — | — | — |
| `Awaken` | `character/awaken/` | From idle | `audio/awaken/from_idle/` | Voice | `Idle → Awaken` |
| | | From disabled | `audio/awaken/from_disabled/` | Sound | `Disabled → Awaken` |
| | | After the extension | `audio/awaken/from_blocked1/` | Voice | `Blocked1 → Awaken` |
| | | After the break | `audio/awaken/from_waiting/` | Voice | `Waiting → Awaken` |
| `Paused` | `character/paused/` | When paused | `audio/paused/pause/` | Sound | On entering `Paused` |
| | | When resumed | `audio/paused/resume/` | Sound | `Paused → Awaken/Warning/SeriousWarning` |
| `Warning` | `character/warning/` | Start | `audio/warning/step_1/` | Voice | On entering `Warning` |
| | | 40 s left | `audio/warning/step_2/` | Voice | Tick with 40 s remaining |
| | | 20 s left | `audio/warning/step_3/` | Voice | Tick with 20 s remaining |
| `SeriousWarning` | `character/serious_warning/` | Start | `audio/serious_warning/step_1/` | Voice | On entering `SeriousWarning` |
| | | 40 s left | `audio/serious_warning/step_2/` | Voice | Tick with 40 s remaining |
| | | 20 s left | `audio/serious_warning/step_3/` | Voice | Tick with 20 s remaining |
| `Blocked1` | `character/blocked_1/` | When blocked | `audio/blocked_1/enter/` | Voice | On entering `Blocked1` |
| | | After 1 minute | `audio/blocked_1/1_min/` | Voice | 60 s in `Blocked1` |
| | | After 5 minutes | `audio/blocked_1/5_min/` | Voice | 300 s in `Blocked1` |
| `Blocked2` | `character/blocked_2/` | When blocked | `audio/blocked_2/enter/` | Voice | On entering `Blocked2` |
| | | After 1 minute | `audio/blocked_2/1_min/` | Voice | 60 s in `Blocked2` |
| | | After 5 minutes | `audio/blocked_2/5_min/` | Voice | 300 s in `Blocked2` |
| `Sleeping` | `character/sleeping/` | — | — | — | — |
| `Waiting` | `character/waiting/` | Alarm | `audio/system/wakeup_alarm.wav` | Sound | Looping for as long as `Waiting` lasts |
| `Disabled` | `character/disabled/` | When deactivated | `audio/disabled/disable/` | Sound | On entering `Disabled` |

Event keys (for example `warning\step_1`) are the same in `VoiceService`, `AudioCatalog`, `AssetPaths.CustomizableFolders`, `CharacterEditorViewModel` and in the `AudioTypes` and `MutedAudio` settings in `settings.json`.

## System audio

| File | Type | Use |
|---|---|---|
| `audio/system/wakeup_alarm.wav` | Sound | `Waiting` alarm. It restarts when it ends (`MediaEnded`) until the state is left. If sounds are muted while it plays, it pauses and continues when they are turned back on. The name is fixed. |
| `audio/system/fallback.mp3` or `.wav` | Voice | Backup voice when the folder of a **built-in voice** event is empty. |

## How the file is chosen

`AssetPaths.FindFiles` first looks in the user folder (`%AppData%\Breaksy\assets\`) and, only if there are no valid files there, in the built-in folder next to the executable. **It never mixes both.** If there are several files, one is chosen at random.

**Images** (`CharacterImageService`, `.png`, `.jpg`, `.jpeg`, `.gif` formats):

1. `character/<state>/` (user, then built-in).
2. `character/fallback/<state>.*` (user, then built-in).
3. If nothing is found, an empty box is shown and a warning is logged.

**Audio** (`VoiceService.PlayAudio`, `.mp3`, `.wav` formats):

1. If the event is individually muted (`MutedAudio`), it doesn't play.
2. The effective type is resolved (`SettingsService.GetAudioType`). If it is a **Voice** and **Play voices** is off, or a **Sound** and **Play sounds** is off, it doesn't play.
3. It looks in `audio/<event>/` (user, then built-in).
4. If there are no files: if the event is a **built-in** voice, `audio/system/fallback.*` is used; in any other case nothing plays.

Voices and sounds use separate `MediaPlayer` instances, so a voice and a sound can play at the same time; two consecutive voices cut each other off.

The image is recomputed on every state change. In addition, `MainViewModel` watches `%AppData%\Breaksy\assets\character` with a `FileSystemWatcher` and picks a new image (with a 400 ms delay to group events) if the files of the current state change.

## Windows linked to each state

| State | Options window (`BlockWindow`) | Central warning (`TimeUpWindow`) | Keyboard locked |
|---|---|---|---|
| `Warning`, `SeriousWarning` | Yes (only **Rest**) | No | No |
| `Blocked1` | Yes (**Rest** and **+5 minutes**) | Strict level only | Intermediate or Strict level |
| `Blocked2` | Yes (only **Rest**) | Strict level only | Intermediate or Strict level |
| `Sleeping` | No | No | Intermediate or Strict level |
| Others | No | No | No |

Details in [Interruption levels](interruption-levels.md).

## Forcing a state

`ForceState(BreaksyState)` is meant for debugging only (**Settings → Developer → Force state**). It ignores the guards and:

- Stops the timer and sets `RemainingTime` according to the state: `NormalDuration` for `Awaken`, `WarningDuration` for warnings, `SleepDuration` for `Sleeping` and zero for the rest.
- Raises `StateChanged` normally, so audio plays, the keyboard is locked and windows open just like in a real change.
- Does **not** modify `ExtensionUsed`: forcing `Awaken` after the extension has been used leads to `SeriousWarning` when it runs out.
- Forcing `Paused` doesn't save a valid previous state; resuming from there returns to the last paused state (by default `Disabled`).

## Behaviors to keep in mind

- **Resuming during a warning repeats its first voice line.** On resume, `Resume()` raises `StateChanged` again with `Warning` or `SeriousWarning` as the new state, and `VoiceService` plays `step_1` again (in addition to the resume sound).
- **Intermediate warnings depend on the remaining time, not the elapsed time.** `step_2` and `step_3` play when exactly 40 and 20 seconds remain. If `WarningDuration` is longer than 1 minute, they still play at the end; the start of the warning is just more spaced out.
- **Pausing hides the options window.** `Paused` is not in the list of states with a `BlockWindow`, so pausing during a warning closes it and resuming opens it again.
- **The application can be closed in any state.** **Close Breaksy** (character menu and tray) has no guard, including during blocks and the break.
- **The timer is not high-precision.** `DispatcherTimer` runs on the UI thread and can be slightly delayed if the thread is busy; for minute-long intervals the drift is negligible.
