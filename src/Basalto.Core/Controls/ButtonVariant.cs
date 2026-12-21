namespace Basalto.Core.Controls;

/// <summary>
/// Visual emphasis of a button, shared by every Basalto platform and mapped to theme tokens.
/// </summary>
public enum ButtonVariant
{
    /// <summary>High-emphasis filled action using the accent container and label tokens.</summary>
    Primary,

    /// <summary>Neutral filled action on a raised surface with a subtle border.</summary>
    Secondary,

    /// <summary>Transparent action with a strong outline border.</summary>
    Outline,

    /// <summary>Borderless low-emphasis action with an accent-colored label.</summary>
    Ghost,

    /// <summary>Destructive action using the danger container and on-danger label tokens.</summary>
    Danger,
}
