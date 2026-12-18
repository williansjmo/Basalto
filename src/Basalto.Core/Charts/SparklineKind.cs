namespace Basalto.Core.Charts;

/// <summary>
/// Visual form of a sparkline.
/// </summary>
public enum SparklineKind
{
    /// <summary>A polyline connecting the values in order.</summary>
    Line,

    /// <summary>A polyline with the area between the line and the bottom of the plot filled.</summary>
    Area,

    /// <summary>One vertical column per value, drawn relative to the zero baseline.</summary>
    Column,
}
