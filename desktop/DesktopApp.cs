// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Presenters;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Breaksy.Desktop.Audio;
using Breaksy.Desktop.Breaks;
using Breaksy.Desktop.Keyboard;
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
        AddPillStyle("accent-pill", "AccentBrush", "AccentTextBrush", "AccentBrush", "AccentHoverBrush", "AccentHoverBrush");
        AddPillStyle("secondary-pill", "PaperBrush", "TextBrush", "BorderBrush", "PaperBrush", "StrongBorderBrush");
    }

    // The rounded buttons of the break windows (AccentButton and SecondaryButton in src/Themes/Controls.xaml)
    private void AddPillStyle(string name, string fill, string text, string border, string hoverFill, string hoverBorder)
    {
        Style Make(bool hover)
        {
            var style = new Style(x =>
            {
                var button = x.OfType<Button>().Class(name);
                return (hover ? button.Class(":pointerover") : button).Template().OfType<ContentPresenter>();
            });
            style.Setters.Add(new Setter(ContentPresenter.BackgroundProperty, new DynamicResourceExtension(hover ? hoverFill : fill)));
            style.Setters.Add(new Setter(ContentPresenter.BorderBrushProperty, new DynamicResourceExtension(hover ? hoverBorder : border)));
            style.Setters.Add(new Setter(ContentPresenter.ForegroundProperty, new DynamicResourceExtension(text)));
            style.Setters.Add(new Setter(ContentPresenter.BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(ContentPresenter.CornerRadiusProperty, new CornerRadius(20)));
            style.Setters.Add(new Setter(ContentPresenter.PaddingProperty, new Thickness(16, 9)));
            return style;
        }

        Styles.Add(Make(false));
        Styles.Add(Make(true));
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

        IAudioPlayer? audio = OperatingSystem.IsWindows() ? new WindowsAudioPlayer()
            : OperatingSystem.IsLinux() ? new LinuxAudioPlayer()
            : null;

        // --probar-sonido: plays the two sounds that come with the app, to check the system can
        if (desktop.Args?.Contains("--probar-sonido") == true && audio != null)
            foreach (var file in AssetPaths.FindFiles(Path.Combine("audio", "system"), "*.*", _ => true))
                audio.Play(file, loop: false);

        var sounds = audio == null ? null
            : new SoundService(_states, _settings, new AvaloniaCountdownTimer(), audio);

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

        window = new CharacterWindow(_viewModel);
        desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
        desktop.MainWindow = window;

        var args = desktop.Args ?? [];
        var shot = args.SkipWhile(a => a != "--captura").Skip(1).FirstOrDefault();

        // --nivel ligero|medio|estricto: tries a level without touching the saved one
        InterruptionLevel? forced = args.SkipWhile(a => a != "--nivel").Skip(1).FirstOrDefault() switch
        {
            "ligero" => InterruptionLevel.Light,
            "medio" => InterruptionLevel.Intermediate,
            "estricto" => InterruptionLevel.Strict,
            _ => null
        };

        // Screenshots never take the keyboard
        IKeyboardLock? keyboard = shot != null ? null
            : OperatingSystem.IsWindows() ? new WindowsKeyboardLock()
            : OperatingSystem.IsLinux() ? new X11KeyboardLock()
            : null;

        var breaks = new BreakController(_states, _viewModel, window, () => forced ?? _settings.InterruptionLevel,
            keyboard);
        window.Closing += (_, _) => breaks.Dispose();

        desktop.Exit += (_, _) =>
        {
            _viewModel.Dispose();
            sounds?.Dispose();
            _states.Dispose();
        };

        TrayIcon.SetIcons(this, [new CharacterTrayIcon(_viewModel, _states, window.BringBack).Icon]);

        // --captura <file.png>: saves what the windows draw and quits, to review them.
        // --estado aviso|bloqueo|descanso|espera starts in that state.
        if (shot != null)
        {
            BreaksyState? start = args.SkipWhile(a => a != "--estado").Skip(1).FirstOrDefault() switch
            {
                "aviso" => BreaksyState.Warning,
                "bloqueo" => BreaksyState.Blocked1,
                "descanso" => BreaksyState.Sleeping,
                "espera" => BreaksyState.Waiting,
                _ => null
            };
            if (start != null) DispatcherTimer.RunOnce(() => _states.ForceState(start.Value), TimeSpan.FromSeconds(1));

            DispatcherTimer.RunOnce(() =>
            {
                window.SaveScreenshot(shot);
                var number = 0;
                foreach (var other in breaks.Windows)
                    CharacterWindow.SaveScreenshot(other, Path.ChangeExtension(shot, $"{++number}.png"));
                window.Close();
            }, TimeSpan.FromSeconds(3));
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void ApplyTheme() => RequestedThemeVariant = _settings.Theme switch
    {
        AppTheme.Light => ThemeVariant.Light,
        AppTheme.Dark => ThemeVariant.Dark,
        _ => ThemeVariant.Default // follows the system
    };
}
