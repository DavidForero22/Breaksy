// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.IO;
using Microsoft.Win32;

namespace Breaksy.Services;

/// <summary>
/// Manages starting with Windows through the current user's Run key.
/// The installer uses the same key and value name, so both stay in sync.
/// </summary>
public static class StartupService
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "Breaksy";

    public static bool IsEnabled
    {
        get
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
                return key?.GetValue(ValueName) is string;
            }
            catch (Exception ex)
            {
                LogService.Log($"[StartupService] ERROR reading the autostart setting: {ex.Message}");
                return false;
            }
        }
    }

    /// <summary>Turns autostart on or off. Returns false if it could not be changed.</summary>
    public static bool SetEnabled(bool enabled)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath);
            if (enabled)
                key.SetValue(ValueName, $"\"{GetLauncherPath()}\"");
            else
                key.DeleteValue(ValueName, throwOnMissingValue: false);

            LogService.Log($"[StartupService] Autostart {(enabled ? "enabled" : "disabled")}.");
            return true;
        }
        catch (Exception ex)
        {
            LogService.Log($"[StartupService] ERROR changing the autostart setting: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// In the installed version, the real executable lives in "current\" and next to that folder there is a
    /// launcher (Breaksy.exe) that doesn't change with updates: that is the one Windows must start.
    /// </summary>
    private static string GetLauncherPath()
    {
        var appDir = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
        var launcher = Path.Combine(Path.GetDirectoryName(appDir) ?? appDir, "Breaksy.exe");

        return Path.GetFileName(appDir).Equals("current", StringComparison.OrdinalIgnoreCase) && File.Exists(launcher)
            ? launcher
            : Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "Breaksy.exe");
    }
}
