// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Breaksy.Models;

namespace Breaksy.Services;

public enum PackKind { Mine, Original, Bundled, Installed }

/// <summary>A character the user can pick.</summary>
/// <param name="Root">Folder with character\ and audio\; null for the original one (only built-in files).</param>
public record CharacterPack(
    string Id, PackKind Kind, string Name, string Description, string Author, DateOnly? Created, string? Root)
{
    public bool CanDelete => Kind == PackKind.Installed;
}

/// <summary>Contents of pack.json.</summary>
public record PackManifest(int FormatVersion, string Id, string Name, string Description, string Author, string Created);

/// <summary>A pack that cannot be used; the message is the translation key that explains why.</summary>
public class PackException(string messageKey) : Exception(messageKey);

/// <summary>
/// Character packs: zip files with pack.json and the same character\ and audio\ folders as the
/// customization folder. They are installed in %AppData%\Breaksy\packs\{id}. "Mine" is the
/// customization folder itself and "Original" is the built-in character.
/// </summary>
public class PackService(string userRoot, string bundledRoot, string installedRoot)
{
    public const string MineId = "mine";
    public const string OriginalId = "original";

    public const int MaxNameLength = 40;
    public const int MaxDescriptionLength = 160;
    public const int MaxAuthorLength = 40;

    private const int FormatVersion = 1;
    private const string ManifestName = "pack.json";
    private const string LicenseName = "LICENSE.txt";
    private const string TempPrefix = ".tmp-";
    private const int MaxFilesPerFolder = 30;
    private const long MaxManifestBytes = 64 * 1024;
    private const long MaxFileBytes = 50L * 1024 * 1024;
    private const long MaxTotalBytes = 500L * 1024 * 1024;

    private static readonly string[] ImageExtensions = [".png", ".jpg", ".jpeg", ".gif"];
    private static readonly string[] SoundExtensions = [".mp3", ".wav"];
    private static readonly string AlarmFolder = Path.Combine("audio", "waiting", "alarm");
    private static readonly string OriginalAlarm = Path.Combine("audio", "system", "wakeup_alarm.wav");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static IReadOnlyList<BreaksyState> States { get; } =
    [
        BreaksyState.Disabled, BreaksyState.Idle, BreaksyState.Awaken, BreaksyState.Paused, BreaksyState.Warning,
        BreaksyState.SeriousWarning, BreaksyState.Blocked1, BreaksyState.Blocked2, BreaksyState.Sleeping,
        BreaksyState.Waiting
    ];

    public static PackService CreateDefault() => new(AssetPaths.UserRoot, AssetPaths.BundledRoot,
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Breaksy", "packs"));

    // ----- Listing -----

    /// <summary>Mine, Original, the packs that come with Breaksy and the installed ones, in that order.</summary>
    public IReadOnlyList<CharacterPack> GetPacks()
    {
        var packs = new List<CharacterPack>
        {
            new(MineId, PackKind.Mine, LocalizationService.Get("pack.mine"),
                LocalizationService.Get("pack.mine_desc"), string.Empty, null, userRoot),
            new(OriginalId, PackKind.Original, LocalizationService.Get("pack.original"),
                LocalizationService.Get("pack.original_desc"), "DavidForero22", new DateOnly(2026, 8, 25), null)
        };

        var bundled = ReadFolder(Path.Combine(bundledRoot, "packs"), PackKind.Bundled)
            // The description of the packs that come with the app is translated
            .Select(p => p with { Description = LocalizationService.Get($"pack.{p.Id}_desc", p.Description) })
            .ToList();
        packs.AddRange(bundled);

        packs.AddRange(ReadFolder(installedRoot, PackKind.Installed)
            .Where(p => packs.All(other => !SameId(other.Id, p.Id))));
        return packs;
    }

    private List<CharacterPack> ReadFolder(string folder, PackKind kind)
    {
        var packs = new List<CharacterPack>();
        if (!Directory.Exists(folder)) return packs;

        foreach (var dir in Directory.GetDirectories(folder).OrderBy(d => d, StringComparer.OrdinalIgnoreCase))
        {
            if (Path.GetFileName(dir).StartsWith(TempPrefix, StringComparison.Ordinal))
            {
                TryDeleteDirectory(dir); // Left over from an interrupted installation or removal
                continue;
            }

            var file = Path.Combine(dir, ManifestName);
            if (!File.Exists(file)) continue;

            try
            {
                var manifest = ParseManifest(File.ReadAllText(file));
                // An installed pack is identified by its folder, whatever the file says
                var id = kind == PackKind.Installed ? Path.GetFileName(dir) : manifest.Id;
                packs.Add(new CharacterPack(id, kind, manifest.Name, manifest.Description, manifest.Author,
                    ParseDate(manifest.Created), dir));
            }
            catch (Exception ex)
            {
                LogService.Log($"[PackService] ERROR reading '{file}': {ex.Message}");
            }
        }

        return kind == PackKind.Installed
            ? [.. packs.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)]
            : packs;
    }

