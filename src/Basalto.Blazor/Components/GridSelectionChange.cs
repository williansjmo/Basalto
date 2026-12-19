using Basalto.Core.Selection;

namespace Basalto.Blazor.Components;

/// <summary>
/// Snapshot of the selection of a <see cref="DataGrid{TItem}"/> delivered to
/// <see cref="DataGrid{TItem}.SelectionChanged"/>.
/// </summary>
public sealed record GridSelectionChange
{
    /// <summary>
    /// Gets the selected row indexes in the current page, in ascending order. In cell selection this list
    /// contains the distinct rows that own at least one selected cell.
    /// </summary>
    public IReadOnlyList<int> RowIndices { get; init; } = [];

    /// <summary>Gets the selected cells in row-major order when cell selection is used; otherwise empty.</summary>
    public IReadOnlyList<GridCell> Cells { get; init; } = [];

    /// <summary>Gets the active (roving focus) cell, or <see langword="null"/> when the grid has no rows or columns.</summary>
    public GridCell? ActiveCell { get; init; }
}
