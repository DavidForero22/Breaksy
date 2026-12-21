// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Desktop.Settings;

/// <summary>Asks for the pack's details and saves "Mine" as a zip (src/Views/GeneratePackWindow.xaml).</summary>
public sealed class GeneratePackWindow : Window
{
    private readonly PackService _packs;
    private readonly IDialogs _dialogs;
    private readonly TextBox _name = new() { MaxLength = PackService.MaxNameLength };
    private readonly TextBox _description = new() { MaxLength = PackService.MaxDescriptionLength, Height = 64, TextWrapping = TextWrapping.Wrap };
    private readonly TextBox _author = new() { MaxLength = PackService.MaxAuthorLength };
    private readonly Button _save;

    public GeneratePackWindow(PackService packs, IReadOnlyList<PackStateCell> contents)
    {
        _packs = packs;
        _dialogs = new AvaloniaDialogs(() => this);

        Title = Ui.Text("pack.generate");
        Width = 520;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        FontFamily = DesktopApp.UiFont;
        this[!BackgroundProperty] = this.GetResourceObservable("ContentBrush").ToBinding();

        Ui.Dress(this);

        _name.PlaceholderText = Ui.Text("pack.placeholder_name");
        _author.PlaceholderText = Ui.Text("pack.placeholder_author");
        _save = Ui.Button(Ui.Text("pack.save"), Save, enabled: false);
        _save.Classes.Add("accent");
        foreach (var box in new[] { _name, _description, _author })
            box.TextChanged += (_, _) => _save.IsEnabled = !string.IsNullOrWhiteSpace(_name.Text)
                && !string.IsNullOrWhiteSpace(_description.Text) && !string.IsNullOrWhiteSpace(_author.Text);

        // What goes in: a filled dot marks the user's own images
        var preview = new WrapPanel();
        foreach (var cell in contents)
        {
            var dot = new TextBlock { Text = cell.IsOwn ? "●" : "○", HorizontalAlignment = HorizontalAlignment.Center };
            var item = new StackPanel { Width = 44, Children = { Ui.Picture(cell.Image, 42), dot } };
            ToolTip.SetTip(item, cell.Name);
            preview.Children.Add(item);
        }
        var own = contents.Count(c => c.IsOwn);

        var buttons = Ui.Row(Ui.Button(Ui.Text("pack.cancel"), Close), _save);
        buttons.HorizontalAlignment = HorizontalAlignment.Right;

        Content = new StackPanel
        {
            Margin = new Thickness(22, 20),
            Spacing = 6,
            Children =
            {
                Ui.Note(Ui.Text("pack.generate_desc")),
                Ui.Heading(Ui.Text("pack.field_name")), _name,
                Ui.Heading(Ui.Text("pack.field_description")), _description,
                Ui.Heading(Ui.Text("pack.field_author")), _author,
                Ui.Heading(LocalizationService.Format("pack.content", own, contents.Count - own)), preview,
                Ui.Note(Ui.Text("pack.generate_note")),
                buttons
            }
        };
    }

    private async void Save()
    {
        var invalid = Path.GetInvalidFileNameChars();
        var clean = new string((_name.Text ?? "").Trim().Select(c => invalid.Contains(c) ? '-' : c).ToArray()).Trim(' ', '.');

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = Ui.Text("pack.generate"),
            SuggestedFileName = (clean.Length == 0 ? "pack" : clean) + ".zip",
            DefaultExtension = "zip",
            FileTypeChoices = [new FilePickerFileType(Ui.Text("pack.zip_filter")) { Patterns = ["*.zip"] }]
        });
        if (file?.TryGetLocalPath() is not { } path) return;

        try
        {
            _packs.Export(path, _name.Text!, _description.Text!, _author.Text!, DateOnly.FromDateTime(DateTime.Today));
        }
        catch (Exception ex)
        {
            LogService.Log($"[Packs] ERROR saving '{path}': {ex}");
            await _dialogs.WarnAsync(LocalizationService.Format("pack.error_io", ex.Message));
            return;
        }

        await _dialogs.WarnAsync(LocalizationService.Format("pack.saved", path));
        Close();
    }
}
