using System;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;
using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>
/// Resolves the character's images based on the current state.
/// </summary>
public class CharacterImageService
{
    private static readonly string[] SupportedExtensions = [".png", ".jpg", ".jpeg", ".gif"];
    private readonly Random _random;

    public CharacterImageService()
    {
        _random = new Random();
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
            LogService.Log($"[CharacterImageService] No hay imágenes en '{stateKey}'. Buscando plantilla en fallback/{stateKey}...");

            chosenImagePath = AssetPaths.FindFiles(Path.Combine("character", "fallback"), $"{stateKey}.*", IsSupportedImage)
                                        .FirstOrDefault() ?? string.Empty;
        }

        // No image was found at all
        if (string.IsNullOrEmpty(chosenImagePath))
        {
            LogService.Log($"[CharacterImageService] AVISO: No hay ninguna imagen ni plantilla para el estado '{stateKey}'. Se mostrará recuadro blanco.");
            return string.Empty;
        }

        try
        {
            var fileInfo = new FileInfo(chosenImagePath);
            double sizeKb = fileInfo.Length / 1024.0;

            using var stream = File.OpenRead(chosenImagePath);
            var frame = BitmapFrame.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);

            LogService.Log($"[CharacterImageService] ASSET ACTIVO: {fileInfo.Name} ({sizeKb:F1} KB, {frame.PixelWidth}x{frame.PixelHeight} px)");
        }
        catch (Exception ex)
        {
            LogService.Log($"[CharacterImageService] ASSET ACTIVO: {Path.GetFileName(chosenImagePath)} (No se pudieron leer propiedades: {ex.Message})");
        }

        return chosenImagePath;
    }
}