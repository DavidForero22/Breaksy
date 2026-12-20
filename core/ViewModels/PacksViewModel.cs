// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;
using Breaksy.Services;

namespace Breaksy.ViewModels;

/// <summary>A pack in the selector.</summary>
public record PackItemViewModel(CharacterPack Pack, object? Thumbnail, bool IsActive, bool IsSelected)
{
    public string Name => Pack.Name;
}

/// <summary>One of the states shown in a pack's details.</summary>
public record PackStateCell(string Name, object? Image, bool IsOwn);

/// <summary>Character packs: the selector, the details of the chosen one and what can be done with it.</summary>
public class PacksViewModel : ObservableBase
{
    public const int PageSize = 4;

    private readonly PackService _packs;
    private readonly SettingsService _settings;
    private readonly Action _userFilesChanged;
    private readonly IDialogs _dialogs;
    private readonly Func<string, int, object?> _loadThumbnail;

    private IReadOnlyList<CharacterPack> _all = [];
    private CharacterPack _selected = null!;
    private int _page;

    public IReadOnlyList<PackItemViewModel> PageItems { get; private set; } = [];
    public IReadOnlyList<PackStateCell> Cells { get; private set; } = [];

    public int PageCount => Math.Max(1, (_all.Count + PageSize - 1) / PageSize);
    public bool HasPages => PageCount > 1;
    public string PageText => $"{_page + 1} / {PageCount}";
    public bool CanGoBack => _page > 0;
    public bool CanGoForward => _page < PageCount - 1;

    public string SelectedName => _selected.Name;
    public string SelectedDescription => _selected.Description;
    public string SelectedMeta { get; private set; } = string.Empty;
    public bool CanUse => !IsActive(_selected);
    public string UseText => LocalizationService.Get(CanUse ? "pack.use" : "pack.in_use");
    public bool CanCopy => _selected.Kind != PackKind.Mine;
    public bool CanDelete => _selected.CanDelete;

    /// <summary>The editor warns that it changes "Mine" while another pack is in use.</summary>
    public bool IsOtherPackActive => _settings.ActivePack != PackService.MineId;
    public string EditorNotice => LocalizationService.Format("pack.editor_notice", ActivePack.Name);

    private CharacterPack ActivePack => _all.FirstOrDefault(IsActive) ?? _all[0];

    public ICommand SelectCommand { get; }
    public ICommand UseCommand { get; }
    public ICommand CopyCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand LoadCommand { get; }
    public ICommand PreviousPageCommand { get; }
    public ICommand NextPageCommand { get; }
    public ICommand CopyActiveCommand { get; }
    public ICommand UseMineCommand { get; }

    public PacksViewModel(PackService packs, SettingsService settings, Action userFilesChanged,
        IDialogs dialogs, Func<string, int, object?> loadThumbnail)
    {
        _dialogs = dialogs;
        _loadThumbnail = loadThumbnail;
        _packs = packs;
        _settings = settings;
        _userFilesChanged = userFilesChanged;

        SelectCommand = new RelayCommand(p => { if (p is PackItemViewModel item) Show(item.Pack); });
        UseCommand = new RelayCommand(_ => Use(_selected));
        CopyCommand = new RelayCommand(async _ => await CopyToMine(_selected));
        DeleteCommand = new RelayCommand(async _ => await Delete(_selected));
        LoadCommand = new RelayCommand(async _ => await Browse());
        PreviousPageCommand = new RelayCommand(_ => GoToPage(_page - 1));
        NextPageCommand = new RelayCommand(_ => GoToPage(_page + 1));
        CopyActiveCommand = new RelayCommand(async _ => await CopyToMine(ActivePack));
        UseMineCommand = new RelayCommand(_ => Use(_all[0]));

        LocalizationService.Subscribe(this, vm => vm.Refresh());
        Refresh(_settings.ActivePack);
    }

    /// <summary>Reads the packs again, keeping the selection unless another id is given.</summary>
    public void Refresh(string? selectId = null)
    {
        var id = selectId ?? _selected?.Id;
        _all = _packs.GetPacks();
        var selected = _all.FirstOrDefault(p => p.Id == id) ?? ActivePack;

        // Jump to its page only when the selection is new; otherwise stay where the user was
        if (selectId != null || _selected == null) _page = IndexOf(selected) / PageSize;
        _page = Math.Clamp(_page, 0, PageCount - 1);
        _selected = selected;

        LoadDetails();
    }

    private void Show(CharacterPack pack)
    {
        _selected = pack;
        LoadDetails();
    }

    private void GoToPage(int page)
    {
        _page = Math.Clamp(page, 0, PageCount - 1);
        LoadPage();
        OnPropertyChanged(string.Empty);
    }

    private void LoadPage() =>
        PageItems = [.. _all.Skip(_page * PageSize).Take(PageSize).Select(p => new PackItemViewModel(
            p, LoadImage(_packs.ImageFor(p, Models.BreaksyState.Awaken), 96), IsActive(p), p.Id == _selected.Id))];

