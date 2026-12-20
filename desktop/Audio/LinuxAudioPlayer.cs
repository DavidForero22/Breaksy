// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.ComponentModel;
using System.Diagnostics;
using Avalonia.Threading;
using Breaksy.Services;

namespace Breaksy.Desktop.Audio;

/// <summary>
/// Hands each file to a player the system already has, one process per sound. PipeWire and
/// PulseAudio come first; the others are tried if one is missing or cannot read the file.
/// </summary>
public sealed class LinuxAudioPlayer : IAudioPlayer
{
    private static readonly (string Name, string[] Options)[] Players =
    [
        ("pw-play", []),
        ("paplay", []),
        ("ffplay", ["-nodisp", "-autoexit", "-loglevel", "error"]),
        ("aplay", ["-q"]) // wav only: it would play the bytes of an mp3 as noise
    ];

    private readonly HashSet<Sound> _playing = [];

    public ISound Play(string file, bool loop)
    {
        var sound = new Sound(this, file, loop);
        _playing.Add(sound);
        sound.Start();
        return sound;
    }

    public void Dispose()
    {
        foreach (var sound in _playing.ToArray()) sound.Dispose();
    }

    private sealed class Sound(LinuxAudioPlayer owner, string file, bool loop) : ISound
    {
        private Process? _process;
        private int _player;
        private bool _paused;

        public void Start()
        {
            for (; _player < Players.Length; _player++)
            {
                var (name, options) = Players[_player];
                if (name == "aplay" && !file.EndsWith(".wav", StringComparison.OrdinalIgnoreCase)) continue;

                var start = new ProcessStartInfo(name);
                foreach (var option in options) start.ArgumentList.Add(option);
                start.ArgumentList.Add(file);
                try
                {
                    var process = new Process { StartInfo = start, EnableRaisingEvents = true };
                    process.Exited += (_, _) => Dispatcher.UIThread.Post(() => OnExited(process));
                    process.Start();
                    _process = process;
                    LogService.Log($"[SoundService] {Path.GetFileName(file)} sent to {name}");
                    return;
                }
                catch (Win32Exception) { /* not installed: try the next one */ }
            }

            LogService.Log($"[SoundService] ERROR no player could play '{Path.GetFileName(file)}'");
            owner._playing.Remove(this);
        }

        private void OnExited(Process process)
        {
            if (process != _process) return; // stopped on purpose

            var failed = process.ExitCode != 0;
            _process = null;
            process.Dispose();

            if (failed)
            {
                _player++;
                Start();
            }
            else if (loop) Start();
            else owner._playing.Remove(this);
        }

        // These players cannot pause: the file starts over when it is resumed
        public void Pause()
        {
            _paused = true;
            Stop();
        }

        public void Resume()
        {
            if (!_paused) return;
            _paused = false;
            Start();
        }

        private void Stop()
        {
            var process = _process;
            _process = null;
            if (process == null) return;

            try { process.Kill(); }
            catch (InvalidOperationException) { /* already finished */ }
            process.Dispose();
        }

        public void Dispose()
        {
            if (owner._playing.Remove(this)) Stop();
        }
    }
}
