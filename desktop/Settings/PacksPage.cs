// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Breaksy.ViewModels;

namespace Breaksy.Desktop.Settings;

/// <summary>Character packs: the selector and the details of the chosen one (src/Views/PacksView.xaml).</summary>
public static class PacksPage
{
    public static Control Create(PacksViewModel packs)
    {
        var page = new Border { Background = Brushes.Transparent };

        // Zips can be dropped anywhere on the page
        DragDrop.SetAllowDrop(page, true);
        page.AddHandler(DragDrop.DropEvent, async (_, e) =>
        {
            var files = e.DataTransfer.TryGetFiles()?.Select(f => f.Path.LocalPath).ToArray();
            if (files != null) await packs.ImportAsync(files);
        });

        page.AttachedToVisualTree += (_, _) => packs.Refresh(); // the editor may have changed "Mine"
        Ui.KeepDrawn(page, () => page.Child = Draw(packs), changed =>
        {
            void OnChanged(object? sender, PropertyChangedEventArgs e) => changed();
            packs.PropertyChanged += OnChanged;
            return () => packs.PropertyChanged -= OnChanged;
        });
        return page;
    }

    private static Control Draw(PacksViewModel packs)
    {
        var list = new StackPanel { Width = 200, Spacing = 4, Margin = new Thickness(0, 0, 20, 16) };
        foreach (var item in packs.PageItems)
        {
            var name = new TextBlock
            {
                Text = item.IsActive ? item.Name + "  ●" : item.Name,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            var entry = Ui.Option("", item.IsSelected, () => packs.SelectCommand.Execute(item));
            entry.Content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Children = { Ui.Picture(item.Thumbnail, 34), name }
            };
            entry.HorizontalAlignment = HorizontalAlignment.Stretch;
            entry.Margin = default;
            list.Children.Add(entry);
        }

        if (packs.HasPages)
        {
            var pager = Ui.Row(
                Ui.Button("‹", () => packs.PreviousPageCommand.Execute(null), packs.CanGoBack),
                new TextBlock { Text = packs.PageText, Margin = new Thickness(4, 6, 12, 0) },
                Ui.Button("›", () => packs.NextPageCommand.Execute(null), packs.CanGoForward));
            pager.HorizontalAlignment = HorizontalAlignment.Center;
            list.Children.Add(pager);
        }

        list.Children.Add(Ui.Button(Ui.Text("pack.load"), () => packs.LoadCommand.Execute(null)));
        list.Children.Add(Ui.Button(Ui.Text("pack.generate"), () =>
        {
            if (TopLevel.GetTopLevel(list) is Window owner)
                _ = new GeneratePackWindow(packs.Service, packs.MineContents()).ShowDialog(owner);
        }));
        foreach (var button in list.Children.OfType<Button>()) button.HorizontalAlignment = HorizontalAlignment.Stretch;
        list.Children.Add(Ui.Note(Ui.Text("pack.drop_hint")));

        var cells = new WrapPanel { Margin = new Thickness(0, 14, 0, 8) };
        foreach (var cell in packs.Cells)
        {
            var border = new Border
            {
                Width = 76,
                Margin = new Thickness(0, 0, 6, 6),
                Padding = new Thickness(4, 6),
                CornerRadius = new CornerRadius(12),
                BorderThickness = new Thickness(1),
                Child = new StackPanel
                {
                    Children =
                    {
                        Ui.Picture(cell.Image, 58),
                        new TextBlock { Text = cell.Name, FontSize = 10.5, TextAlignment = TextAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis }
                    }
                }
            };
            border[!Border.BorderBrushProperty] = border.GetResourceObservable("BorderBrush").ToBinding();
            cells.Children.Add(border);
        }

        var use = Ui.Button(packs.UseText, () => packs.UseCommand.Execute(null), packs.CanUse);
        use.Classes.Add("accent");
        var actions = Ui.Row(use);
        if (packs.CanCopy) actions.Children.Add(Ui.Button(Ui.Text("pack.copy"), () => packs.CopyCommand.Execute(null)));
        if (packs.CanDelete) actions.Children.Add(Ui.Button(Ui.Text("pack.delete"), () => packs.DeleteCommand.Execute(null)));

        var details = new StackPanel
        {
            Width = 390,
            Children =
            {
                new TextBlock { Text = packs.SelectedName, FontSize = 21, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap },
                Ui.Note(packs.SelectedDescription),
                Ui.Note(packs.SelectedMeta),
                cells,
                actions
            }
        };

        return new WrapPanel { Children = { list, details } };
    }
}
