// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Breaksy.Models;
using Breaksy.Services;

namespace Breaksy.ViewModels;

public class MainViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly BreaksyStateMachine _stateMachine;
    private readonly CharacterImageService _imageService;
    private readonly SettingsService _settings;
    private readonly Action _closeAction;
    private FileSystemWatcher? _watcher;
    private readonly ICountdownTimer _refreshTimer;
    private readonly Action<Action> _postToUi;

    private string _imagePath = string.Empty;
    public string ImagePath { get => _imagePath; set => SetProperty(ref _imagePath, value); }

    private string _stateText = string.Empty;
    public string StateText { get => _stateText; set => SetProperty(ref _stateText, value); }

    // State name alone, for the label under the character (StateText keeps the "State: " prefix for the tray)
    private string _stateName = string.Empty;
    public string StateName { get => _stateName; set => SetProperty(ref _stateName, value); }

    // The label's dot takes its colour from the state
    private BreaksyState _state;
    public BreaksyState State { get => _state; set => SetProperty(ref _state, value); }

    private string _timeText = "--:--";
    public string TimeText { get => _timeText; set => SetProperty(ref _timeText, value); }

    // False when there is no countdown ("--:--"): the label hides the time
    private bool _hasTime;
    public bool HasTime { get => _hasTime; set => SetProperty(ref _hasTime, value); }

    private string _pauseMenuHeader = string.Empty;
    public string PauseMenuHeader { get => _pauseMenuHeader; set => SetProperty(ref _pauseMenuHeader, value); }

    private bool _canStart = true;
    public bool CanStart { get => _canStart; set => SetProperty(ref _canStart, value); }

    private bool _canPause = false;
    public bool CanPause { get => _canPause; set => SetProperty(ref _canPause, value); }

    private bool _canDisable = false;
    public bool CanDisable { get => _canDisable; set => SetProperty(ref _canDisable, value); }

    // Activate/Deactivate option in the character menu
    private string _activationMenuHeader = string.Empty;
    public string ActivationMenuHeader { get => _activationMenuHeader; set => SetProperty(ref _activationMenuHeader, value); }

    private bool _canToggleActivation;
    public bool CanToggleActivation { get => _canToggleActivation; set => SetProperty(ref _canToggleActivation, value); }

    public ICommand CharacterClickCommand { get; }
    public ICommand ToggleActivationCommand { get; }
    public ICommand StartCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand DisableCommand { get; }
    public ICommand OpenSettingsCommand { get; }
    public ICommand CloseCommand { get; }

    public bool ShowState => _settings.ShowState;
    public bool ShowTimer => _settings.ShowTimer;

    /// <param name="refreshTimer">A timer of the interface, to wait for files to finish copying.</param>
    /// <param name="postToUi">Runs an action on the interface's thread.</param>
    /// <param name="readImageSize">See <see cref="CharacterImageService"/>.</param>
    public MainViewModel(BreaksyStateMachine stateMachine, SettingsService settings, Action openSettingsAction, Action closeAction,
        ICountdownTimer refreshTimer, Action<Action> postToUi, Func<Stream, (int Width, int Height)> readImageSize)
    {
        _refreshTimer = refreshTimer;
        _postToUi = postToUi;
        _stateMachine = stateMachine;
        _settings = settings;
        _closeAction = closeAction;

        _settings.PropertyChanged += OnSettingsChanged;

        _imageService = new CharacterImageService(readImageSize);

        StartCommand = new RelayCommand(_ => { if (CanStart) _stateMachine.Start(); });
        // Clicking the character: starts from Idle or Waiting, pauses during the countdown, resumes from Paused
        // and does nothing in Disabled
        CharacterClickCommand = new RelayCommand(_ =>
        {
            switch (_stateMachine.CurrentState)
            {
                case BreaksyState.Idle or BreaksyState.Waiting: _stateMachine.Start(); break;
                case BreaksyState.Awaken or BreaksyState.Warning or BreaksyState.SeriousWarning: _stateMachine.Pause(); break;
                case BreaksyState.Paused: _stateMachine.Resume(); break;
            }
        });
        ToggleActivationCommand = new RelayCommand(_ =>
        {
            if (_stateMachine.CurrentState == BreaksyState.Disabled) _stateMachine.Start();
            else _stateMachine.Disable();
        });
        PauseCommand = new RelayCommand(_ => TogglePause());
        DisableCommand = new RelayCommand(_ => _stateMachine.Disable());
        OpenSettingsCommand = new RelayCommand(_ => openSettingsAction());
        CloseCommand = new RelayCommand(_ => _closeAction());

        _stateMachine.StateChanged += OnStateChanged;
        _stateMachine.Tick += OnTick;

        UpdateVisuals(_stateMachine.CurrentState);
        WatchCharacterFolder();
        AssetPaths.ContentRootChanged += ReloadImage;
        LocalizationService.Subscribe(this, vm => vm.UpdateTexts(vm._stateMachine.CurrentState));
    }

    // Another pack was applied: the path may be the same with different content, so it is cleared first
    private void ReloadImage()
    {
        ImagePath = string.Empty;
        ImagePath = _imageService.GetImagePathForState(_stateMachine.CurrentState);
    }

    // If the current state's sprites change (from the editor or by hand) the image is picked again
    private void WatchCharacterFolder()
    {
        try
        {
            var folder = Path.Combine(AssetPaths.UserRoot, "character");
            Directory.CreateDirectory(folder);

            _refreshTimer.Interval = TimeSpan.FromMilliseconds(400);
            _refreshTimer.Tick += (_, _) =>
            {
                _refreshTimer.Stop();
                ImagePath = _imageService.GetImagePathForState(_stateMachine.CurrentState);
            };

            _watcher = new FileSystemWatcher(folder)
            {
                IncludeSubdirectories = true,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite
            };
            _watcher.Created += OnCharacterFilesChanged;
            _watcher.Deleted += OnCharacterFilesChanged;
            _watcher.Renamed += OnCharacterFilesChanged;
            _watcher.EnableRaisingEvents = true;
        }
        catch (Exception ex)
        {
            LogService.Log($"[MainViewModel] ERROR watching the images folder: {ex.Message}");
        }
    }

    private void OnCharacterFilesChanged(object sender, FileSystemEventArgs e)
    {
        var stateKey = CharacterImageService.GetStateKey(_stateMachine.CurrentState);
        var relative = Path.GetRelativePath(Path.Combine(AssetPaths.UserRoot, "character"), e.FullPath);
        if (!relative.StartsWith(stateKey + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) return;

        // Events arrive on another thread; the timer waits for the copy to finish and groups the notifications
        _postToUi(() =>
        {
            _refreshTimer.Stop();
            _refreshTimer.Start();
        });
    }

    private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SettingsService.ShowState))
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowState)));

        if (e.PropertyName == nameof(SettingsService.ShowTimer))
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowTimer)));
    }

    private void TogglePause()
    {
        if (_stateMachine.CurrentState == BreaksyState.Paused)
            _stateMachine.Resume();
        else
            _stateMachine.Pause();
    }

    private void OnTick(object? sender, TimeSpan remaining)
    {
        HasTime = remaining > TimeSpan.Zero;
        TimeText = HasTime
            ? $"{(int)remaining.TotalMinutes:D2}:{remaining.Seconds:D2}"
            : "--:--";
    }

    private void OnStateChanged(object? sender, BreaksyStateChangedEventArgs e)
    {
        LogService.Log($"[StateMachine] State changed: {e.OldState} -> {e.NewState}");

        UpdateVisuals(e.NewState);
        OnTick(null, _stateMachine.RemainingTime);
    }

    private void UpdateVisuals(BreaksyState state)
    {
        State = state;
        CanStart = state is BreaksyState.Idle or BreaksyState.Disabled or BreaksyState.Waiting;
        CanPause = state is BreaksyState.Awaken or BreaksyState.Warning or BreaksyState.SeriousWarning
            or BreaksyState.Paused;
        UpdateTexts(state);
        CanDisable = state is not (BreaksyState.Blocked1 or BreaksyState.Blocked2 or BreaksyState.Sleeping or BreaksyState.Disabled);
        CanToggleActivation = CanDisable || state == BreaksyState.Disabled;

        ImagePath = _imageService.GetImagePathForState(state);
    }

    // Texts that depend on the state and the language
    private void UpdateTexts(BreaksyState state)
    {
        PauseMenuHeader = LocalizationService.Get(state == BreaksyState.Paused ? "menu.resume" : "menu.pause");
        ActivationMenuHeader = LocalizationService.Get(state == BreaksyState.Disabled ? "menu.activate" : "menu.deactivate");
        StateName = LocalizationService.StateName(state);
        StateText = LocalizationService.Format("state.label", StateName);
    }

    public void Dispose()
    {
        _stateMachine.StateChanged -= OnStateChanged;
        _stateMachine.Tick -= OnTick;
        _settings.PropertyChanged -= OnSettingsChanged;
        AssetPaths.ContentRootChanged -= ReloadImage;
        _refreshTimer.Stop();
        _watcher?.Dispose();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value)) return;
        backingStore = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    public event EventHandler? CanExecuteChanged { add { } remove { } }
    public RelayCommand(Action<object?> execute) => _execute = execute;
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute(parameter);
}