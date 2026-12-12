// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Breaksy.Services;

namespace Breaksy.Views;

/// <summary>A log line split into time, source ("[Service]" prefix) and message.</summary>
public partial record LogEntry(string Raw, string Time, string Source, string Message, bool IsError)
{
    // "[yyyy-MM-dd HH:mm:ss] [Source] message"; the source is optional
    [GeneratedRegex(@"^\[(.+?)\] (?:\[(.+?)\] )?(.*)$", RegexOptions.Singleline)]
    private static partial Regex LinePattern();

    public static LogEntry Parse(string line)
    {
        var match = LinePattern().Match(line);
        if (!match.Success) return new LogEntry(line, string.Empty, string.Empty, line, IsErrorText(line));

        var stamp = match.Groups[1].Value;
        var time = stamp.Length >= 8 ? stamp[^8..] : stamp; // only HH:mm:ss
        var message = match.Groups[3].Value;
        return new LogEntry(line, time, match.Groups[2].Value, message, IsErrorText(message));
    }

    private static bool IsErrorText(string text) => text.Contains("ERROR", StringComparison.Ordinal);
}

/// <summary>A filter of the console: everything, one source, or only errors.</summary>
public record ConsoleFilter(string Key, string Name)
{
    public const string AllKey = "\0all";
    public const string ErrorsKey = "\0errors";
}

/// <summary>
/// Shows the LogService log with filters by source and by errors. Closing it doesn't close the application.
/// </summary>
public partial class DebugConsoleWindow : Window
{
    private const int MaxEntries = 1000;

    private readonly ObservableCollection<LogEntry> _entries = [];
    private readonly ObservableCollection<ConsoleFilter> _filters = [];
    private readonly ICollectionView _view;
    private ScrollViewer? _scroll;

    public DebugConsoleWindow()
    {
        InitializeComponent();
        Native.WindowAnimationHelper.Enable(this);
        MaximizeButtonHelper.Attach(this, MaximizeButton, Root);

        _view = CollectionViewSource.GetDefaultView(_entries);
        _view.Filter = Matches;
        EntryList.ItemsSource = _view;

        _filters.Add(new ConsoleFilter(ConsoleFilter.AllKey, LocalizationService.Get("debug.filter_all")));
        _filters.Add(new ConsoleFilter(ConsoleFilter.ErrorsKey, LocalizationService.Get("debug.filter_errors")));
        FilterList.ItemsSource = _filters;
        FilterList.SelectedIndex = 0;

        foreach (var line in LogService.GetHistory())
            Add(LogEntry.Parse(line));
        UpdateCount();

        Loaded += (_, _) =>
        {
            _scroll = FindScrollViewer(EntryList);
            ScrollToEnd();
        };

        LogService.EntryAdded += OnEntryAdded;
        Closed += (_, _) => LogService.EntryAdded -= OnEntryAdded;
        LocalizationService.Subscribe(this, w => w.RefreshFilterNames());
    }

    private void OnEntryAdded(string line)
    {
        Dispatcher.BeginInvoke(() =>
        {
            // Follow new lines only if the user was already at the end
            var atEnd = _scroll == null || _scroll.VerticalOffset >= _scroll.ScrollableHeight - 2;
            Add(LogEntry.Parse(line));
            UpdateCount();
            if (atEnd) ScrollToEnd();
        });
    }

    private void Add(LogEntry entry)
    {
        _entries.Add(entry);
        if (_entries.Count > MaxEntries) _entries.RemoveAt(0);

        // Each new source gets its own filter, between "All" and "Errors", in alphabetical order
        if (entry.Source.Length == 0 || _filters.Any(f => f.Key == entry.Source)) return;
        var index = 1;
        while (index < _filters.Count - 1 && string.Compare(_filters[index].Name, entry.Source, StringComparison.OrdinalIgnoreCase) < 0)
            index++;
        _filters.Insert(index, new ConsoleFilter(entry.Source, entry.Source));
    }

    private bool Matches(object item)
    {
        if (item is not LogEntry entry) return false;
        return (FilterList.SelectedItem as ConsoleFilter)?.Key switch
        {
            null or ConsoleFilter.AllKey => true,
            ConsoleFilter.ErrorsKey => entry.IsError,
            var source => entry.Source == source
        };
    }

    private void OnFilterChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_view == null) return;
        _view.Refresh();
        UpdateCount();
        ScrollToEnd();
    }

    private void RefreshFilterNames()
    {
        var selected = (FilterList.SelectedItem as ConsoleFilter)?.Key;
        _filters[0] = new ConsoleFilter(ConsoleFilter.AllKey, LocalizationService.Get("debug.filter_all"));
        _filters[^1] = new ConsoleFilter(ConsoleFilter.ErrorsKey, LocalizationService.Get("debug.filter_errors"));
        FilterList.SelectedItem = _filters.FirstOrDefault(f => f.Key == selected) ?? _filters[0];
        UpdateCount();
    }

    private void UpdateCount()
    {
        var count = _view.Cast<object>().Count();
        CountText.Text = LocalizationService.Format("debug.lines", count);
    }

    private void ScrollToEnd()
    {
        if (EntryList.Items.Count > 0)
            EntryList.ScrollIntoView(EntryList.Items[^1]);
    }

    private static ScrollViewer? FindScrollViewer(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is ScrollViewer scroll) return scroll;
            if (FindScrollViewer(child) is { } found) return found;
        }
        return null;
    }

    // Ctrl+C and the button: the selected lines (in log order), or every visible line if there is no selection
    private void OnCopyCommand(object sender, ExecutedRoutedEventArgs e) => Copy();

    private void OnCopyClick(object sender, RoutedEventArgs e) => Copy();

    private async void Copy()
    {
        var lines = EntryList.SelectedItems.Count > 0
            ? EntryList.SelectedItems.Cast<LogEntry>().OrderBy(_entries.IndexOf).Select(x => x.Raw)
            : _view.Cast<LogEntry>().Select(x => x.Raw);

        try
        {
            Clipboard.SetText(string.Join(Environment.NewLine, lines));
            CopyText.Text = LocalizationService.Get("debug.copied");
        }
        catch (Exception ex)
        {
            // The clipboard may be briefly locked by another application
            LogService.Log($"[DebugConsole] ERROR copying to the clipboard: {ex.Message}");
            CopyText.Text = LocalizationService.Get("debug.copy_error");
        }

        await Task.Delay(1500);
        LocalizationSource.Bind(CopyText, TextBlock.TextProperty, "debug.copy_all");
    }

    private void OnMinimizeClick(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
}
