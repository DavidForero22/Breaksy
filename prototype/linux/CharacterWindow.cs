// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Breaksy.Services;

namespace Breaksy.Proto;

/// <summary>Question 1: does a transparent, borderless window stay in the corner and above the rest?</summary>
public sealed class CharacterWindow : Window
{
    private readonly Image _image = new() { Width = 110, Height = 110 };
    private readonly TextBlock _label = new() { Foreground = Brushes.White };

    public CharacterWindow(Action onClick)
    {
        Title = "Breaksy";
        Width = 160;
        Height = 160;
        CanResize = false;
        Topmost = true;
        WindowDecorations = WindowDecorations.None;
        Background = Brushes.Transparent;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];

        _image.Cursor = new Cursor(StandardCursorType.Hand);
        _image.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) onClick();
        };

        Content = new StackPanel
        {
            Spacing = 6,
            Children =
            {
                _image,
                new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(30, 30, 40)),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(10, 3),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Child = _label
                }
            }
        };

        Opened += (_, _) => MoveToCorner();
    }

    public void Show(string imagePath, string state)
    {
        if (imagePath.Length > 0) _image.Source = new Bitmap(imagePath);
        _label.Text = state;
    }

    private void MoveToCorner()
    {
        var screen = Screens.Primary ?? Screens.All[0];
        var area = screen.WorkingArea;
        var size = PixelSize.FromSize(new Size(Width, Height), screen.Scaling);
        var target = new PixelPoint(area.Right - size.Width - 10, area.Bottom - size.Height - 20);
        Position = target;
        LogService.Log($"[Prototype] Work area {area}, asked for position {target}, transparency {ActualTransparencyLevel}");
    }
}
