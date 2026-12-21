namespace Basalto.Core.Selection;

/// <summary>
/// Keyboard navigation keys understood by <see cref="GridKeyboardNavigator"/>.
/// </summary>
public enum GridKey
{
    /// <summary>Move the active cell one row up.</summary>
    Up,

    /// <summary>Move the active cell one row down.</summary>
    Down,

    /// <summary>Move the active cell one column left.</summary>
    Left,

    /// <summary>Move the active cell one column right.</summary>
    Right,

    /// <summary>Move to the first column, or with Control to the first cell of the grid.</summary>
    Home,

    /// <summary>Move to the last column, or with Control to the last cell of the grid.</summary>
    End,

    /// <summary>Move the active cell up by the visible row count.</summary>
    PageUp,

    /// <summary>Move the active cell down by the visible row count.</summary>
    PageDown,

    /// <summary>Move to the next cell in row-major order; Shift moves to the previous cell.</summary>
    Tab,
}
