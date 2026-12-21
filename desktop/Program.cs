// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Breaksy.Services;
using Velopack;

namespace Breaksy.Desktop;

internal static class Program
{
    // Windows needs a single-threaded apartment on the UI thread (sound, clipboard, drag and drop)
    [STAThread]
    public static int Main(string[] args)
    {
        // Velopack must run first: it handles the update hooks and may end the process
        VelopackApp.Build().SetArgs(args).Run();

        LogService.EntryAdded += Console.WriteLine;
        return AppBuilder.Configure<DesktopApp>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
    }
}
