namespace Basalto.Core.Selection;

/// <summary>
/// Headless selection state for a linear sequence of items (grid rows or cells, list and combo box options):
/// selection mode, selected indices, active (roving focus) index and range anchor.
/// </summary>
/// <remarks>
/// <para>
/// The model is intended for the UI thread of a control and is not thread-safe. Indices are zero-based and
/// validated against <see cref="ItemCount"/>. Hosts update <see cref="ItemCount"/> when the data source changes;
/// out-of-range state is clamped or removed automatically.
/// </para>
/// <para>
/// <see cref="SelectionMode.None"/> still tracks the active and anchor indices so keyboard focus can move
/// without selecting. <see cref="SelectionChanged"/> is raised once per public operation when the observable
/// state (mode, selection, active index or anchor) changes.
/// </para>
/// </remarks>
public sealed class SelectionModel
{
    private readonly SortedSet<int> _selected = [];
    private SelectionMode _mode;
    private int _itemCount;
    private int? _activeIndex;
    private int? _anchorIndex;

    /// <summary>
    /// Initializes a new selection model.
    /// </summary>
    /// <param name="mode">Selection mode. Defaults to <see cref="SelectionMode.Single"/>.</param>
    /// <param name="itemCount">Initial number of selectable items. Must be zero or greater.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="mode"/> is not defined or <paramref name="itemCount"/> is negative.</exception>
    public SelectionModel(SelectionMode mode = SelectionMode.Single, int itemCount = 0)
    {
        ValidateMode(mode, nameof(mode));
        ArgumentOutOfRangeException.ThrowIfNegative(itemCount);

        _mode = mode;
        _itemCount = itemCount;
    }

    /// <summary>
    /// Raised once after a public operation changes the selection mode, selected indices, active index or anchor.
    /// </summary>
    public event EventHandler<SelectionChangedEventArgs>? SelectionChanged;

    /// <summary>
    /// Gets or sets the selection mode. Switching to <see cref="SelectionMode.None"/> clears the selection and anchor.
    /// Switching from <see cref="SelectionMode.Multiple"/> to <see cref="SelectionMode.Single"/> keeps the active
    /// index when it is selected, otherwise the lowest selected index, and discards the rest.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not a defined <see cref="SelectionMode"/>.</exception>
    public SelectionMode Mode
    {
        get => _mode;
        set
        {
            ValidateMode(value, nameof(value));
            Mutate(() =>
            {
                _mode = value;
                if (value == SelectionMode.None)
                {
                    _selected.Clear();
                    _anchorIndex = null;
                }
                else if (value == SelectionMode.Single)
                {
                    if (_selected.Count > 1)
                    {
                        int keep = _activeIndex is int active && _selected.Contains(active)
                            ? active
                            : _selected.Min;
                        _selected.Clear();
                        _selected.Add(keep);
                        _anchorIndex = keep;
                    }
                    else if (_selected.Count == 1)
                    {
                        _anchorIndex = _selected.Min;
                    }
                    else
                    {
                        _anchorIndex = null;
                    }
                }
            });
        }
    }

    /// <summary>Gets the number of selectable items.</summary>
    public int ItemCount => _itemCount;

    /// <summary>Gets the number of selected indices.</summary>
    public int SelectedCount => _selected.Count;

    /// <summary>Gets a value indicating whether at least one index is selected.</summary>
    public bool HasSelection => _selected.Count != 0;

    /// <summary>Gets the selected indices in ascending order.</summary>
    public IReadOnlyList<int> SelectedIndices => Array.AsReadOnly(_selected.ToArray());

    /// <summary>Gets the current active (roving focus) index, or <see langword="null"/> when no item is active.</summary>
    public int? ActiveIndex => _activeIndex;

    /// <summary>Gets the anchor index used as the fixed end of range selection, or <see langword="null"/>.</summary>
    public int? AnchorIndex => _anchorIndex;

    /// <summary>
    /// Returns whether <paramref name="index"/> is currently selected.
    /// </summary>
    /// <param name="index">Zero-based item index. Out-of-range indices are not selected.</param>
    /// <returns><see langword="true"/> when the index is selected; otherwise <see langword="false"/>.</returns>
    public bool IsSelected(int index) => index >= 0 && _selected.Contains(index);

    /// <summary>
    /// Sets the number of selectable items, clamping <see cref="ActiveIndex"/> and <see cref="AnchorIndex"/> to the
    /// last item and removing selected indices that no longer exist. Passing zero clears everything.
    /// </summary>
    /// <param name="count">New number of items. Must be zero or greater.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative.</exception>
    public void SetItemCount(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        Mutate(() =>
        {
            _itemCount = count;
            if (count == 0)
            {
                _selected.Clear();
                _activeIndex = null;
                _anchorIndex = null;
                return;
            }

            _selected.RemoveWhere(index => index >= count);
            if (_activeIndex >= count)
            {
                _activeIndex = count - 1;
            }

            if (_anchorIndex >= count)
            {
                _anchorIndex = count - 1;
            }
        });
    }

