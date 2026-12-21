namespace Basalto.Core.Charts;

/// <summary>
/// Options controlling donut chart geometry, legend reservation and margins.
/// </summary>
public sealed class DonutChartLayoutOptions
{
    /// <summary>Default ratio between the inner and outer ring radii.</summary>
    public const double DefaultInnerRadiusRatio = 0.6;

    /// <summary>Default angular gap between adjacent slices, in degrees.</summary>
    public const double DefaultGapDegrees = 0;

    /// <summary>Default starting angle, <c>-90</c> degrees (12 o'clock).</summary>
    public const double DefaultStartAngleDegrees = -90;

    /// <summary>
    /// Initializes donut chart layout options.
    /// </summary>
    /// <param name="innerRadiusRatio">Inner/hole radius divided by outer radius. Must be finite and strictly between 0 and 1. Defaults to <see cref="DefaultInnerRadiusRatio"/>.</param>
    /// <param name="gapDegrees">Angular gap between adjacent slices in degrees. Must be finite and in [0, 360). Defaults to <see cref="DefaultGapDegrees"/>.</param>
    /// <param name="startAngleDegrees">Starting angle in degrees, where 0 points right and angles increase clockwise in scene coordinates. Must be finite. Defaults to <see cref="DefaultStartAngleDegrees"/>.</param>
    /// <param name="showLegend">Whether a legend row is reserved when the model has slices. Defaults to <see langword="true"/>.</param>
    /// <param name="margins">Outer spacing around the chart. Defaults to <see cref="DefaultMargins"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="innerRadiusRatio"/> is outside (0, 1), <paramref name="gapDegrees"/> is outside [0, 360),
    /// or <paramref name="startAngleDegrees"/> is not finite.
    /// </exception>
    public DonutChartLayoutOptions(
        double innerRadiusRatio = DefaultInnerRadiusRatio,
        double gapDegrees = DefaultGapDegrees,
        double startAngleDegrees = DefaultStartAngleDegrees,
        bool showLegend = true,
        ChartMargins? margins = null)
    {
        if (!double.IsFinite(innerRadiusRatio) || innerRadiusRatio is <= 0 or >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(innerRadiusRatio), innerRadiusRatio, "Inner radius ratio must be finite and strictly between 0 and 1.");
        }

        if (!double.IsFinite(gapDegrees) || gapDegrees is < 0 or >= 360)
        {
            throw new ArgumentOutOfRangeException(nameof(gapDegrees), gapDegrees, "Gap degrees must be finite and in the [0, 360) interval.");
        }

        if (!double.IsFinite(startAngleDegrees))
        {
            throw new ArgumentOutOfRangeException(nameof(startAngleDegrees), startAngleDegrees, "Start angle must be finite.");
        }

        InnerRadiusRatio = innerRadiusRatio;
        GapDegrees = gapDegrees;
        StartAngleDegrees = startAngleDegrees;
        ShowLegend = showLegend;
        Margins = margins ?? DefaultMargins;
    }

    /// <summary>Gets the default donut chart margins (<c>Left 16, Top 12, Right 16, Bottom 12</c>).</summary>
    public static ChartMargins DefaultMargins => new(16, 12, 16, 12);

    /// <summary>Gets the default options.</summary>
    public static DonutChartLayoutOptions Default => new();

    /// <summary>Gets the ratio between the inner and outer radii.</summary>
    public double InnerRadiusRatio { get; }

    /// <summary>Gets the angular gap between adjacent slices in degrees.</summary>
    public double GapDegrees { get; }

    /// <summary>Gets the starting angle in degrees.</summary>
    public double StartAngleDegrees { get; }

    /// <summary>Gets a value indicating whether a legend row is reserved when the model has slices.</summary>
    public bool ShowLegend { get; }

    /// <summary>Gets the outer spacing around the chart.</summary>
    public ChartMargins Margins { get; }
}
