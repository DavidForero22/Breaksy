using System.IO;
using System.Windows.Media;
using System.Windows.Threading;
using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>
/// Plays the audio files in the assets/audio folder.
/// Voices (each state's audio/ folder) are muted with "Play voices"; sounds
/// (alarm, pause, resume, deactivate, return from deactivated) with "Play sounds".
/// Reacts to the state machine's events and to the time ticks.
/// </summary>
public class VoiceService : IDisposable
{
    private readonly BreaksyStateMachine _stateMachine;
    private readonly SettingsService _settings;
    private readonly MediaPlayer _mediaPlayer;
    private readonly MediaPlayer _soundPlayer;
    private readonly DispatcherTimer _blockedTimer;
    private readonly Random _random;
    private readonly MediaPlayer _alarmPlayer;
    private bool _alarmActive;

    private int _blockedSeconds = 0;

    public VoiceService(BreaksyStateMachine stateMachine, SettingsService settings)
    {
        _stateMachine = stateMachine;
        _settings = settings;
        _mediaPlayer = new MediaPlayer();
        _soundPlayer = new MediaPlayer();
        _random = new Random();
        _alarmPlayer = new MediaPlayer();
        _alarmPlayer.MediaEnded += OnAlarmEnded;

        // Secondary timer used only to count the time spent INSIDE blocks
        _blockedTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _blockedTimer.Tick += OnBlockedTimerTick;

        _stateMachine.StateChanged += OnStateChanged;
        _stateMachine.Tick += OnStateMachineTick;
        _settings.PropertyChanged += OnSettingsChanged;
    }

    private void OnStateChanged(object? sender, BreaksyStateChangedEventArgs e)
    {
        // The alarm rings while the character is waiting
        if (e.OldState == BreaksyState.Waiting) StopWakeupAlarm();
        if (e.NewState == BreaksyState.Waiting) StartWakeupAlarm();

        // Handle the block timer
        if (e.NewState is BreaksyState.Blocked1 or BreaksyState.Blocked2)
        {
            _blockedSeconds = 0;
            _blockedTimer.Start();
        }
        else
        {
            _blockedTimer.Stop();
        }

        // Pause, resume and deactivate sounds
        if (e.NewState == BreaksyState.Paused) PlayAudio(@"paused\pause");
        if (e.OldState == BreaksyState.Paused
            && e.NewState is BreaksyState.Awaken or BreaksyState.Warning or BreaksyState.SeriousWarning)
            PlayAudio(@"paused\resume");
        if (e.NewState == BreaksyState.Disabled) PlayAudio(@"disabled\disable");

        // Trigger transition audio
        switch (e.NewState)
        {
            case BreaksyState.Awaken:
                HandleAwakenVoices(e.OldState);
                break;
            case BreaksyState.Warning:
                PlayAudio(@"warning\step_1");
                break;
            case BreaksyState.SeriousWarning:
                PlayAudio(@"serious_warning\step_1");
                break;
            case BreaksyState.Blocked1:
                PlayAudio(@"blocked_1\enter");
                break;
            case BreaksyState.Blocked2:
                PlayAudio(@"blocked_2\enter");
                break;
        }
    }

    private void HandleAwakenVoices(BreaksyState oldState)
    {
        switch (oldState)
        {
            case BreaksyState.Idle: PlayAudio(@"awaken\from_idle"); break;
            case BreaksyState.Disabled: PlayAudio(@"awaken\from_disabled"); break;
            case BreaksyState.Blocked1: PlayAudio(@"awaken\from_blocked1"); break;
            case BreaksyState.Waiting: PlayAudio(@"awaken\from_waiting"); break;
        }
    }

    private void OnStateMachineTick(object? sender, TimeSpan remaining)
    {
        // Warning and SeriousWarning last 1 minute (60 s).
        // The remaining time counts down.
        double secondsRemaining = remaining.TotalSeconds;

        if (_stateMachine.CurrentState == BreaksyState.Warning)
        {
            if (secondsRemaining == 40) PlayAudio(@"warning\step_2");
            if (secondsRemaining == 20) PlayAudio(@"warning\step_3");
        }
        else if (_stateMachine.CurrentState == BreaksyState.SeriousWarning)
        {
            if (secondsRemaining == 40) PlayAudio(@"serious_warning\step_2");
            if (secondsRemaining == 20) PlayAudio(@"serious_warning\step_3");
        }
    }

    private void OnBlockedTimerTick(object? sender, EventArgs e)
    {
        _blockedSeconds++;

        if (_stateMachine.CurrentState == BreaksyState.Blocked1)
        {
            if (_blockedSeconds == 60) PlayAudio(@"blocked_1\1_min");
            if (_blockedSeconds == 300) PlayAudio(@"blocked_1\5_min");
        }
        else if (_stateMachine.CurrentState == BreaksyState.Blocked2)
        {
            if (_blockedSeconds == 60) PlayAudio(@"blocked_2\1_min");
            if (_blockedSeconds == 300) PlayAudio(@"blocked_2\5_min");
        }
    }

