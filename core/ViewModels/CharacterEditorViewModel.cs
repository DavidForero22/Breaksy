// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using Breaksy.Models;
using Breaksy.Services;

namespace Breaksy.ViewModels;

/// <summary>Character editor: one entry per state, each with its list of images and sounds.</summary>
public class CharacterEditorViewModel : ObservableBase
{
    private StateEditorViewModel _selectedState;

    public IReadOnlyList<StateEditorViewModel> States { get; }

    public StateEditorViewModel SelectedState
    {
        get => _selectedState;
        set
        {
            // Clicking the already selected state must not leave the list without a selection
            if (value == null || value == _selectedState) return;
            _selectedState = value;
            OnPropertyChanged();
        }
    }

    private readonly SettingsService _settings;
    private readonly IDialogs _dialogs;

    public ICommand ResetImagesCommand { get; }
    public ICommand ResetAudioCommand { get; }
    public ICommand ResetAudioMutesCommand { get; }

    public CharacterEditorViewModel(SettingsService settings, IDialogs dialogs, Func<string, int, object?> loadThumbnail)
    {
        _settings = settings;
        _dialogs = dialogs;
        AssetListViewModel Files(string relativeDir, AssetKind kind) => new(relativeDir, kind, dialogs, loadThumbnail);
        StateEditorViewModel State(BreaksyState state, IReadOnlyList<SoundEventOption> events) =>
            new(state, events, Files($@"character\{CharacterImageService.GetStateKey(state)}", AssetKind.Image));

        // The folders match the ones SoundService reads
        SoundEventOption Event(string labelKey, string relativeDir, string? descriptionKey = null) =>
            new(labelKey, settings, relativeDir["audio\\".Length..], Files(relativeDir, AssetKind.Sound), descriptionKey);

        SoundEventOption[] Steps(string folder) =>
        [
            Event("event.start", $@"audio\{folder}\step_1"),
            Event("event.left_40", $@"audio\{folder}\step_2"),
            Event("event.left_20", $@"audio\{folder}\step_3")
        ];

        SoundEventOption[] Blocked(string folder) =>
        [
            Event("event.on_block", $@"audio\{folder}\enter"),
            Event("event.after_1", $@"audio\{folder}\1_min"),
            Event("event.after_5", $@"audio\{folder}\5_min")
        ];

        States =
        [
            State(BreaksyState.Disabled, [Event("event.on_disable", @"audio\disabled\disable")]),
            State(BreaksyState.Idle, []),
            State(BreaksyState.Awaken,
            [
                Event("event.from_idle", @"audio\awaken\from_idle"),
                Event("event.from_disabled", @"audio\awaken\from_disabled"),
                Event("event.from_extension", @"audio\awaken\from_blocked1"),
                Event("event.from_rest", @"audio\awaken\from_waiting")
            ]),
            State(BreaksyState.Paused,
            [
                Event("event.on_pause", @"audio\paused\pause"),
                Event("event.on_resume", @"audio\paused\resume")
            ]),
            State(BreaksyState.Warning, Steps("warning")),
            State(BreaksyState.SeriousWarning, Steps("serious_warning")),
            State(BreaksyState.Blocked1, Blocked("blocked_1")),
            State(BreaksyState.Blocked2, Blocked("blocked_2")),
            State(BreaksyState.Sleeping, []),
            State(BreaksyState.Waiting,
                [Event("event.alarm", @"audio\waiting\alarm", "event.alarm_desc")])
        ];

        _selectedState = States[0];

        ResetImagesCommand = new RelayCommand(async _ => await ResetFiles("editor.confirm_reset_images",
            States.Select(s => s.Images)));
        ResetAudioCommand = new RelayCommand(async _ => await ResetFiles("editor.confirm_reset_audio",
            States.SelectMany(s => s.SoundEvents).Select(e => e.Assets)));
        ResetAudioMutesCommand = new RelayCommand(async _ =>
        {
            if (await Confirm("editor.confirm_reset_mutes")) _settings.ResetAudioMutes();
        });
    }

    /// <summary>Reads the user folder again, after something else has changed it.</summary>
    public void Reload()
    {
        foreach (var state in States)
        {
            state.Images.Refresh();
            foreach (var soundEvent in state.SoundEvents) soundEvent.Assets.Refresh();
        }
    }

    private Task<bool> Confirm(string messageKey) => _dialogs.ConfirmAsync(LocalizationService.Get(messageKey));

    // Deletes the user's own files: the built-in ones (if any) are used again
    private async Task ResetFiles(string confirmKey, IEnumerable<AssetListViewModel> lists)
    {
        if (!await Confirm(confirmKey)) return;

        int failed = lists.Sum(list => list.ClearUserFiles());
        if (failed > 0) await _dialogs.WarnAsync(LocalizationService.Format("editor.reset_failed", failed));
    }
}