    /// <summary>
    /// Applies a selection intent to <paramref name="index"/>.
    /// </summary>
    /// <param name="index">Zero-based target item index. Must be within <see cref="ItemCount"/>.</param>
    /// <param name="intent">Intent to apply.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="intent"/> is not defined or <paramref name="index"/> is outside 0..<see cref="ItemCount"/> - 1.
    /// </exception>
    /// <remarks>
    /// <para>
    /// In <see cref="SelectionMode.None"/> the active and anchor indices move to <paramref name="index"/> and the
    /// selection stays empty.
    /// </para>
    /// <para>
    /// In <see cref="SelectionMode.Single"/> every intent selects only <paramref name="index"/>.
    /// </para>
    /// <para>
    /// In <see cref="SelectionMode.Multiple"/>: <see cref="SelectionIntent.Replace"/> selects only the target;
    /// <see cref="SelectionIntent.Toggle"/> adds or removes the target and resets the anchor to it;
    /// <see cref="SelectionIntent.Extend"/> selects the inclusive range between the anchor (or the target when
    /// there is no anchor) and the target, keeping the anchor fixed and moving the active index to the target.
    /// </para>
    /// </remarks>
    public void Apply(int index, SelectionIntent intent)
    {
        ValidateIntent(intent, nameof(intent));
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        if (index >= _itemCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index),
                index,
                "Selection index is outside the current item count.");
        }

        Mutate(() =>
        {
            if (_mode == SelectionMode.None)
            {
                _activeIndex = index;
                _anchorIndex = index;
                return;
            }

            if (_mode == SelectionMode.Single)
            {
                _selected.Clear();
                _selected.Add(index);
                _activeIndex = index;
                _anchorIndex = index;
                return;
            }

            switch (intent)
            {
                case SelectionIntent.Replace:
                    _selected.Clear();
                    _selected.Add(index);
                    _activeIndex = index;
                    _anchorIndex = index;
                    break;

                case SelectionIntent.Toggle:
                    if (!_selected.Add(index))
                    {
                        _selected.Remove(index);
                    }

                    _activeIndex = index;
                    _anchorIndex = index;
                    break;

                case SelectionIntent.Extend:
                    int anchor = _anchorIndex ?? index;
                    int start = Math.Min(anchor, index);
                    int end = Math.Max(anchor, index);
                    _selected.Clear();
                    for (int i = start; i <= end; i++)
                    {
                        _selected.Add(i);
                    }

                    _activeIndex = index;
                    _anchorIndex = anchor;
                    break;
            }
        });
    }

    /// <summary>
    /// Selects every item when <see cref="Mode"/> is <see cref="SelectionMode.Multiple"/>.
    /// In <see cref="SelectionMode.Single"/> selects the active item (or the first item when none is active).
    /// Does nothing in <see cref="SelectionMode.None"/> or when there are no items.
    /// </summary>
    public void SelectAll()
    {
        Mutate(() =>
        {
            if (_itemCount == 0 || _mode == SelectionMode.None)
            {
                return;
            }

            if (_mode == SelectionMode.Single)
            {
                int index = _activeIndex ?? 0;
                _selected.Clear();
                _selected.Add(index);
                _activeIndex = index;
                _anchorIndex = index;
                return;
            }

            for (int i = 0; i < _itemCount; i++)
            {
                _selected.Add(i);
            }

            _activeIndex ??= 0;
            _anchorIndex = _activeIndex;
        });
    }

    /// <summary>
    /// Clears the selected indices and the range anchor while keeping the active index (focus position).
    /// </summary>
    public void ClearSelection() => Mutate(() =>
    {
        _selected.Clear();
        _anchorIndex = null;
    });

    /// <summary>
    /// Clears the selection, the active index and the anchor while keeping <see cref="ItemCount"/> and <see cref="Mode"/>.
    /// </summary>
    public void Reset() => Mutate(() =>
    {
        _selected.Clear();
        _activeIndex = null;
        _anchorIndex = null;
    });

    private static void ValidateMode(SelectionMode mode, string paramName)
    {
        if (mode is not (SelectionMode.None or SelectionMode.Single or SelectionMode.Multiple))
        {
            throw new ArgumentOutOfRangeException(paramName, mode, "Unknown selection mode.");
        }
    }

    private static void ValidateIntent(SelectionIntent intent, string paramName)
    {
        if (intent is not (SelectionIntent.Replace or SelectionIntent.Toggle or SelectionIntent.Extend))
        {
            throw new ArgumentOutOfRangeException(paramName, intent, "Unknown selection intent.");
        }
    }

    private void Mutate(Action mutation)
    {
        Snapshot before = Capture();
        mutation();
        Snapshot after = Capture();
        if (!before.Equals(after))
        {
            var args = new SelectionChangedEventArgs(
                Array.AsReadOnly(_selected.ToArray()),
                _activeIndex,
                _anchorIndex,
                _mode);
            SelectionChanged?.Invoke(this, args);
        }
    }

    private Snapshot Capture() =>
        new(
            _mode,
            _selected.Count,
            _selected.Count == 0 ? null : _selected.Min,
            _selected.Count == 0 ? null : _selected.Max,
            _activeIndex,
            _anchorIndex);

    private readonly record struct Snapshot(
        SelectionMode Mode,
        int SelectedCount,
        int? MinSelected,
        int? MaxSelected,
        int? ActiveIndex,
        int? AnchorIndex);
}
