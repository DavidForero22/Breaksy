namespace Breaksy.Models;

/// <summary>
/// Interruption level applied when work time runs out.
/// </summary>
public enum InterruptionLevel
{
    /// <summary>The character changes state and warns by voice.</summary>
    Light,
    /// <summary>In addition, the keyboard is locked during blocks and the break.</summary>
    Intermediate,
    /// <summary>In addition, a warning window appears in the center of the screen.</summary>
    Strict
}
