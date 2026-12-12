// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Breaksy.Services;

namespace Breaksy.Views;

/// <summary>Text source for XAML: notifies bindings when the language changes.</summary>
public class LocalizationSource : INotifyPropertyChanged
{
    public static LocalizationSource Instance { get; } = new();

    private LocalizationSource()
    {
        LocalizationService.LanguageChanged += () =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
    }

    public string this[string key] => LocalizationService.Get(key);

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Binds a property to a key's text (to bind it again after assigning a fixed text).</summary>
    public static void Bind(FrameworkElement element, DependencyProperty property, string key) =>
        element.SetBinding(property, new Binding($"[{key}]") { Source = Instance, Mode = BindingMode.OneWay });
}

/// <summary>Usage in XAML: <c>Text="{local:Loc settings.general}"</c>. Updates when the language changes.</summary>
[MarkupExtensionReturnType(typeof(object))]
public class LocExtension : MarkupExtension
{
    public string Key { get; set; } = string.Empty;

    public LocExtension() { }
    public LocExtension(string key) => Key = key;

    public override object ProvideValue(IServiceProvider serviceProvider) =>
        new Binding($"[{Key}]") { Source = LocalizationSource.Instance, Mode = BindingMode.OneWay }
            .ProvideValue(serviceProvider);
}
