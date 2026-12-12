// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Breaksy.Views;

/// <summary>
/// Maximize / restore button for windows with a custom title bar (WindowChrome).
/// Shows the same glyphs as Windows (one square to maximize, two to restore) and, when maximized,
/// pads the content: Windows places a maximized window's frame outside the screen.
/// </summary>
public static class MaximizeButtonHelper
{
    private const string MaximizeGlyph = "";
    private const string RestoreGlyph = "";

    private const int SmCxSizeFrame = 32;
    private const int SmCySizeFrame = 33;
    private const int SmCxPaddedBorder = 92;

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int index);

    /// <param name="root">Window content that gets the padding while maximized.</param>
    public static void Attach(Window window, Button button, FrameworkElement root)
    {
        button.Click += (_, _) =>
            window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

        // Also covers maximizing with a double click on the title bar or Win+Up
        window.StateChanged += (_, _) => Update(window, button, root);
        Update(window, button, root);
    }

    private static void Update(Window window, Button button, FrameworkElement root)
    {
        var maximized = window.WindowState == WindowState.Maximized;
        button.Content = maximized ? RestoreGlyph : MaximizeGlyph;
        LocalizationSource.Bind(button, FrameworkElement.ToolTipProperty, maximized ? "common.restore" : "common.maximize");
        root.Margin = maximized ? FrameThickness(window) : new Thickness(0);
    }

    // Width of the frame that is left off screen, in WPF units
    private static Thickness FrameThickness(Window window)
    {
        var dpi = VisualTreeHelper.GetDpi(window);
        var padded = GetSystemMetrics(SmCxPaddedBorder);
        var x = (GetSystemMetrics(SmCxSizeFrame) + padded) / dpi.DpiScaleX;
        var y = (GetSystemMetrics(SmCySizeFrame) + padded) / dpi.DpiScaleY;
        return new Thickness(x, y, x, y);
    }
}
