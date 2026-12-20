// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

namespace Breaksy.Services;

/// <summary>Plays audio files. Each interface has its own; disposing it stops everything.</summary>
public interface IAudioPlayer : IDisposable
{
    /// <summary>Starts a file (mp3 or wav). Several can play at once.</summary>
    ISound Play(string file, bool loop);
}

/// <summary>A sound that was started. Disposing it stops it.</summary>
public interface ISound : IDisposable
{
    void Pause();
    void Resume();
}
