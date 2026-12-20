// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Runtime.InteropServices;
using System.Text;
using Avalonia.Threading;
using Breaksy.Services;

namespace Breaksy.Desktop.Audio;

/// <summary>
/// Plays mp3 and wav through MCI, which is part of Windows. MCI only answers to the thread that
/// opened the file, so everything happens on the UI thread.
/// </summary>
public sealed class WindowsAudioPlayer : IAudioPlayer
{
    private readonly HashSet<Sound> _playing = [];
    private readonly DispatcherTimer _watch = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private int _last;

    public WindowsAudioPlayer() => _watch.Tick += (_, _) =>
    {
        foreach (var sound in _playing.ToArray()) sound.CheckEnd();
        if (_playing.Count == 0) _watch.Stop();
    };

    public ISound Play(string file, bool loop)
    {
        var sound = new Sound(this, $"breaksy{++_last}", loop);
        if (Send($"open \"{file}\" type mpegvideo alias {sound.Alias}") && Send($"play {sound.Alias}"))
        {
            _playing.Add(sound);
            _watch.Start();
        }
        else LogService.Log($"[SoundService] ERROR playing '{Path.GetFileName(file)}'");
        return sound;
    }

    public void Dispose()
    {
        foreach (var sound in _playing.ToArray()) sound.Dispose();
        _watch.Stop();
    }

    private static bool Send(string command, StringBuilder? answer = null)
    {
        var code = mciSendString(command, answer, answer?.Capacity ?? 0, IntPtr.Zero);
        if (code == 0) return true;

        var reason = new StringBuilder(256);
        mciGetErrorString(code, reason, reason.Capacity);
        LogService.Log($"[SoundService] MCI '{command}': {reason} ({code})");
        return false;
    }

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern bool mciGetErrorString(int code, StringBuilder text, int length);

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string command, StringBuilder? answer, int length, IntPtr callback);

    private sealed class Sound(WindowsAudioPlayer owner, string alias, bool loop) : ISound
    {
        public string Alias => alias;

        public void CheckEnd()
        {
            var mode = new StringBuilder(32);
            if (!Send($"status {alias} mode", mode) || mode.ToString() != "stopped") return;

            if (loop) Send($"play {alias} from 0");
            else Dispose();
        }

        public void Pause() => Send($"pause {alias}");
        public void Resume() => Send($"resume {alias}");

        public void Dispose()
        {
            if (owner._playing.Remove(this)) Send($"close {alias}");
        }
    }
}
