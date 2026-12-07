namespace Breaksy.Models;

/// <summary>Type of an audio event: decides which Application toggle controls it.</summary>
public enum AudioType
{
    /// <summary>A line spoken by the character ("Play voices").</summary>
    Voice,
    /// <summary>An effect that is not a voice ("Play sounds").</summary>
    Sound
}
