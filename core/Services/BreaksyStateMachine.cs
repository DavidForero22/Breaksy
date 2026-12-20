// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>
/// State machine. It doesn't touch the UI: it exposes the current state, the remaining time, and events for the window to react to.
/// The timer is supplied by the interface (see <see cref="ICountdownTimer"/>); all business logic lives here, not in MainWindow.
/// </summary>
public class BreaksyStateMachine : IDisposable
{
public TimeSpan NormalDuration { get; set; } = TimeSpan.FromMinutes(20);
    public TimeSpan ExtensionDuration { get; set; } = TimeSpan.FromMinutes(5);
    public TimeSpan WarningDuration { get; set; } = TimeSpan.FromMinutes(1);
    public TimeSpan SleepDuration { get; set; } = TimeSpan.FromSeconds(40);
    private readonly ICountdownTimer _timer;
    private BreaksyState _stateBeforePause;

    public BreaksyState CurrentState { get; private set; } = BreaksyState.Idle;
    public TimeSpan RemainingTime { get; private set; } = TimeSpan.Zero;
    public bool ExtensionUsed { get; private set; } = false;

    public event EventHandler<BreaksyStateChangedEventArgs>? StateChanged;
    public event EventHandler<TimeSpan>? Tick;

    public BreaksyStateMachine(ICountdownTimer timer)
    {
        _timer = timer;
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTimerTick;
    }

    // === User-triggered actions ===

    /// <summary>Starts a new cycle. Valid from Idle, Disabled or Waiting.</summary>
    public void Start()
    {
        if (CurrentState is not (BreaksyState.Idle or BreaksyState.Disabled or BreaksyState.Waiting)) return;
        ExtensionUsed = false;
        EnterCountdown(BreaksyState.Awaken, NormalDuration);
    }

    /// <summary>Pauses the current cycle. Only valid during Awaken, Warning or SeriousWarning.</summary>
    public void Pause()
    {
        if (CurrentState is not (BreaksyState.Awaken or BreaksyState.Warning or BreaksyState.SeriousWarning)) return;
        _timer.Stop();
        _stateBeforePause = CurrentState;
        ChangeState(BreaksyState.Paused);
    }

    /// <summary>Resumes after a pause, keeping the exact remaining time.</summary>
    public void Resume()
    {
        if (CurrentState != BreaksyState.Paused) return;
        ChangeState(_stateBeforePause);
        _timer.Start();
    }

    /// <summary>Disables the app. Not allowed during Blocked1, Blocked2 or Sleeping.</summary>
    public void Disable()
    {
        if (CurrentState is BreaksyState.Blocked1 or BreaksyState.Blocked2 or BreaksyState.Sleeping) return;
        _timer.Stop();
        RemainingTime = TimeSpan.Zero;
        ExtensionUsed = false;
        ChangeState(BreaksyState.Disabled);
    }

    /// <summary>"5 more minutes!" button. Only available in Blocked1.</summary>
    public void RequestExtension()
    {
        if (CurrentState != BreaksyState.Blocked1) return;
        ExtensionUsed = true;
        EnterCountdown(BreaksyState.Awaken, ExtensionDuration);
    }

    /// <summary>"Rest" button. Available in Warning, SeriousWarning, Blocked1 and Blocked2.</summary>
    public void RequestRest()
    {
        if (CurrentState is not (BreaksyState.Warning or BreaksyState.SeriousWarning
            or BreaksyState.Blocked1 or BreaksyState.Blocked2)) return;
        EnterCountdown(BreaksyState.Sleeping, SleepDuration);
    }

    // === DEBUG ACTIONS ===

    /// <summary>Forces a state change, ignoring the normal rules.</summary>
    public void ForceState(BreaksyState newState)
    {
        _timer.Stop();
        var duration = newState switch
        {
            BreaksyState.Awaken => NormalDuration,
            BreaksyState.Warning or BreaksyState.SeriousWarning => WarningDuration,
            BreaksyState.Sleeping => SleepDuration,
            _ => TimeSpan.Zero
        };

        RemainingTime = duration;
        ChangeState(newState);

        if (duration > TimeSpan.Zero) _timer.Start();
    }

    // === Internal timer ===

    private void OnTimerTick(object? sender, EventArgs e)
    {
        RemainingTime -= _timer.Interval;
        if (RemainingTime < TimeSpan.Zero) RemainingTime = TimeSpan.Zero;

        Tick?.Invoke(this, RemainingTime);

        if (RemainingTime <= TimeSpan.Zero) OnCountdownExpired();
    }

    private void OnCountdownExpired()
    {
        _timer.Stop();

        switch (CurrentState)
        {
            case BreaksyState.Awaken when !ExtensionUsed: EnterCountdown(BreaksyState.Warning, WarningDuration); break;
            case BreaksyState.Awaken when ExtensionUsed: EnterCountdown(BreaksyState.SeriousWarning, WarningDuration); break;
            case BreaksyState.Warning: ChangeState(BreaksyState.Blocked1); break;
            case BreaksyState.SeriousWarning: ChangeState(BreaksyState.Blocked2); break;
            case BreaksyState.Sleeping:
                ExtensionUsed = false;
                ChangeState(BreaksyState.Waiting);
                break;
        }
    }

    private void EnterCountdown(BreaksyState state, TimeSpan duration)
    {
        RemainingTime = duration;
        ChangeState(state);
        _timer.Start();
    }

    private void ChangeState(BreaksyState newState)
    {
        var oldState = CurrentState;
        CurrentState = newState;
        StateChanged?.Invoke(this, new BreaksyStateChangedEventArgs(oldState, newState));
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Tick -= OnTimerTick;
    }
}