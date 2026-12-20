// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows.Threading;

namespace Breaksy.Services;

/// <summary>WPF version of the state machine's timer.</summary>
public sealed class DispatcherCountdownTimer : ICountdownTimer
{
    private readonly DispatcherTimer _timer = new();

    public TimeSpan Interval { get => _timer.Interval; set => _timer.Interval = value; }
    public event EventHandler? Tick { add => _timer.Tick += value; remove => _timer.Tick -= value; }
    public void Start() => _timer.Start();
    public void Stop() => _timer.Stop();
}
