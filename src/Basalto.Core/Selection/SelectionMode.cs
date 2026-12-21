namespace Basalto.Core.Selection;

/// <summary>
/// Selection behavior of a list, combo box or data grid.
/// </summary>
public enum SelectionMode
{
    /// <summary>Items can be focused but not selected.</summary>
    None,

    /// <summary>At most one item can be selected at a time.</summary>
    Single,

    /// <summary>Any number of items can be selected using toggle and range extension intents.</summary>
    Multiple,
}
