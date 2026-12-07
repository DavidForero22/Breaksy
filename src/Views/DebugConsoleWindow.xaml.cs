using System.Windows;
using Breaksy.Services;

namespace Breaksy.Views;

/// <summary>
/// Shows the LogService log. Closing it doesn't close the application.
/// </summary>
public partial class DebugConsoleWindow : Window
{
    public DebugConsoleWindow()
    {
        InitializeComponent();
        Native.WindowAnimationHelper.Enable(this);

        foreach (var line in LogService.GetHistory())
            LogText.AppendText(line + Environment.NewLine);
        LogText.ScrollToEnd();

        LogService.EntryAdded += OnEntryAdded;
        Closed += (_, _) => LogService.EntryAdded -= OnEntryAdded;
    }

    private void OnEntryAdded(string line)
    {
        Dispatcher.BeginInvoke(() =>
        {
            LogText.AppendText(line + Environment.NewLine);
            LogText.ScrollToEnd();
        });
    }

    private async void OnCopyClick(object sender, RoutedEventArgs e)
    {
        try
        {
            Clipboard.SetText(LogText.Text);
            CopyButton.Content = LocalizationService.Get("debug.copied");
        }
        catch (Exception ex)
        {
            // The clipboard may be briefly locked by another application
            LogService.Log($"[DebugConsole] ERROR al copiar al portapapeles: {ex.Message}");
            CopyButton.Content = LocalizationService.Get("debug.copy_error");
        }

        await Task.Delay(1500);
        LocalizationSource.Bind(CopyButton, ContentProperty, "debug.copy_all");
    }

    private void OnMinimizeClick(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
}
