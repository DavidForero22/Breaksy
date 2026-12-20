// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Breaksy.Models;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Desktop;

/// <summary>Creates the services, the character's window and the tray icon.</summary>
public sealed class DesktopApp : Application
{
    public static FontFamily UiFont { get; } = new("avares://Breaksy.Desktop/Fonts#Figtree");

    private readonly SettingsService _settings = new();
    private BreaksyStateMachine? _states;
    private MainViewModel? _viewModel;

    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Resources.MergedDictionaries.Add(Palette.Create());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop) return;

        ApplyTheme();
        _settings.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(SettingsService.Theme)) ApplyTheme(); };
        LocalizationService.SetLanguage(_settings.Language);

        _states = new BreaksyStateMachine(new AvaloniaCountdownTimer())
        {
            NormalDuration = TimeSpan.FromMinutes(_settings.AwakenMinutes),
            WarningDuration = TimeSpan.FromMinutes(_settings.WarningMinutes),
            SleepDuration = TimeSpan.FromSeconds(_settings.SleepSeconds)
        };

        // --rapido: a whole cycle in under a minute, without touching the saved settings
        if (desktop.Args?.Contains("--rapido") == true)
        {
            _states.NormalDuration = TimeSpan.FromSeconds(15);
            _states.WarningDuration = TimeSpan.FromSeconds(10);
            _states.SleepDuration = TimeSpan.FromSeconds(10);
        }

        PackService.CreateDefault().ApplySaved(_settings);

        CharacterWindow? window = null;
        _viewModel = new MainViewModel(_states, _settings,
            openSettingsAction: () => { }, // the settings window is not ported yet
            closeAction: () => window!.Close(),
            new AvaloniaCountdownTimer(), action => Dispatcher.UIThread.Post(action),
            stream =>
            {
                var size = new Avalonia.Media.Imaging.Bitmap(stream).PixelSize;
                return (size.Width, size.Height);
            });

        window = new CharacterWindow(_viewModel, _states);
        desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
        desktop.MainWindow = window;
        desktop.Exit += (_, _) =>
        {
            _viewModel.Dispose();
            _states.Dispose();
        };

        TrayIcon.SetIcons(this, [new CharacterTrayIcon(_viewModel, _states, window.BringBack).Icon]);

        // --captura <file.png>: saves what the character's window draws and quits, to review it
        var shot = desktop.Args?.SkipWhile(a => a != "--captura").Skip(1).FirstOrDefault();
        if (shot != null)
            DispatcherTimer.RunOnce(() => { window.SaveScreenshot(shot); window.Close(); }, TimeSpan.FromSeconds(3));

        base.OnFrameworkInitializationCompleted();
    }

    private void ApplyTheme() => RequestedThemeVariant = _settings.Theme switch
    {
        AppTheme.Light => ThemeVariant.Light,
        AppTheme.Dark => ThemeVariant.Dark,
        _ => ThemeVariant.Default // follows the system
    };
}
