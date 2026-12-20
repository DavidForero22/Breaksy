// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows;
using Microsoft.Win32;

namespace Breaksy.Services;

/// <summary>WPF version of the dialogs the core asks for. They are modal, so the tasks are already done.</summary>
public sealed class WpfDialogs : IDialogs
{
    public Task<bool> ConfirmAsync(string message) => Task.FromResult(
        MessageBox.Show(message, "Breaksy", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes);

    public Task<bool?> AskAsync(string message) => Task.FromResult<bool?>(
        MessageBox.Show(message, "Breaksy", MessageBoxButton.YesNoCancel, MessageBoxImage.Question) switch
        {
            MessageBoxResult.Yes => true,
            MessageBoxResult.No => false,
            _ => null
        });

    public Task WarnAsync(string message)
    {
        MessageBox.Show(message, "Breaksy", MessageBoxButton.OK, MessageBoxImage.Warning);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<string>> PickFilesAsync(string title, string filterName, IReadOnlyList<string> extensions)
    {
        var dialog = new OpenFileDialog
        {
            Title = title,
            Filter = $"{filterName} ({string.Join(", ", extensions)})|{string.Join(";", extensions.Select(e => "*" + e))}",
            Multiselect = true
        };
        return Task.FromResult<IReadOnlyList<string>>(dialog.ShowDialog() == true ? dialog.FileNames : []);
    }
}
