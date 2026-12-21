// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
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
        var list = new StackPanel { Width = 200, Margin = new Thickness(0, 0, 20, 16) };
        foreach (var item in packs.PageItems)
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
            var picture = Ui.Picture(item.Thumbnail, 34);
            picture.Width = 32;
            var name = new TextBlock
            {
                Text = item.Name,
                FontSize = 13,
                Margin = new Thickness(10, 0, 6, 0),
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            Grid.SetColumn(name, 1);
            var dot = new Ellipse { Width = 8, Height = 8, Margin = new Thickness(0, 0, 6, 0), IsVisible = item.IsActive };
            dot[!Shape.FillProperty] = dot.GetResourceObservable("AccentBrush").ToBinding();
            ToolTip.SetTip(dot, Ui.Text("pack.in_use"));
            Grid.SetColumn(dot, 2);
            row.Children.AddRange([picture, name, dot]);

            var entry = new Button
            {
                Classes = { "entry" },
                Content = row,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Margin = new Thickness(0, 0, 0, 4)
            };
            if (item.IsSelected) entry.Classes.Add("selected");
            entry.Click += (_, _) => packs.SelectCommand.Execute(item);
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

        var load = Ui.Button("", () => packs.LoadCommand.Execute(null));
        load.Content = Ui.Labelled(Icons.Plus, Ui.Text("pack.load"));
        var generate = Ui.Button("", () =>
        {
            if (TopLevel.GetTopLevel(list) is Window owner)
                _ = new GeneratePackWindow(packs.Service, packs.MineContents()).ShowDialog(owner);
        });
        generate.Content = Ui.Labelled(Icons.Download, Ui.Text("pack.generate"));
        foreach (var button in new[] { load, generate })
        {
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.Margin = new Thickness(0, 4, 0, 4);
            list.Children.Add(button);
        }
        var hint = Ui.Note(Ui.Text("pack.drop_hint"));
        hint.TextAlignment = TextAlignment.Center;
        list.Children.Add(hint);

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
                        new TextBlock { Text = cell.Name, FontSize = 10.5, Opacity = 0.7, TextAlignment = TextAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis }
                    }
                }
            };
            border[!Border.BorderBrushProperty] = border.GetResourceObservable("BorderBrush").ToBinding();
            cells.Children.Add(border);
        }

        var use = Ui.Button(packs.UseText, () => packs.UseCommand.Execute(null), packs.CanUse);
        use.Classes.Add("accent");
        var actions = Ui.Row(use);
        if (packs.CanCopy)
        {
            var copy = Ui.Button("", () => packs.CopyCommand.Execute(null));
            copy.Content = Ui.Labelled(Icons.Copy, Ui.Text("pack.copy"));
            actions.Children.Add(copy);
        }
        if (packs.CanDelete)
        {
            var delete = Ui.Button("", () => packs.DeleteCommand.Execute(null));
            delete.Classes.Add("danger");
            delete.Content = Ui.Labelled(Icons.Trash, Ui.Text("pack.delete"), "DangerBrush");
            actions.Children.Add(delete);
        }

        var details = new StackPanel
        {
            Width = 390,
            Children =
            {
                new TextBlock { Text = packs.SelectedName, FontFamily = new FontFamily("avares://Breaksy.Desktop/Fonts#Bricolage Grotesque"), FontSize = 21, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap },
                Ui.Note(packs.SelectedDescription),
                Ui.Note(packs.SelectedMeta),
                cells,
                actions
            }
        };

        return new WrapPanel { Children = { list, details } };
    }
}
