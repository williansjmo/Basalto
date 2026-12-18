namespace Basalto.Core.Charts;

/// <summary>
/// Rendered geometry for one series: identity, color token and its points in input order.
/// </summary>
public sealed class ChartSeriesLayout
{
    internal ChartSeriesLayout(int seriesIndex, string name, string colorToken, IReadOnlyList<ChartPointLayout> points)
    {
        SeriesIndex = seriesIndex;
        Name = name;
        ColorToken = colorToken;
        Points = points;
    }

    /// <summary>Gets the zero-based series index.</summary>
    public int SeriesIndex { get; }

    /// <summary>Gets the series name.</summary>
    public string Name { get; }

    /// <summary>Gets the resolved color token for the series (cycling through the eight data series tokens).</summary>
    public string ColorToken { get; }

    /// <summary>Gets the immutable point layouts in input order.</summary>
    public IReadOnlyList<ChartPointLayout> Points { get; }
}
