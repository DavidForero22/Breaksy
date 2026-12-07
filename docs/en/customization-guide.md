# Customization guide

🌐 **English** | [Español](../es/customization-guide.md)

[← Back to README](../../README.md)

You can turn Breaksy into anything you like: your pet, a cartoon character, a meme... This guide explains how to change its **images**, its **voices** and its **sounds** without any programming knowledge.

## Table of contents

- [Before you start](#before-you-start)
- [Option 1: the character editor](#option-1-the-character-editor)
- [Option 2: the customization folder](#option-2-the-customization-folder)
- [The character's images](#the-characters-images)
- [Voices and sounds](#voices-and-sounds)
- [When each audio plays](#when-each-audio-plays)
- [Muting a specific audio](#muting-a-specific-audio)
- [Going back to the original character](#going-back-to-the-original-character)
- [Changing the application's texts](#changing-the-applications-texts)
- [Testing your changes](#testing-your-changes)
- [Tips and common problems](#tips-and-common-problems)

## Before you start

There are three things you need to know:

1. **Each character state has its own images and audio.** For example, one image for when you are working and another for when it is angry because you are not resting. You can see the list of states in the [User guide](user-guide.md#meet-your-character).
2. **If you put several files in the same state, Breaksy picks one at random each time.** That way your character doesn't always repeat the same pose or the same line.
3. **Your files replace the original ones.** If you add even one image to a state, only yours will be shown in that state. The states you don't touch stay as they were.

Your changes **are kept when Breaksy updates**.

## Option 1: the character editor

This is the easiest way.

1. Open **Settings** (right-click the character → **Settings**).
2. Go to the **Customization** tab.
3. In the list on the left, choose the **state** you want to change.
4. Choose the **Image** or **Sound** tab.
5. Click **Choose or drop a file**, or drag your files straight onto it.

You can add up to **30 files** to each list. To take one out, click **Remove** next to it.

If the character is currently in that state, you'll see the new image straight away.

## Option 2: the customization folder

If you prefer working with folders, for example to copy many files at once:

1. Go to **Settings → Customization**.
2. Click **Open folder**.

A folder will open with two folders inside: **character** (images) and **audio** (voices and sounds). Inside each one there is a folder per state. Just copy your files into the matching folder.

Both options do exactly the same thing, so you can combine them: whatever you add with the editor appears in the folder and vice versa.

> Don't change the files in the folder where Breaksy is installed. They are deleted with every update. Always use the editor or the **Open folder** button.

## The character's images

**Supported file types:** `.png`, `.jpg`, `.jpeg` and `.gif`.

**Recommendations:**

- Use **PNG images with a transparent background**, so only the character is visible and not a box around it.
- Use **portrait** images, taller than they are wide. The character is shown in a space of about 140 × 180 pixels; a 280 × 360 pixel image will look sharp.
- If your image has other proportions, that's fine: it is resized without being stretched.

These are the image folders (inside **character**):

| Folder | Status | When it is shown |
|---|---|---|
| `idle` | Idle | When Breaksy opens, before you start. |
| `awaken` | Working | While work time is running. This is the one you'll see most. |
| `paused` | Paused | When you pause the time. |
| `warning` | Warning | The warning minute before the first block. |
| `serious_warning` | Serious warning | The last warning minute, after the 5 extra minutes. |
| `blocked_1` | Blocked 1 | The first block. |
| `blocked_2` | Blocked 2 | The final block. A good place for a very angry face. |
| `sleeping` | Sleeping | During the break. |
| `waiting` | Waiting | When the break ends, while it waits for you to come back. |
| `disabled` | Disabled | When you have deactivated Breaksy. |

If you leave a state empty, Breaksy uses its original image.

## Voices and sounds

**Supported file types:** `.mp3` and `.wav`.

Breaksy distinguishes two kinds of audio, which you can turn on or mute separately in **Settings → Application**:

- **Voices**: the lines the character says. Controlled with **Play voices**.
- **Sounds**: the other effects, such as the alarm at the end of the break or the pause sound. Controlled with **Play sounds**.

In the editor, each audio has a **Type** option to decide whether it counts as a **Voice** or a **Sound**. For example, if you replace the pause sound with a line from your character, mark it as **Voice** so it is muted together with the other voices.

Tips:

- Use **short** audio clips (2 to 5 seconds). A long clip may be cut off by the next one.
- Make the lines for the serious warnings and the final block sound **more impatient** than the first ones: that way the character "escalates".

## When each audio plays

In the editor, when you choose a state and the **Sound** tab, you'll see a section for each moment. In the customization folder, each moment is a folder inside **audio**.

### When you start working (Working state)

| In the editor | Folder | When it plays |
|---|---|---|
| From idle | `awaken/from_idle` | When you start for the first time after opening Breaksy. |
| From disabled | `awaken/from_disabled` | When you activate Breaksy again. |
| After “5 more minutes” | `awaken/from_blocked1` | When you ask for the 5 extra minutes. |
| After the break | `awaken/from_waiting` | When you start a new cycle after resting. |

### Warnings (Warning and Serious warning states)

| In the editor | Folders | When it plays |
|---|---|---|
| Start | `warning/step_1` and `serious_warning/step_1` | When the warning starts. |
| 40 s left | `warning/step_2` and `serious_warning/step_2` | When there are 40 seconds left before the block. |
| 20 s left | `warning/step_3` and `serious_warning/step_3` | When there are 20 seconds left before the block. |

### Blocks (Blocked 1 and Blocked 2 states)

| In the editor | Folders | When it plays |
|---|---|---|
| When blocked | `blocked_1/enter` and `blocked_2/enter` | When the block starts. |
| After 1 minute | `blocked_1/1_min` and `blocked_2/1_min` | If you have been blocked for 1 minute without resting. |
| After 5 minutes | `blocked_1/5_min` and `blocked_2/5_min` | If you have been blocked for 5 minutes without resting. |

### Pausing and deactivating

| In the editor | Folder | When it plays |
|---|---|---|
| When paused | `paused/pause` | When you pause the time. |
| When resumed | `paused/resume` | When you remove the pause. |
| When deactivated | `disabled/disable` | When you deactivate Breaksy. |

These three come **without sound**: if you want them to play, add your own files.

### The alarm and the backup voice

There are two special audio files that don't appear in the editor. If you want to change them, create a folder called `system` inside **audio** and put in it:

- `wakeup_alarm.wav`: the alarm that repeats when the break ends until you click the character. It must be named exactly like this.
- `fallback.mp3` (or `fallback.wav`): the backup voice. It plays when a moment that should have a voice has no file at all.

## Muting a specific audio

If you want a specific moment to stay silent, but without deleting its files:

1. Open the editor and choose the state.
2. In the **Sound** tab, find the moment and turn on **Mute**.

If the option is greyed out, it's because all voices (or all sounds) are already muted in **Settings → Application**.

## Going back to the original character

At the bottom of the editor, under **Defaults**, there are three buttons. All of them ask for confirmation before doing anything:

- **Restore default images**: deletes all your images and goes back to the original ones.
- **Restore default audio**: deletes all your audio files and goes back to the original ones.
- **Restore default types**: every audio goes back to being a voice or a sound as it was at the start, and the mutes you set one by one are removed.

If you only want to undo one state, take its files out with **Remove** in the editor.

## Changing the application's texts

You can also change Breaksy's texts (buttons, menus, state names...). This is a bit more delicate, so follow the steps calmly:

1. Open the folder where Breaksy is installed and go into `assets` → `lang`. You'll see `en.json` (English) and `es.json` (Spanish).
2. Copy the file for the language you use.
3. Click **Open folder** in **Settings → Customization**, create a folder called `lang` there and paste the file inside.
4. Open the copy with Notepad. Each line looks like this:

   ```
   "menu.pause": "Pause",
   ```

   Change **only the text on the right**, the one between the second pair of quotes. Don't touch the left part and don't delete any quotes or commas.
5. Save the file and switch language (or restart Breaksy) to see the result.

Some texts contain special marks you must keep:

- `{0}` is replaced with a value, such as a version number.
- `\n` is a line break.

If something breaks, delete your copy and Breaksy will go back to its original texts.

## Testing your changes

You don't need to wait 20 minutes to see what your angry character looks like:

1. Go to **Settings → Developer**.
2. In **Force state**, choose the state you want to see and click **Apply state**.

> If you force a block state, the keyboard will really be locked. Click **Rest** with the mouse to get out.

You can also turn on the **Debug console** in that same tab: it shows which image and which audio Breaksy is using at every moment.

## Tips and common problems

**I added an image and I can't see it.**
Images are updated when the state changes. If the character was already in that state, it should appear straight away; if not, pause and resume or use **Force state**. Also check that the file is `.png`, `.jpg`, `.jpeg` or `.gif`.

**I added an audio file and it doesn't play.**
Check that it is `.mp3` or `.wav`, that it isn't marked as **Mute** and that its type (voice or sound) is turned on in **Settings → Application**.

**The editor won't let me add a file.**
Only the listed formats are supported, with a maximum of 30 files per list.

**I can't delete my files when restoring.**
Some file may be in use at that moment. Wait a few seconds and try again.
