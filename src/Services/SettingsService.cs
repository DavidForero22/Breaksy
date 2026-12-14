// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>
/// Holds the application's global settings and saves them to %AppData%\Breaksy\settings.json.
/// Start with Windows is not stored here: it lives in the registry (see <see cref="StartupService"/>).
/// </summary>
public class SettingsService : INotifyPropertyChanged
{
    private static readonly string SettingsPath =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Breaksy", "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    // What gets saved to disk; names must not change or users would lose their settings
    private class PersistedSettings
    {
        public string Language { get; set; } = LocalizationService.DefaultLanguage;
        public AppTheme Theme { get; set; } = AppTheme.System;
        public bool IsSoundMuted { get; set; }
        public bool ShowState { get; set; } = true;
        public bool ShowTimer { get; set; } = true;
        public InterruptionLevel InterruptionLevel { get; set; } = InterruptionLevel.Intermediate;
        public bool IsFallbackSoundEnabled { get; set; }
        public int AwakenMinutes { get; set; } = 20;
        public int WarningMinutes { get; set; } = 1;
        public int SleepSeconds { get; set; } = 40;
        // Events muted individually in the character editor
        public List<string> MutedAudio { get; set; } = [];
        // Id of the character pack in use (see PackService)
        public string ActivePack { get; set; } = PackService.MineId;
    }

    private bool _loading;

