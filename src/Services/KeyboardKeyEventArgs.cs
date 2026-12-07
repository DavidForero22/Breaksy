using System.Windows.Input;

namespace Breaksy.Services;

/// <summary>
/// Data for a keystroke detected by KeyboardHookService.
/// </summary>
public class KeyboardKeyEventArgs : EventArgs
{
    public Key Key { get; }
    public bool IsKeyDown { get; }

    public KeyboardKeyEventArgs(Key key, bool isKeyDown)
    {
        Key = key;
        IsKeyDown = isKeyDown;
    }
}
