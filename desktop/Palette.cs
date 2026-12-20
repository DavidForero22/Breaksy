// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Xml.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace Breaksy.Desktop;

/// <summary>
/// The Horizonte colours, read from the palette files of the WPF app: they only hold
/// <c>SolidColorBrush x:Key Color</c> entries, so both apps can share them.
/// </summary>
public static class Palette
{
    private static readonly XName KeyName = XName.Get("Key", "http://schemas.microsoft.com/winfx/2006/xaml");

    public static ResourceDictionary Create()
    {
        var resources = new ResourceDictionary();
        resources.ThemeDictionaries[ThemeVariant.Light] = Read("Palette.Light");
        resources.ThemeDictionaries[ThemeVariant.Dark] = Read("Palette.Dark");
        return resources;
    }

    private static ResourceDictionary Read(string name)
    {
        using var stream = typeof(Palette).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Missing embedded palette {name}");

        var dictionary = new ResourceDictionary();
        foreach (var brush in XDocument.Load(stream).Descendants().Where(e => e.Name.LocalName == "SolidColorBrush"))
            dictionary[brush.Attribute(KeyName)!.Value] = new SolidColorBrush(Color.Parse(brush.Attribute("Color")!.Value));
        return dictionary;
    }
}