    // ----- Contents -----

    /// <summary>Image the pack shows for a state: its first one, or the original drawing.</summary>
    public string? ImageFor(CharacterPack pack, BreaksyState state) => EffectiveImages(pack, state).FirstOrDefault();

    /// <summary>Sound files the pack brings (the built-in alarm does not count).</summary>
    public int CountSounds(CharacterPack pack) =>
        AssetPaths.CustomizableFolders.Where(IsAudioFolder)
            .Sum(folder => FilesIn(pack.Root, folder, SoundExtensions).Length);

    /// <summary>True if the pack has its own image for the state.</summary>
    public bool HasOwnImage(CharacterPack pack, BreaksyState state) =>
        FilesIn(pack.Root, ImageFolder(state), ImageExtensions).Length > 0;

    // The pack's images of a state or, if it has none, the original one
    private string[] EffectiveImages(CharacterPack pack, BreaksyState state)
    {
        var own = FilesIn(pack.Root, ImageFolder(state), ImageExtensions);
        if (own.Length > 0) return own;

        var key = CharacterImageService.GetStateKey(state);
        return [.. FilesIn(bundledRoot, Path.Combine("character", "fallback"), ImageExtensions)
            .Where(f => Path.GetFileNameWithoutExtension(f).Equals(key, StringComparison.OrdinalIgnoreCase))
            .Take(1)];
    }

    private static string ImageFolder(BreaksyState state) =>
        Path.Combine("character", CharacterImageService.GetStateKey(state));

    private static bool IsAudioFolder(string folder) => folder.StartsWith("audio", StringComparison.Ordinal);

