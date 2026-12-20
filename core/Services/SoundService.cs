// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>
/// Plays the audio files of each event (assets/audio/{state}/{event}). There is a single kind of
/// audio: the user decides whether each event holds a voice line, a sound effect or nothing.
/// Everything is muted with "Play sounds", and each event can also be muted on its own.
/// If an event has no files, nothing plays, unless the developer option "Enable default sound"
/// is on: then audio/system/fallback.mp3 plays in its place.
/// The only built-in sound is the alarm when the waiting time ends (audio/system/wakeup_alarm.wav),
/// which the user or a pack can replace with any file in audio/waiting/alarm.
/// Playing the files is left to the interface (see <see cref="IAudioPlayer"/>).
/// </summary>
public class SoundService : IDisposable
{
    private static readonly string SystemDir = Path.Combine("audio", "system");
    private const string AlarmFileName = "wakeup_alarm.wav";
    private const string AlarmEvent = @"waiting\alarm";
    private const string FallbackFileName = "fallback.mp3";

    private readonly BreaksyStateMachine _stateMachine;
    private readonly SettingsService _settings;
    private readonly ICountdownTimer _blockedTimer;
    private readonly Random _random = new();
    private readonly IAudioPlayer _player;

    // The alarm while it rings; null when it is silent
    private ISound? _alarm;

    private int _blockedSeconds = 0;

    public SoundService(BreaksyStateMachine stateMachine, SettingsService settings,
        ICountdownTimer blockedTimer, IAudioPlayer player)
    {
        _stateMachine = stateMachine;
        _settings = settings;
        _player = player;

        // Secondary timer used only to count the time spent INSIDE blocks
        _blockedTimer = blockedTimer;
        _blockedTimer.Interval = TimeSpan.FromSeconds(1);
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

        // Pause, resume and deactivate
        if (e.NewState == BreaksyState.Paused) PlayEvent(@"paused\pause");
        if (e.OldState == BreaksyState.Paused
            && e.NewState is BreaksyState.Awaken or BreaksyState.Warning or BreaksyState.SeriousWarning)
            PlayEvent(@"paused\resume");
        if (e.NewState == BreaksyState.Disabled) PlayEvent(@"disabled\disable");

        // Entering a state
        switch (e.NewState)
        {
            case BreaksyState.Awaken:
                HandleAwaken(e.OldState);
                break;
            case BreaksyState.Warning:
                PlayEvent(@"warning\step_1");
                break;
            case BreaksyState.SeriousWarning:
                PlayEvent(@"serious_warning\step_1");
                break;
            case BreaksyState.Blocked1:
                PlayEvent(@"blocked_1\enter");
                break;
            case BreaksyState.Blocked2:
                PlayEvent(@"blocked_2\enter");
                break;
        }
    }

    private void HandleAwaken(BreaksyState oldState)
    {
        switch (oldState)
        {
            case BreaksyState.Idle: PlayEvent(@"awaken\from_idle"); break;
            case BreaksyState.Disabled: PlayEvent(@"awaken\from_disabled"); break;
            case BreaksyState.Blocked1: PlayEvent(@"awaken\from_blocked1"); break;
            case BreaksyState.Waiting: PlayEvent(@"awaken\from_waiting"); break;
        }
    }

    private void OnStateMachineTick(object? sender, TimeSpan remaining)
    {
        // Warning and SeriousWarning last 1 minute (60 s).
        // The remaining time counts down.
        double secondsRemaining = remaining.TotalSeconds;

        if (_stateMachine.CurrentState == BreaksyState.Warning)
        {
            if (secondsRemaining == 40) PlayEvent(@"warning\step_2");
            if (secondsRemaining == 20) PlayEvent(@"warning\step_3");
        }
        else if (_stateMachine.CurrentState == BreaksyState.SeriousWarning)
        {
            if (secondsRemaining == 40) PlayEvent(@"serious_warning\step_2");
            if (secondsRemaining == 20) PlayEvent(@"serious_warning\step_3");
        }
    }

