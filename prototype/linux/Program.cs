// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Themes.Fluent;
using Breaksy.Proto;
using Breaksy.Services;

LogService.EntryAdded += line =>
{
    Console.WriteLine(line);
    try { File.AppendAllText(PrototypeApp.LogPath, line + Environment.NewLine); }
    catch (IOException) { }
};

// Only the built-in files: the prototype never reads or writes the user's customization
AssetPaths.UseContentRoot(null);

// UsePlatformDetect uses X11 on Linux, which on a Wayland session means XWayland
return AppBuilder.Configure<PrototypeApp>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
