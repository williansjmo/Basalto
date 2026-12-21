namespace Basalto.Blazor.Components;

/// <summary>
/// Unit selected by pointer and keyboard interaction in a <see cref="DataGrid{TItem}"/>.
/// </summary>
public enum GridSelectionUnit
{
    /// <summary>Selects whole rows; the active cell only tracks keyboard focus.</summary>
    Row,

    /// <summary>Selects individual cells identified by row and column indexes.</summary>
    Cell,
}
