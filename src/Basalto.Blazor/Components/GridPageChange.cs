namespace Basalto.Blazor.Components;

/// <summary>
/// Snapshot of the page state delivered when a <see cref="DataGrid{TItem}"/> changes page or page size.
/// </summary>
public sealed record GridPageChange
{
    /// <summary>Gets the zero-based current page index after the change.</summary>
    public int PageIndex { get; init; }

    /// <summary>Gets the number of rows per page after the change.</summary>
    public int PageSize { get; init; }

    /// <summary>Gets the total number of rows known to the grid, or <see langword="null"/> when unknown.</summary>
    public int? TotalCount { get; init; }
}
