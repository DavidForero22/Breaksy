// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.IO;
using System.Windows.Forms;
using Breaksy.ViewModels;

namespace Breaksy.Services;

/// <summary>
/// System tray icon with quick access to the character's actions,
/// useful when the window is minimized or out of reach.
/// </summary>
public class TrayIconService : IDisposable
{
    private readonly MainViewModel _viewModel;
    private readonly NotifyIcon _notifyIcon;

    private ToolStripMenuItem _showItem = null!;
    private readonly ToolStripMenuItem _settingsItem = new();
    private readonly ToolStripMenuItem _closeItem = new();
    private readonly ToolStripMenuItem _toggleItem = new();
    private readonly ToolStripMenuItem _pauseItem = new();
    private readonly ToolStripMenuItem _updateItem = new() { Visible = false };

    private readonly UpdateService _updates;
    private readonly ContextMenuStrip _menu;
    private readonly TrayMenuRenderer _renderer = new();

    public TrayIconService(MainViewModel viewModel, UpdateService updates, Action showCharacterAction)
    {
        _viewModel = viewModel;
        _updates = updates;

        var iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "icon", "icon.ico");
        var menu = _menu = new ContextMenuStrip
        {
            Renderer = _renderer,
            ShowCheckMargin = false,
            ShowImageMargin = true,
            Padding = new Padding(4, 6, 4, 6),
            Font = TrayMenuRenderer.CreateFont("Figtree-Medium.ttf", 10f)
        };

        var showItem = _showItem = new ToolStripMenuItem(null, null, (_, _) => showCharacterAction());
        showItem.Font = TrayMenuRenderer.CreateFont("Figtree-SemiBold.ttf", 10f);
        _closeItem.Tag = TrayMenuRenderer.DangerTag;

        _toggleItem.Click += (_, _) => ToggleActive();
        _pauseItem.Click += (_, _) => _viewModel.PauseCommand.Execute(null);
        _updateItem.Click += async (_, _) => await _updates.DownloadAndRestartAsync();

        menu.Items.Add(_updateItem);
        menu.Items.Add(showItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_toggleItem);
        menu.Items.Add(_pauseItem);
        menu.Items.Add(new ToolStripSeparator());
        _settingsItem.Click += (_, _) => _viewModel.OpenSettingsCommand.Execute(null);
        _closeItem.Click += (_, _) => _viewModel.CloseCommand.Execute(null);
        menu.Items.Add(_settingsItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_closeItem);

        // Taller rows with room around the text, like the character's menu
        foreach (ToolStripItem item in menu.Items)
        {
            if (item is ToolStripMenuItem) item.Padding = new Padding(4, 5, 12, 5);
            else item.Margin = new Padding(0, 3, 0, 3);
        }
        UpdateIcons();
        ThemeService.ThemeChanged += OnThemeChanged;

        // Refresh texts and availability right before showing the menu
        menu.Opening += (_, _) =>
        {
            UpdateMenuItems();
            // The renderer places the text itself, so the menu must be wide enough for the longest row
            var width = menu.Items.OfType<ToolStripMenuItem>().Where(i => i.Visible || i == _updateItem && _updates.IsUpdateAvailable)
                .Select(i => TrayMenuRenderer.RowWidth(menu, i)).DefaultIfEmpty(0).Max();
            menu.MinimumSize = new System.Drawing.Size(width + menu.Padding.Horizontal, 0);
            _renderer.ApplyWindowStyle(menu);
        };

        _notifyIcon = new NotifyIcon
        {
            Icon = File.Exists(iconPath) ? new System.Drawing.Icon(iconPath) : System.Drawing.SystemIcons.Application,
            Text = "Breaksy",
            ContextMenuStrip = menu,
            Visible = true
        };
        _notifyIcon.MouseDoubleClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) showCharacterAction();
        };

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        _updates.UpdateFound += OnUpdateFound;
        // Clicking the update notification opens the settings (General section)
        _notifyIcon.BalloonTipClicked += (_, _) =>
        {
            if (_updates.IsUpdateAvailable) _viewModel.OpenSettingsCommand.Execute(null);
        };
        UpdateTooltip();
    }

    private void ToggleActive()
    {
        if (_viewModel.CanStart)
            _viewModel.StartCommand.Execute(null);
        else if (_viewModel.CanDisable)
            _viewModel.DisableCommand.Execute(null);
    }

    private void OnThemeChanged(object? sender, EventArgs e)
    {
        _renderer.Refresh();
        UpdateIcons();
        _menu.Invalidate();
    }

    // Icons follow the theme colours and the screen scale
    private void UpdateIcons()
    {
        var size = (int)Math.Round(16 * _menu.DeviceDpi / 96.0);
        _menu.ImageScalingSize = new System.Drawing.Size(size, size);

        SetIcon(_updateItem, "IconDownload", false, size);
        SetIcon(_showItem, "IconPerson", false, size);
        SetIcon(_toggleItem, "IconPower", false, size);
        SetPauseIcon();
        SetIcon(_settingsItem, "IconGear", false, size);
        SetIcon(_closeItem, "IconClose", true, size);
    }

    // Play while paused, pause otherwise
    private void SetPauseIcon() =>
        SetIcon(_pauseItem, _viewModel.State == Models.BreaksyState.Paused ? "IconPlay" : "IconPause", false, _menu.ImageScalingSize.Width);

    private void SetIcon(ToolStripItem item, string geometryKey, bool danger, int size)
    {
        var old = item.Image;
        item.Image = TrayMenuRenderer.RenderIcon(geometryKey, _renderer.IconColor(danger), size);
        old?.Dispose();
    }

    private void UpdateMenuItems()
    {
        // During blocks and the break it can't be deactivated (CanStart and CanDisable are false)
        _showItem.Text = LocalizationService.Get("menu.show_character");
        _settingsItem.Text = LocalizationService.Get("menu.settings");
        _closeItem.Text = LocalizationService.Get("menu.close");
        _toggleItem.Text = LocalizationService.Get(_viewModel.CanStart ? "menu.activate" : "menu.deactivate");
        _toggleItem.Enabled = _viewModel.CanStart || _viewModel.CanDisable;

        _pauseItem.Text = _viewModel.PauseMenuHeader;
        _pauseItem.Enabled = _viewModel.CanPause;
        SetPauseIcon();

        _updateItem.Visible = _updates.IsUpdateAvailable;
        _updateItem.Enabled = !_updates.IsBusy;
        _updateItem.Text = LocalizationService.Format("menu.update_to", _updates.AvailableVersion ?? string.Empty);
    }

    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.StateText))
            UpdateTooltip();
    }

    private void UpdateTooltip()
    {
        // NotifyIcon.Text allows at most 63 characters
        var text = $"Breaksy - {_viewModel.StateText}";
        _notifyIcon.Text = text.Length > 63 ? text[..63] : text;
    }

    private void OnUpdateFound(string version)
    {
        _notifyIcon.ShowBalloonTip(8000, LocalizationService.Get("tray.update_title"),
            LocalizationService.Format("tray.update_text", version),
            ToolTipIcon.Info);
    }

    public void ShowWarning(string title, string message)
    {
        _notifyIcon.ShowBalloonTip(5000, title, message, ToolTipIcon.Warning);
    }

    public void Dispose()
    {
        _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        ThemeService.ThemeChanged -= OnThemeChanged;
        _updates.UpdateFound -= OnUpdateFound;
        _notifyIcon.Visible = false;
        _notifyIcon.Icon?.Dispose();
        _notifyIcon.ContextMenuStrip?.Dispose();
        _notifyIcon.Dispose();
    }
}
