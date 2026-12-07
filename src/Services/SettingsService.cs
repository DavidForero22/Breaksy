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
        public bool IsMuted { get; set; }
        public bool IsSoundMuted { get; set; }
        public bool ShowState { get; set; } = true;
        public bool ShowTimer { get; set; } = true;
        public InterruptionLevel InterruptionLevel { get; set; } = InterruptionLevel.Intermediate;
        public bool IsDebugConsoleEnabled { get; set; }
        public int AwakenMinutes { get; set; } = 20;
        public int WarningMinutes { get; set; } = 1;
        public int SleepSeconds { get; set; } = 40;
        // Only the events whose type differs from the built-in one, and those muted individually
        public Dictionary<string, AudioType> AudioTypes { get; set; } = [];
        public List<string> MutedAudio { get; set; } = [];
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
            IsMuted = data.IsMuted;
            IsSoundMuted = data.IsSoundMuted;
            ShowState = data.ShowState;
            ShowTimer = data.ShowTimer;
            InterruptionLevel = Enum.IsDefined(data.InterruptionLevel) ? data.InterruptionLevel : InterruptionLevel.Intermediate;
            IsDebugConsoleEnabled = data.IsDebugConsoleEnabled;
            AwakenMinutes = Math.Max(1, data.AwakenMinutes);
            WarningMinutes = Math.Max(1, data.WarningMinutes);
            SleepSeconds = Math.Max(1, data.SleepSeconds);

            foreach (var (key, type) in data.AudioTypes ?? [])
                if (Enum.IsDefined(type) && type != AudioCatalog.DefaultType(key)) _audioTypes[key] = type;
            foreach (var key in data.MutedAudio ?? [])
                _mutedAudio.Add(key);
        }
        catch (Exception ex)
        {
            // Corrupt or unreadable file: defaults are used and it will be overwritten on save
            LogService.Log($"[SettingsService] ERROR al leer la configuración: {ex.Message}");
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
                IsMuted = IsMuted,
                IsSoundMuted = IsSoundMuted,
                ShowState = ShowState,
                ShowTimer = ShowTimer,
                InterruptionLevel = InterruptionLevel,
                IsDebugConsoleEnabled = IsDebugConsoleEnabled,
                AwakenMinutes = AwakenMinutes,
                WarningMinutes = WarningMinutes,
                SleepSeconds = SleepSeconds,
                AudioTypes = new Dictionary<string, AudioType>(_audioTypes),
                MutedAudio = [.. _mutedAudio]
            };
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(data, JsonOptions));
        }
        catch (Exception ex)
        {
            LogService.Log($"[SettingsService] ERROR al guardar la configuración: {ex.Message}");
        }
    }

    // === Per-event audio ===
    // The key is the folder inside audio\ (for example "warning\step_1")

    private readonly Dictionary<string, AudioType> _audioTypes = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _mutedAudio = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Type an event is treated as: the one chosen by the user or, if none, the built-in one.</summary>
    public AudioType GetAudioType(string key) =>
        _audioTypes.TryGetValue(key, out var type) ? type : AudioCatalog.DefaultType(key);

    public void SetAudioType(string key, AudioType type)
    {
        if (GetAudioType(key) == type) return;

        if (type == AudioCatalog.DefaultType(key)) _audioTypes.Remove(key);
        else _audioTypes[key] = type;
        OnPropertyChanged(AudioSettingsProperty);
    }

    public bool IsAudioMuted(string key) => _mutedAudio.Contains(key);

    public void SetAudioMuted(string key, bool muted)
    {
        if (!(muted ? _mutedAudio.Add(key) : _mutedAudio.Remove(key))) return;
        OnPropertyChanged(AudioSettingsProperty);
    }

    /// <summary>Resets every event to its built-in type and removes individual mutes.</summary>
    public void ResetAudioSettings()
    {
        if (_audioTypes.Count == 0 && _mutedAudio.Count == 0) return;
        _audioTypes.Clear();
        _mutedAudio.Clear();
        OnPropertyChanged(AudioSettingsProperty);
    }

    /// <summary>Name of the notification raised when any event's type or mute changes.</summary>
    public const string AudioSettingsProperty = "AudioSettings";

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

    private bool _isMuted = false;
    public bool IsMuted
    {
        get => _isMuted;
        set
        {
            if (_isMuted != value)
            {
                _isMuted = value;
                OnPropertyChanged();
            }
        }
    }

    private bool _isSoundMuted = false;
    /// <summary>Mutes the sounds that are not voices (for example, the alarm when the break ends).</summary>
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

    private bool _isDebugConsoleEnabled = false;
    public bool IsDebugConsoleEnabled
    {
        get => _isDebugConsoleEnabled;
        set
        {
            if (_isDebugConsoleEnabled != value)
            {
                _isDebugConsoleEnabled = value;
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