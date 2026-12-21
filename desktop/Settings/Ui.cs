// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Breaksy.Services;

namespace Breaksy.Desktop.Settings;

/// <summary>Small pieces shared by the settings pages.</summary>
public static class Ui
{
    public static string Text(string key) => LocalizationService.Get(key);

    public static TextBlock Heading(string text) => Label(text, "option");

    /// <summary>Small heading over a group of options.</summary>
    public static TextBlock Section(string text) => Label(text, "section");

    public static TextBlock Note(string? text) => Label(text, "desc");

    private static TextBlock Label(string? text, string style)
    {
        var label = new TextBlock { Text = text };
        label.Classes.Add(style);
        return label;
    }

    public static Border Divider()
    {
        var line = new Border();
        line.Classes.Add("divider");
        return line;
    }

    /// <summary>Gives a window the look of the settings (Theme.axaml).</summary>
    public static void Dress(Window window) =>
        window.Styles.Add(new StyleInclude(new Uri("avares://Breaksy.Desktop/"))
        {
            Source = new Uri("avares://Breaksy.Desktop/Settings/Theme.axaml")
        });

    /// <summary>A segmented selector with one option chosen.</summary>
    public static ListBox Segmented(IReadOnlyList<string> options, int selected, Action<int> choose)
    {
        var list = new ListBox { ItemsSource = options, SelectedIndex = selected, Margin = new Thickness(0, 8, 0, 0) };
        list.SelectionChanged += (_, _) =>
        {
            if (list.SelectedIndex >= 0 && list.SelectedIndex != selected) choose(list.SelectedIndex);
        };
        return list;
    }

    /// <summary>A line icon followed by a text, for the content of a button.</summary>
    public static StackPanel Labelled(string icon, string text, string brushKey = "TextBrush") => new()
    {
        Orientation = Orientation.Horizontal,
        Spacing = 8,
        Children = { Icons.Create(icon, brushKey), new TextBlock { Text = text } }
    };

    public static Button Button(string text, Action click, bool enabled = true)
    {
        var button = new Button { Content = text, IsEnabled = enabled, Margin = new Thickness(0, 0, 8, 8) };
        button.Click += (_, _) => click();
        return button;
    }

    /// <summary>A button that stays highlighted while its option is the chosen one.</summary>
    public static Button Option(string text, bool chosen, Action click, bool enabled = true)
    {
        var button = Button(text, click, enabled);
        if (chosen) button.Classes.Add("accent");
        return button;
    }

    public static WrapPanel Row(params Control[] children)
    {
        var row = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
        row.Children.AddRange(children);
        return row;
    }

    /// <summary>Opens a file, folder or web page with whatever the system uses for it.</summary>
    public static void Open(string target)
    {
        try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true }); }
        catch (Exception ex) { LogService.Log($"[Settings] ERROR opening '{target}': {ex.Message}"); }
    }

    // Loaded into memory so the file is not left locked
    public static object? LoadThumbnail(string path, int width)
    {
        try
        {
            using var stream = File.OpenRead(path);
            return Bitmap.DecodeToWidth(stream, width);
        }
        catch (Exception ex)
        {
            LogService.Log($"[Thumbnails] ERROR loading '{path}': {ex.Message}");
            return null;
        }
    }

    public static Image Picture(object? source, double height) =>
        new() { Source = source as Bitmap, Height = height, Stretch = Stretch.Uniform };

    /// <summary>
    /// Redraws a page while it is on screen: <paramref name="watch"/> subscribes to what it shows and
    /// returns how to unsubscribe. Several changes in a row redraw it once.
    /// </summary>
    public static void KeepDrawn(Control page, Action draw, Func<Action, Action> watch)
    {
        Action stop = () => { };
        var queued = false;
        var attached = false;

        void Draw()
        {
            queued = false;
            if (!attached) return;
            stop();
            draw();
            stop = watch(Queue);
        }

        void Queue()
        {
            if (queued) return;
            queued = true;
            Dispatcher.UIThread.Post(Draw);
        }

        page.AttachedToVisualTree += (_, _) => { attached = true; Queue(); };
        page.DetachedFromVisualTree += (_, _) => { attached = false; stop(); stop = () => { }; };
    }
}
