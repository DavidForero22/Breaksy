// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System;
using System.IO;
using System.Linq;
using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>
/// Resolves the character's images based on the current state.
/// </summary>
public class CharacterImageService
{
    private static readonly string[] SupportedExtensions = [".png", ".jpg", ".jpeg", ".gif"];
    private readonly Random _random;

    private readonly Func<Stream, (int Width, int Height)> _readSize;

    /// <param name="readSize">Reads an image's pixel size; it depends on the interface's graphics library.</param>
    public CharacterImageService(Func<Stream, (int Width, int Height)> readSize)
    {
        _random = new Random();
        _readSize = readSize;
    }

    private static bool IsSupportedImage(string file) =>
        SupportedExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase);

    /// <summary>Name of a state's image folder (character\{key}).</summary>
    public static string GetStateKey(BreaksyState state) => state switch
    {
        BreaksyState.Disabled => "disabled",
        BreaksyState.Idle => "idle",
        BreaksyState.Awaken => "awaken",
        BreaksyState.Paused => "paused",
        BreaksyState.Warning => "warning",
        BreaksyState.SeriousWarning => "serious_warning",
        BreaksyState.Blocked1 => "blocked_1",
        BreaksyState.Blocked2 => "blocked_2",
        BreaksyState.Sleeping => "sleeping",
        BreaksyState.Waiting => "waiting",
        _ => "fallback"
    };

    /// <summary>
    /// Returns the path of a random image from the state's folder.
    /// If there is none, looks for the specific template in fallback/{state}.*
    /// </summary>
    public string GetImagePathForState(BreaksyState state)
    {
        string stateKey = GetStateKey(state);

        // Look for images in the state's folder (the user's first, then the built-in ones)
        var files = AssetPaths.FindFiles(Path.Combine("character", stateKey), "*.*", IsSupportedImage);

        string chosenImagePath = string.Empty;

        if (files.Length > 0)
        {
            chosenImagePath = files[_random.Next(files.Length)];
        }
        else
        {
            // Look for the template named exactly like the state in fallback/ (whatever its extension)
            LogService.Log($"[CharacterImageService] No images in '{stateKey}'. Looking for a template in fallback/{stateKey}...");

            chosenImagePath = AssetPaths.FindFiles(Path.Combine("character", "fallback"), $"{stateKey}.*", IsSupportedImage)
                                        .FirstOrDefault() ?? string.Empty;
        }

        // No image was found at all
        if (string.IsNullOrEmpty(chosenImagePath))
        {
            LogService.Log($"[CharacterImageService] WARNING: no image or template for state '{stateKey}'. A blank square will be shown.");
            return string.Empty;
        }

        try
        {
            var fileInfo = new FileInfo(chosenImagePath);
            double sizeKb = fileInfo.Length / 1024.0;

            using var stream = File.OpenRead(chosenImagePath);
            var (width, height) = _readSize(stream);

            LogService.Log($"[CharacterImageService] ACTIVE ASSET: {fileInfo.Name} ({sizeKb:F1} KB, {width}x{height} px)");
        }
        catch (Exception ex)
        {
            LogService.Log($"[CharacterImageService] ACTIVE ASSET: {Path.GetFileName(chosenImagePath)} (could not read its properties: {ex.Message})");
        }

        return chosenImagePath;
    }
}