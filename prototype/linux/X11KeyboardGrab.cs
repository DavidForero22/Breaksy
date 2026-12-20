// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Runtime.InteropServices;
using Breaksy.Services;

namespace Breaksy.Proto;

/// <summary>
/// Asks the X server for the whole keyboard. On an X11 session this blocks it for every other program.
/// Under XWayland the compositor decides: the message sent before the grab asks it to keep its own
/// shortcuts off too (GNOME only listens when its "xwayland-allow-grabs" setting is on).
/// </summary>
public sealed class X11KeyboardGrab : IDisposable
{
    private const int GrabModeAsync = 1;
    private const int ClientMessage = 33;
    private const int KeyPress = 2;
    private const long RootEventMask = (1L << 19) | (1L << 20);

    private nint _display;

    private X11KeyboardGrab(nint display) => _display = display;

    public static X11KeyboardGrab? Take(nint window)
    {
        try
        {
            // A connection of our own, so Avalonia's event loop is not touched
            var display = XOpenDisplay(0);
            if (display == 0) return null;

            var message = new XClientMessageEvent
            {
                Type = ClientMessage,
                Window = window,
                MessageType = XInternAtom(display, "_XWAYLAND_MAY_GRAB_KEYBOARD", false),
                Format = 32,
                Data0 = 1
            };
            XSendEvent(display, XDefaultRootWindow(display), false, RootEventMask, ref message);

            var result = XGrabKeyboard(display, window, false, GrabModeAsync, GrabModeAsync, 0);
            XFlush(display);
            LogService.Log($"[Prototype] XGrabKeyboard returned {result} (0 = accepted)");

            if (result == 0) return new X11KeyboardGrab(display);
            XCloseDisplay(display);
            return null;
        }
        catch (DllNotFoundException ex)
        {
            LogService.Log($"[Prototype] ERROR X11 library not found: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Names of the keys pressed since the last call. While the grab lasts, X delivers the keyboard to
    /// this connection, not to Avalonia's windows, so they have to be read here.
    /// </summary>
    public IReadOnlyList<string> ReadKeys()
    {
        var keys = new List<string>();
        var buffer = new nint[24]; // an XEvent; its first field is the event type
        while (_display != 0 && XPending(_display) > 0)
        {
            XNextEvent(_display, buffer);
            if ((int)buffer[0] != KeyPress) continue;

            var name = Marshal.PtrToStringAnsi(XKeysymToString(XLookupKeysym(buffer, 0)));
            keys.Add(name ?? "?");
        }
        return keys;
    }

    public void Dispose()
    {
        if (_display == 0) return;
        XUngrabKeyboard(_display, 0);
        XCloseDisplay(_display); // also releases it
        _display = 0;
    }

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
    [DllImport(X11)] private static extern nint XLookupKeysym([In, Out] nint[] keyEvent, int index);
    [DllImport(X11)] private static extern nint XKeysymToString(nint keysym);
}
