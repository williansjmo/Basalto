namespace Basalto.Core.Layout;

/// <summary>
/// Fenwick-tree index over variable row heights. Provides row prefixes and offset-to-row lookup in O(log n),
/// plus O(log n) height updates.
/// </summary>
public sealed class HeightIndex
{
    private double[] _heights;
    private double[] _tree;
    private double _totalHeight;

    /// <summary>
    /// Initializes an index with <paramref name="count"/> rows that all have the same height.
    /// </summary>
    /// <param name="count">Number of rows. Must be zero or greater.</param>
    /// <param name="defaultHeight">Initial height of every row. Must be finite and greater than zero.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative or <paramref name="defaultHeight"/> is not a finite positive number.</exception>
    public HeightIndex(int count, double defaultHeight = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ValidateHeight(defaultHeight, nameof(defaultHeight));

        _heights = new double[count];
        _tree = new double[count + 1];
        if (count > 0)
        {
            Array.Fill(_heights, defaultHeight);
        }

        BuildTree();
    }

    /// <summary>
    /// Initializes an index from explicit row heights.
    /// </summary>
    /// <param name="heights">Height of each row in display order. Every height must be finite and greater than zero.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="heights"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when any height is not a finite positive number.</exception>
    public HeightIndex(IReadOnlyList<double> heights)
    {
        ArgumentNullException.ThrowIfNull(heights);

        _heights = new double[heights.Count];
        _tree = new double[heights.Count + 1];
        for (int i = 0; i < heights.Count; i++)
        {
            ValidateHeight(heights[i], nameof(heights));
            _heights[i] = heights[i];
        }

        BuildTree();
    }

    /// <summary>Gets the number of rows.</summary>
    public int Count => _heights.Length;

    /// <summary>Gets the sum of all row heights.</summary>
    public double TotalHeight => _totalHeight;

    /// <summary>Gets the height of a row.</summary>
    /// <param name="index">Zero-based row index.</param>
    /// <returns>The row height.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside <c>[0, Count)</c>.</exception>
    public double GetHeight(int index)
    {
        CheckRowIndex(index);
        return _heights[index];
    }

    /// <summary>
    /// Gets the vertical offset of the top of a row (the sum of heights of all preceding rows).
    /// </summary>
    /// <param name="index">Zero-based row index, or <see cref="Count"/> to obtain the total height.</param>
    /// <returns>The sum of heights of rows <c>[0, index)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside <c>[0, Count]</c>.</exception>
    public double GetOffset(int index)
    {
        if (index < 0 || index > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "Row index must be between zero and Count.");
        }

        return PrefixSum(index);
    }

    /// <summary>
    /// Gets the vertical offset of the bottom of a row (<see cref="GetOffset"/> plus its height).
    /// </summary>
    /// <param name="index">Zero-based row index.</param>
    /// <returns>The sum of heights of rows <c>[0, index]</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside <c>[0, Count)</c>.</exception>
    public double GetEndOffset(int index)
    {
        CheckRowIndex(index);
        return GetOffset(index) + _heights[index];
    }

    /// <summary>
    /// Updates the height of a row in O(log n).
    /// </summary>
    /// <param name="index">Zero-based row index.</param>
    /// <param name="height">New height. Must be finite and greater than zero.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside <c>[0, Count)</c> or <paramref name="height"/> is not a finite positive number.</exception>
    public void SetHeight(int index, double height)
    {
        CheckRowIndex(index);
        ValidateHeight(height, nameof(height));

        double delta = height - _heights[index];
        if (delta == 0)
        {
            return;
        }

        _heights[index] = height;
        _totalHeight += delta;

        for (int i = index + 1; i < _tree.Length; i += i & -i)
        {
            _tree[i] += delta;
        }
    }

    /// <summary>
    /// Finds the zero-based index of the row that contains a vertical offset.
    /// An offset exactly on a row boundary belongs to the following row. Offsets below 0 (and negative infinity)
    /// are clamped to row 0; offsets at or beyond <see cref="TotalHeight"/> (and positive infinity) are clamped to the last row.
    /// </summary>
    /// <param name="offset">Vertical offset in pixels.</param>
    /// <returns>The zero-based row index, or -1 when the index is empty.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="offset"/> is <see cref="double.NaN"/>.</exception>
    public int FindRowAt(double offset)
    {
        if (double.IsNaN(offset))
        {
            throw new ArgumentOutOfRangeException(nameof(offset), offset, "Offset cannot be NaN.");
        }

        int count = Count;
        if (count == 0)
        {
            return -1;
        }

        if (offset <= 0)
        {
            return 0;
        }

        if (offset >= _totalHeight)
        {
            return count - 1;
        }

        // Binary lifting on the Fenwick tree: find how many complete rows end at or before offset.
        int row = 0;
        double prefix = 0;
        int step = 1;
        while (step <= count / 2)
        {
            step <<= 1;
        }

        for (; step > 0; step >>= 1)
        {
            int next = row + step;
            if (next <= count && prefix + _tree[next] <= offset)
            {
                row = next;
                prefix += _tree[next];
            }
        }

        return Math.Min(row, count - 1);
    }

    /// <summary>
    /// Replaces all rows with <paramref name="count"/> rows of equal height and rebuilds the index.
    /// </summary>
    /// <param name="count">New number of rows. Must be zero or greater.</param>
    /// <param name="defaultHeight">Height of every row. Must be finite and greater than zero.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative or <paramref name="defaultHeight"/> is not a finite positive number.</exception>
    public void Reset(int count, double defaultHeight)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ValidateHeight(defaultHeight, nameof(defaultHeight));

        if (count != _heights.Length)
        {
            _heights = new double[count];
            _tree = new double[count + 1];
        }

        Array.Fill(_heights, defaultHeight);
        BuildTree();
    }

    private static void ValidateHeight(double height, string parameterName)
    {
        if (!double.IsFinite(height) || height <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, height, "Row height must be a finite positive number.");
        }
    }

    private void CheckRowIndex(int index)
    {
        if (index < 0 || index >= _heights.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "Row index is outside the index range.");
        }
    }

    private double PrefixSum(int count)
    {
        double sum = 0;
        for (int i = count; i > 0; i -= i & -i)
        {
            sum += _tree[i];
        }

        return sum;
    }

    private void BuildTree()
    {
        Array.Clear(_tree, 0, _tree.Length);
        for (int i = 0; i < _heights.Length; i++)
        {
            _tree[i + 1] = _heights[i];
        }

        for (int i = 1; i <= _heights.Length; i++)
        {
            int parent = i + (i & -i);
            if (parent <= _heights.Length)
            {
                _tree[parent] += _tree[i];
            }
        }

        _totalHeight = PrefixSum(_heights.Length);
    }
}
