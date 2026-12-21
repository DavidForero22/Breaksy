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
    public const string Gear = "M12.22,2 h-0.44 a2,2 0 0 0 -2,2 v0.18 a2,2 0 0 1 -1,1.73 l-0.43,0.25 a2,2 0 0 1 -2,0 l-0.15,-0.08 a2,2 0 0 0 -2.73,0.73 l-0.22,0.38 a2,2 0 0 0 0.73,2.73 l0.15,0.1 a2,2 0 0 1 1,1.72 v0.51 a2,2 0 0 1 -1,1.74 l-0.15,0.09 a2,2 0 0 0 -0.73,2.73 l0.22,0.38 a2,2 0 0 0 2.73,0.73 l0.15,-0.08 a2,2 0 0 1 2,0 l0.43,0.25 a2,2 0 0 1 1,1.73 V20 a2,2 0 0 0 2,2 h0.44 a2,2 0 0 0 2,-2 v-0.18 a2,2 0 0 1 1,-1.73 l0.43,-0.25 a2,2 0 0 1 2,0 l0.15,0.08 a2,2 0 0 0 2.73,-0.73 l0.22,-0.39 a2,2 0 0 0 -0.73,-2.73 l-0.15,-0.08 a2,2 0 0 1 -1,-1.74 v-0.5 a2,2 0 0 1 1,-1.74 l0.15,-0.09 a2,2 0 0 0 0.73,-2.73 l-0.22,-0.38 a2,2 0 0 0 -2.73,-0.73 l-0.15,0.08 a2,2 0 0 1 -2,0 l-0.43,-0.25 a2,2 0 0 1 -1,-1.73 V4 a2,2 0 0 0 -2,-2 z M15,12 A3,3 0 1 1 9,12 A3,3 0 1 1 15,12 z";
    public const string Close = "M6,6 L18,18 M18,6 L6,18";
    public const string Plus = "M12,5 L12,19 M5,12 L19,12";
    public const string Download = "M12,3 L12,15 M7,10 L12,15 L17,10 M4,20.5 L20,20.5";
    public const string Copy = "M9,9 h10 a2,2 0 0 1 2,2 v8 a2,2 0 0 1 -2,2 h-8 a2,2 0 0 1 -2,-2 z M5,15 H4.5 A1.5,1.5 0 0 1 3,13.5 V4.5 A1.5,1.5 0 0 1 4.5,3 H13.5 A1.5,1.5 0 0 1 15,4.5 V5";
    public const string Trash = "M4,7 H20 M10,11 V17 M14,11 V17 M6,7 L7,20 H17 L18,7 M9,7 V4 H15 V7";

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
