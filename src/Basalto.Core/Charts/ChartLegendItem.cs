using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// One legend entry: the series it represents, its display label, resolved color token and slot bounds.
/// </summary>
public sealed class ChartLegendItem
{
    internal ChartLegendItem(int seriesIndex, string label, string colorToken, SceneRect bounds)
    {
        SeriesIndex = seriesIndex;
        Label = label;
        ColorToken = colorToken;
        Bounds = bounds;
    }

    /// <summary>Gets the zero-based series index in the chart model.</summary>
    public int SeriesIndex { get; }

    /// <summary>Gets the series name used as legend label.</summary>
    public string Label { get; }

    /// <summary>Gets the series color token.</summary>
    public string ColorToken { get; }

    /// <summary>Gets the legend slot bounds in scene coordinates.</summary>
    public SceneRect Bounds { get; }
}
