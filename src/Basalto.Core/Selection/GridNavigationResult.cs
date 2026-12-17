namespace Basalto.Core.Selection;

/// <summary>
/// Outcome of a grid keyboard navigation key press.
/// </summary>
/// <param name="Target">Target cell, or <see langword="null"/> when the grid has no cells.</param>
/// <param name="SelectionIntent">Selection intent implied by the key and modifiers.</param>
/// <param name="Handled">
/// <see langword="true"/> when focus and selection should move to <paramref name="Target"/> within the grid;
/// <see langword="false"/> when the grid is empty or when Tab/Shift+Tab is pressed at the first or last cell
/// and the host should move focus out of the grid.
/// </param>
public readonly record struct GridNavigationResult(
    GridCell? Target,
    SelectionIntent SelectionIntent,
    bool Handled);
