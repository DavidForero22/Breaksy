// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>
/// Data for a state transition raised by BreaksyStateMachine.
/// </summary>
public class BreaksyStateChangedEventArgs : EventArgs
{
    public BreaksyState OldState { get; }
    public BreaksyState NewState { get; }

    public BreaksyStateChangedEventArgs(BreaksyState oldState, BreaksyState newState)
    {
        OldState = oldState;
        NewState = newState;
    }
}