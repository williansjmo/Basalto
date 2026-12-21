using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// Rendered geometry for one data point: its source point, optional category index, stacked extents,
/// rendered outer and baseline positions, and the bar rectangle for column/bar charts.
/// </summary>
public sealed class ChartPointLayout
{
    internal ChartPointLayout(
        int seriesIndex,
        int pointIndex,
        ChartPoint point,
        int categoryIndex,
        double baseValue,
        double topValue,
        ScenePoint position,
        ScenePoint basePosition,
        SceneRect? bar)
    {
        SeriesIndex = seriesIndex;
        PointIndex = pointIndex;
        DataPoint = point;
        CategoryIndex = categoryIndex;
        BaseValue = baseValue;
        TopValue = topValue;
        Position = position;
        BasePosition = basePosition;
        Bar = bar;
    }

    /// <summary>Gets the zero-based series index.</summary>
    public int SeriesIndex { get; }

    /// <summary>Gets the zero-based point index within its series.</summary>
    public int PointIndex { get; }

    /// <summary>Gets the original data point.</summary>
    public ChartPoint DataPoint { get; }

    /// <summary>Gets the zero-based category index, or -1 when the horizontal axis is continuous.</summary>
    public int CategoryIndex { get; }

    /// <summary>
    /// Gets the lower stacked bound in value-axis data units (always less than or equal to <see cref="TopValue"/>).
    /// For line charts both bounds equal the raw value; for unstacked area/column/bar charts they represent the
    /// extent from zero.
    /// </summary>
    public double BaseValue { get; }

    /// <summary>Gets the upper stacked bound in value-axis data units.</summary>
    public double TopValue { get; }

    /// <summary>
    /// Gets the rendered position of the point's outer extent: the mapped data value for line/area charts, or
    /// the outer end of the bar center for column/bar charts. For stacked points this is the cumulative extent
    /// away from zero, not the raw value.
    /// </summary>
    public ScenePoint Position { get; }

    /// <summary>
    /// Gets the rendered position of the inner boundary (zero baseline or previous stack extent).
    /// For line charts this equals <see cref="Position"/>.
    /// </summary>
    public ScenePoint BasePosition { get; }

    /// <summary>Gets the bar rectangle for column and bar charts, or <see langword="null"/> for line and area charts.</summary>
    public SceneRect? Bar { get; }

    /// <summary>Gets a value indicating whether the raw data value is negative.</summary>
    public bool IsNegative => DataPoint.Y < 0;
}
