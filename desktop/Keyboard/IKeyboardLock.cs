// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia.Controls;

namespace Breaksy.Desktop.Keyboard;

/// <summary>Keeps keystrokes away from other programs during a break.</summary>
public interface IKeyboardLock : IDisposable
{
    /// <summary>Takes the keyboard. Returns false if the system refused; safe to call again.</summary>
    bool Lock(Window target);

    void Unlock();
}
