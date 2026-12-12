// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows;
using Breaksy.Models;
using Microsoft.Win32;

namespace Breaksy.Services;

/// <summary>
/// Applies the colour theme (Themes\Horizonte.Light.xaml or Horizonte.Dark.xaml) and follows Windows
/// when the setting is <see cref="AppTheme.System"/>. The palette is always the first merged
/// dictionary of App.xaml; views read its brushes with DynamicResource, so open windows repaint.
/// </summary>
public static class ThemeService
{
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    private static SettingsService? _settings;
    private static bool? _appliedDark;

    /// <summary>Raised after the palette changes, for UI that doesn't use WPF resources (tray menu).</summary>
    public static event EventHandler? ThemeChanged;

    /// <summary>True when the palette in use is the dark one.</summary>
    public static bool IsDark => _appliedDark == true;

    public static void Initialize(SettingsService settings)
    {
        _settings = settings;
        Apply();

        settings.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SettingsService.Theme)) Apply();
        };

        // Windows raises this (with General) when the light/dark app mode changes
        SystemEvents.UserPreferenceChanged += (_, e) =>
        {
            if (e.Category == UserPreferenceCategory.General && _settings?.Theme == AppTheme.System)
                Application.Current?.Dispatcher.BeginInvoke(Apply);
        };
    }

    private static void Apply()
    {
        var dark = (_settings?.Theme ?? AppTheme.System) switch
        {
            AppTheme.Light => false,
            AppTheme.Dark => true,
            _ => IsSystemDark()
        };
        if (_appliedDark == dark) return;

        var dictionaries = Application.Current.Resources.MergedDictionaries;
        var palette = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Breaksy;component/Themes/Horizonte.{(dark ? "Dark" : "Light")}.xaml")
        };
        if (dictionaries.Count > 0) dictionaries[0] = palette;
        else dictionaries.Add(palette);

        _appliedDark = dark;
        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    // Windows stores the app mode as AppsUseLightTheme (1 light, 0 dark); light when the value is missing
    private static bool IsSystemDark()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
            return key?.GetValue("AppsUseLightTheme") is int value && value == 0;
        }
        catch (Exception ex)
        {
            LogService.Log($"[ThemeService] Could not read the Windows theme: {ex.Message}");
            return false;
        }
    }
}
