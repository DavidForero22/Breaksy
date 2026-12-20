// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Threading;
using Breaksy.Services;

namespace Breaksy.Desktop.Keyboard;

/// <summary>
/// Asks the X server for the whole keyboard. It is a soft lock: on an X11 session it holds, under
/// XWayland the compositor decides. The message sent before the grab asks it to keep its own
/// shortcuts off too. While the grab lasts X delivers the keys to this connection, where they are
/// read and dropped.
/// </summary>
public sealed class X11KeyboardLock : IKeyboardLock
{
    private const int GrabModeAsync = 1;
    private const int ClientMessage = 33;
    private const long RootEventMask = (1L << 19) | (1L << 20);

    private readonly DispatcherTimer _drain = new() { Interval = TimeSpan.FromMilliseconds(100) };
    private nint _display;

    public X11KeyboardLock() => _drain.Tick += (_, _) => Drain();

    public bool Lock(Window target)
    {
        if (_display != 0) return true;

        var handle = target.TryGetPlatformHandle();
        if (handle?.HandleDescriptor != "XID") return false;

        try
        {
            // A connection of our own, so Avalonia's event loop is not touched
            var display = XOpenDisplay(0);
            if (display == 0) return false;

            var message = new XClientMessageEvent
            {
                Type = ClientMessage,
                Window = handle.Handle,
                MessageType = XInternAtom(display, "_XWAYLAND_MAY_GRAB_KEYBOARD", false),
                Format = 32,
                Data0 = 1
            };
            XSendEvent(display, XDefaultRootWindow(display), false, RootEventMask, ref message);

            var result = XGrabKeyboard(display, handle.Handle, false, GrabModeAsync, GrabModeAsync, 0);
            XFlush(display);
            LogService.Log($"[Keyboard] XGrabKeyboard returned {result} (0 = accepted)");

            if (result != 0)
            {
                XCloseDisplay(display);
                return false;
            }
            _display = display;
            _drain.Start();
            return true;
        }
        catch (DllNotFoundException ex)
        {
            LogService.Log($"[Keyboard] ERROR X11 library not found: {ex.Message}");
            return false;
        }
    }

    public void Unlock()
    {
        if (_display == 0) return;
        _drain.Stop();
        XUngrabKeyboard(_display, 0);
        XCloseDisplay(_display);
        _display = 0;
        LogService.Log("[Keyboard] Released");
    }

    private void Drain()
    {
        var buffer = new nint[24]; // an XEvent
        while (_display != 0 && XPending(_display) > 0) XNextEvent(_display, buffer);
    }

    public void Dispose() => Unlock();

    // XEvent is a union of 24 longs; only the client message fields are filled in
    [StructLayout(LayoutKind.Sequential)]
    private struct XClientMessageEvent
    {
        public nint Type, Serial, SendEvent, Display, Window, MessageType, Format, Data0, Data1, Data2, Data3, Data4;
        private readonly nint _p0, _p1, _p2, _p3, _p4, _p5, _p6, _p7, _p8, _p9, _p10, _p11;
    }

    private const string X11 = "libX11.so.6";
    [DllImport(X11)] private static extern nint XOpenDisplay(nint name);
    [DllImport(X11)] private static extern int XCloseDisplay(nint display);
    [DllImport(X11)] private static extern nint XDefaultRootWindow(nint display);
    [DllImport(X11)] private static extern nint XInternAtom(nint display, string name, bool onlyIfExists);
    [DllImport(X11)] private static extern int XSendEvent(nint display, nint window, bool propagate, long mask, ref XClientMessageEvent message);
    [DllImport(X11)] private static extern int XGrabKeyboard(nint display, nint window, bool ownerEvents, int pointerMode, int keyboardMode, nint time);
    [DllImport(X11)] private static extern int XUngrabKeyboard(nint display, nint time);
    [DllImport(X11)] private static extern int XFlush(nint display);
    [DllImport(X11)] private static extern int XPending(nint display);
    [DllImport(X11)] private static extern int XNextEvent(nint display, [In, Out] nint[] xevent);
}