public class SoundEventOption : ObservableBase
{
    private readonly string _labelKey;
    private readonly string? _descriptionKey;
    private readonly SettingsService _settings;

    public string Label => LocalizationService.Get(_labelKey);
    public string? Description => _descriptionKey == null ? null : LocalizationService.Get(_descriptionKey);
    public bool HasDescription => _descriptionKey != null;
    public AssetListViewModel Assets { get; }

    /// <summary>Identifies the event in the settings: its folder inside audio\.</summary>
    public string Key { get; }

    public bool IsMuted
    {
        get => _settings.IsAudioMuted(Key);
        set => _settings.SetAudioMuted(Key, value);
    }

    /// <summary>Muting a single event can only be changed while "Play sounds" is on in Application.</summary>
    public bool CanMute => !_settings.IsSoundMuted;

    public SoundEventOption(string labelKey, SettingsService settings, string key, AssetListViewModel assets,
        string? descriptionKey = null)
    {
        _labelKey = labelKey;
        _descriptionKey = descriptionKey;
        _settings = settings;
        Key = key;
        Assets = assets;

        LocalizationService.Subscribe(this, o =>
        {
            o.OnPropertyChanged(nameof(Label));
            o.OnPropertyChanged(nameof(Description));
        });
        // Weak link: the settings service lives for the whole session and this object only while the window is open
        var weak = new WeakReference<SoundEventOption>(this);
        void Forward(object? sender, PropertyChangedEventArgs e)
        {
            if (weak.TryGetTarget(out var option)) option.OnSettingsChanged(sender, e);
            else settings.PropertyChanged -= Forward;
        }
        settings.PropertyChanged += Forward;
    }

    private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(SettingsService.IsSoundMuted) or SettingsService.AudioSettingsProperty)) return;

        OnPropertyChanged(nameof(IsMuted));
        OnPropertyChanged(nameof(CanMute));
    }
}

public class StateEditorViewModel : ObservableBase
{
    private enum EditorMode { None, Image, Sound }

    private EditorMode _mode = EditorMode.Image;
    private SoundEventOption? _selectedSoundEvent;

    private readonly BreaksyState _state;

    public string Name => LocalizationService.StateName(_state);
    public AssetListViewModel Images { get; }
    public IReadOnlyList<SoundEventOption> SoundEvents { get; }

    public bool HasSounds => SoundEvents.Count > 0;
    /// <summary>The event selector only makes sense when the state has more than one sound.</summary>
    public bool HasMultipleSoundEvents => SoundEvents.Count > 1;
    public bool IsImageMode => _mode == EditorMode.Image;
    public bool IsSoundMode => _mode == EditorMode.Sound;

    public SoundEventOption? SelectedSoundEvent
    {
        get => _selectedSoundEvent;
        set
        {
            if (value == null || value == _selectedSoundEvent) return;
            _selectedSoundEvent = value;
            OnPropertyChanged();
        }
    }

    public ICommand ToggleImageCommand { get; }
    public ICommand ToggleSoundCommand { get; }

    public StateEditorViewModel(BreaksyState state, IReadOnlyList<SoundEventOption> soundEvents,
        AssetListViewModel images)
    {
        _state = state;
        LocalizationService.Subscribe(this, o => o.OnPropertyChanged(nameof(Name)));
        Images = images;
        SoundEvents = soundEvents;
        _selectedSoundEvent = soundEvents.FirstOrDefault();

        ToggleImageCommand = new RelayCommand(_ => SetMode(EditorMode.Image));
        ToggleSoundCommand = new RelayCommand(_ => { if (HasSounds) SetMode(EditorMode.Sound); });
    }

    private void SetMode(EditorMode mode)
    {
        if (_mode == mode) return;
        _mode = mode;
        OnPropertyChanged(nameof(IsImageMode));
        OnPropertyChanged(nameof(IsSoundMode));
    }
}

public enum AssetKind { Image, Sound }

/// <summary>
/// Dynamic list of the files in one of the user's customization folders. It always ends with an empty
/// slot to add another file, up to a maximum of <see cref="MaxSlots"/>.
/// </summary>
public class AssetListViewModel
{
    public const int MaxSlots = 30;

    private static readonly string[] ImageExtensions = [".png", ".jpg", ".jpeg", ".gif"];
    private static readonly string[] SoundExtensions = [".mp3", ".wav"];

    private readonly string _relativeDir;
    private readonly AssetKind _kind;
    private readonly IDialogs _dialogs;
    private readonly Func<string, int, object?> _loadThumbnail;

    public ObservableCollection<AssetSlotViewModel> Slots { get; } = [];

    public string FormatsText => _kind == AssetKind.Image ? ".png, .jpg, .jpeg, .gif" : ".mp3, .wav";

    private string Folder => Path.Combine(AssetPaths.UserRoot, _relativeDir);

