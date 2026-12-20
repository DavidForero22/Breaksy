// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace Breaksy.Desktop;

/// <summary>The line icons of the menus (the same geometries as src/Themes/Controls.xaml).</summary>
public static class Icons
{
    public const string Pause = "M9,5 L9,19 M15,5 L15,19";
    public const string Play = "M8,5 L19,12 L8,19 Z";
    public const string Power = "M12,2.5 L12,11 M6.4,6.2 A8,8 0 1 0 17.6,6.2";
    public const string Close = "M6,6 L18,18 M18,6 L6,18";

    public static Avalonia.Controls.Shapes.Path Create(string data, string brushKey = "TextBrush")
    {
        var icon = new Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse(data),
            Width = 14,
            Height = 14,
            Stretch = Stretch.Uniform,
            StrokeThickness = 1.6
        };
        icon[!Shape.StrokeProperty] = icon.GetResourceObservable(brushKey).ToBinding();
        return icon;
    }
}
