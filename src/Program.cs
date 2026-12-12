// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Breaksy.Services;
using Velopack;

namespace Breaksy;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Velopack must run first: it handles the install, update and uninstall hooks,
        // and may end the process in those cases.
        VelopackApp.Build()
            .SetArgs(args)
            // On uninstall, remove autostart so no broken registry entry is left behind
            .OnBeforeUninstallFastCallback(_ => StartupService.SetEnabled(false))
            .Run();

        var app = new App();
        app.InitializeComponent();
        app.Run();
    }
}