    private void LoadDetails()
    {
        LoadPage();
        Cells = [.. PackService.States.Select(state => new PackStateCell(
            LocalizationService.StateName(state),
            LoadImage(_packs.ImageFor(_selected, state), 128),
            _packs.HasOwnImage(_selected, state)))];
        SelectedMeta = Describe(_selected);
        OnPropertyChanged(string.Empty); // Everything shown depends on the selected pack
    }

    private bool IsActive(CharacterPack pack) => pack.Id == _settings.ActivePack;

    private int IndexOf(CharacterPack pack)
    {
        for (int i = 0; i < _all.Count; i++)
            if (_all[i].Id == pack.Id) return i;
        return 0;
    }

    // "Author · date · sounds"
    private string Describe(CharacterPack pack)
    {
        var sounds = _packs.CountSounds(pack) switch
        {
            0 => LocalizationService.Get("pack.sounds_none"),
            1 => LocalizationService.Get("pack.sounds_one"),
            var n => LocalizationService.Format("pack.sounds_many", n)
        };

        if (pack.Kind == PackKind.Mine) return sounds;

        var date = pack.Created?.ToString("d", CultureInfo.GetCultureInfo(LocalizationService.Language));
        return string.Join(" · ", new[] { pack.Author, date, sounds }.Where(t => !string.IsNullOrEmpty(t)));
    }

    private object? LoadImage(string? path, int width) => path == null ? null : _loadThumbnail(path, width);

    // ----- Actions -----

    public PackService Service => _packs;

    /// <summary>What "Mine" holds, to show it before saving it as a pack.</summary>
    public IReadOnlyList<PackStateCell> MineContents()
    {
        var mine = _packs.GetPacks()[0];
        return [.. PackService.States.Select(state => new PackStateCell(
            LocalizationService.StateName(state),
            LoadImage(_packs.ImageFor(mine, state), 96),
            _packs.HasOwnImage(mine, state)))];
    }

    private void Use(CharacterPack pack)
    {
        _packs.Activate(pack, _settings);
        Refresh(pack.Id);
    }

    private async Task CopyToMine(CharacterPack pack)
    {
        if (!await _dialogs.ConfirmAsync(LocalizationService.Format("pack.confirm_copy", pack.Name))) return;

        try
        {
            _packs.CopyToUser(pack);
            _packs.Activate(_all[0], _settings);
        }
        catch (Exception ex)
        {
            await Report(ex);
        }
        _userFilesChanged();
        Refresh(PackService.MineId);
    }

    private async Task Delete(CharacterPack pack)
    {
        bool active = IsActive(pack);
        var question = LocalizationService.Format("pack.confirm_delete", pack.Name);
        if (active) question += "\n\n" + LocalizationService.Get("pack.confirm_delete_active");
        if (!await _dialogs.ConfirmAsync(question)) return;

        // Switched first, so none of its files are in use
        if (active) _packs.Activate(_all[0], _settings);
        try
        {
            _packs.Delete(pack);
        }
        catch (Exception ex)
        {
            await Report(ex);
        }
        Refresh(_settings.ActivePack);
    }

    private async Task Browse() => await ImportAsync(await _dialogs.PickFilesAsync(
        LocalizationService.Get("pack.load_title"), LocalizationService.Get("pack.zip_filter"), [".zip"]));

    /// <summary>Installs the zips chosen or dropped by the user and selects the last one.</summary>
    public async Task ImportAsync(IEnumerable<string> files)
    {
        string? lastId = null;

        foreach (var file in files)
        {
            var fileName = Path.GetFileName(file);
            if (!Path.GetExtension(file).Equals(".zip", StringComparison.OrdinalIgnoreCase))
            {
                await _dialogs.WarnAsync(LocalizationService.Format("pack.error_file", fileName, LocalizationService.Get("pack.error_zip")));
                continue;
            }

            try
            {
                var manifest = _packs.Read(file);
                bool replace = false;

                if (_packs.IsInstalled(manifest.Id))
                {
                    var answer = await _dialogs.AskAsync(LocalizationService.Format("pack.confirm_replace", manifest.Name));
                    if (answer == null) continue;
                    replace = answer.Value;
                }

                lastId = _packs.Install(file, replace);

                // Replacing the pack in use: load its new files
                if (lastId == _settings.ActivePack)
                    _packs.Activate(_packs.GetPacks().First(p => p.Id == lastId), _settings);
            }
            catch (Exception ex)
            {
                await Report(ex, fileName);
            }
        }

        if (lastId != null) Refresh(lastId);
    }

    private async Task Report(Exception ex, string? fileName = null)
    {
        LogService.Log($"[Packs] ERROR: {ex}");
        var reason = ex is PackException
            ? LocalizationService.Get(ex.Message)
            : LocalizationService.Format("pack.error_io", ex.Message);
        await _dialogs.WarnAsync(fileName == null ? reason : LocalizationService.Format("pack.error_file", fileName, reason));
    }
}
