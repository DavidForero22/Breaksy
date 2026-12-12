// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows.Input;

namespace Breaksy.Services;

/// <summary>
/// Data for a keystroke detected by KeyboardHookService.
/// </summary>
public class KeyboardKeyEventArgs : EventArgs
{
    public Key Key { get; }
    public bool IsKeyDown { get; }

    public KeyboardKeyEventArgs(Key key, bool isKeyDown)
    {
        Key = key;
        IsKeyDown = isKeyDown;
    }
}
