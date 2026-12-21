// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Breaksy.Services;

namespace Breaksy.Desktop.Settings;

/// <summary>Avalonia version of the dialogs the core asks for, over the window that is open.</summary>
public sealed class AvaloniaDialogs(Func<Window?> owner) : IDialogs
{
    public async Task<bool> ConfirmAsync(string message) =>
        await Show(message, ("dialog.yes", true), ("dialog.no", false)) == true;

    public Task<bool?> AskAsync(string message) =>
        Show(message, ("dialog.yes", true), ("dialog.no", false), ("pack.cancel", null));

    public Task WarnAsync(string message) => Show(message, ("dialog.ok", true));

    public async Task<IReadOnlyList<string>> PickFilesAsync(string title, string filterName, IReadOnlyList<string> extensions)
    {
        if (owner() is not { } window) return [];

        var files = await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = true,
            FileTypeFilter = [new FilePickerFileType(filterName) { Patterns = [.. extensions.Select(e => "*" + e)] }]
        });
        return [.. files.Select(f => f.TryGetLocalPath()).OfType<string>()];
    }

    private async Task<bool?> Show(string message, params (string Key, bool? Answer)[] buttons)
    {
        var dialog = new Window
        {
            Title = "Breaksy",
            Width = 420,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            FontFamily = DesktopApp.UiFont
            };
        dialog[!Window.BackgroundProperty] = dialog.GetResourceObservable("ContentBrush").ToBinding();

        Ui.Dress(dialog);

        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        foreach (var (key, answer) in buttons)
        {
            var button = new Button { Content = LocalizationService.Get(key) };
            button.Click += (_, _) => dialog.Close(answer);
            row.Children.Add(button);
        }
        dialog.Content = new StackPanel
        {
            Margin = new Thickness(24, 20),
            Spacing = 20,
            Children = { new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap }, row }
        };

        if (owner() is { } window) return await dialog.ShowDialog<bool?>(window);

        dialog.Show();
        return null;
    }
}
