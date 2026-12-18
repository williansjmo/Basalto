namespace Basalto.Core.Charts;

/// <summary>
/// Options controlling chart layout, axis inference, tick density, category bands and legend presentation.
/// </summary>
public sealed class ChartLayoutOptions
{
    /// <summary>
    /// Initializes chart layout options.
    /// </summary>
    /// <param name="xAxisKind">Horizontal axis family. Defaults to <see cref="ChartAxisKind.Auto"/>.</param>
    /// <param name="yAxisKind">Vertical axis family. Defaults to <see cref="ChartAxisKind.Auto"/>.</param>
    /// <param name="margins">Outer spacing around the chart. Defaults to <see cref="ChartMargins.Default"/>.</param>
    /// <param name="targetXTickCount">Requested number of horizontal axis ticks. Must be between 1 and <see cref="TickGenerator.MaxTargetTickCount"/>.</param>
    /// <param name="targetYTickCount">Requested number of vertical axis ticks. Must be between 1 and <see cref="TickGenerator.MaxTargetTickCount"/>.</param>
    /// <param name="categoryPadding">Inner band padding ratio in [0, 1) for category axes. Defaults to 0.2.</param>
    /// <param name="showLegend">Whether a legend row is reserved when the chart has series. Defaults to <see langword="true"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when an axis kind is undefined, a tick count is outside 1..<see cref="TickGenerator.MaxTargetTickCount"/>,
    /// or <paramref name="categoryPadding"/> is outside [0, 1).
    /// </exception>
    public ChartLayoutOptions(
        ChartAxisKind xAxisKind = ChartAxisKind.Auto,
        ChartAxisKind yAxisKind = ChartAxisKind.Auto,
        ChartMargins? margins = null,
        int targetXTickCount = 6,
        int targetYTickCount = 5,
        double categoryPadding = 0.2,
        bool showLegend = true)
    {
        if (!Enum.IsDefined(xAxisKind))
        {
            throw new ArgumentOutOfRangeException(nameof(xAxisKind), xAxisKind, "Unknown horizontal axis kind.");
        }

        if (!Enum.IsDefined(yAxisKind))
        {
            throw new ArgumentOutOfRangeException(nameof(yAxisKind), yAxisKind, "Unknown vertical axis kind.");
        }

        if (targetXTickCount < 1 || targetXTickCount > TickGenerator.MaxTargetTickCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(targetXTickCount),
                targetXTickCount,
                $"Target horizontal tick count must be between 1 and {TickGenerator.MaxTargetTickCount}.");
        }

        if (targetYTickCount < 1 || targetYTickCount > TickGenerator.MaxTargetTickCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(targetYTickCount),
                targetYTickCount,
                $"Target vertical tick count must be between 1 and {TickGenerator.MaxTargetTickCount}.");
        }

        if (!double.IsFinite(categoryPadding) || categoryPadding is < 0 or >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(categoryPadding), categoryPadding, "Category padding must be in the [0, 1) interval.");
        }

        XAxisKind = xAxisKind;
        YAxisKind = yAxisKind;
        Margins = margins ?? ChartMargins.Default;
        TargetXTickCount = targetXTickCount;
        TargetYTickCount = targetYTickCount;
        CategoryPadding = categoryPadding;
        ShowLegend = showLegend;
    }

    /// <summary>Gets the default options.</summary>
    public static ChartLayoutOptions Default => new();

    /// <summary>Gets the requested horizontal axis family.</summary>
    public ChartAxisKind XAxisKind { get; }

    /// <summary>Gets the requested vertical axis family.</summary>
    public ChartAxisKind YAxisKind { get; }

    /// <summary>Gets the outer spacing around the chart.</summary>
    public ChartMargins Margins { get; }

    /// <summary>Gets the requested number of horizontal axis ticks.</summary>
    public int TargetXTickCount { get; }

    /// <summary>Gets the requested number of vertical axis ticks.</summary>
    public int TargetYTickCount { get; }

    /// <summary>Gets the inner band padding ratio for category axes.</summary>
    public double CategoryPadding { get; }

    /// <summary>Gets a value indicating whether a legend row is reserved when the chart has series.</summary>
    public bool ShowLegend { get; }
}
