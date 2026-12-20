// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Breaksy.Desktop.Keyboard;
using Breaksy.Models;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Desktop.Breaks;

/// <summary>
/// Shows the break windows and locks the keyboard as the state asks for. Up to the Intermediate level
/// it behaves like the WPF app, with a card in the corner; at the Strict level the break covers every screen.
/// On Linux the Intermediate level covers them too: without that the keyboard can be used again by
/// clicking on another program.
/// </summary>
public sealed class BreakController : IDisposable
{
    private const int LockAttempts = 6;

    private readonly BreaksyStateMachine _states;
    private readonly MainViewModel _viewModel;
    private readonly Window _character;
    private readonly Func<InterruptionLevel> _level;
    private readonly IKeyboardLock? _keyboard;
    private readonly DispatcherTimer _lockTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    private readonly List<CoverWindow> _covers = [];
    private CardWindow? _options;
    private BlockViewModel? _block;
    private int _attempts;

    /// <summary>Raised when the system never let go of the keyboard.</summary>
    public event Action? LockFailed;

    public BreakController(BreaksyStateMachine states, MainViewModel viewModel, Window character,
        Func<InterruptionLevel> level, IKeyboardLock? keyboard)
    {
        _states = states;
        _viewModel = viewModel;
        _character = character;
        _level = level;
        _keyboard = keyboard;
        _lockTimer.Tick += (_, _) => TryLock();
        _states.StateChanged += OnStateChanged;
    }

    /// <summary>Windows currently open, for the screenshots.</summary>
    public IEnumerable<Window> Windows =>
        new Window?[] { _options }.OfType<Window>().Concat(_covers.Take(1));

    private void OnStateChanged(object? sender, BreaksyStateChangedEventArgs e) => Update(e.NewState);

    private void Update(BreaksyState state)
    {
        var level = _level();
        var locks = InterruptionPolicy.LocksKeyboard(level, state);
        var cover = locks && (level == InterruptionLevel.Strict || OperatingSystem.IsLinux());

        CloseCards();
        if (InterruptionPolicy.ShowsOptions(state) || cover) _block ??= new BlockViewModel(_states);

        if (cover)
        {
            ShowCovers(state);
        }
        else
        {
            CloseCovers();
            if (InterruptionPolicy.ShowsOptions(state)) _options = ShowOptions();
        }

        _lockTimer.Stop();
        if (!locks)
        {
            _keyboard?.Unlock();
            return;
        }

        _attempts = 0;
        // Retries until the system lets go of the keyboard. A cover has to be on screen first.
        _lockTimer.Start();
        if (!cover) TryLock();
    }

    private void TryLock()
    {
        var target = _covers.Count > 0 ? _covers[0] : _character;
        // Outside Windows the keyboard is taken through a window, which should have the focus
        if (!OperatingSystem.IsWindows()) target.Activate();

        var locked = _keyboard?.Lock(target) == true;
        if (locked || ++_attempts >= LockAttempts) _lockTimer.Stop();
        if (locked || _keyboard == null || _attempts < LockAttempts) return;

        LogService.Log("[BreakController] The keyboard could not be locked");
        LockFailed?.Invoke();
    }

    private CardWindow ShowOptions()
    {
        var card = BreakViews.Card(216, 20, new Thickness(20, 18),
            BreakViews.Heading("block.heading", 25), BreakViews.Options(_block!));
        var window = new CardWindow("block.title", card);
        window.Show();
        return window;
    }

    // The covers stay open from the block to the end of the break; only their content changes
    private void ShowCovers(BreaksyState state)
    {
        if (_covers.Count == 0)
        {
            var screens = _character.Screens.All;
            // The primary screen is shown last so it keeps the focus
            foreach (var screen in screens.OrderBy(s => s.IsPrimary))
            {
                var window = new CoverWindow(screen);
                _covers.Insert(0, window);
                window.Show();
            }
        }

        var content = new List<Control>();
        if (state == BreaksyState.Sleeping)
        {
            var time = new TextBlock { FontSize = 44, FontWeight = FontWeight.Bold, HorizontalAlignment = HorizontalAlignment.Center };
            time.Bind(TextBlock.TextProperty, new Binding(nameof(MainViewModel.TimeText)) { Source = _viewModel });
            content.Add(BreakViews.Heading($"state.{state}", 36));
            content.Add(time);
        }
        else
        {
            content.Add(BreakViews.Heading("timeup.heading", 36, "DangerBrush"));
            content.Add(BreakViews.Message(state == BreaksyState.Blocked1 ? "timeup.can_extend" : "timeup.no_extend"));
            var options = BreakViews.Options(_block!);
            options.Margin = new Thickness(0, 16, 0, 0);
            content.Add(options);
        }

        var character = new Image { Height = 180, Margin = new Thickness(0, 0, 0, 16) };
        if (File.Exists(_viewModel.ImagePath)) character.Source = new Bitmap(_viewModel.ImagePath);

        var card = BreakViews.Card(440, 24, new Thickness(40, 26, 40, 32), content.ToArray());
        _covers[0].Content = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            Children = { character, card }
        };
    }

    private void CloseCards()
    {
        _options?.Close();
        _options = null;
        _block?.Dispose();
        _block = null;
    }

    private void CloseCovers()
    {
        foreach (var window in _covers) window.Finish();
        _covers.Clear();
    }

    public void Dispose()
    {
        _states.StateChanged -= OnStateChanged;
        _lockTimer.Stop();
        _keyboard?.Dispose();
        CloseCards();
        CloseCovers();
    }
}
