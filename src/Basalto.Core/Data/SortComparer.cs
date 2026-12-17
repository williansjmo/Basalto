namespace Basalto.Core.Data;

/// <summary>
/// Builds stable, multi-column comparers for in-memory row collections.
/// Register one typed key selector per sortable column key and bind it to a list of <see cref="SortDescriptor"/> values.
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public sealed class SortComparer<TItem>
{
    private readonly Dictionary<string, IKeyComparer> _keys = new(StringComparer.Ordinal);

    /// <summary>
    /// Registers (or replaces) the key selector and comparer for a column key.
    /// </summary>
    /// <typeparam name="TKey">Key type returned by <paramref name="keySelector"/>.</typeparam>
    /// <param name="key">Column key matched against <see cref="SortDescriptor.Key"/> (ordinal comparison).</param>
    /// <param name="keySelector">Selector that extracts the sort key from a row.</param>
    /// <param name="comparer">Comparer for non-null keys; defaults to <see cref="Comparer{T}.Default"/>.</param>
    /// <returns>This instance, to allow fluent registration.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="key"/> is null, empty or whitespace.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="keySelector"/> is null.</exception>
    public SortComparer<TItem> AddKey<TKey>(
        string key,
        Func<TItem, TKey> keySelector,
        IComparer<TKey>? comparer = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(keySelector);

        _keys[key] = new KeyComparer<TKey>(keySelector, comparer ?? Comparer<TKey>.Default);
        return this;
    }

    /// <summary>
    /// Binds the registered key selectors to an ordered list of sort descriptors.
    /// The returned comparer snapshots both the descriptors and the registered keys.
    /// </summary>
    /// <param name="descriptors">Sort descriptors, primary first. An empty list compares all rows as equal.</param>
    /// <returns>A comparer that applies the descriptors in order.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="descriptors"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="descriptors"/> contains a null entry.</exception>
    /// <exception cref="InvalidOperationException">Thrown when a descriptor references a key that has not been registered.</exception>
    public IComparer<TItem> For(IReadOnlyList<SortDescriptor> descriptors)
    {
        ArgumentNullException.ThrowIfNull(descriptors);

        var descriptorCopy = new SortDescriptor[descriptors.Count];
        var keyComparers = new IKeyComparer[descriptors.Count];

        for (int i = 0; i < descriptors.Count; i++)
        {
            SortDescriptor? descriptor = descriptors[i];
            if (descriptor is null)
            {
                throw new ArgumentException("Sort descriptors cannot contain null entries.", nameof(descriptors));
            }

            if (!_keys.TryGetValue(descriptor.Key, out IKeyComparer? keyComparer))
            {
                throw new InvalidOperationException(
                    $"No sort key selector has been registered for column '{descriptor.Key}'.");
            }

            descriptorCopy[i] = descriptor;
            keyComparers[i] = keyComparer;
        }

        return new BoundComparer(descriptorCopy, keyComparers);
    }

    /// <summary>
    /// Returns a stable, sorted snapshot of <paramref name="items"/> using the supplied descriptors.
    /// Rows with equal sort keys keep their original relative order.
    /// </summary>
    /// <param name="items">Source rows.</param>
    /// <param name="descriptors">Sort descriptors, primary first.</param>
    /// <returns>A read-only sorted snapshot; when no descriptors are supplied, a snapshot in source order.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="items"/> or <paramref name="descriptors"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when a descriptor references a key that has not been registered.</exception>
    public IReadOnlyList<TItem> Sort(IEnumerable<TItem> items, IReadOnlyList<SortDescriptor> descriptors)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(descriptors);

        TItem[] snapshot = items.ToArray();

        if (descriptors.Count == 0)
        {
            return Array.AsReadOnly(snapshot);
        }

        IComparer<TItem> comparer = For(descriptors);
        TItem[] sorted = snapshot.OrderBy(item => item, comparer).ToArray();
        return Array.AsReadOnly(sorted);
    }

    private interface IKeyComparer
    {
        int Compare(TItem left, TItem right, SortDescriptor descriptor);
    }

    private sealed class KeyComparer<TKey>(
        Func<TItem, TKey> keySelector,
        IComparer<TKey> comparer) : IKeyComparer
    {
        public int Compare(TItem left, TItem right, SortDescriptor descriptor)
        {
            TKey leftValue = keySelector(left);
            TKey rightValue = keySelector(right);

            bool leftIsNull = leftValue is null;
            bool rightIsNull = rightValue is null;

            if (leftIsNull || rightIsNull)
            {
                if (leftIsNull && rightIsNull)
                {
                    return 0;
                }

                int nullComparison = leftIsNull ? -1 : 1;
                return descriptor.NullOrder == NullOrder.First ? nullComparison : -nullComparison;
            }

            int result = Math.Sign(comparer.Compare(leftValue, rightValue));
            return descriptor.Direction == SortDirection.Descending ? -result : result;
        }
    }

    private sealed class BoundComparer(
        SortDescriptor[] descriptors,
        IKeyComparer[] keyComparers) : IComparer<TItem>
    {
        public int Compare(TItem? x, TItem? y)
        {
            if (ReferenceEquals(x, y))
            {
                return 0;
            }

            if (x is null)
            {
                return -1;
            }

            if (y is null)
            {
                return 1;
            }

            for (int i = 0; i < descriptors.Length; i++)
            {
                int result = keyComparers[i].Compare(x, y, descriptors[i]);
                if (result != 0)
                {
                    return result;
                }
            }

            return 0;
        }
    }
}
