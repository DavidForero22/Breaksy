// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows;

namespace Breaksy.Views;

/// <summary>
/// Warning window centered on screen (Strict interruption level).
/// Closes automatically when the block state ends.
/// </summary>
public partial class TimeUpWindow : Window
{
    public TimeUpWindow(bool canExtend)
    {
        InitializeComponent();

        MessageText.Text = Services.LocalizationService.Get(canExtend ? "timeup.can_extend" : "timeup.no_extend");
    }
}
