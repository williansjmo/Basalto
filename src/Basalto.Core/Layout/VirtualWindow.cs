namespace Basalto.Core.Layout;

/// <summary>
/// Immutable range of rows to render for a virtualized viewport, including overscan rows.
/// <see cref="StartIndex"/> is inclusive and <see cref="EndIndex"/> is exclusive.
/// </summary>
public readonly record struct VirtualWindow
{
    /// <summary>Gets an empty window at the start of the list.</summary>
    public static VirtualWindow Empty => default;

    /// <summary>Gets the zero-based index of the first rendered row (inclusive).</summary>
    public int StartIndex { get; init; }

    /// <summary>Gets the zero-based index after the last rendered row (exclusive).</summary>
    public int EndIndex { get; init; }

    /// <summary>Gets the vertical offset of the top of the first rendered row.</summary>
    public double StartOffset { get; init; }

    /// <summary>Gets the vertical offset of the bottom of the last rendered row.</summary>
    public double EndOffset { get; init; }

    /// <summary>Gets the total height of all rows, including rows outside the window.</summary>
    public double TotalHeight { get; init; }

    /// <summary>Gets the number of rendered rows in the window.</summary>
    public int Count => EndIndex > StartIndex ? EndIndex - StartIndex : 0;

    /// <summary>Gets a value indicating whether the window contains no rows.</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>
    /// Determines whether a row index is inside the window.
    /// </summary>
    /// <param name="index">Zero-based row index.</param>
    /// <returns><see langword="true"/> when <see cref="StartIndex"/> ≤ <paramref name="index"/> &lt; <see cref="EndIndex"/>.</returns>
    public bool Contains(int index) => index >= StartIndex && index < EndIndex;

    /// <summary>
    /// Computes the window for rows of equal height.
    /// </summary>
    /// <param name="itemCount">Total number of rows. Must be zero or greater.</param>
    /// <param name="rowHeight">Height of every row. Must be finite and greater than zero.</param>
    /// <param name="scrollOffset">Vertical scroll offset. Negative values are clamped to 0; values beyond the maximum scroll are clamped to the end.</param>
    /// <param name="viewportHeight">Visible viewport height. Must be finite and zero or greater; zero yields an empty window.</param>
    /// <param name="overscan">Number of extra rows rendered before and after the visible rows. Must be zero or greater.</param>
    /// <returns>The rows to render and their vertical offsets.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a numeric argument is out of range or not finite.</exception>
    public static VirtualWindow ForFixedRowHeight(
        int itemCount,
        double rowHeight,
        double scrollOffset,
        double viewportHeight,
        int overscan = 2)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(itemCount);
        ArgumentOutOfRangeException.ThrowIfNegative(overscan);
        ValidatePositiveFinite(rowHeight, nameof(rowHeight));
        ValidateNonNegativeFinite(viewportHeight, nameof(viewportHeight));
        ValidateFinite(scrollOffset, nameof(scrollOffset));

        double totalHeight = itemCount * rowHeight;
        return Calculate(itemCount, totalHeight, heights: null, rowHeight, scrollOffset, viewportHeight, overscan);
    }

    /// <summary>
    /// Computes the window for rows with variable heights using a <see cref="HeightIndex"/>.
    /// </summary>
    /// <param name="heights">Index with the height and prefix offset of every row.</param>
    /// <param name="scrollOffset">Vertical scroll offset. Negative values are clamped to 0; values beyond the maximum scroll are clamped to the end.</param>
    /// <param name="viewportHeight">Visible viewport height. Must be finite and zero or greater; zero yields an empty window.</param>
    /// <param name="overscan">Number of extra rows rendered before and after the visible rows. Must be zero or greater.</param>
    /// <returns>The rows to render and their vertical offsets.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="heights"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a numeric argument is out of range or not finite.</exception>
    public static VirtualWindow ForVariableRowHeight(
        HeightIndex heights,
        double scrollOffset,
        double viewportHeight,
        int overscan = 2)
    {
        ArgumentNullException.ThrowIfNull(heights);
        ArgumentOutOfRangeException.ThrowIfNegative(overscan);
        ValidateNonNegativeFinite(viewportHeight, nameof(viewportHeight));
        ValidateFinite(scrollOffset, nameof(scrollOffset));

        return Calculate(heights.Count, heights.TotalHeight, heights, rowHeight: 1, scrollOffset, viewportHeight, overscan);
    }

    private static VirtualWindow Calculate(
        int itemCount,
        double totalHeight,
        HeightIndex? heights,
        double rowHeight,
        double scrollOffset,
        double viewportHeight,
        int overscan)
    {
        if (itemCount == 0)
        {
            return new VirtualWindow
            {
                StartIndex = 0,
                EndIndex = 0,
                StartOffset = 0,
                EndOffset = 0,
                TotalHeight = 0,
            };
        }

        if (viewportHeight == 0)
        {
            return new VirtualWindow
            {
                StartIndex = 0,
                EndIndex = 0,
                StartOffset = 0,
                EndOffset = 0,
                TotalHeight = totalHeight,
            };
        }

        double maxScroll = Math.Max(0, totalHeight - viewportHeight);
        double offset = Math.Clamp(scrollOffset, 0, maxScroll);
        double bottom = Math.Min(totalHeight, offset + viewportHeight);

        int firstVisible;
        int lastVisible;
        if (heights is null)
        {
            firstVisible = Math.Clamp((int)Math.Floor(offset / rowHeight), 0, itemCount - 1);
            lastVisible = Math.Clamp((int)Math.Floor(Math.BitDecrement(bottom) / rowHeight), 0, itemCount - 1);
        }
        else
        {
            firstVisible = Math.Clamp(heights.FindRowAt(offset), 0, itemCount - 1);
            lastVisible = Math.Clamp(heights.FindRowAt(Math.BitDecrement(bottom)), 0, itemCount - 1);
        }

        if (lastVisible < firstVisible)
        {
            lastVisible = firstVisible;
        }

        int start = Math.Max(0, firstVisible - overscan);
        int end = (int)Math.Min(itemCount, (long)lastVisible + 1 + overscan);
        double startOffset = heights is null ? start * rowHeight : heights.GetOffset(start);
        double endOffset = heights is null ? end * rowHeight : heights.GetOffset(end);

        return new VirtualWindow
        {
            StartIndex = start,
            EndIndex = end,
            StartOffset = startOffset,
            EndOffset = endOffset,
            TotalHeight = totalHeight,
        };
    }

    private static void ValidatePositiveFinite(double value, string parameterName)
    {
        if (!double.IsFinite(value) || value <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "Value must be a finite positive number.");
        }
    }

    private static void ValidateNonNegativeFinite(double value, string parameterName)
    {
        if (!double.IsFinite(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "Value must be a finite non-negative number.");
        }
    }

    private static void ValidateFinite(double value, string parameterName)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "Value must be finite.");
        }
    }
}
