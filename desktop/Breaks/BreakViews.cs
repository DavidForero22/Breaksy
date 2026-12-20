// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Shapes;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Desktop.Breaks;

/// <summary>The pieces the break windows are made of (src/Views/BlockWindow.xaml and TimeUpWindow.xaml).</summary>
public static class BreakViews
{
    public static FontFamily VoiceFont { get; } = new("avares://Breaksy.Desktop/Fonts#Patrick Hand");

    public static T Themed<T>(T control, AvaloniaProperty property, string brushKey) where T : Control
    {
        control[!property] = control.GetResourceObservable(brushKey).ToBinding();
        return control;
    }

    /// <summary>Paper card with the horizon line on top.</summary>
    public static Border Card(double width, double radius, Thickness padding, params Control[] content)
    {
        var line = Themed(new Rectangle { Height = 1.5, VerticalAlignment = VerticalAlignment.Center }, Shape.FillProperty, "HorizonBrush");
        var node = Themed(new Ellipse { Width = 11, Height = 11, StrokeThickness = 2, HorizontalAlignment = HorizontalAlignment.Left },
            Shape.FillProperty, "PaperBrush");
        Themed(node, Shape.StrokeProperty, "HorizonBrush");

        var stack = new StackPanel();
        stack.Children.Add(new Panel { Height = 12, Margin = new Thickness(0, 0, 0, 14), Children = { line, node } });
        stack.Children.AddRange(content);

        var card = new Border
        {
            Width = width,
            Padding = padding,
            CornerRadius = new CornerRadius(radius),
            BorderThickness = new Thickness(1),
            BoxShadow = BoxShadows.Parse("0 6 24 0 #59000000"),
            Child = stack
        };
        Themed(card, Border.BackgroundProperty, "PaperBrush");
        Themed(card, Border.BorderBrushProperty, "BorderBrush");
        return Themed(card, TextElement.ForegroundProperty, "TextBrush");
    }

    public static TextBlock Heading(string key, double size, string brushKey = "TextBrush") =>
        Themed(new TextBlock
        {
            Text = LocalizationService.Get(key),
            FontFamily = VoiceFont,
            FontSize = size,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 12)
        }, TextBlock.ForegroundProperty, brushKey);

    public static TextBlock Message(string key) => new()
    {
        Text = LocalizationService.Get(key),
        FontSize = 16,
        LineHeight = 26,
        TextWrapping = TextWrapping.Wrap
    };

    /// <summary>"Rest" and, in the first block only, "5 more minutes".</summary>
    public static StackPanel Options(BlockViewModel viewModel)
    {
        var rest = PillButton("block.rest", "accent-pill");
        rest.Command = viewModel.RestCommand;
        var extend = PillButton("block.extend", "secondary-pill");
        extend.Command = viewModel.ExtendCommand;
        extend.Bind(Visual.IsVisibleProperty, new Binding(nameof(BlockViewModel.CanExtend)) { Source = viewModel });
        return new StackPanel { Spacing = 8, Children = { rest, extend } };
    }

    private static Button PillButton(string key, string style)
    {
        var button = new Button
        {
            Content = LocalizationService.Get(key),
            Focusable = false, // a key typed by chance must not press it
            FontWeight = FontWeight.SemiBold,
            Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center
        };
        button.Classes.Add(style);
        return button;
    }
}
