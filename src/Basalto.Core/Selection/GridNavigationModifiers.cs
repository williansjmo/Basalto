namespace Basalto.Core.Selection;

/// <summary>
/// Modifier keys held during a grid keyboard navigation key press.
/// </summary>
[Flags]
public enum GridNavigationModifiers
{
    /// <summary>No modifier key is held.</summary>
    None = 0,

    /// <summary>Shift is held: the movement extends the selection from the anchor.</summary>
    Shift = 1 << 0,

    /// <summary>Control is held: Home and End jump to the first and last cell of the grid.</summary>
    Control = 1 << 1,
}
