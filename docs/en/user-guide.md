# User guide

[⬅️ Back to README](../../README.md)

🌐 **English** | [Español](../es/user-guide.md)

Welcome to **Breaksy**! Your virtual companion for looking after your eyes while you work at the computer.

## Table of contents

- [What is Breaksy?](#what-is-breaksy)
- [Installing Breaksy](#installing-breaksy)
- [Meet your character](#meet-your-character)
- [Start working](#start-working)
- [When time is up](#when-time-is-up)
- [The break](#the-break)
- [The character menu](#the-character-menu)
- [The icon next to the Windows clock](#the-icon-next-to-the-windows-clock)
- [Settings](#settings)
- [Choosing how strict Breaksy is](#choosing-how-strict-breaksy-is)
- [Updates](#updates)
- [Frequently asked questions](#frequently-asked-questions)

## What is Breaksy?

Spending many hours staring at the screen without a pause tires your eyes. Breaksy is a small mascot that lives in a corner of your screen and reminds you when to take a break.

Here's how it works: every **20 minutes** of work, Breaksy asks you for a **40-second** break so you can look into the distance and relax your eyes. First it warns you kindly, then it gets impatient and, if you still ignore it, it **locks your keyboard** until you rest.

## Installing Breaksy

1. Download the installer from the [download page](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy-win-Setup.zip).
2. Unzip the file and open `Breaksy-win-Setup.exe`.
3. If Windows shows the message *"Windows protected your PC"*, click **More info** and then **Run anyway**. It appears because Breaksy is a small independent program, not because it is dangerous.

Breaksy creates a shortcut on the desktop and in the Start menu.

> Rather not install anything? Download the [portable version](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy-win-Portable.zip), unzip it wherever you like and open `Breaksy.exe`.

## Meet your character

When you open Breaksy, the character appears in the **bottom-right corner** of the screen, always on top of other windows. Below it you will see:

- **The status**: what it is doing right now (for example, *Working* or *Paused*).
- **The remaining time**: how long until the next change.

You can hide either of them in the [settings](#settings).

<img src="../img/en/character.png" alt="The character working, with its state and remaining time below" width="230">

The character changes its picture (and, if you have added sounds, what it plays) depending on how it is:

| Status | What it means |
|---|---|
| **Idle** | You have just opened Breaksy and it is waiting for you to start. |
| **Working** | Work time is running. |
| **Paused** | You have stopped the time for a moment. |
| **Warning** | Your work time is up: you have one minute before the block. |
| **Serious warning** | The 5 extra minutes are up: last warning before the final block. |
| **Blocked 1** | First block: choose between resting or asking for 5 more minutes. |
| **Blocked 2** | Final block: the only option left is to rest. |
| **Sleeping** | You are on your break. |
| **Waiting** | The break is over and the character is waiting for you to come back. |
| **Disabled** | You have temporarily turned Breaksy off. |

## Start working

**Left-click** the character. It will switch to *Working* and the 20-minute countdown will start.

While you work, each left-click on the character **pauses** or **resumes** the time. This is handy if you get up for a coffee or take a phone call.

## When time is up

1. **Warning (1 minute).** The character changes its face and warns you (with a sound, if you have added one). A small box with a **Rest** button appears next to it: if you click it now, you start your break without waiting for the block.
2. **Blocked 1.** If you let the minute pass, the first block arrives. Depending on the level you chose, the keyboard stops working. Use the **mouse** to choose:
   - **Rest**: you start your break.
   - **+5 minutes**: gives you 5 more minutes of work. You can only use it **once** per cycle.
3. **Serious warning (1 minute).** If you asked for the 5 extra minutes and they run out, the character warns you again, more seriously this time.
4. **Blocked 2.** If you still don't rest, the final block arrives. No more extensions: you can only click **Rest**.

While you are blocked, the character keeps reminding you to rest if more time goes by without you choosing anything.

<img src="../img/en/warning.png" alt="Warning: card with the Rest button above the character" width="280">

<img src="../img/en/blocked.png" alt="First block: Rest and +5 minutes buttons above the character" width="280">

## The break

When you click **Rest**, the character falls asleep for **40 seconds**. Use the time to look out of the window or at something far away. During the break the keyboard stays locked (depending on the chosen level).

When it ends, an **alarm** rings and the character switches to *Waiting*. **Click it** to start a new 20-minute cycle. Breaksy doesn't start counting again on its own so it doesn't waste your work time if you have left the computer.

> Why 40 seconds and not 20? The first seconds of a break are spent looking away and finding a distant point. With 40 seconds you make sure your eyes really rest.

## The character menu

**Right-click** the character to open its menu:

- **Pause / Resume**: stops the time or starts it again.
- **Deactivate / Activate**: turns Breaksy off until you activate it again. While deactivated it doesn't count time or warn you.
- **Settings**: opens the options window.
- **Close Breaksy**: closes the program.

During blocks and the break you can't pause or deactivate: those options are greyed out.

<img src="../img/en/menu.png" alt="Character menu" width="266">

## The icon next to the Windows clock

Breaksy also has an icon in the Windows notification area (next to the clock, sometimes inside the **^** arrow). If you hover over it, you'll see the current status. **Right-click** it for the same actions as the character menu, plus **Show character** in case you lost sight of it. A **double-click** also shows it.

## Settings

Open the settings from the character menu or from the icon next to the clock. There are four tabs:

### General

- **Start with Windows**: opens Breaksy automatically when you turn on the computer.
- **Language**: English or Spanish.
- **Version**: the version you have installed and a link to the release history.
- **Updates**: checks for and installs new versions.

### Application

- **Play sounds**: turns all sounds on or off: the ones you add to each state (voice lines or effects) and the alarm at the end of the break.
- **Show status** and **Show timer**: show or hide the texts below the character.
- **Interruption level**: how strict Breaksy is when time is up (see the [next section](#choosing-how-strict-breaksy-is)).
- **Durations**: how many minutes of work, how many minutes each warning lasts and how many seconds the break lasts.

### Customization

Here you can change the character's images and sounds. Breaksy comes without sounds (only the alarm): you add the ones you like. Everything is explained step by step in the [Customization guide](customization-guide.md).

### Developer

Tools meant for testing changes, for example while you are creating your own character:

- **Debug console**: the **Open** button opens a window that shows everything Breaksy is doing (in English).
- **Enable default sound**: plays a generic sound (`assets/audio/system/fallback.mp3`) at every moment that has no sound of its own. Useful to know when each sound would play. Off by default.
- **Force state**: pick a state from the list and click **Apply state** to instantly see how it looks and sounds, without waiting 20 minutes.

> Careful: if you force a block state, the keyboard will really be locked. Click **Rest** with the mouse to get out.

## Choosing how strict Breaksy is

In **Settings → Application → Interruption level** you can choose between three levels:

| Level | What happens when time is up |
|---|---|
| **Light** | The character warns you and the box with **Rest** appears, but you can keep typing. |
| **Intermediate** *(recommended)* | In addition, the keyboard is locked during blocks and the break. |
| **Strict** | In addition, a large message appears in the center of the screen during blocks. |

The mouse is never locked: you need it to click **Rest** or **+5 minutes**.

<img src="../img/en/strict.png" alt="Centre message of the Strict level" width="480">

## Updates

Breaksy checks for new versions when it opens and every few hours. When there is one, you'll see a notice next to the Windows clock. To install it:

- Click the notice, or
- Choose **Update to version...** in the menu of the icon next to the clock, or
- Go to **Settings → General** and click **Update and restart**.

Breaksy will close for a moment and open again already updated. Your settings and your customized character are kept.

## Frequently asked questions

**The keyboard isn't locked in some programs.**
If a program was opened "as administrator", Windows doesn't let Breaksy lock the keyboard while that program is in the foreground. If this happens often, open Breaksy as administrator too (right-click its shortcut → **Run as administrator**).

**Breaksy tells me the keyboard lock is not available.**
Windows didn't allow Breaksy to lock the keyboard on this computer. Everything else keeps working (warnings, sounds and buttons), but the keyboard won't be locked. Try restarting Breaksy.

**Can I still use `Ctrl + Alt + Del` during a block?**
Yes. Windows reserves some key combinations, such as `Ctrl + Alt + Del` or `Win + L`, and no program can block them.

**I can't hear anything.**
Check in **Settings → Application** that **Play sounds** is turned on and that the Windows volume isn't muted. Remember that Breaksy comes without sounds: apart from the alarm, you'll only hear the ones you add in **Customization**.

**I lost sight of the character.**
Double-click the Breaksy icon next to the Windows clock, or choose **Show character** in its menu.
