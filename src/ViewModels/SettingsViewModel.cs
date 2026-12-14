// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Breaksy.Models;
using Breaksy.Services;

namespace Breaksy.ViewModels;

public record InterruptionLevelOption(InterruptionLevel Level, string Name, string Description);
public record ThemeOption(AppTheme Theme, string Name);

public class SettingsViewModel : INotifyPropertyChanged
{
    private readonly SettingsService _settings;

    // Rebuilt when the language changes so names and descriptions are translated
    public IReadOnlyList<InterruptionLevelOption> InterruptionLevels { get; private set; } = BuildInterruptionLevels();

    private static InterruptionLevelOption[] BuildInterruptionLevels() =>
    [
        new(InterruptionLevel.Light, LocalizationService.Get("level.light"), LocalizationService.Get("level.light_desc")),
        new(InterruptionLevel.Intermediate, LocalizationService.Get("level.intermediate"), LocalizationService.Get("level.intermediate_desc")),
        new(InterruptionLevel.Strict, LocalizationService.Get("level.strict"), LocalizationService.Get("level.strict_desc"))
    ];

    public IReadOnlyList<ThemeOption> Themes { get; private set; } = BuildThemes();

    private static ThemeOption[] BuildThemes() =>
    [
        new(AppTheme.System, LocalizationService.Get("theme.system")),
        new(AppTheme.Light, LocalizationService.Get("theme.light")),
        new(AppTheme.Dark, LocalizationService.Get("theme.dark"))
    ];

    public ThemeOption SelectedTheme
    {
        get => Themes.First(o => o.Theme == _settings.Theme);
        // null while the list is rebuilt on a language change
        set { if (value != null) _settings.Theme = value.Theme; }
    }

    public IReadOnlyList<LanguageInfo> Languages => LocalizationService.Languages;

    public LanguageInfo SelectedLanguage
    {
        get => Languages.First(l => l.Code == _settings.Language);
        set { if (value != null) _settings.Language = value.Code; }
    }

    private void RefreshLanguageTexts()
    {
        InterruptionLevels = BuildInterruptionLevels();
        OnPropertyChanged(nameof(InterruptionLevels));
        OnPropertyChanged(nameof(SelectedInterruptionLevel));
        Themes = BuildThemes();
        OnPropertyChanged(nameof(Themes));
        OnPropertyChanged(nameof(SelectedTheme));
    }

    public InterruptionLevelOption SelectedInterruptionLevel
    {
        get => InterruptionLevels.First(o => o.Level == _settings.InterruptionLevel);
        // The ListBox clears its selection (null) while the list is rebuilt on a language change
        set { if (value != null) _settings.InterruptionLevel = value.Level; }
    }

    // The UI says "play"; SettingsService stores the opposite (muted)
    public bool PlaySounds
    {
        get => !_settings.IsSoundMuted;
        set => _settings.IsSoundMuted = !value;
    }

    // Stored in the Windows registry, not in SettingsService, so the installer can turn it on
    public bool StartWithWindows
    {
        get => StartupService.IsEnabled;
        set
        {
            StartupService.SetEnabled(value);
            // Read the real value again in case it could not be changed
            OnPropertyChanged();
        }
    }

    public bool IsKeyboardBlockUnavailable => !_settings.IsKeyboardBlockAvailable;

    public bool ShowState
    {
        get => _settings.ShowState;
        set => _settings.ShowState = value;
    }

    public bool ShowTimer
    {
        get => _settings.ShowTimer;
        set => _settings.ShowTimer = value;
    }

    public bool IsFallbackSoundEnabled
    {
        get => _settings.IsFallbackSoundEnabled;
        set => _settings.IsFallbackSoundEnabled = value;
    }

    public TestMenuViewModel TestMenu { get; }
    public CharacterEditorViewModel CharacterEditor { get; }
    public PacksViewModel Packs { get; }

    public UpdateService Updates { get; }
    public ICommand CheckUpdatesCommand { get; }
    public ICommand InstallUpdateCommand { get; }
    public ICommand OpenCustomizationGuideCommand { get; }
    public ICommand OpenCustomizationFolderCommand { get; }
    public ICommand OpenReleaseHistoryCommand { get; }
    public ICommand OpenDebugConsoleCommand { get; }
    public ICommand OpenLicenseCommand { get; }
    public ICommand OpenSourceCodeCommand { get; }
    public string CustomizationFolder => AssetPaths.UserRoot;

