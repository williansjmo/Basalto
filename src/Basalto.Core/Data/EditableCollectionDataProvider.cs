using Basalto.Core.Validation;

namespace Basalto.Core.Data;

/// <summary>
/// In-memory <see cref="IGridDataProvider{TItem}"/> that supports cell editing.
/// Rows are stored in a mutable list; cell values are updated through
/// <see cref="SetCellValue{TValue}"/>. Supports pagination, sorting (when a
/// <see cref="SortComparer{TItem}"/> is supplied) and cell editing.
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public sealed class EditableCollectionDataProvider<TItem> : IGridDataProvider<TItem>, IGridDataEditor<TItem, object?>
{
    private readonly List<TItem> _items;
    private readonly SortComparer<TItem>? _sortComparer;
    private readonly Dictionary<(int RowIndex, string ColumnKey), object?> _edits = [];
    private readonly Dictionary<(int RowIndex, string ColumnKey), object?> _originalEdits = [];

    /// <summary>
    /// Initializes a provider over a mutable list of items.
    /// </summary>
    /// <param name="items">Rows to expose. The sequence is copied into a mutable list.</param>
    /// <param name="sortComparer">Optional comparer used when a request contains sort descriptors.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="items"/> is null.</exception>
    public EditableCollectionDataProvider(IEnumerable<TItem> items, SortComparer<TItem>? sortComparer = null)
    {
        ArgumentNullException.ThrowIfNull(items);
        _items = items.ToList();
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

    /// <summary>
    /// Sets the value of a cell in the underlying item list. The row index is relative to the current
    /// (unsorted, unfiltered) item order. The column key identifies which property/field to update.
    /// </summary>
    /// <typeparam name="TValue">Type of the cell value.</typeparam>
    /// <param name="rowIndex">Zero-based row index in the item list.</param>
    /// <param name="columnKey">Column key identifying the property to update.</param>
    /// <param name="value">New cell value.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="rowIndex"/> is out of range.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="columnKey"/> is empty or the item type has no matching property.</exception>
    public void SetCellValue<TValue>(int rowIndex, string columnKey, TValue value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rowIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(rowIndex, _items.Count);

        if (string.IsNullOrWhiteSpace(columnKey))
        {
            throw new ArgumentException("Column key must be non-empty.", nameof(columnKey));
        }

        TItem item = _items[rowIndex];
        ArgumentNullException.ThrowIfNull(item);

        var property = item.GetType().GetProperty(columnKey);
        if (property is null || !property.CanWrite)
        {
            throw new ArgumentException(
                $"Item type '{item.GetType().Name}' has no writable property '{columnKey}'.",
                nameof(columnKey));
        }

        if (!_originalEdits.ContainsKey((rowIndex, columnKey)))
        {
            _originalEdits[(rowIndex, columnKey)] = property.GetValue(item);
        }

        property.SetValue(item, value);
        _edits[(rowIndex, columnKey)] = value;
    }

    /// <summary>
    /// Gets the current value of a cell, or <see langword="null"/> if no explicit edit has been applied.
    /// </summary>
    /// <param name="rowIndex">Zero-based row index in the item list.</param>
    /// <param name="columnKey">Column key identifying the property.</param>
    /// <returns>The current cell value, or <see langword="null"/> when no edit has been applied.</returns>
    public object? GetCellValue(int rowIndex, string columnKey)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rowIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(rowIndex, _items.Count);

        if (string.IsNullOrWhiteSpace(columnKey))
        {
            throw new ArgumentException("Column key must be non-empty.", nameof(columnKey));
        }

        if (_edits.TryGetValue((rowIndex, columnKey), out object? value))
        {
            return value;
        }

        TItem item = _items[rowIndex];
        ArgumentNullException.ThrowIfNull(item);

        var property = item.GetType().GetProperty(columnKey);
        return property is null ? null : property.GetValue(item);
    }

    /// <summary>
    /// Gets the item at the specified row index.
    /// </summary>
    /// <param name="rowIndex">Zero-based row index in the item list.</param>
    /// <returns>The item at the specified index.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="rowIndex"/> is out of range.</exception>
    public TItem GetItem(int rowIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rowIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(rowIndex, _items.Count);
        TItem item = _items[rowIndex];
        ArgumentNullException.ThrowIfNull(item);
        return item;
    }

    /// <summary>
    /// Clears all explicit cell edits, restoring values from the underlying items.
    /// </summary>
    public void ClearEdits()
    {
        foreach (var ((rowIndex, columnKey), originalValue) in _originalEdits)
        {
            TItem item = _items[rowIndex];
            ArgumentNullException.ThrowIfNull(item);

            var property = item.GetType().GetProperty(columnKey);
            if (property is not null && property.CanWrite)
            {
                property.SetValue(item, originalValue);
            }
        }

        _edits.Clear();
        _originalEdits.Clear();
    }

    /// <summary>
    /// Returns a read-only view of all explicit cell edits applied so far.
    /// </summary>
    public IReadOnlyDictionary<(int RowIndex, string ColumnKey), object?> Edits => _edits;

    #region IGridDataEditor<TItem, object?> implementation

    /// <inheritdoc />
    public DataGridCellEditContext<TItem, object?> BeginEdit(DataGridCellEditContext<TItem, object?> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(context.CurrentItem);

        TItem currentItem = context.CurrentItem;
        var property = currentItem.GetType().GetProperty(context.ColumnKey);

        object? currentValue = property is null
            ? null
            : property.GetValue(currentItem);

        return new DataGridCellEditContext<TItem, object?>
        {
            RowIndex = context.RowIndex,
            ColumnIndex = context.ColumnIndex,
            ColumnKey = context.ColumnKey,
            CurrentItem = currentItem,
            CurrentValue = currentValue,
            ProposedValue = currentValue,
            State = CellEditState.Editing,
            Errors = [],
        };
    }

    /// <inheritdoc />
    public CellEditResult CommitEdit(DataGridCellEditContext<TItem, object?> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(context.CurrentItem);

        if (context.State != CellEditState.Editing)
        {
            return CellEditResult.Cancelled;
        }

        var errors = Validate(context);
        if (errors.Count > 0)
        {
            return CellEditResult.ValidationError;
        }

        var property = context.CurrentItem.GetType().GetProperty(context.ColumnKey);
        if (property is null || !property.CanWrite)
        {
            return CellEditResult.ValidationError;
        }

        property.SetValue(context.CurrentItem, context.ProposedValue);
        _edits[(context.RowIndex, context.ColumnKey)] = context.ProposedValue;

        return CellEditResult.Committed;
    }

    /// <inheritdoc />
    public DataGridCellEditContext<TItem, object?> CancelEdit(DataGridCellEditContext<TItem, object?> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(context.CurrentItem);

        return new DataGridCellEditContext<TItem, object?>
        {
            RowIndex = context.RowIndex,
            ColumnIndex = context.ColumnIndex,
            ColumnKey = context.ColumnKey,
            CurrentItem = context.CurrentItem,
            CurrentValue = context.CurrentValue,
            ProposedValue = context.CurrentValue,
            State = CellEditState.Cancelled,
            Errors = [],
        };
    }

    /// <inheritdoc />
    public IReadOnlyList<ValidationError> Validate(DataGridCellEditContext<TItem, object?> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(context.CurrentItem);

        var errors = new List<ValidationError>();

        if (context.ColumnKey is { Length: > 0 })
        {
            var property = context.CurrentItem.GetType().GetProperty(context.ColumnKey);
            if (property is null)
            {
                errors.Add(new ValidationError(
                    context.ColumnKey,
                    $"Property '{context.ColumnKey}' not found on item type '{context.CurrentItem.GetType().Name}'.",
                    null));
                return errors;
            }

            if (context.ProposedValue is not null && property.PropertyType != typeof(object)
                && !property.PropertyType.IsInstanceOfType(context.ProposedValue)
                && !property.PropertyType.IsAssignableFrom(context.ProposedValue.GetType()))
            {
                // Try a simple conversion for common types (string -> int, decimal, etc.)
                try
                {
                    var converted = Convert.ChangeType(context.ProposedValue, property.PropertyType);
                    context.ProposedValue = converted;
                }
                catch
                {
                    errors.Add(new ValidationError(
                        context.ColumnKey,
                        $"Value cannot be converted to type '{property.PropertyType.Name}'.",
                        null));
                }
            }
        }

        return errors;
    }

    #endregion
}
