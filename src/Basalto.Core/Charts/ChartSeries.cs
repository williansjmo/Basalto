namespace Basalto.Core.Charts;

/// <summary>
/// Immutable named series of chart points. The points sequence is copied on construction and exposed read-only.
/// </summary>
public sealed class ChartSeries
{
    /// <summary>
    /// Initializes a chart series.
    /// </summary>
    /// <param name="name">Non-empty series name used in legends and accessibility text.</param>
    /// <param name="points">Series points in drawing order.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="name"/> or <paramref name="points"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is empty or whitespace.</exception>
    public ChartSeries(string name, IEnumerable<ChartPoint> points)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(points);

        Name = name;
        Points = Array.AsReadOnly(points.ToArray());
    }

    /// <summary>Gets the series name.</summary>
    public string Name { get; }

    /// <summary>Gets the immutable points sequence in drawing order.</summary>
    public IReadOnlyList<ChartPoint> Points { get; }
}
