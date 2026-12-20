// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Windows.Media.Imaging;

namespace Breaksy.Services;

/// <summary>Small images for the packs and the editor.</summary>
public static class WpfThumbnails
{
    // Loaded into memory so the file is not left locked
    public static object? Load(string path, int width)
    {
        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bitmap.DecodePixelWidth = width;
            bitmap.UriSource = new Uri(path);
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }
        catch (Exception ex)
        {
            LogService.Log($"[Thumbnails] ERROR loading '{path}': {ex.Message}");
            return null;
        }
    }
}
