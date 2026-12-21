using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// Rendered geometry for one sparkline value: its mapped vertex (or the top-center of its column),
/// the source value and, for column sparklines, the bar rectangle.
/// </summary>
public sealed class SparklinePointLayout
{
    internal SparklinePointLayout(int index, double value, ScenePoint position, SceneRect? column)
    {
        Index = index;
        Value = value;
        Position = position;
        Column = column;
    }

    /// <summary>Gets the zero-based value index.</summary>
    public int Index { get; }

    /// <summary>Gets the source value.</summary>
    public double Value { get; }

    /// <summary>Gets the mapped point in scene coordinates.</summary>
    public ScenePoint Position { get; }

    /// <summary>
    /// Gets the column rectangle for column sparklines, including zero-height rectangles for zero values;
    /// <see langword="null"/> for line and area sparklines.
    /// </summary>
    public SceneRect? Column { get; }
}
