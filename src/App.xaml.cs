// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows;
using System.Windows.Threading;
using Breaksy.Services;

namespace Breaksy;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;

        base.OnStartup(e);
    }

    // Errors on the UI thread: they are logged and reported without closing the application
    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        LogService.Log($"[App] ERROR unhandled exception: {e.Exception}");

        MessageBox.Show(
            $"Se ha producido un error inesperado:\n\n{e.Exception.Message}\n\n" +
            "Breaksy intentará seguir funcionando. Si el problema persiste, reinicia la aplicación.",
            "Breaksy - Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        e.Handled = true;
    }

    // Errors on other threads: they can't be recovered, only logged before the process ends
    private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        LogService.Log($"[App] ERROR fatal exception: {e.ExceptionObject}");
    }
}
