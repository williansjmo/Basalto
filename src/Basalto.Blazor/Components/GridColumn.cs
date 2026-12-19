using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Components;

/// <summary>
/// Describes one read-only column of a <see cref="DataGrid{TItem}"/>.
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public sealed class GridColumn<TItem>
{
    /// <summary>Gets the non-empty unique key used for sorting descriptors and query strings.</summary>
    public required string Key { get; init; }

    /// <summary>Gets the non-empty header text announced for the column.</summary>
    public required string Header { get; init; }

    /// <summary>
    /// Gets the selector that produces the plain text of a cell. It is used for TSV clipboard output
    /// and, when <see cref="CellTemplate"/> is not set, as the visible cell content.
    /// </summary>
    public required Func<TItem, string?> TextSelector { get; init; }

    /// <summary>
    /// Gets an optional typed sort key selector used by the built-in comparer when no
    /// <see cref="DataGrid{TItem}.SortComparer"/> is supplied. When omitted, <see cref="TextSelector"/> is sorted as text.
    /// </summary>
    public Func<TItem, object?>? SortKeySelector { get; init; }

    /// <summary>Gets an optional template used to render the cell content instead of <see cref="TextSelector"/>.</summary>
    public RenderFragment<TItem>? CellTemplate { get; init; }

    /// <summary>Gets a value indicating whether the column can be sorted from its header. Defaults to <see langword="true"/>.</summary>
    public bool Sortable { get; init; } = true;

    /// <summary>Gets the horizontal alignment of the header and cells. Defaults to <see cref="GridColumnAlignment.Start"/>.</summary>
    public GridColumnAlignment Alignment { get; init; } = GridColumnAlignment.Start;
}
