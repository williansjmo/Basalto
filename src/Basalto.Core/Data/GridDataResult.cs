namespace Basalto.Core.Data;

/// <summary>
/// Result of a paged data request.
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public sealed record GridDataResult<TItem>
{
    /// <summary>Gets the items of the requested page.</summary>
    public required IReadOnlyList<TItem> Items { get; init; }

    /// <summary>
    /// Gets the optional total number of rows across all pages. When <see langword="null"/>,
    /// <see cref="GridDataEngine{TItem}"/> estimates the total from the current page
    /// (a full page implies at least one additional row).
    /// </summary>
    public int? TotalCount { get; init; }
}
