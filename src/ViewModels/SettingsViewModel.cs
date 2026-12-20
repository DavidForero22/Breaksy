// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Diagnostics;
using System.IO;
using System.Windows.Input;
using Breaksy.Services;

namespace Breaksy.ViewModels;

/// <summary>The preferences plus what only the Windows app offers: autostart, updates, packs and the editor.</summary>
public class SettingsViewModel : PreferencesViewModel
{
    private readonly SettingsService _settings;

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
        : base(settings, stateMachine)
    {
        _settings = settings;
        var dialogs = new WpfDialogs();
        CharacterEditor = new CharacterEditorViewModel(_settings, dialogs, WpfThumbnails.Load);
        Packs = new PacksViewModel(packs, _settings, CharacterEditor.Reload, dialogs, WpfThumbnails.Load);
        Updates = updates;
        CheckUpdatesCommand = new RelayCommand(async _ => await Updates.CheckAsync());
        InstallUpdateCommand = new RelayCommand(async _ => await Updates.DownloadAndRestartAsync());
        OpenCustomizationGuideCommand = new RelayCommand(_ => OpenCustomizationGuide());
        OpenCustomizationFolderCommand = new RelayCommand(_ => OpenCustomizationFolder());
        OpenReleaseHistoryCommand = new RelayCommand(_ => OpenReleaseHistory());
        OpenDebugConsoleCommand = new RelayCommand(_ => openDebugConsole());
        OpenLicenseCommand = new RelayCommand(_ => OpenLink(LicensePath));
        OpenSourceCodeCommand = new RelayCommand(_ => OpenLink(UpdateService.RepositoryUrl));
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
}
