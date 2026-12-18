namespace Basalto.Core.Charts;

/// <summary>
/// Requested or resolved axis family for a chart layout. <see cref="Auto"/> is an input-only option
/// resolved to a concrete family by <see cref="ChartLayout"/>.
/// </summary>
public enum ChartAxisKind
{
    /// <summary>Infer the axis from the chart kind, model categories and data.</summary>
    Auto,

    /// <summary>Continuous linear numeric axis.</summary>
    Linear,

    /// <summary>Continuous time axis expressed in Unix epoch milliseconds.</summary>
    Time,

    /// <summary>Logarithmic numeric axis over strictly positive values.</summary>
    Log,

    /// <summary>Categorical band axis.</summary>
    Category,
}
