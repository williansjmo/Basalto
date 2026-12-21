namespace Basalto.Core.Selection;

/// <summary>
/// Pure keyboard navigation rules for a read-only data grid: arrow keys, Home/End (with Control for grid
/// extremes), PageUp/PageDown and Tab/Shift+Tab, plus Shift range-extension intent.
/// </summary>
/// <remarks>
/// The navigator is stateless and thread-safe. Results are expressed in grid coordinates and never wrap across
/// rows, except Tab/Shift+Tab which follow row-major reading order.
/// </remarks>
public static class GridKeyboardNavigator
{
    private const GridNavigationModifiers KnownModifiers =
        GridNavigationModifiers.Shift | GridNavigationModifiers.Control;

    /// <summary>
    /// Computes the effect of pressing a navigation key.
    /// </summary>
    /// <param name="current">Current active cell. Negative coordinates are rejected; coordinates beyond the grid bounds are clamped.</param>
    /// <param name="key">Navigation key pressed.</param>
    /// <param name="rowCount">Number of rows. Must be zero or greater.</param>
    /// <param name="columnCount">Number of columns. Must be zero or greater.</param>
    /// <param name="pageRowCount">Number of rows a PageUp/PageDown moves. Must be greater than zero.</param>
    /// <param name="modifiers">Modifier keys held. Defaults to <see cref="GridNavigationModifiers.None"/>.</param>
    /// <returns>
    /// The target cell, selection intent and handled flag. When <paramref name="rowCount"/> or
    /// <paramref name="columnCount"/> is zero the result has no target and is not handled.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="current"/> has a negative coordinate, a count is negative,
    /// <paramref name="pageRowCount"/> is not positive, <paramref name="key"/> is not defined or
    /// <paramref name="modifiers"/> contains unknown flags.
    /// </exception>
    public static GridNavigationResult Move(
        GridCell current,
        GridKey key,
        int rowCount,
        int columnCount,
        int pageRowCount,
        GridNavigationModifiers modifiers = GridNavigationModifiers.None)
    {
        if (current.Row < 0 || current.Column < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(current), current, "Cell coordinates must be zero or greater.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(rowCount);
        ArgumentOutOfRangeException.ThrowIfNegative(columnCount);
        if (pageRowCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pageRowCount), pageRowCount, "Page row count must be greater than zero.");
        }

        if (key is not (GridKey.Up
            or GridKey.Down
            or GridKey.Left
            or GridKey.Right
            or GridKey.Home
            or GridKey.End
            or GridKey.PageUp
            or GridKey.PageDown
            or GridKey.Tab))
        {
            throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown navigation key.");
        }

        if ((modifiers & ~KnownModifiers) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(modifiers), modifiers, "Unknown navigation modifiers.");
        }

        if (rowCount == 0 || columnCount == 0)
        {
            return new GridNavigationResult(null, SelectionIntent.Replace, false);
        }

        int row = Math.Min(current.Row, rowCount - 1);
        int column = Math.Min(current.Column, columnCount - 1);
        bool shift = (modifiers & GridNavigationModifiers.Shift) != 0;
        bool control = (modifiers & GridNavigationModifiers.Control) != 0;
        SelectionIntent intent = shift ? SelectionIntent.Extend : SelectionIntent.Replace;
        bool handled = true;

        switch (key)
        {
            case GridKey.Up:
                row = Math.Max(row - 1, 0);
                break;

            case GridKey.Down:
                row = Math.Min(row + 1, rowCount - 1);
                break;

            case GridKey.Left:
                column = Math.Max(column - 1, 0);
                break;

            case GridKey.Right:
                column = Math.Min(column + 1, columnCount - 1);
                break;

            case GridKey.Home:
                if (control)
                {
                    row = 0;
                }

                column = 0;
                break;

            case GridKey.End:
                if (control)
                {
                    row = rowCount - 1;
                }

                column = columnCount - 1;
                break;

            case GridKey.PageUp:
                row = Math.Max(row - pageRowCount, 0);
                break;

            case GridKey.PageDown:
                row = Math.Min(row + pageRowCount, rowCount - 1);
                break;

            case GridKey.Tab:
                intent = SelectionIntent.Replace;
                if (shift)
                {
                    if (column > 0)
                    {
                        column--;
                    }
                    else if (row > 0)
                    {
                        row--;
                        column = columnCount - 1;
                    }
                    else
                    {
                        handled = false;
                    }
                }
                else if (column + 1 < columnCount)
                {
                    column++;
                }
                else if (row + 1 < rowCount)
                {
                    row++;
                    column = 0;
                }
                else
                {
                    handled = false;
                }

                break;
        }

        return new GridNavigationResult(new GridCell(row, column), intent, handled);
    }
}
