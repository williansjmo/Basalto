namespace Basalto.Core.Charts;

/// <summary>
/// Visual form of a cartesian chart series.
/// </summary>
public enum ChartKind
{
    /// <summary>Connected points drawn as a line.</summary>
    Line,

    /// <summary>Connected points with the area below the line filled.</summary>
    Area,

    /// <summary>Vertical columns grouped or stacked by category.</summary>
    Column,

    /// <summary>Horizontal bars grouped or stacked by category.</summary>
    Bar,
}
