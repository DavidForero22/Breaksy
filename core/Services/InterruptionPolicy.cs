// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>What each state calls for at each interruption level; the same for every interface.</summary>
public static class InterruptionPolicy
{
    private static bool IsBlocked(BreaksyState state) => state is BreaksyState.Blocked1 or BreaksyState.Blocked2;

    /// <summary>Keyboard lock: during blocks and the break, from the Intermediate level.</summary>
    public static bool LocksKeyboard(InterruptionLevel level, BreaksyState state) =>
        level >= InterruptionLevel.Intermediate && (IsBlocked(state) || state == BreaksyState.Sleeping);

    /// <summary>Centered warning window: during blocks, Strict level only.</summary>
    public static bool ShowsTimeUp(InterruptionLevel level, BreaksyState state) =>
        level == InterruptionLevel.Strict && IsBlocked(state);

    /// <summary>Options window: also during warnings, so the user can rest before the block.</summary>
    public static bool ShowsOptions(BreaksyState state) =>
        IsBlocked(state) || state is BreaksyState.Warning or BreaksyState.SeriousWarning;
}
