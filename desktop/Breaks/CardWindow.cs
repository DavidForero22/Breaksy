// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Breaksy.Services;

namespace Breaksy.Desktop.Breaks;

/// <summary>A borderless card over the other windows that does not take the focus.</summary>
public sealed class CardWindow : Window
{
    public CardWindow(string titleKey, Control card, bool centered)
    {
        Title = LocalizationService.Get(titleKey);
        WindowDecorations = WindowDecorations.None;
        CanResize = false;
        SizeToContent = SizeToContent.WidthAndHeight;
        Topmost = true;
        ShowActivated = false;
        ShowInTaskbar = false;
        Background = Brushes.Transparent;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        FontFamily = DesktopApp.UiFont;

        card.Margin = new Thickness(24, 16, 24, 32); // room for the shadow
        Content = card;

        Opened += (_, _) =>
        {
            var screen = Screens.Primary ?? Screens.All[0];
            var area = screen.WorkingArea;
            var size = PixelSize.FromSize(ClientSize, screen.Scaling);

            // The options card sits above the character, in the same corner
            var above = PixelSize.FromSize(new Size(8, 180), screen.Scaling);
            Position = centered
                ? new PixelPoint(area.X + (area.Width - size.Width) / 2, area.Y + (area.Height - size.Height) / 2)
                : new PixelPoint(area.Right - size.Width - above.Width, area.Bottom - above.Height - size.Height);
        };
    }
}
