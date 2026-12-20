// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Breaksy.Native;
using Breaksy.Services;

namespace Breaksy.Desktop.Keyboard;

/// <summary>Low-level keyboard hook that swallows every keystroke, as in the WPF app.</summary>
public sealed class WindowsKeyboardLock : IKeyboardLock
{
    // Kept in a field so the GC does not collect it while the hook is installed
    private readonly LowLevelKeyboardProc _proc;
    private IntPtr _hook;

    public WindowsKeyboardLock() => _proc = OnKey;

    public bool Lock(Window target)
    {
        if (_hook != IntPtr.Zero) return true;

        using var process = Process.GetCurrentProcess();
        _hook = KeyboardHookNative.SetWindowsHookEx(KeyboardHookNative.WH_KEYBOARD_LL, _proc,
            KeyboardHookNative.GetModuleHandle(process.MainModule?.ModuleName), 0);

        LogService.Log(_hook != IntPtr.Zero
            ? "[Keyboard] Locked"
            : $"[Keyboard] ERROR registering the hook (Win32 error {Marshal.GetLastWin32Error()})");
        return _hook != IntPtr.Zero;
    }

    public void Unlock()
    {
        if (_hook == IntPtr.Zero) return;
        KeyboardHookNative.UnhookWindowsHookEx(_hook);
        _hook = IntPtr.Zero;
        LogService.Log("[Keyboard] Released");
    }

    // A non-zero result consumes the keystroke; CallNextHookEx would let it through
    private IntPtr OnKey(int code, IntPtr wParam, IntPtr lParam) =>
        code >= 0 ? 1 : KeyboardHookNative.CallNextHookEx(_hook, code, wParam, lParam);

    public void Dispose() => Unlock();
}