    public SettingsViewModel(SettingsService settings, BreaksyStateMachine stateMachine, UpdateService updates,
        PackService packs, Action openDebugConsole)
    {
        _settings = settings;
        TestMenu = new TestMenuViewModel(stateMachine, _settings);
        CharacterEditor = new CharacterEditorViewModel(_settings);
        Packs = new PacksViewModel(packs, _settings, CharacterEditor.Reload);
        Updates = updates;
        CheckUpdatesCommand = new RelayCommand(async _ => await Updates.CheckAsync());
        InstallUpdateCommand = new RelayCommand(async _ => await Updates.DownloadAndRestartAsync());
        OpenCustomizationGuideCommand = new RelayCommand(_ => OpenCustomizationGuide());
        OpenCustomizationFolderCommand = new RelayCommand(_ => OpenCustomizationFolder());
        OpenReleaseHistoryCommand = new RelayCommand(_ => OpenReleaseHistory());
        OpenDebugConsoleCommand = new RelayCommand(_ => openDebugConsole());
        OpenLicenseCommand = new RelayCommand(_ => OpenLink(LicensePath));
        OpenSourceCodeCommand = new RelayCommand(_ => OpenLink(UpdateService.RepositoryUrl));

        // Level names and descriptions are plain strings, so they must be rebuilt when the language changes
        LocalizationService.Subscribe(this, vm => vm.RefreshLanguageTexts());

        _settings.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(SettingsService.IsSoundMuted))
                OnPropertyChanged(nameof(PlaySounds));

            if (e.PropertyName == nameof(SettingsService.IsKeyboardBlockAvailable))
                OnPropertyChanged(nameof(IsKeyboardBlockUnavailable));

            if (e.PropertyName == nameof(SettingsService.ShowState))
                OnPropertyChanged(nameof(ShowState));

            if (e.PropertyName == nameof(SettingsService.ShowTimer))
                OnPropertyChanged(nameof(ShowTimer));

            if (e.PropertyName == nameof(SettingsService.IsFallbackSoundEnabled))
                OnPropertyChanged(nameof(IsFallbackSoundEnabled));

            if (e.PropertyName == nameof(SettingsService.Theme))
                OnPropertyChanged(nameof(SelectedTheme));

            if (e.PropertyName == nameof(SettingsService.InterruptionLevel))
                OnPropertyChanged(nameof(SelectedInterruptionLevel));
        };
    }

    private const string CustomizationGuideFileName = "Guía de Personalización Breaksy.pdf";

    // Copy of LICENSE that ships next to the executable
    private static string LicensePath =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "licenses", "LICENSE.txt");

    private static void OpenLink(string target)
    {
        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LogService.Log($"[Settings] ERROR opening '{target}': {ex.Message}");
            System.Windows.MessageBox.Show($"{ex.Message}\n\n{target}",
                "Breaksy", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
        }
    }

    private static void OpenReleaseHistory()
    {
        try
        {
            // Opens the GitHub releases page in the default browser
            Process.Start(new ProcessStartInfo(UpdateService.ReleasesUrl) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LogService.Log($"[Settings] ERROR opening the release history: {ex.Message}");
            System.Windows.MessageBox.Show($"No se pudo abrir el navegador:\n\n{ex.Message}\n\n{UpdateService.ReleasesUrl}",
                "Breaksy", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
        }
    }

    private static void OpenCustomizationFolder()
    {
        try
        {
            // Created with all its subfolders so the user can see where each file goes
            AssetPaths.EnsureUserFolders();
            Process.Start(new ProcessStartInfo(AssetPaths.UserRoot) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LogService.Log($"[Settings] ERROR opening the customization folder: {ex.Message}");
            System.Windows.MessageBox.Show($"No se pudo abrir la carpeta de personalización:\n\n{ex.Message}",
                "Breaksy", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
        }
    }

    private static void OpenCustomizationGuide()
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CustomizationGuideFileName);
        if (!File.Exists(path))
        {
            LogService.Log($"[Settings] Customization guide not found at '{path}'.");
            System.Windows.MessageBox.Show(LocalizationService.Get("msg.guide_missing"),
                "Breaksy", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            return;
        }

        try
        {
            // Opens the PDF with the system's default viewer
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LogService.Log($"[Settings] ERROR opening the customization guide: {ex.Message}");
            System.Windows.MessageBox.Show($"No se pudo abrir la guía de personalización:\n\n{ex.Message}",
                "Breaksy", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
