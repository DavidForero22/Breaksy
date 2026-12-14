// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Breaksy.Services;
using Breaksy.ViewModels;
using Microsoft.Win32;

namespace Breaksy.Views;

/// <summary>Asks for the pack's details and saves "Mine" as a zip.</summary>
public partial class GeneratePackWindow : Window
{
    private readonly PackService _packs;

    public GeneratePackWindow(PackService packs, IReadOnlyList<PackStateCell> contents)
    {
        InitializeComponent();
        _packs = packs;

        Preview.ItemsSource = contents;
        var own = contents.Count(c => c.IsOwn);
        ContentText.Text = LocalizationService.Format("pack.content", own, contents.Count - own);

        // Room for the shadow and the edges of the screen
        Scroller.MaxHeight = SystemParameters.WorkArea.Height - 48;
        UpdateForm();
        Loaded += (_, _) => NameBox.Focus();
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e) => UpdateForm();

    private void UpdateForm()
    {
        // Raised while the window is still being built
        if (SaveButton == null) return;

        Counter.Text = $"{DescriptionBox.Text.Length} / {PackService.MaxDescriptionLength}";
        SaveButton.IsEnabled = !string.IsNullOrWhiteSpace(NameBox.Text)
            && !string.IsNullOrWhiteSpace(DescriptionBox.Text)
            && !string.IsNullOrWhiteSpace(AuthorBox.Text);
    }

    private void OnSaveClick(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = LocalizationService.Get("pack.generate"),
            Filter = $"{LocalizationService.Get("pack.zip_filter")} (.zip)|*.zip",
            FileName = FileNameFor(NameBox.Text),
            DefaultExt = ".zip"
        };
        if (dialog.ShowDialog(this) != true) return;

        try
        {
            _packs.Export(dialog.FileName, NameBox.Text, DescriptionBox.Text, AuthorBox.Text,
                DateOnly.FromDateTime(DateTime.Today));
        }
        catch (Exception ex)
        {
            LogService.Log($"[Packs] ERROR saving '{dialog.FileName}': {ex}");
            MessageBox.Show(this, LocalizationService.Format("pack.error_io", ex.Message), "Breaksy",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        MessageBox.Show(this, LocalizationService.Format("pack.saved", dialog.FileName), "Breaksy",
            MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
    }

    private static string FileNameFor(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var clean = new string(name.Trim().Select(c => invalid.Contains(c) ? '-' : c).ToArray()).Trim(' ', '.');
        return (clean.Length == 0 ? "pack" : clean) + ".zip";
    }

    // The window has no title bar: it is moved by dragging the card
    private void OnCardMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }
}
