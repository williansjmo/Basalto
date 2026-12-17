namespace Basalto.Core.Data;

/// <summary>
/// Immutable, normalized pagination state: zero-based page index, page size, optional total count
/// and the sequence of visible page links (with ellipsis markers).
/// </summary>
/// <remarks>
/// When <see cref="TotalCount"/> is known, an out-of-range page index is clamped to the last page.
/// Page indexes are zero-based in the core; <see cref="GridQueryString"/> converts them to
/// one-based values for URLs.
/// </remarks>
public sealed record PaginationState
{
    /// <summary>Default number of rows per page.</summary>
    public const int DefaultPageSize = 25;

    /// <summary>Default maximum number of entries (page links plus ellipsis markers) in <see cref="VisiblePages"/>.</summary>
    public const int DefaultMaxVisiblePages = 7;

    /// <summary>Minimum value accepted for <see cref="MaxVisiblePages"/>.</summary>
    public const int MinimumMaxVisiblePages = 5;

    /// <summary>
    /// Initializes a normalized pagination state.
    /// </summary>
    /// <param name="pageIndex">Zero-based page index. Clamped to the last page when <paramref name="totalCount"/> is known.</param>
    /// <param name="pageSize">Number of rows per page. Must be greater than zero.</param>
    /// <param name="totalCount">Total number of rows, or <see langword="null"/> when unknown. Must be zero or greater.</param>
    /// <param name="maxVisiblePages">Maximum number of entries in <see cref="VisiblePages"/>. Must be at least <see cref="MinimumMaxVisiblePages"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="pageIndex"/> is negative, <paramref name="pageSize"/> is not positive, <paramref name="totalCount"/> is negative or <paramref name="maxVisiblePages"/> is below <see cref="MinimumMaxVisiblePages"/>.</exception>
    public PaginationState(
        int pageIndex = 0,
        int pageSize = DefaultPageSize,
        int? totalCount = null,
        int maxVisiblePages = DefaultMaxVisiblePages)
    {
        if (pageIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pageIndex), pageIndex, "Page index must be zero or greater.");
        }

        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), pageSize, "Page size must be greater than zero.");
        }

        if (totalCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalCount), totalCount, "Total count cannot be negative.");
        }

        if (maxVisiblePages < MinimumMaxVisiblePages)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxVisiblePages),
                maxVisiblePages,
                $"At least {MinimumMaxVisiblePages} visible page entries are required.");
        }

        PageSize = pageSize;
        TotalCount = totalCount;
        MaxVisiblePages = maxVisiblePages;

        int lastPageIndex = totalCount is int total
            ? ComputePageCount(total, pageSize) - 1
            : int.MaxValue;
        PageIndex = Math.Min(pageIndex, lastPageIndex);
    }

    /// <summary>Gets the zero-based current page index.</summary>
    public int PageIndex { get; }

    /// <summary>Gets the number of rows per page.</summary>
    public int PageSize { get; }

    /// <summary>Gets the total number of rows, or <see langword="null"/> when the provider did not report it.</summary>
    public int? TotalCount { get; }

    /// <summary>Gets the maximum number of entries (page links plus ellipsis markers) in <see cref="VisiblePages"/>.</summary>
    public int MaxVisiblePages { get; }

    /// <summary>
    /// Gets the total number of pages, or <see langword="null"/> when <see cref="TotalCount"/> is unknown.
    /// An empty data set still has one page (page 0).
    /// </summary>
    public int? PageCount => TotalCount is int total ? ComputePageCount(total, PageSize) : null;

    /// <summary>Gets the zero-based index of the last page, or <see langword="null"/> when <see cref="TotalCount"/> is unknown.</summary>
    public int? LastPageIndex => PageCount - 1;

    /// <summary>Gets a value indicating whether the total number of rows is known.</summary>
    public bool HasKnownTotalCount => TotalCount.HasValue;

    /// <summary>Gets a value indicating whether there is a previous page.</summary>
    public bool CanGoPrevious => PageIndex > 0;

    /// <summary>
    /// Gets a value indicating whether there is a next page. Always <see langword="false"/> when <see cref="TotalCount"/> is unknown.
    /// </summary>
    public bool CanGoNext => PageCount is int count && PageIndex < count - 1;

    /// <summary>Gets the number of rows that precede the current page (<see cref="PageIndex"/> multiplied by <see cref="PageSize"/>).</summary>
    public long SkipCount => (long)PageIndex * PageSize;

    /// <summary>
    /// Gets the one-based number of the first row on the current page, or 0 when the data set is empty
    /// or <see cref="TotalCount"/> is unknown.
    /// </summary>
    public int FirstItemNumber
    {
        get
        {
            if (TotalCount is not int total || total == 0)
            {
                return 0;
            }

            return (int)Math.Min((long)PageIndex * PageSize + 1, total);
        }
    }

    /// <summary>
    /// Gets the one-based number of the last row on the current page, or 0 when the data set is empty
    /// or <see cref="TotalCount"/> is unknown.
    /// </summary>
    public int LastItemNumber
    {
        get
        {
            if (TotalCount is not int total || total == 0)
            {
                return 0;
            }

            long last = (long)PageIndex * PageSize + PageSize;
            return (int)Math.Min(last, total);
        }
    }

    /// <summary>
    /// Gets the visible page indexes in ascending order. A <see langword="null"/> entry is an ellipsis gap.
    /// Empty when <see cref="TotalCount"/> is unknown.
    /// </summary>
    public IReadOnlyList<int?> VisiblePages => BuildVisiblePages();

    /// <summary>
    /// Returns a state positioned at <paramref name="pageIndex"/>. Negative values are clamped to 0 and,
    /// when the total count is known, values beyond the last page are clamped to the last page.
    /// </summary>
    /// <param name="pageIndex">Requested zero-based page index.</param>
    /// <returns>A normalized state with the same page size, total count and visible-page limit.</returns>
    public PaginationState GoToPage(int pageIndex) =>
        new(Math.Max(0, pageIndex), PageSize, TotalCount, MaxVisiblePages);

    /// <summary>Returns a state for the next page, clamped to the last page when the total is known.</summary>
    /// <returns>A normalized state positioned on the next page (or the same page when already on the last one).</returns>
    public PaginationState NextPage() =>
        PageIndex == int.MaxValue
            ? this
            : new(PageIndex + 1, PageSize, TotalCount, MaxVisiblePages);

    /// <summary>Returns a state for the previous page, clamped to page 0.</summary>
    /// <returns>A normalized state positioned on the previous page (or the same page when already on page 0).</returns>
    public PaginationState PreviousPage() => GoToPage(PageIndex - 1);

    /// <summary>
    /// Returns a state with a new total count. The current page index is clamped to the last page if needed.
    /// </summary>
    /// <param name="totalCount">New total number of rows, or <see langword="null"/> when unknown.</param>
    /// <returns>A normalized state with the new total count.</returns>
    public PaginationState WithTotalCount(int? totalCount) =>
        new(PageIndex, PageSize, totalCount, MaxVisiblePages);

    /// <summary>
    /// Returns a state with a new page size. By default the page index resets to 0.
    /// </summary>
    /// <param name="pageSize">New number of rows per page. Must be greater than zero.</param>
    /// <param name="resetToFirstPage"><see langword="true"/> to reset to page 0; <see langword="false"/> to preserve the current page (clamped if needed).</param>
    /// <returns>A normalized state with the new page size.</returns>
    public PaginationState WithPageSize(int pageSize, bool resetToFirstPage = true) =>
        new(resetToFirstPage ? 0 : PageIndex, pageSize, TotalCount, MaxVisiblePages);

    private static int ComputePageCount(int totalCount, int pageSize) =>
        totalCount == 0 ? 1 : ((totalCount - 1) / pageSize) + 1;

    private IReadOnlyList<int?> BuildVisiblePages()
    {
        if (PageCount is not int pageCount)
        {
            return [];
        }

        if (pageCount <= MaxVisiblePages)
        {
            var all = new int?[pageCount];
            for (int i = 0; i < pageCount; i++)
            {
                all[i] = i;
            }

            return Array.AsReadOnly(all);
        }

        var items = new List<int?>(MaxVisiblePages);
        int inner = MaxVisiblePages - 2;

        if (PageIndex < inner)
        {
            for (int i = 0; i < inner; i++)
            {
                items.Add(i);
            }

            items.Add(null);
            items.Add(pageCount - 1);
        }
        else if (PageIndex > pageCount - inner)
        {
            items.Add(0);
            items.Add(null);
            for (int i = pageCount - inner; i < pageCount; i++)
            {
                items.Add(i);
            }
        }
        else
        {
            int middleSlots = inner - 2;
            int start = PageIndex - ((middleSlots - 1) / 2);
            items.Add(0);
            items.Add(null);
            for (int i = 0; i < middleSlots; i++)
            {
                items.Add(start + i);
            }

            // Avoid hiding a single page behind an ellipsis; only add it when the gap has two or more pages.
            items.Add(start + middleSlots == pageCount - 2 ? pageCount - 2 : null);
            items.Add(pageCount - 1);
        }

        return Array.AsReadOnly(items.ToArray());
    }
}
