// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Breaksy.Services;

namespace Breaksy.Desktop.Breaks;

/// <summary>
/// Covers one screen during a break, for systems where the keyboard can only be held by a window that
/// is in front: with the screen covered, there is no other program to click on.
/// </summary>
public sealed class CoverWindow : Window
{
    private bool _done;

    public CoverWindow(Screen screen)
    {
        Title = LocalizationService.Get("block.title");
        WindowDecorations = WindowDecorations.None;
        Topmost = true;
        ShowInTaskbar = false;
        Background = new SolidColorBrush(Color.FromRgb(20, 22, 34));
        FontFamily = DesktopApp.UiFont;
        Position = screen.Bounds.Position;
        WindowState = WindowState.FullScreen;

        // Alt+F4 must not uncover the screen
        Closing += (_, e) => e.Cancel = !_done && !e.IsProgrammatic;
    }

    public void Finish()
    {
        _done = true;
        Close();
    }
}
