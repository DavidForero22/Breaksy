// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using Velopack;
using Velopack.Sources;

namespace Breaksy.Services;

/// <summary>
/// Checks, downloads and installs updates published on GitHub Releases through Velopack.
/// Only works when the app was installed with the installer (not when running from Visual Studio).
/// </summary>
public class UpdateService : INotifyPropertyChanged, IDisposable
{
    public const string RepositoryUrl = "https://github.com/DavidForero22/Breaksy";
    public const string ReleasesUrl = RepositoryUrl + "/releases";
    private static readonly TimeSpan CheckInterval = TimeSpan.FromHours(6);

    private readonly UpdateManager _manager;
    private readonly System.Windows.Threading.DispatcherTimer _timer;
    private UpdateInfo? _pendingUpdate;

    /// <summary>Raised (once per version) when a new update is found.</summary>
    public event Action<string>? UpdateFound;

    public bool IsInstalled => _manager.IsInstalled;

    public string CurrentVersion => _manager.CurrentVersion?.ToString() ?? LocalizationService.Get("update.dev_version");

    private string? _availableVersion;
    public string? AvailableVersion { get => _availableVersion; private set => SetProperty(ref _availableVersion, value); }

    public bool IsUpdateAvailable => _pendingUpdate != null;

    private bool _isBusy;
    public bool IsBusy { get => _isBusy; private set => SetProperty(ref _isBusy, value); }

    private string _status = string.Empty;
    public string Status { get => _status; private set => SetProperty(ref _status, value); }

    // The message key is kept so it can be translated again when the language changes
    private string _statusKey = string.Empty;
    private object[] _statusArgs = [];

    private void SetStatus(string key, params object[] args)
    {
        _statusKey = key;
        _statusArgs = args;
        Status = LocalizationService.Format(key, args);
    }

    private void RefreshLanguage()
    {
        if (_statusKey.Length > 0) Status = LocalizationService.Format(_statusKey, _statusArgs);
        OnPropertyChanged(nameof(CurrentVersion));
    }

    public UpdateService()
    {
        _manager = new UpdateManager(new GithubSource(RepositoryUrl, null, false));

        SetStatus(IsInstalled ? "update.press_check" : "update.only_installed");
        LocalizationService.Subscribe(this, u => u.RefreshLanguage());

        _timer = new System.Windows.Threading.DispatcherTimer { Interval = CheckInterval };
        _timer.Tick += async (_, _) => await CheckAsync();
    }

    /// <summary>Checks now and then periodically.</summary>
    public async void StartPeriodicChecks()
    {
        if (!IsInstalled) return;
        _timer.Start();
        await CheckAsync();
    }

    public async Task CheckAsync()
    {
        if (!IsInstalled || IsBusy) return;

        IsBusy = true;
        SetStatus("update.checking");
        try
        {
            var update = await _manager.CheckForUpdatesAsync();
            var previousVersion = AvailableVersion;

            _pendingUpdate = update;
            AvailableVersion = update?.TargetFullRelease.Version.ToString();
            OnPropertyChanged(nameof(IsUpdateAvailable));

            if (update == null)
            {
                SetStatus("update.up_to_date");
            }
            else
            {
                SetStatus("update.available", AvailableVersion!);
                LogService.Log($"[UpdateService] Update available: {CurrentVersion} -> {AvailableVersion}");
                if (AvailableVersion != previousVersion)
                    UpdateFound?.Invoke(AvailableVersion!);
            }
        }
        catch (Exception ex)
        {
            // No connection, GitHub rate limit, etc. Not critical: it is retried on the next check.
            SetStatus("update.check_failed");
            LogService.Log($"[UpdateService] ERROR checking for updates: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Downloads the pending update, applies it and restarts the application.</summary>
    public async Task DownloadAndRestartAsync()
    {
        if (_pendingUpdate == null || IsBusy) return;

        IsBusy = true;
        try
        {
            await _manager.DownloadUpdatesAsync(_pendingUpdate, progress => SetStatus("update.downloading", progress));
            SetStatus("update.installing");
            LogService.Log($"[UpdateService] Applying update {AvailableVersion} and restarting.");
            _manager.ApplyUpdatesAndRestart(_pendingUpdate);
        }
        catch (Exception ex)
        {
            SetStatus("update.download_failed");
            LogService.Log($"[UpdateService] ERROR downloading/applying the update: {ex.Message}");
            IsBusy = false;
        }
    }

    public void Dispose() => _timer.Stop();

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        OnPropertyChanged(propertyName);
    }
}
