namespace Basalto.Core.Data;

/// <summary>
/// Immutable request sent to an <see cref="IGridDataProvider{TItem}"/> for one page of data.
/// </summary>
public sealed record GridDataRequest
{
    /// <summary>Gets the zero-based page index. Defaults to 0 (first page).</summary>
    public int PageIndex { get; init; }

    /// <summary>Gets the requested page size. Defaults to 25.</summary>
    public int PageSize { get; init; } = PaginationState.DefaultPageSize;

    /// <summary>
    /// Gets the ordered sort descriptors (primary sort first). Empty means provider-defined natural order.
    /// </summary>
    public IReadOnlyList<SortDescriptor> SortDescriptors { get; init; } = [];

    /// <summary>
    /// Gets the ordered filter descriptors (primary filter first). Empty means no filtering.
    /// </summary>
    public IReadOnlyList<FilterDescriptor> FilterDescriptors { get; init; } = [];

    /// <summary>
    /// Validates that page index and page size are usable.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <see cref="PageIndex"/> is negative or <see cref="PageSize"/> is not positive.</exception>
    public void Validate()
    {
        if (PageIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PageIndex), PageIndex, "PageIndex must be zero or greater.");
        }

        if (PageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PageSize), PageSize, "PageSize must be greater than zero.");
        }
    }
}
