// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using Avalonia.Controls;
using Breaksy.Services;

namespace Breaksy.Desktop.Settings;

/// <summary>The version and the updates of the general settings (src/Views/SettingsWindow.xaml).</summary>
/// <param name="restartArgs">What the app was started with, to start it the same way after updating.</param>
public sealed class UpdatesSection(UpdateService updates, string[] restartArgs)
{
    public Control Create()
    {
        var version = Ui.Heading("");
        var status = Ui.Note("");
        var check = Ui.Button(Ui.Text("general.check_updates"), async () => await updates.CheckAsync());
        var install = Ui.Button(Ui.Text("general.install_update"),
            async () => await updates.DownloadAndRestartAsync(restartArgs));
        install.Classes.Add("accent");

        void Refresh()
        {
            version.Text = $"Breaksy {updates.CurrentVersion}";
            status.Text = updates.Status;
            check.IsEnabled = updates.IsInstalled && !updates.IsBusy;
            install.IsVisible = updates.IsUpdateAvailable;
            install.IsEnabled = !updates.IsBusy;
        }
        void OnChanged(object? sender, PropertyChangedEventArgs e) => Avalonia.Threading.Dispatcher.UIThread.Post(Refresh);

        var history = Ui.Button(Ui.Text("general.history"), () => Ui.Open(UpdateService.ReleasesUrl));
        ToolTip.SetTip(history, Ui.Text("general.history_tip"));

        var section = new StackPanel
        {
            Children =
            {
                Ui.Section(Ui.Text("general.version")), version, Ui.Row(history),
                Ui.Divider(),
                Ui.Section(Ui.Text("general.updates")), status, Ui.Row(check, install)
            }
        };
        section.AttachedToVisualTree += (_, _) => { updates.PropertyChanged += OnChanged; Refresh(); };
        section.DetachedFromVisualTree += (_, _) => updates.PropertyChanged -= OnChanged;
        return section;
    }
}
