// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

namespace Breaksy.Models;

/// <summary>
/// Interruption level applied when work time runs out.
/// </summary>
public enum InterruptionLevel
{
    /// <summary>The character changes state and warns by voice.</summary>
    Light,
    /// <summary>In addition, the keyboard is locked during blocks and the break.</summary>
    Intermediate,
    /// <summary>In addition, a warning window appears in the center of the screen.</summary>
    Strict
}