    public SettingsService()
    {
        Load();
        PropertyChanged += (_, e) =>
        {
            // IsKeyboardBlockAvailable depends on the machine; it is not a preference
            if (!_loading && e.PropertyName != nameof(IsKeyboardBlockAvailable)) Save();
        };
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return;

            var data = JsonSerializer.Deserialize<PersistedSettings>(File.ReadAllText(SettingsPath));
            if (data == null) return;

            _loading = true;
            Language = data.Language;
            Theme = Enum.IsDefined(data.Theme) ? data.Theme : AppTheme.System;
            IsSoundMuted = data.IsSoundMuted;
            ShowState = data.ShowState;
            ShowTimer = data.ShowTimer;
            InterruptionLevel = Enum.IsDefined(data.InterruptionLevel) ? data.InterruptionLevel : InterruptionLevel.Intermediate;
            IsFallbackSoundEnabled = data.IsFallbackSoundEnabled;
            AwakenMinutes = Math.Max(1, data.AwakenMinutes);
            WarningMinutes = Math.Max(1, data.WarningMinutes);
            SleepSeconds = Math.Max(1, data.SleepSeconds);

            ActivePack = string.IsNullOrEmpty(data.ActivePack) ? PackService.MineId : data.ActivePack;

            foreach (var key in data.MutedAudio ?? [])
                _mutedAudio.Add(key);
        }
        catch (Exception ex)
        {
            // Corrupt or unreadable file: defaults are used and it will be overwritten on save
            LogService.Log($"[SettingsService] ERROR reading the settings: {ex.Message}");
        }
        finally
        {
            _loading = false;
        }
    }

    private void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            var data = new PersistedSettings
            {
                Language = Language,
                Theme = Theme,
                IsSoundMuted = IsSoundMuted,
                ShowState = ShowState,
                ShowTimer = ShowTimer,
                InterruptionLevel = InterruptionLevel,
                IsFallbackSoundEnabled = IsFallbackSoundEnabled,
                AwakenMinutes = AwakenMinutes,
                WarningMinutes = WarningMinutes,
                SleepSeconds = SleepSeconds,
                MutedAudio = [.. _mutedAudio],
                ActivePack = ActivePack
            };
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(data, JsonOptions));
        }
        catch (Exception ex)
        {
            LogService.Log($"[SettingsService] ERROR saving the settings: {ex.Message}");
        }
    }

    // === Per-event audio ===
    // The key is the folder inside audio\ (for example "warning\step_1")

    private readonly HashSet<string> _mutedAudio = new(StringComparer.OrdinalIgnoreCase);

    public bool IsAudioMuted(string key) => _mutedAudio.Contains(key);

    public void SetAudioMuted(string key, bool muted)
    {
        if (!(muted ? _mutedAudio.Add(key) : _mutedAudio.Remove(key))) return;
        OnPropertyChanged(AudioSettingsProperty);
    }

    /// <summary>Removes every individual mute.</summary>
    public void ResetAudioMutes()
    {
        if (_mutedAudio.Count == 0) return;
        _mutedAudio.Clear();
        OnPropertyChanged(AudioSettingsProperty);
    }

    /// <summary>Name of the notification raised when any event's individual mute changes.</summary>
    public const string AudioSettingsProperty = "AudioSettings";

    private string _activePack = PackService.MineId;
    /// <summary>Id of the character pack in use; change it through <see cref="PackService.Activate"/>.</summary>
    public string ActivePack
    {
        get => _activePack;
        set { if (_activePack != value) { _activePack = value; OnPropertyChanged(); } }
    }

    // Durations (edited in Settings → Application)
    private int _awakenMinutes = 20;
    public int AwakenMinutes
    {
        get => _awakenMinutes;
        set { if (_awakenMinutes != value) { _awakenMinutes = value; OnPropertyChanged(); } }
    }

    private int _warningMinutes = 1;
    public int WarningMinutes
    {
        get => _warningMinutes;
        set { if (_warningMinutes != value) { _warningMinutes = value; OnPropertyChanged(); } }
    }

    private int _sleepSeconds = 40;
    public int SleepSeconds
    {
        get => _sleepSeconds;
        set { if (_sleepSeconds != value) { _sleepSeconds = value; OnPropertyChanged(); } }
    }

    private string _language = LocalizationService.DefaultLanguage;
    /// <summary>Interface language (code, e.g. "en" or "es").</summary>
    public string Language
    {
        get => _language;
        set
        {
            if (!LocalizationService.Languages.Any(l => l.Code == value)) value = LocalizationService.DefaultLanguage;
            if (_language == value) return;
            _language = value;
            LocalizationService.SetLanguage(value);
            OnPropertyChanged();
        }
    }

    private AppTheme _theme = AppTheme.System;
    /// <summary>Colour theme; <see cref="ThemeService"/> applies it.</summary>
    public AppTheme Theme
    {
        get => _theme;
        set
        {
            if (_theme == value) return;
            _theme = value;
            OnPropertyChanged();
        }
    }

    private bool _isSoundMuted = false;
    /// <summary>Mutes every sound: the events' audio and the alarm when the waiting time ends.</summary>
    public bool IsSoundMuted
    {
        get => _isSoundMuted;
        set
        {
            if (_isSoundMuted != value)
            {
                _isSoundMuted = value;
                OnPropertyChanged();
            }
        }
    }

    private InterruptionLevel _interruptionLevel = InterruptionLevel.Intermediate;
    public InterruptionLevel InterruptionLevel
    {
        get => _interruptionLevel;
        set
        {
            if (_interruptionLevel != value)
            {
                _interruptionLevel = value;
                OnPropertyChanged();
            }
        }
    }

    private bool _showState = true;
    public bool ShowState
    {
        get => _showState;
        set
        {
            if (_showState != value)
            {
                _showState = value;
                OnPropertyChanged();
            }
        }
    }

    private bool _showTimer = true;
    public bool ShowTimer
    {
        get => _showTimer;
        set
        {
            if (_showTimer != value)
            {
                _showTimer = value;
                OnPropertyChanged();
            }
        }
    }

    // Not a user preference: tells whether the keyboard lock works on this machine.
    // Exposed here so the settings can warn when it is not available.
    private bool _isKeyboardBlockAvailable = true;
    public bool IsKeyboardBlockAvailable
    {
        get => _isKeyboardBlockAvailable;
        set
        {
            if (_isKeyboardBlockAvailable != value)
            {
                _isKeyboardBlockAvailable = value;
                OnPropertyChanged();
            }
        }
    }

    private bool _isFallbackSoundEnabled = false;
    /// <summary>Developer option: plays audio\system\fallback.mp3 for every event that has no file.</summary>
    public bool IsFallbackSoundEnabled
    {
        get => _isFallbackSoundEnabled;
        set
        {
            if (_isFallbackSoundEnabled != value)
            {
                _isFallbackSoundEnabled = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