    private void OnBlockedTimerTick(object? sender, EventArgs e)
    {
        _blockedSeconds++;

        if (_stateMachine.CurrentState == BreaksyState.Blocked1)
        {
            if (_blockedSeconds == 60) PlayEvent(@"blocked_1\1_min");
            if (_blockedSeconds == 300) PlayEvent(@"blocked_1\5_min");
        }
        else if (_stateMachine.CurrentState == BreaksyState.Blocked2)
        {
            if (_blockedSeconds == 60) PlayEvent(@"blocked_2\1_min");
            if (_blockedSeconds == 300) PlayEvent(@"blocked_2\5_min");
        }
    }

    private bool IsAlarmMuted => _settings.IsSoundMuted || _settings.IsAudioMuted(AlarmEvent);

    // If the alarm is muted while ringing, it pauses; when it is turned back on it continues
    private void OnSettingsChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(SettingsService.IsSoundMuted) or SettingsService.AudioSettingsProperty)
            || _alarm == null) return;

        if (IsAlarmMuted) _alarm.Pause();
        else _alarm.Resume();
    }

    private void StartWakeupAlarm()
    {
        if (IsAlarmMuted) return;

        // A custom alarm first; otherwise the original one
        var files = AssetPaths.FindFiles(Path.Combine("audio", AssetPaths.ToLocalPath(AlarmEvent)), "*.*", IsSupportedAudio);
        if (files.Length == 0)
            files = AssetPaths.FindFiles(SystemDir, "*.*",
                f => Path.GetFileName(f).Equals(AlarmFileName, StringComparison.OrdinalIgnoreCase));

        if (files.Length == 0)
        {
            LogService.Log($"[SoundService] '{AlarmFileName}' not found in assets/audio/system/.");
            files = FindFallback();
            if (files.Length == 0) return;
        }

        var alarm = files[_random.Next(files.Length)];
        LogService.Log($"[SoundService] ALARM -> {Path.GetFileName(alarm)}");
        // It repeats until the user restarts the cycle (leaves Waiting)
        _alarm = _player.Play(alarm, loop: true);
    }

    private void StopWakeupAlarm()
    {
        _alarm?.Dispose();
        _alarm = null;
    }

    /// <summary>
    /// Plays a random file of the event (its folder inside audio\). Honors "Play sounds" and the
    /// event's own mute. If the event has no files, the default sound plays only if it is enabled.
    /// </summary>
    private void PlayEvent(string key)
    {
        if (_settings.IsSoundMuted || _settings.IsAudioMuted(key)) return;

        var files = AssetPaths.FindFiles(Path.Combine("audio", AssetPaths.ToLocalPath(key)), "*.*", IsSupportedAudio);

        if (files.Length == 0)
        {
            files = FindFallback();
            if (files.Length == 0)
            {
                LogService.Log($"[SoundService] SKIPPED: no sounds in {key}.");
                return;
            }
            LogService.Log($"[SoundService] No sounds in {key}. Using the default sound.");
        }

        var targetFile = files.Length == 1 ? files[0] : files[_random.Next(files.Length)];
        LogService.Log($"[SoundService] PLAYING -> {Path.GetFileName(targetFile)}");
        _player.Play(targetFile, loop: false);
    }

    // Default sound: only when the developer option is on and the file exists
    private string[] FindFallback()
    {
        if (!_settings.IsFallbackSoundEnabled) return [];

        var files = AssetPaths.FindFiles(SystemDir, "*.*",
            f => Path.GetFileName(f).Equals(FallbackFileName, StringComparison.OrdinalIgnoreCase));
        if (files.Length == 0)
            LogService.Log($"[SoundService] '{FallbackFileName}' not found in assets/audio/system/.");
        return files;
    }

    private static bool IsSupportedAudio(string file) =>
        file.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
        file.EndsWith(".wav", StringComparison.OrdinalIgnoreCase);

    public void Dispose()
    {
        _stateMachine.StateChanged -= OnStateChanged;
        _stateMachine.Tick -= OnStateMachineTick;
        _settings.PropertyChanged -= OnSettingsChanged;
        _blockedTimer.Tick -= OnBlockedTimerTick;
        _blockedTimer.Stop();
        _alarm = null;
        _player.Dispose(); // stops whatever is playing
    }
}
