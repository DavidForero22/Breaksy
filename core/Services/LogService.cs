// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System;
using System.Collections.Generic;

namespace Breaksy.Services;

/// <summary>
/// Centralized logging service with timestamps.
/// Keeps an in-memory history so the debug console can show it when opened.
/// </summary>
public static class LogService
{
    private const int MaxEntries = 1000;
    private static readonly Queue<string> _entries = new();
    private static readonly object _lock = new();

    /// <summary>Raised for every new line (may arrive from any thread).</summary>
    public static event Action<string>? EntryAdded;

    public static void Log(string message)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var line = $"[{timestamp}] {message}";

        lock (_lock)
        {
            _entries.Enqueue(line);
            if (_entries.Count > MaxEntries) _entries.Dequeue();
        }

        System.Diagnostics.Debug.WriteLine(line);
        EntryAdded?.Invoke(line);
    }

    public static IReadOnlyList<string> GetHistory()
    {
        lock (_lock) return _entries.ToArray();
    }
}
