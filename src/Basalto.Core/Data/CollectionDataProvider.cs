namespace Basalto.Core.Data;

/// <summary>
/// In-memory <see cref="IGridDataProvider{TItem}"/> over a fixed snapshot of rows.
/// Supports pagination and, when a <see cref="SortComparer{TItem}"/> is supplied, multi-column sorting.
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public sealed class CollectionDataProvider<TItem> : IGridDataProvider<TItem>
{
    private readonly IReadOnlyList<TItem> _items;
    private readonly SortComparer<TItem>? _sortComparer;

    /// <summary>
    /// Initializes a provider over a snapshot of <paramref name="items"/>.
    /// Later changes to the source collection do not affect this provider; create a new instance or use a remote provider to refresh.
    /// </summary>
    /// <param name="items">Rows to expose. The sequence is copied.</param>
    /// <param name="sortComparer">Optional key selector registry used when a request contains sort descriptors.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="items"/> is null.</exception>
    public CollectionDataProvider(IEnumerable<TItem> items, SortComparer<TItem>? sortComparer = null)
    {
        ArgumentNullException.ThrowIfNull(items);
        _items = Array.AsReadOnly(items.ToArray());
        _sortComparer = sortComparer;
    }

    /// <summary>Gets the number of rows in the snapshot.</summary>
    public int Count => _items.Count;

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the request contains sort descriptors and no <see cref="SortComparer{TItem}"/> was supplied.</exception>
    public ValueTask<GridDataResult<TItem>> GetPageAsync(
        GridDataRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Validate();
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<TItem> ordered;
        if (request.SortDescriptors.Count == 0)
        {
            ordered = _items;
        }
        else
        {
            if (_sortComparer is null)
            {
                throw new InvalidOperationException(
                    "The request contains sort descriptors but no SortComparer was supplied to the collection provider.");
            }

            ordered = _sortComparer.Sort(_items, request.SortDescriptors);
        }

        long skip = (long)request.PageIndex * request.PageSize;
        TItem[] pageItems;

        if (skip >= ordered.Count)
        {
            pageItems = [];
        }
        else
        {
            int start = (int)skip;
            int count = Math.Min(request.PageSize, ordered.Count - start);
            pageItems = new TItem[count];
            for (int i = 0; i < count; i++)
            {
                pageItems[i] = ordered[start + i];
            }
        }

        var result = new GridDataResult<TItem>
        {
            Items = Array.AsReadOnly(pageItems),
            TotalCount = ordered.Count,
        };

        return ValueTask.FromResult(result);
    }
}
