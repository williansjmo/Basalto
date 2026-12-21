namespace Basalto.Core.Charts;

/// <summary>
/// Reference to one data point in a chart by series and point index.
/// </summary>
public readonly record struct ChartPointReference
{
    /// <summary>
    /// Initializes a point reference.
    /// </summary>
    /// <param name="seriesIndex">Zero-based series index. Must not be negative.</param>
    /// <param name="pointIndex">Zero-based point index within the series. Must not be negative.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an index is negative.</exception>
    public ChartPointReference(int seriesIndex, int pointIndex)
    {
        if (seriesIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(seriesIndex), seriesIndex, "Series index cannot be negative.");
        }

        if (pointIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pointIndex), pointIndex, "Point index cannot be negative.");
        }

        SeriesIndex = seriesIndex;
        PointIndex = pointIndex;
    }

    /// <summary>Gets the zero-based series index.</summary>
    public int SeriesIndex { get; }

    /// <summary>Gets the zero-based point index within the series.</summary>
    public int PointIndex { get; }

    /// <summary>Deconstructs the reference into its indices.</summary>
    /// <param name="seriesIndex">Series index.</param>
    /// <param name="pointIndex">Point index.</param>
    public void Deconstruct(out int seriesIndex, out int pointIndex)
    {
        seriesIndex = SeriesIndex;
        pointIndex = PointIndex;
    }
}
