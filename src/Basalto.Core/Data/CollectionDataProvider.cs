using System.Globalization;
using System.Reflection;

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

        IReadOnlyList<TItem> filtered = ApplyFilters(_items, request.FilterDescriptors);
        IReadOnlyList<TItem> ordered;
        if (request.SortDescriptors.Count == 0)
        {
            ordered = filtered;
        }
        else
        {
            if (_sortComparer is null)
            {
                throw new InvalidOperationException(
                    "The request contains sort descriptors but no SortComparer was supplied to the collection provider.");
            }

            ordered = _sortComparer.Sort(filtered, request.SortDescriptors);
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

    private static IReadOnlyList<TItem> ApplyFilters(
        IReadOnlyList<TItem> items,
        IReadOnlyList<FilterDescriptor> filters)
    {
        if (filters.Count == 0)
        {
            return items;
        }

        var result = new List<TItem>(items.Count);
        foreach (TItem item in items)
        {
            if (MatchesAllFilters(item, filters))
            {
                result.Add(item);
            }
        }
        return result;
    }

    private static bool MatchesAllFilters(TItem item, IReadOnlyList<FilterDescriptor> filters)
    {
        if (item is null)
        {
            return false;
        }

        foreach (FilterDescriptor filter in filters)
        {
            if (!MatchesFilter(item, filter))
            {
                return false;
            }
        }
        return true;
    }

    private static bool MatchesFilter(TItem item, FilterDescriptor filter)
    {
        if (item is null)
        {
            return false;
        }

        if (filter.IsGlobal)
        {
            return MatchesGlobalFilter(item, filter);
        }

        var property = item.GetType().GetProperty(filter.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (property is null)
        {
            return false;
        }

        object? cellValue = property.GetValue(item);
        return MatchesOperator(cellValue, filter.Operator, filter.Value);
    }

    private static bool MatchesGlobalFilter(TItem item, FilterDescriptor filter)
    {
        if (item is null)
        {
            return false;
        }

        if (filter.Value is null)
        {
            return true;
        }

        string? valueText = filter.Value.ToString();
        if (string.IsNullOrWhiteSpace(valueText))
        {
            return true;
        }

        string searchText = valueText!;

        foreach (PropertyInfo property in item.GetType().GetProperties(
                     BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.GetIndexParameters().Length > 0)
            {
                continue;
            }

            try
            {
                object? value = property.GetValue(item);
                if (value is not null && MatchesOperator(value, FilterOperator.Contains, searchText))
                {
                    return true;
                }
            }
            catch
            {
                // Ignore properties that cannot be read.
            }
        }

        return false;
    }

    private static bool MatchesOperator(object? cellValue, FilterOperator op, object? filterValue)
    {
        string? cellText = cellValue is null ? null : cellValue.ToString();
        string filterText = filterValue is null ? string.Empty : filterValue.ToString() ?? string.Empty;

        switch (op)
        {
            case FilterOperator.Equals:
                return Equals(cellValue, filterValue);

            case FilterOperator.NotEquals:
                return !Equals(cellValue, filterValue);

            case FilterOperator.GreaterThan:
                return CompareValues(cellValue, filterValue) > 0;

            case FilterOperator.LessThan:
                return CompareValues(cellValue, filterValue) < 0;

            case FilterOperator.Contains:
                return !string.IsNullOrEmpty(cellText)
                    && !string.IsNullOrEmpty(filterText)
                    && cellText.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;

            case FilterOperator.StartsWith:
                return !string.IsNullOrEmpty(cellText)
                    && !string.IsNullOrEmpty(filterText)
                    && cellText.StartsWith(filterText, StringComparison.OrdinalIgnoreCase);

            default:
                return false;
        }
    }

    private static int CompareValues(object? left, object? right)
    {
        if (left is null && right is null)
        {
            return 0;
        }

        if (left is null)
        {
            return -1;
        }

        if (right is null)
        {
            return 1;
        }

        if (left is IComparable comparable && left.GetType() == right.GetType())
        {
            return comparable.CompareTo(right);
        }

        return string.Compare(
            left.ToString() ?? string.Empty,
            right.ToString() ?? string.Empty,
            CultureInfo.InvariantCulture,
            CompareOptions.IgnoreCase);
    }
}
