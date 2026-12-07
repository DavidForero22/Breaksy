using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>
/// Built-in type of each audio event. Keys are the folder inside audio\ (for example
/// "warning\step_1"). The user can change the type of each event in the character editor.
/// </summary>
public static class AudioCatalog
{
    private static readonly HashSet<string> DefaultSounds = new(StringComparer.OrdinalIgnoreCase)
    {
        @"awaken\from_disabled",
        @"paused\pause",
        @"paused\resume",
        @"disabled\disable"
    };

    public static AudioType DefaultType(string key) =>
        DefaultSounds.Contains(key) ? AudioType.Sound : AudioType.Voice;
}
