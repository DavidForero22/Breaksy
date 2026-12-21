// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Desktop.Settings;

/// <summary>
/// The settings (src/Views/SettingsWindow.xaml).
/// </summary>
public sealed class SettingsWindow : Window
{
    private const string SourceUrl = "https://github.com/DavidForero22/Breaksy";

    private readonly PreferencesViewModel _viewModel;
    private readonly Customization _custom;
    private readonly UpdatesSection _updates;
    private TabControl? _tabs;
    private string _builtLanguage = "";

    public SettingsWindow(PreferencesViewModel viewModel, Func<SettingsWindow, Customization> customization,
        UpdatesSection updates, int tab = 0)
    {
        _updates = updates;
        _custom = customization(this);
        _viewModel = viewModel;
        DataContext = viewModel;
        Width = 920;
        Height = 560;
        MinWidth = 600;
        MinHeight = 400;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        FontFamily = DesktopApp.UiFont;
        this[!BackgroundProperty] = this.GetResourceObservable("ContentBrush").ToBinding();
        this[!ForegroundProperty] = this.GetResourceObservable("TextBrush").ToBinding();

        Build(tab);

        // The texts are plain strings, so the window is rebuilt when the language changes
        void OnChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(PreferencesViewModel.Themes)) return;
            Dispatcher.UIThread.Post(() =>
            {
                if (LocalizationService.Language != _builtLanguage) Build(_tabs!.SelectedIndex);
            });
        }
        viewModel.PropertyChanged += OnChanged;
        Closed += (_, _) => viewModel.PropertyChanged -= OnChanged;
    }

    private void Build(int tab)
    {
        _builtLanguage = LocalizationService.Language;
        Title = Text("settings.title");
        _tabs = new TabControl
        {
            TabStripPlacement = Dock.Left,
            Padding = new Thickness(28, 16),
            ItemsSource = new[]
            {
                Tab("tab.general", General()), Tab("tab.app", Application()),
                Tab("tab.custom", [CustomizationPage.Create(_custom)]), Tab("tab.dev", Developer())
            },
            SelectedIndex = tab
        };
        Content = _tabs;
    }

    private static TabItem Tab(string key, Control[] content)
    {
        var page = new StackPanel { MaxWidth = 620, HorizontalAlignment = HorizontalAlignment.Left };
        page.Children.Add(new TextBlock { Text = Text(key), FontSize = 28, FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 0, 0, 16) });
        page.Children.AddRange(content);
        return new TabItem { Header = Text(key), FontSize = 16, Content = new ScrollViewer { Content = page } };
    }

    private Control[] General() =>
    [
        Title2("general.language"), Description("general.language_desc"),
        Choices(nameof(PreferencesViewModel.Languages), nameof(PreferencesViewModel.SelectedLanguage)),
        Divider(),
        Title2("general.theme"), Description("general.theme_desc"),
        Choices(nameof(PreferencesViewModel.Themes), nameof(PreferencesViewModel.SelectedTheme)),
        Divider(),
        AutoStartToggle(),
        Divider(),
        _updates.Create(),
        Divider(),
        Title2("about.title"), Description("about.notice"), Description("about.assets"),
        new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Margin = new Thickness(0, 8, 0, 0),
            Children =
            {
                // The licence next to the program, as the GPL asks
                Link("about.license", Path.Combine(AppContext.BaseDirectory, "licenses", "LICENSE.txt")),
                Link("about.source", SourceUrl)
            }
        }
    ];

    private Control[] Application()
    {
        var level = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 13, Opacity = 0.75, Margin = new Thickness(0, 8, 0, 0) };
        void Describe()
        {
            var selected = _viewModel.SelectedInterruptionLevel;
            var covers = selected.Level == Models.InterruptionLevel.Strict
                || (selected.Level == Models.InterruptionLevel.Intermediate && OperatingSystem.IsLinux());
            level.Text = covers ? Text("level.cover_desc") : selected.Description;
        }
        void OnChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PreferencesViewModel.SelectedInterruptionLevel)) Describe();
        }
        level.AttachedToVisualTree += (_, _) => { _viewModel.PropertyChanged += OnChanged; Describe(); };
        level.DetachedFromVisualTree += (_, _) => _viewModel.PropertyChanged -= OnChanged;

        var warning = Description("app.keyboard_warning");
        warning.Bind(IsVisibleProperty, new Binding(nameof(PreferencesViewModel.IsKeyboardBlockUnavailable)));

        return
        [
            Toggle("app.sounds", "app.sounds_desc", nameof(PreferencesViewModel.PlaySounds)),
            Divider(),
            Toggle("app.show_state", "app.show_state_desc", nameof(PreferencesViewModel.ShowState)),
            Divider(),
            Toggle("app.show_timer", "app.show_timer_desc", nameof(PreferencesViewModel.ShowTimer)),
            Divider(),
            Title2("app.level"),
            Choices(nameof(PreferencesViewModel.InterruptionLevels), nameof(PreferencesViewModel.SelectedInterruptionLevel)),
            level, warning,
            Divider(),
            Title2("app.durations"),
            new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 16,
                Margin = new Thickness(0, 8, 0, 0),
                Children =
                {
                    Duration("app.work", nameof(TestMenuViewModel.AwakenMinutes)),
                    Duration("app.warnings", nameof(TestMenuViewModel.WarningMinutes)),
                    Duration("app.rest", nameof(TestMenuViewModel.SleepSeconds))
                }
            }
        ];
    }

    private Control[] Developer()
    {
        var states = Choices(nameof(TestMenuViewModel.AvailableStates), nameof(TestMenuViewModel.SelectedState), named: false);
        states.DataContext = _viewModel.TestMenu;
        return
        [
            Toggle("dev.fallback_sound", "dev.fallback_sound_desc", nameof(PreferencesViewModel.IsFallbackSoundEnabled)),
            Divider(),
            Title2("dev.force_state"),
            states,
            new Button
            {
                Content = Text("dev.apply_state"),
                Command = _viewModel.TestMenu.ForceStateCommand,
                Margin = new Thickness(0, 12, 0, 0)
            }
        ];
    }

    private static string Text(string key) => LocalizationService.Get(key);

    private static TextBlock Title2(string key) =>
        new() { Text = Text(key), FontSize = 15, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap };

    private static TextBlock Description(string key) =>
        new() { Text = Text(key), FontSize = 13, Opacity = 0.75, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) };

    private static Border Divider()
    {
        var line = new Border { Height = 1, Margin = new Thickness(0, 16) };
        line[!Border.BackgroundProperty] = line.GetResourceObservable("BorderBrush").ToBinding();
        return line;
    }

    private static Grid Toggle(string titleKey, string descriptionKey, string? property)
    {
        var toggle = new ToggleSwitch { OnContent = null, OffContent = null, Margin = new Thickness(16, 0, 0, 0) };
        if (property != null) toggle.Bind(ToggleSwitch.IsCheckedProperty, new Binding(property) { Mode = BindingMode.TwoWay });
        Grid.SetColumn(toggle, 1);
        return new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,Auto"),
            Children = { new StackPanel { Children = { Title2(titleKey), Description(descriptionKey) } }, toggle }
        };
    }

    // Not a preference of the settings file: it is read from and written to the system
    private static Grid AutoStartToggle()
    {
        var row = Toggle("general.autostart_login", "general.autostart_desc", null);
        var toggle = row.Children.OfType<ToggleSwitch>().Single();
        toggle.IsChecked = AutoStart.IsEnabled;
        toggle.IsEnabled = AutoStart.IsSupported;
        toggle.IsCheckedChanged += (_, _) =>
        {
            var wanted = toggle.IsChecked == true;
            if (wanted != AutoStart.IsEnabled && !AutoStart.SetEnabled(wanted)) toggle.IsChecked = !wanted;
        };
        return row;
    }

    // A row of options of which one is selected
    private static ListBox Choices(string items, string selected, bool named = true)
    {
        var list = new ListBox
        {
            Background = Brushes.Transparent,
            Margin = new Thickness(0, 8, 0, 0),
            ItemsPanel = new FuncTemplate<Panel?>(() => new WrapPanel())
        };
        if (named) list.DisplayMemberBinding = new Binding("Name");
        list.Bind(ItemsControl.ItemsSourceProperty, new Binding(items));
        list.Bind(ListBox.SelectedItemProperty, new Binding(selected) { Mode = BindingMode.TwoWay });
        return list;
    }

    private StackPanel Duration(string key, string property)
    {
        var box = new TextBox { Width = 90, HorizontalAlignment = HorizontalAlignment.Left };
        box.Bind(TextBox.TextProperty, new Binding(property) { Mode = BindingMode.TwoWay, Source = _viewModel.TestMenu });
        return new StackPanel { Spacing = 6, Children = { Description(key), box } };
    }

    private static Button Link(string key, string target)
    {
        var button = new Button { Content = Text(key) };
        button.Click += (_, _) =>
        {
            try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true }); }
            catch (Exception ex) { LogService.Log($"[Settings] ERROR opening '{target}': {ex.Message}"); }
        };
        return button;
    }
}
