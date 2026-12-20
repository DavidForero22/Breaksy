// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.IO;
using System.Windows.Media;

namespace Breaksy.Services;

/// <summary>WPF version of the audio player the core asks for, on MediaPlayer.</summary>
public sealed class WpfAudioPlayer : IAudioPlayer
{
    // One player per sound being played, so two events that fire at once (for example
    // "resume" and the Awaken line) do not cut each other off. Kept here so they are not collected.
    private readonly HashSet<Sound> _playing = [];

    public ISound Play(string file, bool loop)
    {
        var sound = new Sound(this, file, loop);
        _playing.Add(sound);
        return sound;
    }

    public void Dispose()
    {
        foreach (var sound in _playing.ToArray()) sound.Dispose();
    }

    private sealed class Sound : ISound
    {
        private readonly WpfAudioPlayer _owner;
        private readonly MediaPlayer _player = new();

        public Sound(WpfAudioPlayer owner, string file, bool loop)
        {
            _owner = owner;
            _player.MediaEnded += (_, _) =>
            {
                if (!loop) Dispose();
                else
                {
                    _player.Position = TimeSpan.Zero;
                    _player.Play();
                }
            };
            _player.MediaFailed += (_, e) =>
            {
                LogService.Log($"[SoundService] ERROR playing '{Path.GetFileName(file)}': {e.ErrorException?.Message}");
                Dispose();
            };
            _player.Open(new Uri(file));
            _player.Play();
        }

        public void Pause() => _player.Pause();
        public void Resume() => _player.Play();

        public void Dispose()
        {
            if (_owner._playing.Remove(this)) _player.Close();
        }
    }
}
