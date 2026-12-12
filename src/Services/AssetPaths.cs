// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.IO;

namespace Breaksy.Services;

/// <summary>
/// Resolves where to look for images and sounds.
/// The user's customization folder (%AppData%\Breaksy\assets), which updates never touch, is checked
/// first; if nothing is found there, the built-in files next to the executable are used.
/// </summary>
public static class AssetPaths
{
    /// <summary>User customization folder.</summary>
    public static string UserRoot { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Breaksy", "assets");

    /// <summary>Built-in files next to the executable (replaced on every update).</summary>
    public static string BundledRoot { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets");

    // Structure created in the customization folder so the user can see where each file goes
    private static readonly string[] CustomizableFolders =
    [
        @"character\disabled", @"character\idle", @"character\awaken", @"character\paused",
        @"character\warning", @"character\serious_warning", @"character\blocked_1",
        @"character\blocked_2", @"character\sleeping", @"character\waiting",
        @"audio\awaken\from_idle", @"audio\awaken\from_disabled", @"audio\awaken\from_blocked1",
        @"audio\awaken\from_waiting",
        @"audio\warning\step_1", @"audio\warning\step_2", @"audio\warning\step_3",
        @"audio\serious_warning\step_1", @"audio\serious_warning\step_2", @"audio\serious_warning\step_3",
        @"audio\blocked_1\enter", @"audio\blocked_1\1_min", @"audio\blocked_1\5_min",
        @"audio\blocked_2\enter", @"audio\blocked_2\1_min", @"audio\blocked_2\5_min",
        @"audio\paused\pause", @"audio\paused\resume", @"audio\disabled\disable"
    ];

    /// <summary>
    /// Returns the files in <paramref name="relativeDir"/> that match the filter: the user's if there
    /// are any; otherwise, the built-in ones. It never mixes both, so customizing a state fully replaces
    /// the original images or sounds.
    /// </summary>
    public static string[] FindFiles(string relativeDir, string searchPattern, Func<string, bool> filter)
    {
        foreach (var root in new[] { UserRoot, BundledRoot })
        {
            var dir = Path.Combine(root, relativeDir);
            if (!Directory.Exists(dir)) continue;

            try
            {
                var files = Directory.GetFiles(dir, searchPattern).Where(filter).ToArray();
                if (files.Length > 0) return files;
            }
            catch (Exception ex)
            {
                LogService.Log($"[AssetPaths] ERROR reading '{dir}': {ex.Message}");
            }
        }

        return [];
    }

    /// <summary>Creates the customization folder with all its (empty) subfolders if they don't exist.</summary>
    public static void EnsureUserFolders()
    {
        foreach (var folder in CustomizableFolders)
            Directory.CreateDirectory(Path.Combine(UserRoot, folder));
    }
}
