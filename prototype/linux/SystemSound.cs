// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Diagnostics;
using Breaksy.Services;

namespace Breaksy.Proto;

/// <summary>Question 3: does the sound play? Uses the player the system already has.</summary>
public static class SystemSound
{
    public static void PlayAlarm()
    {
        var file = Path.Combine(AssetPaths.BundledRoot, "audio", "system", "wakeup_alarm.wav");
        foreach (var player in new[] { "pw-play", "paplay", "aplay" })
        {
            try
            {
                Process.Start(new ProcessStartInfo(player) { ArgumentList = { file } });
                LogService.Log($"[Prototype] Sound sent to {player}");
                return;
            }
            catch (System.ComponentModel.Win32Exception) { /* not installed: try the next one */ }
        }
        LogService.Log("[Prototype] ERROR no sound player found (pw-play, paplay, aplay)");
    }
}
