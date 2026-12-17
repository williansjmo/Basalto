namespace Basalto.Core.Interaction;

/// <summary>
/// Keyboard keys understood by <see cref="ControlStateMachine"/>.
/// </summary>
public enum ControlKey
{
    /// <summary>Enter key. Activates on key down (including auto-repeat).</summary>
    Enter,

    /// <summary>Space key. Presses while held and activates on key up.</summary>
    Space,

    /// <summary>Escape key. Cancels active presses and drags.</summary>
    Escape,
}