    private static string[] FilesIn(string? root, string folder, string[] extensions)
    {
        if (root == null) return [];
        var dir = Path.Combine(root, folder);
        if (!Directory.Exists(dir)) return [];

        return [.. Directory.GetFiles(dir)
            .Where(f => extensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
            .Take(MaxFilesPerFolder)];
    }

    // ----- Active pack -----

    /// <summary>Applies the pack saved in the settings; if it is gone, "Mine".</summary>
    public void ApplySaved(SettingsService settings)
    {
        var packs = GetPacks();
        Activate(packs.FirstOrDefault(p => SameId(p.Id, settings.ActivePack)) ?? packs[0], settings);
    }

    public void Activate(CharacterPack pack, SettingsService settings)
    {
        AssetPaths.UseContentRoot(pack.Root);
        settings.ActivePack = pack.Id;
    }

    // ----- Installing -----

    /// <summary>Checks a zip and returns its description, without installing anything.</summary>
    public PackManifest Read(string zipPath)
    {
        using var zip = OpenZip(zipPath);
        var (manifest, prefix) = ReadManifest(zip);
        if (!AssetEntries(zip, prefix).Any()) throw new PackException("pack.error_empty");
        return manifest;
    }

    /// <summary>True if a pack with this id is already installed.</summary>
    public bool IsInstalled(string id) =>
        IsSafeId(id) && File.Exists(Path.Combine(installedRoot, id, ManifestName));

    /// <summary>
    /// Installs the zip and returns the new pack's id. If it is already installed it is replaced when
    /// <paramref name="replace"/> is true; otherwise both are kept and the new one is renamed.
    /// </summary>
    public string Install(string zipPath, bool replace)
    {
        using var zip = OpenZip(zipPath);
        var (manifest, prefix) = ReadManifest(zip);
        var entries = AssetEntries(zip, prefix).ToList();
        if (entries.Count == 0) throw new PackException("pack.error_empty");

        var id = manifest.Id;
        if (!IsSafeId(id) || IsReserved(id)) id = NewId();
        else if (IsInstalled(id) && !replace)
        {
            id = NewId();
            const string suffix = " (2)";
            manifest = manifest with { Name = Clean(manifest.Name, MaxNameLength - suffix.Length) + suffix };
        }
        manifest = manifest with { Id = id };

        Directory.CreateDirectory(installedRoot);
        var staging = TempFolder(installedRoot);

        try
        {
            long total = 0;
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var (entry, folder, fileName) in entries)
            {
                counts[folder] = counts.GetValueOrDefault(folder) + 1;
                if (counts[folder] > MaxFilesPerFolder) continue;

                var dir = Path.Combine(staging, folder);
                Directory.CreateDirectory(dir);
                total += Extract(entry, Path.Combine(dir, fileName), Math.Min(MaxFileBytes, MaxTotalBytes - total));
            }

            File.WriteAllText(Path.Combine(staging, ManifestName), JsonSerializer.Serialize(manifest, JsonOptions));

            var target = Path.Combine(installedRoot, id);
            if (Directory.Exists(target)) RemoveDirectory(target);
            Directory.Move(staging, target);
        }
        finally
        {
            TryDeleteDirectory(staging);
        }

        return id;
    }

    /// <summary>Removes an installed pack.</summary>
    public void Delete(CharacterPack pack)
    {
        if (pack is { Kind: PackKind.Installed, Root: not null }) RemoveDirectory(pack.Root);
    }

    // Moved aside first: if a file is in use the move fails and the pack stays whole
    private void RemoveDirectory(string dir)
    {
        var aside = Path.Combine(installedRoot, TempPrefix + Guid.NewGuid().ToString("N"));
        Directory.Move(dir, aside);
        TryDeleteDirectory(aside);
    }

    private static ZipArchive OpenZip(string path)
    {
        try
        {
            return ZipFile.OpenRead(path);
        }
        catch (InvalidDataException)
        {
            throw new PackException("pack.error_zip");
        }
    }

    // pack.json is at the root of the zip, or inside a single folder (what Windows makes when zipping a folder)
    private static (PackManifest Manifest, string Prefix) ReadManifest(ZipArchive zip)
    {
        var entry = zip.Entries
            .Where(e => e.Name.Equals(ManifestName, StringComparison.OrdinalIgnoreCase))
            .Where(e => e.FullName.Replace('\\', '/').Count(c => c == '/') <= 1)
            .MinBy(e => e.FullName.Length);

        if (entry == null || entry.Length > MaxManifestBytes) throw new PackException("pack.error_manifest");

        using var reader = new StreamReader(entry.Open(), Encoding.UTF8);
        var buffer = new char[MaxManifestBytes];
        var read = reader.ReadBlock(buffer, 0, buffer.Length);

        var fullName = entry.FullName.Replace('\\', '/');
        return (ParseManifest(new string(buffer, 0, read)), fullName[..^entry.Name.Length]);
    }

    private static PackManifest ParseManifest(string json)
    {
        PackManifest? data;
        try
        {
            data = JsonSerializer.Deserialize<PackManifest>(json, JsonOptions);
        }
        catch (JsonException)
        {
            throw new PackException("pack.error_manifest");
        }

        if (data == null) throw new PackException("pack.error_manifest");
        if (data.FormatVersion > FormatVersion) throw new PackException("pack.error_version");

        data = data with
        {
            Id = data.Id ?? string.Empty,
            Name = Clean(data.Name, MaxNameLength),
            Description = Clean(data.Description, MaxDescriptionLength),
            Author = Clean(data.Author, MaxAuthorLength),
            Created = data.Created ?? string.Empty
        };

        if (data.Name.Length == 0 || data.Description.Length == 0 || data.Author.Length == 0
            || ParseDate(data.Created) == null)
            throw new PackException("pack.error_fields");

        return data;
    }

