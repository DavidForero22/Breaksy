// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Breaksy.Services;

namespace Breaksy.Desktop.Settings;

/// <summary>Small pieces shared by the settings pages.</summary>
public static class Ui
{
    public static string Text(string key) => LocalizationService.Get(key);

    public static TextBlock Heading(string text) =>
        new() { Text = text, FontSize = 15, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap };

    public static TextBlock Note(string? text) =>
        new() { Text = text, FontSize = 13, Opacity = 0.75, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) };

    public static Border Divider()
    {
        var line = new Border { Height = 1, Margin = new Thickness(0, 16) };
        line[!Border.BackgroundProperty] = line.GetResourceObservable("BorderBrush").ToBinding();
        return line;
    }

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
