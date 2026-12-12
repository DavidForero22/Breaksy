// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows;
using System.Windows.Controls;

namespace Breaksy.Views;

/// <summary>
/// Pill shape for a Border: <c>local:Pill.IsEnabled="True"</c> keeps its radius at half the height.
/// A huge CornerRadius is not enough in WPF, which scales each axis on its own and draws an ellipse.
/// </summary>
public static class Pill
{
    // Taller borders (a selector that wraps into two rows) become rounded cards instead of circles
    private const double MaxRadius = 20;

    public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached(
        "IsEnabled", typeof(bool), typeof(Pill), new PropertyMetadata(false, OnIsEnabledChanged));

    public static bool GetIsEnabled(Border border) => (bool)border.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(Border border, bool value) => border.SetValue(IsEnabledProperty, value);

    private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Border border) return;

        border.SizeChanged -= Round;
        if (e.NewValue is true) border.SizeChanged += Round;
    }

    private static void Round(object sender, SizeChangedEventArgs e) =>
        ((Border)sender).CornerRadius = new CornerRadius(Math.Min(e.NewSize.Height / 2, MaxRadius));
}
