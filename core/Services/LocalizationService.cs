// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.IO;
using System.Text.Json;
using Breaksy.Models;

namespace Breaksy.Services;

public record LanguageInfo(string Code, string Name);

/// <summary>
/// Translated texts, read from assets\lang\{language}.json (the user folder first, then the built-in one).
/// English is the default language and also the fallback: if another language is missing a key, the English one is used.
/// </summary>
public static class LocalizationService
{
    public const string DefaultLanguage = "en";

    /// <summary>Available languages; the name is always shown in its own language.</summary>
    public static IReadOnlyList<LanguageInfo> Languages { get; } =
    [
        new("en", "English"),
        new("es", "Español")
    ];

    private static readonly List<(WeakReference Owner, Action<object> Handler)> Subscribers = [];

    private static Dictionary<string, string>? _fallback;
    private static Dictionary<string, string>? _texts;

    public static string Language { get; private set; } = DefaultLanguage;

    /// <summary>Raised on the UI thread when the language changes.</summary>
    public static event Action? LanguageChanged;

    /// <summary>Changes the interface language. An unknown code is replaced with the default language.</summary>
    public static void SetLanguage(string code)
    {
        if (!Languages.Any(l => l.Code == code)) code = DefaultLanguage;
        if (_texts != null && code == Language) return;

        Language = code;
        Load();

        LanguageChanged?.Invoke();

        foreach (var (owner, handler) in Subscribers.ToArray())
        {
            if (owner.Target is { } target) handler(target);
            else Subscribers.RemoveAll(s => s.Owner == owner);
        }
    }

    /// <summary>
    /// Notifies <paramref name="owner"/> when the language changes without keeping it alive. The handler must not
    /// capture the owner: receive it as a parameter (<c>o => o.Refresh()</c>).
    /// </summary>
    public static void Subscribe<T>(T owner, Action<T> handler) where T : class =>
        Subscribers.Add((new WeakReference(owner), o => handler((T)o)));

    private static void Load()
    {
        _fallback = Read(DefaultLanguage);
        _texts = Language == DefaultLanguage ? _fallback : Read(Language);
    }

    private static Dictionary<string, string> Read(string language)
    {
        try
        {
            var file = AssetPaths.FindFiles("lang", $"{language}.json", _ => true).FirstOrDefault();
            if (file == null)
            {
                LogService.Log($"[LocalizationService] 'lang/{language}.json' not found.");
                return [];
            }

            return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? [];
        }
        catch (Exception ex)
        {
            LogService.Log($"[LocalizationService] ERROR reading the '{language}' translations: {ex.Message}");
            return [];
        }
    }

    /// <summary>Returns the text for the key; if missing in the current language, the English one; otherwise <paramref name="fallback"/> or the key itself.</summary>
    public static string Get(string key, string? fallback = null)
    {
        if (_texts == null) Load();
        if (_texts!.TryGetValue(key, out var text)) return text;
        return _fallback!.TryGetValue(key, out text) ? text : fallback ?? key;
    }

    /// <summary>Like <see cref="Get"/>, applying <see cref="string.Format(string, object[])"/> to the text.</summary>
    public static string Format(string key, params object[] args) => string.Format(Get(key), args);

    public static string StateName(BreaksyState state) => Get($"state.{state}", state.ToString());
}
