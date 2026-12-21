namespace Basalto.Core.Selection;

/// <summary>
/// Event data raised by <see cref="SelectionModel.SelectionChanged"/> after selection state changes.
/// </summary>
public sealed class SelectionChangedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes the event data.
    /// </summary>
    /// <param name="selectedIndices">Selected indices in ascending order.</param>
    /// <param name="activeIndex">Current active (focused) index, or <see langword="null"/>.</param>
    /// <param name="anchorIndex">Anchor index used for range extension, or <see langword="null"/>.</param>
    /// <param name="mode">Selection mode in effect when the change occurred.</param>
    public SelectionChangedEventArgs(
        IReadOnlyList<int> selectedIndices,
        int? activeIndex,
        int? anchorIndex,
        SelectionMode mode)
    {
        SelectedIndices = selectedIndices;
        ActiveIndex = activeIndex;
        AnchorIndex = anchorIndex;
        Mode = mode;
    }

    /// <summary>Gets the selected indices in ascending order.</summary>
    public IReadOnlyList<int> SelectedIndices { get; }

    /// <summary>Gets the current active index (roving focus), or <see langword="null"/> when no item is active.</summary>
    public int? ActiveIndex { get; }

    /// <summary>Gets the anchor index used as the fixed end of range selection, or <see langword="null"/>.</summary>
    public int? AnchorIndex { get; }

    /// <summary>Gets the selection mode in effect when the change occurred.</summary>
    public SelectionMode Mode { get; }

    /// <summary>Gets the number of selected indices.</summary>
    public int SelectedCount => SelectedIndices.Count;

    /// <summary>Gets a value indicating whether at least one index is selected.</summary>
    public bool HasSelection => SelectedIndices.Count != 0;
}
