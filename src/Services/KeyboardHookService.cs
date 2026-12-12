// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Runtime.InteropServices;
using System.Windows.Input;
using Breaksy.Native;

namespace Breaksy.Services;

/// <summary>
/// Registers the global WH_KEYBOARD_LL hook and exposes each keystroke as an event.
/// </summary>
public class KeyboardHookService : IDisposable
{
    // Dynamic property that replaces the old 'const bool HideKeys'
    public bool SuppressKeys { get; set; } = false;

    private readonly LowLevelKeyboardProc _proc;
    private IntPtr _hookId = IntPtr.Zero;

    public event EventHandler<KeyboardKeyEventArgs>? KeyPressed;

    public KeyboardHookService()
    {
        // Keep a reference to the delegate so the GC doesn't collect it while the hook is active.
        _proc = HookCallback;
    }
    
    // Installs the hook in the current process. Throws if Windows rejects it.
    public void Start()
    {
        if (_hookId != IntPtr.Zero) return;

        using var currentProcess = System.Diagnostics.Process.GetCurrentProcess();
        using var currentModule = currentProcess.MainModule
            ?? throw new InvalidOperationException("No se pudo obtener el módulo principal del proceso.");

        _hookId = KeyboardHookNative.SetWindowsHookEx(
            KeyboardHookNative.WH_KEYBOARD_LL,
            _proc,
            KeyboardHookNative.GetModuleHandle(currentModule.ModuleName),
            0);

        if (_hookId == IntPtr.Zero)
        {
            var error = Marshal.GetLastWin32Error();
            throw new InvalidOperationException($"SetWindowsHookEx falló (error de Win32: {error}).");
        }
    }

    // Same as Start, but without throwing: returns false and stores the reason in LastError.
    public bool TryStart()
    {
        try
        {
            Start();
            LastError = null;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            LogService.Log($"[KeyboardHookService] ERROR registering the keyboard hook: {ex.Message}");
            return false;
        }
    }

    /// <summary>Reason for the last TryStart failure, or null if the last attempt succeeded.</summary>
    public string? LastError { get; private set; }

    // Checks that Windows allows registering the hook, without leaving it installed.
    public bool CheckAvailability()
    {
        if (_hookId != IntPtr.Zero) return true;
        if (!TryStart()) return false;
        Stop();
        return true;
    }

    // Releases the hook. Calling it several times is safe.
    public void Stop()
    {
        if (_hookId == IntPtr.Zero) return;

        KeyboardHookNative.UnhookWindowsHookEx(_hookId);
        _hookId = IntPtr.Zero;
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            var message = wParam.ToInt32();
            var isKeyDown = message is KeyboardHookNative.WM_KEYDOWN or KeyboardHookNative.WM_SYSKEYDOWN;
            var isKeyUp = message is KeyboardHookNative.WM_KEYUP or KeyboardHookNative.WM_SYSKEYUP;

            if (isKeyDown || isKeyUp)
            {
                var hookStruct = Marshal.PtrToStructure<KbdLlHookStruct>(lParam);
                var key = KeyInterop.KeyFromVirtualKey((int)hookStruct.VkCode);
                KeyPressed?.Invoke(this, new KeyboardKeyEventArgs(key, isKeyDown));

                // If suppression is on, swallow the keystroke
                if (SuppressKeys)
                {
                    // A non-zero value tells Windows the keystroke has been "consumed".
                    // IMPORTANT: don't call CallNextHookEx on this path, or the key would get through anyway.
                    return (IntPtr)1;
                }
            }
        }

        return KeyboardHookNative.CallNextHookEx(_hookId, nCode, wParam, lParam);
    }

    public void Dispose() => Stop();
}