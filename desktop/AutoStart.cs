// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Breaksy.Services;
using Microsoft.Win32;

namespace Breaksy.Desktop;

/// <summary>
/// Starts the app when the user signs in: the Run key on Windows and an entry in the autostart folder on Linux.
/// </summary>
public static class AutoStart
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

    // Not "Breaksy", which belongs to the installed WPF app; it becomes that once this app replaces it
    private const string ValueName = "Breaksy.Desktop";

    public static bool IsSupported => OperatingSystem.IsWindows() || OperatingSystem.IsLinux();

    // ApplicationData is $XDG_CONFIG_HOME, or ~/.config
    private static string EntryPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "autostart", "breaksy.desktop");

    // An AppImage runs from a temporary mount; this variable holds the file the user has
    private static string Executable =>
        Environment.GetEnvironmentVariable("APPIMAGE") is { Length: > 0 } image ? image : Environment.ProcessPath!;

    public static bool IsEnabled
    {
        get
        {
            try
            {
                if (!OperatingSystem.IsWindows()) return File.Exists(EntryPath);

                using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
                return key?.GetValue(ValueName) is string;
            }
            catch (Exception ex)
            {
                LogService.Log($"[AutoStart] ERROR reading the autostart setting: {ex.Message}");
                return false;
            }
        }
    }

    /// <summary>Turns autostart on or off. Returns false if it could not be changed.</summary>
    public static bool SetEnabled(bool enabled)
    {
        try
        {
            if (OperatingSystem.IsWindows())
            {
                using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath);
                if (enabled) key.SetValue(ValueName, $"\"{Executable}\"");
                else key.DeleteValue(ValueName, throwOnMissingValue: false);
            }
            else if (enabled)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(EntryPath)!);
                File.WriteAllText(EntryPath,
                    $"[Desktop Entry]\nType=Application\nName=Breaksy\nExec={Quote(Executable)}\nTerminal=false\n");
            }
            else
            {
                File.Delete(EntryPath);
            }

            LogService.Log($"[AutoStart] Autostart {(enabled ? "enabled" : "disabled")}.");
            return true;
        }
        catch (Exception ex)
        {
            LogService.Log($"[AutoStart] ERROR changing the autostart setting: {ex.Message}");
            return false;
        }
    }

    // Quoting of the Exec key in the desktop entry specification: the value is unescaped twice
    private static string Quote(string path)
    {
        var quoted = path.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("`", "\\`").Replace("$", "\\$");
        return "\"" + quoted.Replace("\\", "\\\\").Replace("%", "%%") + "\"";
    }
}
