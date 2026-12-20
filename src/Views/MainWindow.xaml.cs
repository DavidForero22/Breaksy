// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows;
using Breaksy.Models;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Views;

public partial class MainWindow : Window
{
    private readonly BreaksyStateMachine _stateMachine = new(new DispatcherCountdownTimer());
    private readonly KeyboardHookService _keyboardHook = new();
    private readonly SettingsService _settingsService = new();
    private readonly SoundService _soundService;
    private readonly TrayIconService _trayIcon;
    private readonly UpdateService _updateService = new();
    private readonly PackService _packService = PackService.CreateDefault();

    private MainViewModel? _viewModel;
    private BlockWindow? _blockWindow;
    private TimeUpWindow? _timeUpWindow;
    private SettingsWindow? _settingsWindow;
    private DebugConsoleWindow? _debugConsoleWindow;

    public MainWindow()
    {
        // Before any window is built, so the first paint already uses the saved theme
        ThemeService.Initialize(_settingsService);

        InitializeComponent();

        // Durations saved from the previous session
        _stateMachine.NormalDuration = TimeSpan.FromMinutes(_settingsService.AwakenMinutes);
        _stateMachine.WarningDuration = TimeSpan.FromMinutes(_settingsService.WarningMinutes);
        _stateMachine.SleepDuration = TimeSpan.FromSeconds(_settingsService.SleepSeconds);

        // Before the character is drawn, so it starts with the saved pack
        _packService.ApplySaved(_settingsService);

        _soundService = new SoundService(_stateMachine, _settingsService);

        _viewModel = new MainViewModel(_stateMachine, _settingsService, OpenSettingsWindow, Close,
            new DispatcherCountdownTimer(), action => Application.Current?.Dispatcher.BeginInvoke(action), WpfImageSize.Read);
        DataContext = _viewModel;

        _trayIcon = new TrayIconService(_viewModel, _updateService, ShowCharacter);

        _stateMachine.StateChanged += OnStateChanged;

        Loaded += OnLoaded;
        ContentRendered += (_, _) =>
        {
            CheckKeyboardHook();
            _updateService.StartPeriodicChecks();
        };
        Closed += OnClosed;
    }

    // Checks at startup that the keyboard hook can be registered, to warn before the first block
    private void CheckKeyboardHook()
    {
        if (_keyboardHook.CheckAvailability()) return;

        _settingsService.IsKeyboardBlockAvailable = false;
        MessageBox.Show(
            this,
            LocalizationService.Format("keyboard.message", _keyboardHook.LastError ?? string.Empty),
            LocalizationService.Get("keyboard.title"),
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
    }


    private void ShowCharacter()
    {
        Show();
        if (WindowState == WindowState.Minimized)
            WindowState = WindowState.Normal;
        Activate();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var workArea = SystemParameters.WorkArea;
        // The window is wider than the character so the label fits; the character stays near the corner
        Left = workArea.Right - Width - 5;
        Top = workArea.Bottom - Height - 20;
    }

    private void OnStateChanged(object? sender, BreaksyStateChangedEventArgs e)
    {
        var level = _settingsService.InterruptionLevel;
        bool isBlocked = e.NewState is BreaksyState.Blocked1 or BreaksyState.Blocked2;

        // Keyboard lock: only at the Intermediate level or higher
        bool requiresKeyboardBlock = level >= InterruptionLevel.Intermediate
            && (isBlocked || e.NewState == BreaksyState.Sleeping);
        if (requiresKeyboardBlock && _settingsService.IsKeyboardBlockAvailable)
        {
            _keyboardHook.SuppressKeys = true;
            if (!_keyboardHook.TryStart())
            {
                // The rest of the cycle (sounds, block windows) keeps working without the keyboard locked
                _keyboardHook.SuppressKeys = false;
                _settingsService.IsKeyboardBlockAvailable = false;
                _trayIcon.ShowWarning(LocalizationService.Get("tray.keyboard_title"),
                    LocalizationService.Get("tray.keyboard_text"));
            }
        }
        else
        {
            _keyboardHook.SuppressKeys = false;
            _keyboardHook.Stop();
        }

        // Block windows management
        // Centered warning window: Strict level only.
        // It is shown before the options window so the latter stays on top.
        bool requiresTimeUpWindow = level == InterruptionLevel.Strict && isBlocked;

        if (requiresTimeUpWindow && _timeUpWindow == null)
        {
            _timeUpWindow = new TimeUpWindow(canExtend: e.NewState == BreaksyState.Blocked1);
            _timeUpWindow.Show();
        }
        else if (!requiresTimeUpWindow && _timeUpWindow != null)
        {
            _timeUpWindow.Close();
            _timeUpWindow = null;
        }

        // The options window also appears during warnings, so the user can rest before the block
        bool requiresBlockWindow = isBlocked || e.NewState is BreaksyState.Warning or BreaksyState.SeriousWarning;

        if (requiresBlockWindow && _blockWindow == null)
        {
            var blockViewModel = new BlockViewModel(_stateMachine);
            _blockWindow = new BlockWindow(blockViewModel);
            _blockWindow.Show();
        }
        else if (!requiresBlockWindow && _blockWindow != null)
        {
            _blockWindow.Close();
            _blockWindow = null;
        }
    }

    private void OpenSettingsWindow()
    {
        // Modeless and single-instance, so the debug console can be used at the same time
        if (_settingsWindow != null)
        {
            if (_settingsWindow.WindowState == WindowState.Minimized)
                _settingsWindow.WindowState = WindowState.Normal;
            _settingsWindow.Activate();
            return;
        }

        // No owner: a window with an Owner always stays above the character's window (Topmost)
        var settingsViewModel = new SettingsViewModel(_settingsService, _stateMachine, _updateService, _packService,
            OpenDebugConsole);
        _settingsWindow = new SettingsWindow(settingsViewModel);
        _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow.Show();
    }

    // Settings → Developer → Open: a single console; if it is already open it is brought to the front
    private void OpenDebugConsole()
    {
        if (_debugConsoleWindow != null)
        {
            if (_debugConsoleWindow.WindowState == WindowState.Minimized)
                _debugConsoleWindow.WindowState = WindowState.Normal;
            _debugConsoleWindow.Activate();
            return;
        }

        _debugConsoleWindow = new DebugConsoleWindow();
        _debugConsoleWindow.Closed += (_, _) => _debugConsoleWindow = null;
        _debugConsoleWindow.Show();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _stateMachine.StateChanged -= OnStateChanged;

        _viewModel?.Dispose();
        _stateMachine.Dispose();
        _keyboardHook.Dispose();
        _soundService.Dispose();
        _trayIcon.Dispose();
        _updateService.Dispose();

        _blockWindow?.Close();
        _timeUpWindow?.Close();
        _settingsWindow?.Close();
        _debugConsoleWindow?.Close();
    }

}