    // Only files in known folders with a known extension; anything else in the zip is ignored
    private static IEnumerable<(ZipArchiveEntry Entry, string Folder, string FileName)> AssetEntries(
        ZipArchive zip, string prefix)
    {
        foreach (var entry in zip.Entries)
        {
            var path = entry.FullName.Replace('\\', '/');
            if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
            path = path[prefix.Length..];

            var slash = path.LastIndexOf('/');
            if (slash < 0) continue;

            var fileName = path[(slash + 1)..];
            var folder = path[..slash].Replace('/', Path.DirectorySeparatorChar);
            var known = AssetPaths.CustomizableFolders
                .FirstOrDefault(f => f.Equals(folder, StringComparison.OrdinalIgnoreCase));
            if (known == null || fileName.Length == 0 || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                continue;

            var extensions = IsAudioFolder(known) ? SoundExtensions : ImageExtensions;
            if (!extensions.Contains(Path.GetExtension(fileName), StringComparer.OrdinalIgnoreCase)) continue;

            yield return (entry, known, fileName);
        }
    }

    // Counts the bytes actually written: the size a zip declares cannot be trusted
    private static long Extract(ZipArchiveEntry entry, string destination, long limit)
    {
        using var source = entry.Open();
        using var target = new FileStream(destination, FileMode.Create, FileAccess.Write);

        var buffer = new byte[81920];
        long written = 0;
        int read;
        while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
        {
            written += read;
            if (written > limit) throw new PackException("pack.error_size");
            target.Write(buffer, 0, read);
        }

        return written;
    }

    // ----- Copying to Mine -----

    /// <summary>
    /// Replaces the user's images and sounds with the pack's (the original drawing for the states it
    /// does not have), so they can be used as a starting point.
    /// </summary>
    public void CopyToUser(CharacterPack pack)
    {
        if (pack.Kind == PackKind.Mine) return;

        var staging = TempFolder(Path.GetTempPath());
        try
        {
            // Everything is copied aside first: if something fails the user's files are still there
            foreach (var state in States)
            {
                var folder = ImageFolder(state);
                var own = FilesIn(pack.Root, folder, ImageExtensions);
                var files = own.Length > 0 ? own : EffectiveImages(pack, state);

                foreach (var file in files)
                {
                    var name = own.Length > 0
                        ? Path.GetFileName(file)
                        : CharacterImageService.GetStateKey(state) + Path.GetExtension(file);
                    CopyInto(file, Path.Combine(staging, folder), name);
                }
            }

            foreach (var folder in AssetPaths.CustomizableFolders.Where(IsAudioFolder))
                foreach (var file in FilesIn(pack.Root, folder, SoundExtensions))
                    CopyInto(file, Path.Combine(staging, folder), Path.GetFileName(file));

            foreach (var folder in AssetPaths.CustomizableFolders)
            {
                var extensions = IsAudioFolder(folder) ? SoundExtensions : ImageExtensions;
                foreach (var old in FilesIn(userRoot, folder, extensions)) File.Delete(old);

                foreach (var file in FilesIn(staging, folder, extensions))
                    CopyInto(file, Path.Combine(userRoot, folder), Path.GetFileName(file));
            }
        }
        finally
        {
            TryDeleteDirectory(staging);
        }
    }

    private static void CopyInto(string source, string folder, string fileName)
    {
        Directory.CreateDirectory(folder);
        File.Copy(source, Path.Combine(folder, fileName), overwrite: true);
    }

    // ----- Generating -----

    /// <summary>
    /// Writes a pack with what "Mine" shows today: the user's files and, where there are none, the
    /// original drawings and alarm.
    /// </summary>
    public void Export(string zipPath, string name, string description, string author, DateOnly created)
    {
        var mine = new CharacterPack(MineId, PackKind.Mine, name, description, author, created, userRoot);
        var manifest = new PackManifest(FormatVersion, NewId(), Clean(name, MaxNameLength),
            Clean(description, MaxDescriptionLength), Clean(author, MaxAuthorLength),
            created.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (manifest.Name.Length == 0 || manifest.Description.Length == 0 || manifest.Author.Length == 0)
            throw new PackException("pack.error_fields");

        var temp = zipPath + ".tmp";
        try
        {
            using (var zip = new ZipArchive(File.Create(temp), ZipArchiveMode.Create))
            {
                WriteText(zip, ManifestName, JsonSerializer.Serialize(manifest, JsonOptions));
                bool usesOriginals = false;

                foreach (var state in States)
                {
                    var key = CharacterImageService.GetStateKey(state);
                    bool own = HasOwnImage(mine, state);
                    foreach (var file in EffectiveImages(mine, state))
                    {
                        var fileName = own ? Path.GetFileName(file) : key + Path.GetExtension(file);
                        zip.CreateEntryFromFile(file, $"character/{key}/{fileName}");
                        usesOriginals |= !own;
                    }
                }

                foreach (var folder in AssetPaths.CustomizableFolders.Where(IsAudioFolder))
                {
                    var files = FilesIn(userRoot, folder, SoundExtensions);

                    if (files.Length == 0 && folder == AlarmFolder)
                    {
                        // The alarm the user replaced the old way, or the original one
                        var legacy = Path.Combine(userRoot, OriginalAlarm);
                        var original = Path.Combine(bundledRoot, OriginalAlarm);
                        if (File.Exists(legacy)) files = [legacy];
                        else if (File.Exists(original))
                        {
                            files = [original];
                            usesOriginals = true;
                        }
                    }

                    foreach (var file in files)
                        zip.CreateEntryFromFile(file, $"{folder.Replace('\\', '/')}/{Path.GetFileName(file)}");
                }

                if (usesOriginals) WriteText(zip, LicenseName, OriginalsLicense);
            }

            File.Move(temp, zipPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    private const string OriginalsLicense =
        """
        This pack includes drawings and/or sounds from Breaksy, by DavidForero22
        (https://github.com/DavidForero22/Breaksy), licensed under CC BY-SA 4.0
        (https://creativecommons.org/licenses/by-sa/4.0/). Say if you changed them and share
        your version under the same license.

        Este paquete incluye dibujos y/o sonidos de Breaksy, de DavidForero22
        (https://github.com/DavidForero22/Breaksy), bajo licencia CC BY-SA 4.0
        (https://creativecommons.org/licenses/by-sa/4.0/deed.es). Indica si los has cambiado y
        comparte tu versión con la misma licencia.
        """;

    private static void WriteText(ZipArchive zip, string name, string text)
    {
        using var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false));
        writer.Write(text);
    }

    // ----- Helpers -----

    /// <summary>One line of text without control characters, cut to the limit.</summary>
    public static string Clean(string? text, int maxLength)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        var chars = text.Select(c => char.IsControl(c) || char.IsWhiteSpace(c) ? ' ' : c).ToArray();
        var clean = string.Join(' ', new string(chars).Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (clean.Length <= maxLength) return clean;

        // Without splitting a surrogate pair (emoji) in half
        var length = char.IsHighSurrogate(clean[maxLength - 1]) ? maxLength - 1 : maxLength;
        return clean[..length].TrimEnd();
    }

    private static DateOnly? ParseDate(string text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;

    private static bool SameId(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);

    // The id becomes a folder name
    private static bool IsSafeId(string id) =>
        id.Length is > 0 and <= 64 && id.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');

    private bool IsReserved(string id) =>
        SameId(id, MineId) || SameId(id, OriginalId)
        || ReadFolder(Path.Combine(bundledRoot, "packs"), PackKind.Bundled).Any(p => SameId(p.Id, id));

    private static string NewId() => Guid.NewGuid().ToString("N");

    private static string TempFolder(string parent)
    {
        var path = Path.Combine(parent, TempPrefix + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
        }
        catch (Exception ex)
        {
            LogService.Log($"[PackService] ERROR deleting '{path}': {ex.Message}");
        }
    }
}