    // If sounds are muted while the alarm is ringing, it pauses; when they are turned back on it continues
    private void OnSettingsChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(SettingsService.IsSoundMuted) || !_alarmActive) return;

        if (_settings.IsSoundMuted) _alarmPlayer.Pause();
        else _alarmPlayer.Play();
    }

    private void StartWakeupAlarm()
    {
        if (_settings.IsSoundMuted) return;

        var files = AssetPaths.FindFiles(Path.Combine("audio", "system"), "*.*",
            f => Path.GetFileName(f).Equals("wakeup_alarm.wav", StringComparison.OrdinalIgnoreCase));

        if (files.Length == 0)
        {
            LogService.Log("[VoiceService] OMITIDO: No se encontró 'wakeup_alarm.wav' en assets/audio/system/.");
            return;
        }

        _alarmActive = true;
        LogService.Log($"[VoiceService] ALARMA -> {Path.GetFileName(files[0])}");
        _alarmPlayer.Open(new Uri(files[0]));
        _alarmPlayer.Play();
    }

    private void StopWakeupAlarm()
    {
        if (!_alarmActive) return;
        _alarmActive = false;
        _alarmPlayer.Stop();
        _alarmPlayer.Close();
    }

    // The alarm repeats until the user restarts the cycle (leaves Waiting)
    private void OnAlarmEnded(object? sender, EventArgs e)
    {
        if (!_alarmActive || _settings.IsSoundMuted) return;
        _alarmPlayer.Position = TimeSpan.Zero;
        _alarmPlayer.Play();
    }

    // Plays an event according to its type (built-in or chosen by the user) and its individual mute
    private void PlayAudio(string key)
    {
        if (_settings.IsAudioMuted(key)) return;

        if (_settings.GetAudioType(key) == AudioType.Voice) PlayRandomVoice(key);
        else PlayRandomSound(key);
    }

    // Sound (not a voice): honors "Play sounds" and, if there are no files, nothing plays
    private void PlayRandomSound(string subCategoryPath)
    {
        if (_settings.IsSoundMuted) return;

        var files = AssetPaths.FindFiles(Path.Combine("audio", subCategoryPath), "*.*",
            f => f.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                 f.EndsWith(".wav", StringComparison.OrdinalIgnoreCase));
        if (files.Length == 0) return;

        var targetFile = files.Length == 1 ? files[0] : files[_random.Next(files.Length)];
        LogService.Log($"[VoiceService] SONIDO -> {Path.GetFileName(targetFile)}");

        _soundPlayer.Open(new Uri(targetFile));
        _soundPlayer.Play();
    }

    // Voice: honors "Play voices". If the folder is empty the fallback plays, except for events
    // that are not built-in voices (an empty pause sound must not be replaced by a generic line).
    private void PlayRandomVoice(string subCategoryPath)
    {
        if (_settings.IsMuted) return;

        // Try the state's specific folder (the user's first, then the built-in one)
        var files = AssetPaths.FindFiles(Path.Combine("audio", subCategoryPath), "*.*",
            f => f.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                 f.EndsWith(".wav", StringComparison.OrdinalIgnoreCase));

        // Fallback logic if the folder doesn't exist or is empty
        if (files.Length == 0 && AudioCatalog.DefaultType(subCategoryPath) != AudioType.Voice)
        {
            LogService.Log($"[VoiceService] OMITIDO: no hay audios en {subCategoryPath} y no usa fallback.");
            return;
        }

        if (files.Length == 0)
        {
            LogService.Log($"[VoiceService] Faltan audios en -> {subCategoryPath}. Buscando fallback.mp3...");

            files = AssetPaths.FindFiles(Path.Combine("audio", "system"), "*.*",
                f => f.EndsWith("fallback.mp3", StringComparison.OrdinalIgnoreCase) ||
                     f.EndsWith("fallback.wav", StringComparison.OrdinalIgnoreCase));

            // If the specific fallback file isn't found, give up
            if (files.Length == 0)
            {
                LogService.Log("[VoiceService] OMITIDO: No se encontró 'fallback.mp3' en assets/audio/system/."); return;
            }
        }

        // Play the file (either the specific one or the fallback)
        var targetFile = files.Length == 1 ? files[0] : files[_random.Next(files.Length)];
        LogService.Log($"[VoiceService] REPRODUCIENDO -> {Path.GetFileName(targetFile)}");

        _mediaPlayer.Open(new Uri(targetFile));
        _mediaPlayer.Play();
    }

    public void Dispose()
    {
        _stateMachine.StateChanged -= OnStateChanged;
        _stateMachine.Tick -= OnStateMachineTick;
        _settings.PropertyChanged -= OnSettingsChanged;
        _blockedTimer.Tick -= OnBlockedTimerTick;
        _blockedTimer.Stop();
        _mediaPlayer.Close();
        _soundPlayer.Close();
        _alarmPlayer.MediaEnded -= OnAlarmEnded;
        _alarmPlayer.Close();
    }
}