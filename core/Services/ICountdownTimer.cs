// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

namespace Breaksy.Services;

/// <summary>
/// Repeating timer used by <see cref="BreaksyStateMachine"/>. Each interface provides its own, so that
/// <see cref="Tick"/> is raised on its UI thread.
/// </summary>
public interface ICountdownTimer
{
    TimeSpan Interval { get; set; }
    event EventHandler? Tick;
    void Start();
    void Stop();
}
