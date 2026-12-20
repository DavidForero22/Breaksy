// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Breaksy.Models;
using Breaksy.Services;

namespace Breaksy.Proto;

/// <summary>
/// Question 2: does a full screen window keep the keyboard? One window per screen; the first one takes
/// the focus and asks X11 for the keyboard. It always closes on its own after <see cref="SafetySeconds"/>.
/// </summary>
public sealed class BreakScreen
{
    private const int SafetySeconds = 30;

    private readonly BreaksyStateMachine _states;
    private readonly List<Window> _windows = [];
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly TextBlock _info = new() { Foreground = Brushes.White, FontSize = 18, TextAlignment = TextAlignment.Center };
    private readonly DispatcherTimer _keyReader = new() { Interval = TimeSpan.FromMilliseconds(100) };
    private X11KeyboardGrab? _grab;
    private int _seconds;
    private int _keys;
    private int _focusLost;
    private bool _closed;
    private bool _watching; // focus changes while the windows open do not count

    public BreakScreen(BreaksyStateMachine states) => _states = states;

    public void Open(Window owner)
    {
        var screens = owner.Screens.All;
        // The first screen goes last, so the other windows do not take the focus from it
        for (var i = screens.Count - 1; i >= 0; i--)
        {
            var window = new Window
            {
                Title = "Breaksy - descanso",
                WindowDecorations = WindowDecorations.None,
                Topmost = true,
                ShowInTaskbar = false,
                Background = new SolidColorBrush(Color.FromRgb(20, 22, 34)),
                Position = screens[i].Bounds.Position,
                WindowState = WindowState.FullScreen
            };
            if (i == 0) Fill(window);
            _windows.Insert(0, window);
            window.Show();
        }

        LogService.Log($"[Prototype] Break screen on {screens.Count} screen(s)");

        _timer.Tick += (_, _) =>
        {
            _seconds++;
            UpdateText();
            if (_seconds >= SafetySeconds) Leave("safety time reached");
        };
        _timer.Start();

        // Once the window is really on screen: X refuses to grab for a window that is not visible yet
        DispatcherTimer.RunOnce(Grab, TimeSpan.FromMilliseconds(500));
    }

    private void Fill(Window window)
    {
        var rest = new Button { Content = "Descansar", HorizontalAlignment = HorizontalAlignment.Center, Focusable = false };
        rest.Click += (_, _) => _states.RequestRest();
        var exit = new Button { Content = "Salir de la prueba", HorizontalAlignment = HorizontalAlignment.Center, Focusable = false };
        exit.Click += (_, _) => Leave("exit button");

        window.Content = new StackPanel
        {
            Spacing = 20,
            VerticalAlignment = VerticalAlignment.Center,
            Children =
            {
                new TextBlock { Text = "Hora de descansar", Foreground = Brushes.White, FontSize = 40, HorizontalAlignment = HorizontalAlignment.Center },
                _info, rest, exit
            }
        };

        // Keys that reach this window are keys that did not reach other programs
        window.AddHandler(InputElement.KeyDownEvent, (_, e) =>
        {
            CountKey($"{e.KeyModifiers} + {e.Key} (window)");
            e.Handled = true;
        }, RoutingStrategies.Tunnel);

        window.Deactivated += (_, _) =>
        {
            if (_closed || !_watching) return;
            _focusLost++;
            LogService.Log("[Prototype] The break screen LOST the focus");
            UpdateText();
        };
    }

    private void Grab()
    {
        if (_closed || _windows.Count == 0) return;
        _windows[0].Activate();
        _windows[0].Focusable = true;
        _windows[0].Focus();
        _watching = true;
        var handle = _windows[0].TryGetPlatformHandle();
        if (handle?.HandleDescriptor != "XID") LogService.Log($"[Prototype] No X11 window ({handle?.HandleDescriptor})");
        else _grab = X11KeyboardGrab.Take(handle.Handle);

        _keyReader.Tick += (_, _) =>
        {
            foreach (var key in _grab?.ReadKeys() ?? []) CountKey($"{key} (X11 grab)");
        };
        _keyReader.Start();
        UpdateText();
    }

    private void CountKey(string key)
    {
        _keys++;
        LogService.Log($"[Prototype] Key received: {key}");
        UpdateText();
    }

    private void UpdateText() =>
        _info.Text = "Escribe y prueba Alt+Tab, la tecla Super, Alt+F4 o Ctrl+Alt+flechas.\n"
            + $"Teclas recibidas: {_keys}  ·  Veces que se perdió el foco: {_focusLost}\n"
            + $"Captura X11: {(_grab != null ? "aceptada" : "no")}  ·  Se cierra sola en {Math.Max(0, SafetySeconds - _seconds)} s";

    private void Leave(string reason)
    {
        LogService.Log($"[Prototype] Break screen closed: {reason}");
        _states.ForceState(BreaksyState.Idle);
    }

    public void Close()
    {
        if (_closed) return;
        _closed = true;
        _timer.Stop();
        _keyReader.Stop();
        _grab?.Dispose();
        LogService.Log($"[Prototype] RESULT: {_keys} key(s) received, focus lost {_focusLost} time(s)");
        foreach (var window in _windows) window.Close();
    }
}
