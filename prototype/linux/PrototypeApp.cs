// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Breaksy.Models;
using Breaksy.Services;

namespace Breaksy.Proto;

public sealed class PrototypeApp : Application
{
    public static string LogPath { get; } = Path.Combine(AppContext.BaseDirectory, "prototype.log");

    private readonly BreaksyStateMachine _states = new(new AvaloniaCountdownTimer())
    {
        NormalDuration = TimeSpan.FromSeconds(10),
        WarningDuration = TimeSpan.FromSeconds(5),
        SleepDuration = TimeSpan.FromSeconds(15)
    };

    private CharacterWindow _character = null!;
    private BreakScreen? _breakScreen;

    public override void Initialize() => Styles.Add(new FluentTheme());

    public override void OnFrameworkInitializationCompleted()
    {
        var desktop = (IClassicDesktopStyleApplicationLifetime)ApplicationLifetime!;

        LogService.Log($"[Prototype] Session: {Env("XDG_SESSION_TYPE")}, desktop: {Env("XDG_CURRENT_DESKTOP")}, "
            + $"WAYLAND_DISPLAY: {Env("WAYLAND_DISPLAY")}, DISPLAY: {Env("DISPLAY")}");

        _character = new CharacterWindow(OnCharacterClick);
        desktop.MainWindow = _character;

        var menu = new NativeMenu();
        menu.Items.Add(Item("Empezar ciclo corto (10 s)", () => _states.ForceState(BreaksyState.Awaken)));
        menu.Items.Add(Item("Probar la pantalla de descanso", () => _states.ForceState(BreaksyState.Blocked1)));
        menu.Items.Add(Item("Probar el sonido", SystemSound.PlayAlarm));
        menu.Items.Add(new NativeMenuItemSeparator());
        menu.Items.Add(Item("Salir", () => desktop.Shutdown()));
        _character.ContextMenu = new ContextMenu
        {
            ItemsSource = menu.Items.OfType<NativeMenuItem>().Where(i => i is not NativeMenuItemSeparator)
                .Select(i => new MenuItem { Header = i.Header, Command = i.Command }).ToList()
        };

        TrayIcon.SetIcons(this,
        [
            new TrayIcon
            {
                Icon = new WindowIcon(new Bitmap(Image(BreaksyState.Idle))),
                ToolTipText = "Breaksy (prototipo)",
                Menu = menu
            }
        ]);

        _states.StateChanged += (_, e) => OnState(e.NewState);
        OnState(_states.CurrentState);

        // --smoke: opens the break screen and quits on its own, to check that it starts without clicking
        if (desktop.Args?.Contains("--smoke") == true)
        {
            DispatcherTimer.RunOnce(() => _states.ForceState(BreaksyState.Blocked1), TimeSpan.FromSeconds(2));
            DispatcherTimer.RunOnce(SystemSound.PlayAlarm, TimeSpan.FromSeconds(3));
            DispatcherTimer.RunOnce(() => _states.ForceState(BreaksyState.Idle), TimeSpan.FromSeconds(5));
            DispatcherTimer.RunOnce(() => desktop.Shutdown(), TimeSpan.FromSeconds(7));
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnCharacterClick()
    {
        if (_states.CurrentState is BreaksyState.Idle or BreaksyState.Waiting) _states.Start();
    }

    private void OnState(BreaksyState state)
    {
        LogService.Log($"[Prototype] State: {state}");
        _character.Show(Image(state), state.ToString());

        if (state is BreaksyState.Blocked1 or BreaksyState.Blocked2 or BreaksyState.Sleeping)
        {
            if (_breakScreen == null)
            {
                _breakScreen = new BreakScreen(_states);
                _breakScreen.Open(_character);
            }
        }
        else
        {
            _breakScreen?.Close();
            _breakScreen = null;
        }

        if (state == BreaksyState.Waiting) SystemSound.PlayAlarm();
    }

    private static string Image(BreaksyState state) =>
        new CharacterImageService(stream =>
        {
            var size = new Bitmap(stream).PixelSize;
            return (size.Width, size.Height);
        }).GetImagePathForState(state);

    private static NativeMenuItem Item(string header, Action action) =>
        new(header) { Command = new Command(action) };

    private static string Env(string name) => Environment.GetEnvironmentVariable(name) ?? "-";

    private sealed class Command(Action action) : System.Windows.Input.ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => Dispatcher.UIThread.Post(action);
    }
}

/// <summary>Avalonia version of the state machine's timer.</summary>
public sealed class AvaloniaCountdownTimer : ICountdownTimer
{
    private readonly DispatcherTimer _timer = new();

    public TimeSpan Interval { get => _timer.Interval; set => _timer.Interval = value; }
    public event EventHandler? Tick { add => _timer.Tick += value; remove => _timer.Tick -= value; }
    public void Start() => _timer.Start();
    public void Stop() => _timer.Stop();
}
