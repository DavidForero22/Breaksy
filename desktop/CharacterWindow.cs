// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Shapes;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Breaksy.Models;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Desktop;

/// <summary>The character in the corner, its label and its menu (src/Views/MainWindow.xaml).</summary>
public sealed class CharacterWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly Image _image = new() { Stretch = Stretch.Uniform };
    private readonly Ellipse _dot = new() { Width = 7, Height = 7, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 1, 6, 0) };
    private IDisposable? _dotColor;

    public CharacterWindow(MainViewModel viewModel, BreaksyStateMachine states)
    {
        _viewModel = viewModel;
        DataContext = viewModel;

        Title = "Breaksy";
        Width = 190;
        Height = 180;
        CanResize = false;
        Topmost = true;
        WindowDecorations = WindowDecorations.None;
        Background = Brushes.Transparent;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        FontFamily = DesktopApp.UiFont;

        var character = new Border
        {
            Margin = new Thickness(35, 10, 35, 45),
            Cursor = new Cursor(StandardCursorType.Hand),
            Background = Brushes.Transparent,
            Child = _image
        };
        character.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) _viewModel.CharacterClickCommand.Execute(null);
        };

        Content = new Panel
        {
            Background = Brushes.Transparent,
            ContextMenu = CreateMenu(states),
            Children = { character, CreateLabel() }
        };

        _viewModel.PropertyChanged += OnViewModelChanged;
        ShowImage();
        ShowDot();
        Opened += (_, _) => MoveToCorner();
    }

    /// <summary>Shows the window again from the tray.</summary>
    public void BringBack()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    public void SaveScreenshot(string path)
    {
        using var bitmap = new RenderTargetBitmap(new PixelSize((int)Width, (int)Height));
        bitmap.Render(this);
        bitmap.Save(path, new PngBitmapEncoderOptions());
    }

    // Paper label: state dot, state name and countdown
    private Border CreateLabel()
    {
        var name = new TextBlock { FontSize = 11.5, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center };
        name.Bind(TextBlock.TextProperty, new Binding(nameof(MainViewModel.StateName)));

        var state = new StackPanel { Orientation = Orientation.Horizontal, Children = { _dot, name } };
        state.Bind(IsVisibleProperty, new Binding(nameof(MainViewModel.ShowState)));

        var time = new TextBlock { FontSize = 12.5, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center };
        time.Bind(TextBlock.TextProperty, new Binding(nameof(MainViewModel.TimeText)));
        time.Bind(IsVisibleProperty, TimeIsShown());

        var label = new Border
        {
            VerticalAlignment = VerticalAlignment.Bottom,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(4, 0, 4, 8),
            Padding = new Thickness(9, 4, 10, 4),
            CornerRadius = new CornerRadius(20),
            BorderThickness = new Thickness(1),
            Child = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7, Children = { state, time } }
        };
        label[!Border.BackgroundProperty] = label.GetResourceObservable("PaperBrush").ToBinding();
        label[!Border.BorderBrushProperty] = label.GetResourceObservable("BorderBrush").ToBinding();
        label[!TextElement.ForegroundProperty] = label.GetResourceObservable("TextBrush").ToBinding();

        // Hidden when there is neither a state nor a running countdown to show
        label.Bind(IsVisibleProperty, new MultiBinding
        {
            Converter = BoolConverters.Or,
            Bindings = { new Binding(nameof(MainViewModel.ShowState)), TimeIsShown() }
        });
        return label;
    }

    private static MultiBinding TimeIsShown() => new()
    {
        Converter = BoolConverters.And,
        Bindings = { new Binding(nameof(MainViewModel.ShowTimer)), new Binding(nameof(MainViewModel.HasTime)) }
    };

    private ContextMenu CreateMenu(BreaksyStateMachine states)
    {
        var pause = new MenuItem { Command = _viewModel.PauseCommand };
        var activation = new MenuItem { Command = _viewModel.ToggleActivationCommand, Icon = Icons.Create(Icons.Power) };
        // Until the options window is ported, this is the only way out of a block
        var rest = new MenuItem { Header = "Descansar (provisional)" };
        rest.Click += (_, _) => states.RequestRest();
        var close = new MenuItem { Command = _viewModel.CloseCommand, Icon = Icons.Create(Icons.Close, "DangerBrush") };

        var menu = new ContextMenu { ItemsSource = new Control[] { pause, activation, rest, new Separator(), close } };
        menu.Opening += (_, _) =>
        {
            pause.Header = _viewModel.PauseMenuHeader;
            pause.IsEnabled = _viewModel.CanPause;
            pause.Icon = Icons.Create(_viewModel.State == BreaksyState.Paused ? Icons.Play : Icons.Pause);
            activation.Header = _viewModel.ActivationMenuHeader;
            activation.IsEnabled = _viewModel.CanToggleActivation;
            rest.IsVisible = states.CurrentState is BreaksyState.Warning or BreaksyState.SeriousWarning
                or BreaksyState.Blocked1 or BreaksyState.Blocked2;
            close.Header = LocalizationService.Get("menu.close");
        };
        return menu;
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.ImagePath)) ShowImage();
        if (e.PropertyName == nameof(MainViewModel.State)) ShowDot();
    }

    // Loaded into memory, so the file is not left locked
    private void ShowImage()
    {
        var previous = _image.Source as Bitmap;
        try
        {
            _image.Source = File.Exists(_viewModel.ImagePath) ? new Bitmap(_viewModel.ImagePath) : null;
        }
        catch (Exception ex)
        {
            LogService.Log($"[CharacterWindow] ERROR loading '{_viewModel.ImagePath}': {ex.Message}");
            _image.Source = null;
        }
        previous?.Dispose();
    }

    private void ShowDot()
    {
        var key = _viewModel.State switch
        {
            BreaksyState.Awaken or BreaksyState.Waiting => "StateCalmBrush",
            BreaksyState.Warning => "StateWarningBrush",
            BreaksyState.SeriousWarning => "StateSeriousBrush",
            BreaksyState.Blocked1 or BreaksyState.Blocked2 => "StateBlockedBrush",
            BreaksyState.Sleeping or BreaksyState.Paused => "StateRestBrush",
            _ => "StateIdleBrush"
        };
        _dotColor?.Dispose();
        _dotColor = _dot.Bind(Shape.FillProperty, _dot.GetResourceObservable(key));
    }

    private void MoveToCorner()
    {
        var screen = Screens.Primary ?? Screens.All[0];
        var area = screen.WorkingArea;
        var size = PixelSize.FromSize(new Size(Width, Height), screen.Scaling);
        var margin = PixelSize.FromSize(new Size(5, 20), screen.Scaling);
        Position = new PixelPoint(area.Right - size.Width - margin.Width, area.Bottom - size.Height - margin.Height);
    }
}
