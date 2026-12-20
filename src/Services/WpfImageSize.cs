// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.IO;
using System.Windows.Media.Imaging;

namespace Breaksy.Services;

/// <summary>Pixel size of an image, read with WPF, for the character's log line.</summary>
public static class WpfImageSize
{
    public static (int Width, int Height) Read(Stream stream)
    {
        var frame = BitmapFrame.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
        return (frame.PixelWidth, frame.PixelHeight);
    }
}
