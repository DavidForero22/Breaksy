using Breaksy.Models;

namespace Breaksy.Services;

/// <summary>
/// Data for a state transition raised by BreaksyStateMachine.
/// </summary>
public class BreaksyStateChangedEventArgs : EventArgs
{
    public BreaksyState OldState { get; }
    public BreaksyState NewState { get; }

    public BreaksyStateChangedEventArgs(BreaksyState oldState, BreaksyState newState)
    {
        OldState = oldState;
        NewState = newState;
    }
}