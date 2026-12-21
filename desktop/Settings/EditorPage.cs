// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Breaksy.Services;
using Breaksy.ViewModels;

namespace Breaksy.Desktop.Settings;

/// <summary>Editor of the character's images and sounds (src/Views/CharacterEditorView.xaml).</summary>
public static class EditorPage
{
    public static Control Create(CharacterEditorViewModel editor, AvaloniaDialogs dialogs)
    {
        var page = new Border();
        page.AttachedToVisualTree += (_, _) => editor.Reload(); // a pack may have changed the files
        Ui.KeepDrawn(page, () => page.Child = Draw(editor, dialogs), changed => Watch(editor, changed));
        return page;
    }

    // Everything the page shows: the chosen state, its mode, the chosen sound and both file lists
    private static Action Watch(CharacterEditorViewModel editor, Action changed)
    {
        void OnProperty(object? sender, PropertyChangedEventArgs e) => changed();
        void OnFiles(object? sender, NotifyCollectionChangedEventArgs e) => changed();

        var state = editor.SelectedState;
        var sound = state.SelectedSoundEvent;
        editor.PropertyChanged += OnProperty;
        state.PropertyChanged += OnProperty;
        state.Images.Slots.CollectionChanged += OnFiles;
        if (sound != null)
        {
            sound.PropertyChanged += OnProperty;
            sound.Assets.Slots.CollectionChanged += OnFiles;
        }

        return () =>
        {
            editor.PropertyChanged -= OnProperty;
            state.PropertyChanged -= OnProperty;
            state.Images.Slots.CollectionChanged -= OnFiles;
            if (sound == null) return;
            sound.PropertyChanged -= OnProperty;
            sound.Assets.Slots.CollectionChanged -= OnFiles;
        };
    }

    private static Control Draw(CharacterEditorViewModel editor, AvaloniaDialogs dialogs)
    {
        var state = editor.SelectedState;
        var page = new StackPanel();

        page.Children.Add(Ui.Note(Ui.Text("custom.editor_desc")));
        page.Children.Add(Ui.Segmented([.. editor.States.Select(s => s.Name)], editor.States.ToList().IndexOf(state),
            index => editor.SelectedState = editor.States[index]));
        var image = Ui.Option(Ui.Text("editor.image"), state.IsImageMode, () => state.ToggleImageCommand.Execute(null));
        var audio = Ui.Option(Ui.Text("editor.sound"), state.IsSoundMode, () => state.ToggleSoundCommand.Execute(null), state.HasSounds);
        image.Classes.Add("mode");
        audio.Classes.Add("mode");
        var modes = Ui.Row(image, audio);
        modes.Margin = new Thickness(0, 14, 0, 0);
        page.Children.Add(modes);

        if (state.IsImageMode)
        {
            page.Children.Add(Ui.Note(Ui.Text("editor.formats") + state.Images.FormatsText));
            page.Children.Add(Slots(state.Images, dialogs));
        }
        else if (state.SelectedSoundEvent is { } sound)
        {
            if (state.HasMultipleSoundEvents)
                page.Children.Add(Ui.Segmented([.. state.SoundEvents.Select(e => e.Label)], state.SoundEvents.ToList().IndexOf(sound),
                    index => state.SelectedSoundEvent = state.SoundEvents[index]));
            if (sound.HasDescription) page.Children.Add(Ui.Note(sound.Description));

            var mute = new CheckBox { IsChecked = sound.IsMuted, IsEnabled = sound.CanMute };
            mute.IsCheckedChanged += (_, _) => sound.IsMuted = mute.IsChecked == true;
            var muteLabel = Ui.Note(Ui.Text("editor.mute"));
            muteLabel.Margin = new Thickness(0, 2, 10, 0);
            page.Children.Add(Ui.Row(muteLabel, mute));

            page.Children.Add(Ui.Note(Ui.Text("editor.formats") + sound.Assets.FormatsText));
            page.Children.Add(Slots(sound.Assets, dialogs));
        }

        page.Children.Add(Ui.Divider());
        page.Children.Add(Ui.Section(Ui.Text("editor.defaults")));
        Reset("editor.reset_images", editor.ResetImagesCommand);
        Reset("editor.reset_audio", editor.ResetAudioCommand);
        Reset("editor.reset_mutes", editor.ResetAudioMutesCommand);
        return page;

        void Reset(string key, System.Windows.Input.ICommand command)
        {
            page.Children.Add(Ui.Heading(Ui.Text(key)));
            page.Children.Add(Ui.Note(Ui.Text(key + "_desc")));
            var row = Ui.Row(Ui.Button(Ui.Text(key + "_btn"), () => command.Execute(null)));
            row.Margin = new Thickness(0, 10, 0, 8);
            page.Children.Add(row);
        }
    }

    // One tile per file, with a button to remove it, and an empty one to add by click or drop
    private static WrapPanel Slots(AssetListViewModel files, AvaloniaDialogs dialogs)
    {
        var panel = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
        foreach (var slot in files.Slots)
        {
            var tile = new Border
            {
                Width = 88,
                Height = 88,
                Margin = new Thickness(0, 0, 8, 8),
                CornerRadius = new CornerRadius(16),
                BorderThickness = new Thickness(1),
            };
            tile[!Border.BackgroundProperty] = tile.GetResourceObservable("SidebarBrush").ToBinding();
            tile[!Border.BorderBrushProperty] = tile.GetResourceObservable("BorderBrush").ToBinding();

            if (slot.IsEmpty)
            {
                var hint = Ui.Note(Ui.Text("editor.pick_or_drop"));
                hint.TextAlignment = TextAlignment.Center;
                hint.VerticalAlignment = VerticalAlignment.Center;
                hint.Margin = new Thickness(6);
                tile.Child = hint;
                tile.Cursor = new Cursor(StandardCursorType.Hand);
                tile.PointerReleased += (_, _) => slot.BrowseCommand.Execute(null);
            }
            else
            {
                Control shown = slot.IsImage ? Ui.Picture(slot.Thumbnail, 66) : new TextBlock
                {
                    Text = slot.FileName,
                    FontSize = 11,
                    TextWrapping = TextWrapping.Wrap,
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(6, 16, 6, 6)
                };
                var remove = new Button
                {
                    Content = "✕",
                    Classes = { "bare" },
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Command = slot.RemoveCommand
                };
                ToolTip.SetTip(remove, Ui.Text("editor.remove"));
                ToolTip.SetTip(tile, slot.FileName);
                tile.Child = new Panel { Children = { shown, remove } };
            }

            DragDrop.SetAllowDrop(tile, true);
            tile.AddHandler(DragDrop.DropEvent, async (_, e) =>
            {
                var dropped = e.DataTransfer.TryGetFiles()?.Select(f => f.Path.LocalPath).ToArray();
                if (dropped != null && slot.AddFiles(dropped) > 0)
                    await dialogs.WarnAsync(LocalizationService.Format("editor.rejected", slot.FormatsText, AssetListViewModel.MaxSlots));
            });
            panel.Children.Add(tile);
        }
        return panel;
    }
}
