// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

namespace Breaksy.Services;

/// <summary>The questions and file pickers the view models need; each interface has its own.</summary>
public interface IDialogs
{
    Task<bool> ConfirmAsync(string message);

    /// <summary>Yes, no, or null if the user cancels.</summary>
    Task<bool?> AskAsync(string message);

    Task WarnAsync(string message);

    /// <summary>The files chosen, or none. Extensions include the dot.</summary>
    Task<IReadOnlyList<string>> PickFilesAsync(string title, string filterName, IReadOnlyList<string> extensions);
}
