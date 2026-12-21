namespace Basalto.Core.Charts;

/// <summary>
/// Options controlling sparkline geometry: visual form, stroke width, column gap and margins.
/// </summary>
public sealed class SparklineLayoutOptions
{
    /// <summary>Default line/area stroke width in DIP.</summary>
    public const double DefaultStrokeWidth = 2;

    /// <summary>Default gap between adjacent columns as a fraction of each column slot, in [0, 1).</summary>
    public const double DefaultBarGapRatio = 0.2;

    /// <summary>
    /// Initializes sparkline layout options.
    /// </summary>
    /// <param name="kind">Visual form. Defaults to <see cref="SparklineKind.Line"/>.</param>
    /// <param name="strokeWidth">Line/area stroke width in DIP. Must be finite and positive. Defaults to <see cref="DefaultStrokeWidth"/>.</param>
    /// <param name="barGapRatio">Horizontal gap between adjacent columns as a fraction of the column slot. Must be finite and in [0, 1). Defaults to <see cref="DefaultBarGapRatio"/>.</param>
    /// <param name="margins">Outer spacing around the sparkline. Defaults to <see cref="DefaultMargins"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="kind"/> is undefined, <paramref name="strokeWidth"/> is not finite/positive,
    /// or <paramref name="barGapRatio"/> is outside [0, 1).
    /// </exception>
    public SparklineLayoutOptions(
        SparklineKind kind = SparklineKind.Line,
        double strokeWidth = DefaultStrokeWidth,
        double barGapRatio = DefaultBarGapRatio,
        ChartMargins? margins = null)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown sparkline kind.");
        }

        if (!double.IsFinite(strokeWidth) || strokeWidth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(strokeWidth), strokeWidth, "Stroke width must be finite and greater than zero.");
        }

        if (!double.IsFinite(barGapRatio) || barGapRatio is < 0 or >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(barGapRatio), barGapRatio, "Bar gap ratio must be finite and in the [0, 1) interval.");
        }

        Kind = kind;
        StrokeWidth = strokeWidth;
        BarGapRatio = barGapRatio;
        Margins = margins ?? DefaultMargins;
    }

    /// <summary>Gets the default margins (<c>Left 2, Top 2, Right 2, Bottom 2</c>).</summary>
    public static ChartMargins DefaultMargins => new(2, 2, 2, 2);

    /// <summary>Gets the default options.</summary>
    public static SparklineLayoutOptions Default => new();

    /// <summary>Gets the visual form.</summary>
    public SparklineKind Kind { get; }

    /// <summary>Gets the line/area stroke width in DIP.</summary>
    public double StrokeWidth { get; }

    /// <summary>Gets the horizontal gap between columns as a fraction of the column slot.</summary>
    public double BarGapRatio { get; }

    /// <summary>Gets the outer spacing around the sparkline.</summary>
    public ChartMargins Margins { get; }
}
