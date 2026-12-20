// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows;
using System.Windows.Controls;
using Breaksy.ViewModels;

namespace Breaksy.Views;

/// <summary>Character packs, inside the Customization tab.</summary>
public partial class PacksView : UserControl
{
    // Under this width the details go below the selector instead of beside it
    private const double NarrowWidth = 500;
    private const double EntryHeight = 52;

    public PacksView()
    {
        InitializeComponent();

        SizeChanged += (_, e) => Arrange(e.NewSize.Width < NarrowWidth);
        // The editor may have changed "Mine" while this was hidden
        IsVisibleChanged += (_, e) => { if ((bool)e.NewValue) ViewModel?.Refresh(); };
        DataContextChanged += (_, _) => KeepListHeight();
        Loaded += (_, _) => KeepListHeight();
    }

    private PacksViewModel? ViewModel => DataContext as PacksViewModel;

    // Takes all the available width, so it does not change with the length of each pack's texts
    protected override Size MeasureOverride(Size constraint)
    {
        var size = base.MeasureOverride(constraint);
        return double.IsInfinity(constraint.Width) ? size : new Size(constraint.Width, size.Height);
    }

    private void Arrange(bool narrow)
    {
        ListColumn.Width = narrow ? new GridLength(1, GridUnitType.Star) : new GridLength(200);
        DetailColumn.Width = narrow ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
        Grid.SetColumn(Detail, narrow ? 0 : 1);
        Grid.SetRow(Detail, narrow ? 1 : 0);
        Detail.Margin = narrow ? new Thickness(0, 20, 0, 0) : new Thickness(20, 0, 0, 0);
    }

    // With several pages the buttons below stay in place, even on a half empty page
    private void KeepListHeight()
    {
        if (ViewModel is { HasPages: true }) PackList.MinHeight = PacksViewModel.PageSize * EntryHeight;
    }

    // Opens the dialog that saves "Mine" as a pack
    private void OnGenerateClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is { } packs)
            new GeneratePackWindow(packs.Service, packs.MineContents()) { Owner = Window.GetWindow(this) }.ShowDialog();
    }

    protected override void OnDragEnter(DragEventArgs e) => OnDragging(e);

    protected override void OnDragOver(DragEventArgs e) => OnDragging(e);

    private void OnDragging(DragEventArgs e)
    {
        bool files = e.Data.GetDataPresent(DataFormats.FileDrop);
        e.Effects = files ? DragDropEffects.Copy : DragDropEffects.None;
        DropOverlay.Visibility = files ? Visibility.Visible : Visibility.Collapsed;
        e.Handled = true;
    }

    // Also raised when moving between children: hide only when the pointer really leaves
    protected override void OnDragLeave(DragEventArgs e)
    {
        var position = e.GetPosition(this);
        if (position.X <= 0 || position.Y <= 0 || position.X >= ActualWidth || position.Y >= ActualHeight)
            DropOverlay.Visibility = Visibility.Collapsed;
    }

    protected override void OnDrop(DragEventArgs e)
    {
        DropOverlay.Visibility = Visibility.Collapsed;
        e.Handled = true;

        if (e.Data.GetData(DataFormats.FileDrop) is not string[] files) return;

        // Later, so the program the files are dragged from is not kept waiting on a question
        Dispatcher.BeginInvoke(async () =>
        {
            if (ViewModel is { } packs) await packs.ImportAsync(files);
            KeepListHeight();
        });
    }
}
