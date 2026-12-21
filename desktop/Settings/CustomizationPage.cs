// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia.Controls;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Desktop.Settings;

/// <summary>What the Customization tab works with, created once and kept while the app runs.</summary>
public sealed class Customization
{
    public AvaloniaDialogs Dialogs { get; }
    public CharacterEditorViewModel Editor { get; }
    public PacksViewModel Packs { get; }

    /// <summary>0 shows the packs and 1 the editor.</summary>
    public int Section { get; set; }

    public Customization(SettingsService settings, PackService packs, Func<Window?> owner)
    {
        Dialogs = new AvaloniaDialogs(owner);
        Editor = new CharacterEditorViewModel(settings, Dialogs, Ui.LoadThumbnail);
        Packs = new PacksViewModel(packs, settings, Editor.Reload, Dialogs, Ui.LoadThumbnail);
    }
}

public static class CustomizationPage
{
    private const string GuideFileName = "Guía de Personalización Breaksy.pdf";

    public static Control Create(Customization custom)
    {
        var page = new StackPanel();
        var content = new StackPanel();
        var sections = new Border { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left };
        var packsPage = PacksPage.Create(custom.Packs);
        var editorPage = EditorPage.Create(custom.Editor, custom.Dialogs);

        void Show(int section)
        {
            custom.Section = section;
            sections.Child = Ui.Segmented([Ui.Text("custom.packs"), Ui.Text("custom.editor")], section, Show);

            content.Children.Clear();
            if (section == 0)
            {
                content.Children.Add(packsPage);
                return;
            }

            // While another pack is in use, the editor says where its changes go
            if (custom.Packs.IsOtherPackActive)
            {
                content.Children.Add(Ui.Note(custom.Packs.EditorNotice));
                content.Children.Add(Ui.Row(
                    Ui.Button(Ui.Text("pack.copy_here"), () => custom.Packs.CopyActiveCommand.Execute(null)),
                    Ui.Button(Ui.Text("pack.use_mine"), () => { custom.Packs.UseMineCommand.Execute(null); Show(1); })));
            }
            content.Children.Add(Ui.Section(Ui.Text("custom.editor")));
            content.Children.Add(editorPage);
            content.Children.Add(Ui.Divider());
            content.Children.Add(Ui.Section(Ui.Text("custom.manual")));
            content.Children.Add(Ui.Heading(Ui.Text("custom.guide")));
            content.Children.Add(Ui.Note(Ui.Text("custom.guide_desc")));
            content.Children.Add(Ui.Row(Ui.Button(Ui.Text("custom.open_guide"),
                () => Ui.Open(Path.Combine(AppContext.BaseDirectory, GuideFileName)))));
            content.Children.Add(Ui.Heading(Ui.Text("custom.folder")));
            content.Children.Add(Ui.Note(Ui.Text("custom.folder_desc")));
            content.Children.Add(Ui.Note(AssetPaths.UserRoot));
            content.Children.Add(Ui.Row(Ui.Button(Ui.Text("custom.open_folder"), () =>
            {
                AssetPaths.EnsureUserFolders();
                Ui.Open(AssetPaths.UserRoot);
            })));
        }

        Show(custom.Section);
        page.Children.Add(sections);
        page.Children.Add(new Border { Height = 18 });
        page.Children.Add(content);
        return page;
    }
}
