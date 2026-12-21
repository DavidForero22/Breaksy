// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Breaksy.Models;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Desktop;

/// <summary>Tray icon with the character's actions; the menu takes the look of each system.</summary>
public sealed class CharacterTrayIcon
{
    public TrayIcon Icon { get; }

    public CharacterTrayIcon(MainViewModel viewModel, BreaksyStateMachine states, Action showCharacter,
        UpdateService updates, Action openSettings)
    {
        // Shown only when there is a new version; it opens the settings, where the button is
        var update = new NativeMenuItem { IsVisible = false };
        update.Click += (_, _) => openSettings();
        var show = new NativeMenuItem();
        show.Click += (_, _) => showCharacter();
        var toggle = new NativeMenuItem { Command = viewModel.ToggleActivationCommand };
        var pause = new NativeMenuItem { Command = viewModel.PauseCommand };
        var settings = new NativeMenuItem { Command = viewModel.OpenSettingsCommand };
        var close = new NativeMenuItem();
        close.Click += (_, _) => viewModel.CloseCommand.Execute(null);

        Icon = new TrayIcon
        {
            Icon = new WindowIcon(new Bitmap(Path.Combine(AssetPaths.BundledRoot, "icon", "icon.ico"))),
            Command = new RelayCommand(_ => showCharacter()),
            Menu = new NativeMenu
            {
                show, update, new NativeMenuItemSeparator(), toggle, pause, new NativeMenuItemSeparator(), settings, new NativeMenuItemSeparator(), close
            }
        };

        void Refresh()
        {
            update.IsVisible = updates.IsUpdateAvailable;
            update.Header = LocalizationService.Format("menu.update_to", updates.AvailableVersion ?? string.Empty);
            show.Header = LocalizationService.Get("menu.show_character");
            toggle.Header = viewModel.ActivationMenuHeader;
            toggle.IsEnabled = viewModel.CanToggleActivation;
            pause.Header = viewModel.PauseMenuHeader;
            pause.IsEnabled = viewModel.CanPause;
            settings.Header = LocalizationService.Get("menu.settings");
            close.Header = LocalizationService.Get("menu.close");
            Icon.ToolTipText = $"Breaksy - {viewModel.StateText}";
        }

        viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName != nameof(MainViewModel.TimeText)) Refresh();
        };
        updates.PropertyChanged += (_, _) => Refresh();
        Refresh();
    }
}
