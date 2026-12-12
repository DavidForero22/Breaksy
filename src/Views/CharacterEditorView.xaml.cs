// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Breaksy.ViewModels;

namespace Breaksy.Views;

/// <summary>Editor for the character's images and sounds, inside the Customization tab.</summary>
public partial class CharacterEditorView : UserControl
{
    public CharacterEditorView()
    {
        InitializeComponent();
    }

    // Click on an empty slot: opens the file picker. On a filled one it does nothing (removed with its X)
    private void OnSlotClick(object sender, MouseButtonEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is AssetSlotViewModel { IsEmpty: true } slot)
            slot.BrowseCommand.Execute(null);
    }

    // While a file is dragged over it, the border is highlighted (IsMouseOver doesn't fire during a drag)
    private void OnSlotDragEnter(object sender, DragEventArgs e) => Highlight(sender, e.Data.GetDataPresent(DataFormats.FileDrop));

    private void OnSlotDragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void OnSlotDragLeave(object sender, DragEventArgs e) => Highlight(sender, false);

    private static void Highlight(object sender, bool on)
    {
        if (sender is not Border border) return;

        if (on)
            border.SetResourceReference(Border.BorderBrushProperty, "AccentBrush");
        else
            border.ClearValue(Border.BorderBrushProperty);
    }

    private void OnSlotDrop(object sender, DragEventArgs e)
    {
        Highlight(sender, false);

        if (((FrameworkElement)sender).DataContext is not AssetSlotViewModel slot ||
            e.Data.GetData(DataFormats.FileDrop) is not string[] files)
            return;

        if (slot.AddFiles(files) > 0)
            MessageBox.Show(Services.LocalizationService.Format("editor.rejected", slot.FormatsText, AssetListViewModel.MaxSlots),
                "Breaksy", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
