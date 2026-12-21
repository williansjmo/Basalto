namespace Basalto.Core.Charts;

/// <summary>
/// One finite data point of a chart series. Numeric X and Y values are expressed in the domain of the
/// corresponding axis scale (for a time axis X is milliseconds since the Unix epoch; for a category axis
/// X is the zero-based category index).
/// </summary>
public readonly record struct ChartPoint
{
    /// <summary>
    /// Initializes a chart point.
    /// </summary>
    /// <param name="x">Horizontal value in axis domain units. Must be finite.</param>
    /// <param name="y">Vertical value in axis domain units. Must be finite.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="x"/> or <paramref name="y"/> is not finite.</exception>
    public ChartPoint(double x, double y)
    {
        if (!double.IsFinite(x))
        {
            throw new ArgumentOutOfRangeException(nameof(x), x, "Chart coordinates must be finite.");
        }

        if (!double.IsFinite(y))
        {
            throw new ArgumentOutOfRangeException(nameof(y), y, "Chart coordinates must be finite.");
        }

        X = x;
        Y = y;
    }

    /// <summary>Gets the horizontal value in axis domain units.</summary>
    public double X { get; }

    /// <summary>Gets the vertical value in axis domain units.</summary>
    public double Y { get; }
}
