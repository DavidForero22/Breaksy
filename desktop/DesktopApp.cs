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
using Breaksy.Desktop.Settings;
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
        var palette = Palette.Create();
        var theme = new FluentTheme();
        foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark })
        {
            var colors = (ResourceDictionary)palette.ThemeDictionaries[variant];
            theme.Palettes[variant] = new ColorPaletteResources { Accent = ((SolidColorBrush)colors["AccentBrush"]!).Color };
        }
        Styles.Add(theme);
        Resources.MergedDictionaries.Add(palette);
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

        var packs = PackService.CreateDefault();
        packs.ApplySaved(_settings);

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

        // --actualizaciones <folder>: looks for new versions there instead of on GitHub
        var updates = new UpdateService(desktop.Args?.SkipWhile(a => a != "--actualizaciones").Skip(1).FirstOrDefault());
        var updatesSection = new UpdatesSection(updates, desktop.Args ?? []);
        PreferencesViewModel? preferences = null;
        SettingsWindow? settings = null;
        Customization? customization = null;

        // A single window: if it is already open it is brought to the front
        void OpenSettings(int tab)
        {
            if (settings != null)
            {
                settings.WindowState = WindowState.Normal;
                settings.Activate();
                return;
            }
            settings = new SettingsWindow(preferences ??= new PreferencesViewModel(_settings, _states),
                _ => customization ??= new Customization(_settings, packs, () => settings), updatesSection, tab);
            settings.Closed += (_, _) => settings = null;
            settings.Show();
        }

        _viewModel = new MainViewModel(_states, _settings,
            openSettingsAction: () => OpenSettings(0),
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
        breaks.LockFailed += () => _settings.IsKeyboardBlockAvailable = false;
        window.Closing += (_, _) => breaks.Dispose();

        // --ajustes general|app|dev: starts with the settings open
        var page = args.SkipWhile(a => a != "--ajustes").Skip(1).FirstOrDefault() switch
        {
            "general" => 0,
            "app" => 1,
            "custom" or "editor" => 2,
            "dev" => 3,
            _ => -1
        };
        if (page >= 0) DispatcherTimer.RunOnce(() =>
        {
            customization = new Customization(_settings, packs, () => settings) { Section = args.Contains("editor") ? 1 : 0 };
            OpenSettings(page);
        }, TimeSpan.FromSeconds(1));

        desktop.Exit += (_, _) =>
        {
            updates.Dispose();
            _viewModel.Dispose();
            sounds?.Dispose();
            _states.Dispose();
        };

        TrayIcon.SetIcons(this, [new CharacterTrayIcon(_viewModel, _states, window.BringBack, updates, () => OpenSettings(0)).Icon]);

        updates.UpdateFound += Notify;
        if (shot == null) updates.StartPeriodicChecks();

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
                foreach (var other in breaks.Windows.Concat(settings == null ? [] : [(Window)settings]))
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

    // The tray icon cannot show balloons here; Linux desktops have notify-send for that
    private static void Notify(string version)
    {
        if (!OperatingSystem.IsLinux()) return;
        try
        {
            System.Diagnostics.Process.Start("notify-send",
                [LocalizationService.Get("tray.update_title"), LocalizationService.Format("update.available", version)]);
        }
        catch (Exception ex)
        {
            LogService.Log($"[Updates] Could not notify: {ex.Message}");
        }
    }
}