    public AssetListViewModel(string relativeDir, AssetKind kind, IDialogs dialogs, Func<string, int, object?> loadThumbnail)
    {
        _dialogs = dialogs;
        _loadThumbnail = loadThumbnail;
        _relativeDir = AssetPaths.ToLocalPath(relativeDir);
        _kind = kind;
        Refresh();
    }

    public bool IsImageList => _kind == AssetKind.Image;

    internal object? LoadThumbnail(string path) => _loadThumbnail(path, 160);

    public bool IsSupported(string file) =>
        (_kind == AssetKind.Image ? ImageExtensions : SoundExtensions)
            .Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase);

    /// <summary>Reads the user folder again.</summary>
    public void Refresh()
    {
        Slots.Clear();

        try
        {
            if (Directory.Exists(Folder))
            {
                foreach (var file in Directory.GetFiles(Folder).Where(IsSupported)
                             .OrderBy(f => f, StringComparer.OrdinalIgnoreCase).Take(MaxSlots))
                    Slots.Add(new AssetSlotViewModel(this, file));
            }
        }
        catch (Exception ex)
        {
            LogService.Log($"[CharacterEditor] ERROR reading '{Folder}': {ex.Message}");
        }

        if (Slots.Count < MaxSlots)
            Slots.Add(new AssetSlotViewModel(this, null));
    }

    /// <summary>Opens the file picker and adds whatever is chosen.</summary>
    public async Task Browse()
    {
        var image = _kind == AssetKind.Image;
        AddFiles(await _dialogs.PickFilesAsync(
            LocalizationService.Get(image ? "editor.choose_image" : "editor.choose_sound"),
            LocalizationService.Get(image ? "editor.images_filter" : "editor.sounds_filter"),
            image ? ImageExtensions : SoundExtensions));
    }

    /// <summary>Copies the valid files to the user folder. Returns how many were rejected.</summary>
    public int AddFiles(IEnumerable<string> files)
    {
        int rejected = 0;

        foreach (var source in files)
        {
            if (!File.Exists(source) || !IsSupported(source) || Slots.Count(s => !s.IsEmpty) >= MaxSlots)
            {
                rejected++;
                continue;
            }

            try
            {
                Directory.CreateDirectory(Folder);
                File.Copy(source, UniqueDestination(source));
                Refresh();
            }
            catch (Exception ex)
            {
                rejected++;
                LogService.Log($"[CharacterEditor] ERROR copying '{source}': {ex.Message}");
            }
        }

        return rejected;
    }

    // If a file with that name already exists a number is appended, so the user's files are not overwritten
    private string UniqueDestination(string source)
    {
        var name = Path.GetFileNameWithoutExtension(source);
        var ext = Path.GetExtension(source);
        var path = Path.Combine(Folder, name + ext);

        for (int i = 2; File.Exists(path); i++)
            path = Path.Combine(Folder, $"{name} ({i}){ext}");

        return path;
    }

    /// <summary>Deletes all the user's files in this list. Returns how many could not be deleted.</summary>
    public int ClearUserFiles()
    {
        int failed = 0;

        foreach (var slot in Slots.Where(s => !s.IsEmpty).ToList())
        {
            try
            {
                File.Delete(slot.FilePath!);
            }
            catch (Exception ex)
            {
                failed++;
                LogService.Log($"[CharacterEditor] ERROR deleting '{slot.FilePath}': {ex.Message}");
            }
        }

        Refresh();
        return failed;
    }

    public void Remove(AssetSlotViewModel slot)
    {
        if (slot.FilePath == null) return;

        try
        {
            File.Delete(slot.FilePath);
        }
        catch (Exception ex)
        {
            LogService.Log($"[CharacterEditor] ERROR deleting '{slot.FilePath}': {ex.Message}");
        }

        Refresh();
    }
}

public class AssetSlotViewModel
{
    private readonly AssetListViewModel _owner;

    public string? FilePath { get; }
    public bool IsEmpty => FilePath == null;
    public string FileName => Path.GetFileName(FilePath) ?? string.Empty;
    public string FormatsText => _owner.FormatsText;
    public bool IsImage => _owner.IsImageList;

    /// <summary>Image thumbnail, loaded into memory so the file is not left locked.</summary>
    public object? Thumbnail { get; }

    public ICommand RemoveCommand { get; }
    public ICommand BrowseCommand { get; }

    public AssetSlotViewModel(AssetListViewModel owner, string? filePath)
    {
        _owner = owner;
        FilePath = filePath;
        if (filePath != null && owner.IsImageList) Thumbnail = owner.LoadThumbnail(filePath);

        RemoveCommand = new RelayCommand(_ => _owner.Remove(this));
        BrowseCommand = new RelayCommand(async _ => await _owner.Browse());
    }

    public int AddFiles(IEnumerable<string> files) => _owner.AddFiles(files);
}
