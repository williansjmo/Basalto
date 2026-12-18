namespace Basalto.Core.Charts;

/// <summary>
/// A chart point with its stacked vertical extent. <see cref="Base"/> is always less than or equal to
/// <see cref="Top"/>: non-negative values (including zero) stack upward from zero and negative values stack
/// downward from zero.
/// </summary>
public readonly record struct StackedPoint
{
    /// <summary>
    /// Initializes a stacked point.
    /// </summary>
    /// <param name="seriesIndex">Zero-based index of the series in the stacked order. Cannot be negative.</param>
    /// <param name="pointIndex">Zero-based index of the point within its series. Cannot be negative.</param>
    /// <param name="point">Original chart point, including its exact X and Y values.</param>
    /// <param name="baseValue">Lower stacked bound in data units. Must be finite and less than or equal to <paramref name="top"/>.</param>
    /// <param name="top">Upper stacked bound in data units. Must be finite and greater than or equal to <paramref name="baseValue"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when an index is negative, a bound is not finite, or <paramref name="baseValue"/> is greater than <paramref name="top"/>.
    /// </exception>
    public StackedPoint(
        int seriesIndex,
        int pointIndex,
        ChartPoint point,
        double baseValue,
        double top)
    {
        if (seriesIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(seriesIndex), seriesIndex, "Series index cannot be negative.");
        }

        if (pointIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pointIndex), pointIndex, "Point index cannot be negative.");
        }

        if (!double.IsFinite(baseValue))
        {
            throw new ArgumentOutOfRangeException(nameof(baseValue), baseValue, "Stacked bounds must be finite.");
        }

        if (!double.IsFinite(top))
        {
            throw new ArgumentOutOfRangeException(nameof(top), top, "Stacked bounds must be finite.");
        }

        if (baseValue > top)
        {
            throw new ArgumentOutOfRangeException(nameof(baseValue), baseValue, "Stacked base cannot be greater than the top.");
        }

        SeriesIndex = seriesIndex;
        PointIndex = pointIndex;
        Point = point;
        Base = baseValue;
        Top = top;
    }

    /// <summary>Gets the zero-based index of the series in input order.</summary>
    public int SeriesIndex { get; }

    /// <summary>Gets the zero-based index of the point within its series.</summary>
    public int PointIndex { get; }

    /// <summary>Gets the original chart point.</summary>
    public ChartPoint Point { get; }

    /// <summary>Gets the lower stacked bound in data units.</summary>
    public double Base { get; }

    /// <summary>Gets the upper stacked bound in data units.</summary>
    public double Top { get; }

    /// <summary>Gets the horizontal value of <see cref="Point"/>.</summary>
    public double X => Point.X;

    /// <summary>Gets the original, signed vertical value of <see cref="Point"/>.</summary>
    public double Value => Point.Y;

    /// <summary>Gets the non-negative stacked extent (<see cref="Top"/> minus <see cref="Base"/>).</summary>
    public double Height => Top - Base;

    /// <summary>Gets a value indicating whether the original value is negative (therefore stacked downward).</summary>
    public bool IsNegative => Point.Y < 0;
}
