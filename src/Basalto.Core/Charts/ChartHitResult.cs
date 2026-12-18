using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// Result of a hit test against a rendered chart: the matched series and point, their data and rendered
/// geometry, and the distance from the tested position.
/// </summary>
public sealed class ChartHitResult
{
    internal ChartHitResult(ChartPointLayout point, double distance)
    {
        Point = point;
        Distance = distance;
    }

    /// <summary>Gets the matched point layout.</summary>
    public ChartPointLayout Point { get; }

    /// <summary>Gets the zero-based series index.</summary>
    public int SeriesIndex => Point.SeriesIndex;

    /// <summary>Gets the zero-based point index within its series.</summary>
    public int PointIndex => Point.PointIndex;

    /// <summary>Gets the zero-based category index, or -1 for continuous horizontal axes.</summary>
    public int CategoryIndex => Point.CategoryIndex;

    /// <summary>Gets the original data point.</summary>
    public ChartPoint DataPoint => Point.DataPoint;

    /// <summary>Gets the rendered outer position of the point.</summary>
    public ScenePoint Position => Point.Position;

    /// <summary>Gets the bar rectangle for column/bar charts, or <see langword="null"/> for line/area charts.</summary>
    public SceneRect? Bar => Point.Bar;

    /// <summary>Gets the non-negative distance between the tested position and the matched shape.</summary>
    public double Distance { get; }
}
