// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Breaksy.Services;
using Microsoft.Win32;

namespace Breaksy.ViewModels;

/// <summary>A pack in the selector.</summary>
public record PackItemViewModel(CharacterPack Pack, ImageSource? Thumbnail, bool IsActive, bool IsSelected)
{
    public string Name => Pack.Name;
}

/// <summary>One of the states shown in a pack's details.</summary>
public record PackStateCell(string Name, ImageSource? Image, bool IsOwn);

/// <summary>Character packs: the selector, the details of the chosen one and what can be done with it.</summary>
public class PacksViewModel : ObservableBase
{
    public const int PageSize = 4;

    private readonly PackService _packs;
    private readonly SettingsService _settings;
    private readonly Action _userFilesChanged;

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

    public PacksViewModel(PackService packs, SettingsService settings, Action userFilesChanged)
    {
        _packs = packs;
        _settings = settings;
        _userFilesChanged = userFilesChanged;

        SelectCommand = new RelayCommand(p => { if (p is PackItemViewModel item) Show(item.Pack); });
        UseCommand = new RelayCommand(_ => Use(_selected));
        CopyCommand = new RelayCommand(_ => CopyToMine(_selected));
        DeleteCommand = new RelayCommand(_ => Delete(_selected));
        LoadCommand = new RelayCommand(_ => Browse());
        PreviousPageCommand = new RelayCommand(_ => GoToPage(_page - 1));
        NextPageCommand = new RelayCommand(_ => GoToPage(_page + 1));
        CopyActiveCommand = new RelayCommand(_ => CopyToMine(ActivePack));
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

    // Loaded into memory so the file is not left locked
    public static ImageSource? LoadImage(string? path, int width)
    {
        if (path == null) return null;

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
            LogService.Log($"[Packs] ERROR loading '{path}': {ex.Message}");
            return null;
        }
    }

    // ----- Actions -----

    /// <summary>Opens the dialog that saves "Mine" as a pack.</summary>
    public void Generate(Window? owner)
    {
        var mine = _packs.GetPacks()[0];
        var contents = PackService.States.Select(state => new PackStateCell(
            LocalizationService.StateName(state),
            LoadImage(_packs.ImageFor(mine, state), 96),
            _packs.HasOwnImage(mine, state))).ToList();

        new Views.GeneratePackWindow(_packs, contents) { Owner = owner }.ShowDialog();
    }

    private void Use(CharacterPack pack)
    {
        _packs.Activate(pack, _settings);
        Refresh(pack.Id);
    }

    private void CopyToMine(CharacterPack pack)
    {
        if (!Confirm(LocalizationService.Format("pack.confirm_copy", pack.Name))) return;

        Try(() =>
        {
            _packs.CopyToUser(pack);
            _packs.Activate(_all[0], _settings);
        });
        _userFilesChanged();
        Refresh(PackService.MineId);
    }

    private void Delete(CharacterPack pack)
    {
        bool active = IsActive(pack);
        var question = LocalizationService.Format("pack.confirm_delete", pack.Name);
        if (active) question += "\n\n" + LocalizationService.Get("pack.confirm_delete_active");
        if (!Confirm(question)) return;

        // Switched first, so none of its files are in use
        if (active) _packs.Activate(_all[0], _settings);
        Try(() => _packs.Delete(pack));
        Refresh(_settings.ActivePack);
    }

    private void Browse()
    {
        var dialog = new OpenFileDialog
        {
            Title = LocalizationService.Get("pack.load_title"),
            Filter = $"{LocalizationService.Get("pack.zip_filter")} (.zip)|*.zip",
            Multiselect = true
        };

        if (dialog.ShowDialog() == true) Import(dialog.FileNames);
    }

    /// <summary>Installs the zips chosen or dropped by the user and selects the last one.</summary>
    public void Import(IEnumerable<string> files)
    {
        string? lastId = null;

        foreach (var file in files)
        {
            var fileName = Path.GetFileName(file);
            if (!Path.GetExtension(file).Equals(".zip", StringComparison.OrdinalIgnoreCase))
            {
                Warn(LocalizationService.Format("pack.error_file", fileName, LocalizationService.Get("pack.error_zip")));
                continue;
            }

            Try(() =>
            {
                var manifest = _packs.Read(file);
                bool replace = false;

                if (_packs.IsInstalled(manifest.Id))
                {
                    var answer = MessageBox.Show(LocalizationService.Format("pack.confirm_replace", manifest.Name),
                        "Breaksy", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                    if (answer == MessageBoxResult.Cancel) return;
                    replace = answer == MessageBoxResult.Yes;
                }

                lastId = _packs.Install(file, replace);

                // Replacing the pack in use: load its new files
                if (lastId == _settings.ActivePack)
                    _packs.Activate(_packs.GetPacks().First(p => p.Id == lastId), _settings);
            }, fileName);
        }

        if (lastId != null) Refresh(lastId);
    }

    private static void Try(Action action, string? fileName = null)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            LogService.Log($"[Packs] ERROR: {ex}");
            var reason = ex is PackException
                ? LocalizationService.Get(ex.Message)
                : LocalizationService.Format("pack.error_io", ex.Message);
            Warn(fileName == null ? reason : LocalizationService.Format("pack.error_file", fileName, reason));
        }
    }

    private static bool Confirm(string message) =>
        MessageBox.Show(message, "Breaksy", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

    private static void Warn(string message) =>
        MessageBox.Show(message, "Breaksy", MessageBoxButton.OK, MessageBoxImage.Warning);
}
