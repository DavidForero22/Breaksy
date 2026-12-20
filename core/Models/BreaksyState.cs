// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

namespace Breaksy.Models;

public enum BreaksyState
{
    Disabled,
    Idle,
    Awaken,
    Paused,
    Warning,
    SeriousWarning,
    Blocked1,
    Blocked2,
    Sleeping,
    Waiting
}