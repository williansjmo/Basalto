using System.Globalization;
using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// Computes the deterministic geometry of a donut chart from a <see cref="DonutChartModel"/> and a
/// target canvas size: header, legend, ring center and radii, per-slice angular spans and resolved
/// color tokens. Angles are in degrees, with zero pointing right and positive values sweeping clockwise
/// in scene coordinates (Y grows downward). The layout is immutable.
/// </summary>
public sealed class DonutChartLayout
{
    private const double TitleHeight = 24;
    private const double TitleAdvance = 28;
    private const double LegendHeight = 20;
    private const double LegendAdvance = 24;

    private DonutChartLayout(
        DonutChartModel model,
        DonutChartLayoutOptions options,
        double width,
        double height,
        SceneRect plotArea,
        SceneRect? titleBounds,
        SceneRect? legendBounds,
        IReadOnlyList<ChartLegendItem> legendItems,
        ScenePoint center,
        double outerRadius,
        double innerRadius,
        IReadOnlyList<DonutSliceLayout> slices)
    {
        Model = model;
        Options = options;
        Width = width;
        Height = height;
        PlotArea = plotArea;
        TitleBounds = titleBounds;
        LegendBounds = legendBounds;
        LegendItems = legendItems;
        Center = center;
        OuterRadius = outerRadius;
        InnerRadius = innerRadius;
        Slices = slices;
    }

    /// <summary>Gets the source donut model.</summary>
    public DonutChartModel Model { get; }

    /// <summary>Gets the options used to compute the layout.</summary>
    public DonutChartLayoutOptions Options { get; }

    /// <summary>Gets the layout width in DIP.</summary>
    public double Width { get; }

    /// <summary>Gets the layout height in DIP.</summary>
    public double Height { get; }

    /// <summary>Gets the rectangle in which the ring is inscribed.</summary>
    public SceneRect PlotArea { get; }

    /// <summary>Gets the title rectangle when the model has a title; otherwise <see langword="null"/>.</summary>
    public SceneRect? TitleBounds { get; }

    /// <summary>Gets the legend row rectangle when a legend is shown; otherwise <see langword="null"/>.</summary>
    public SceneRect? LegendBounds { get; }

    /// <summary>Gets the legend entries, one per slice in model order.</summary>
    public IReadOnlyList<ChartLegendItem> LegendItems { get; }

    /// <summary>Gets the ring center in scene coordinates.</summary>
    public ScenePoint Center { get; }

    /// <summary>Gets the outer ring radius in DIP.</summary>
    public double OuterRadius { get; }

    /// <summary>Gets the inner hole radius in DIP.</summary>
    public double InnerRadius { get; }

    /// <summary>Gets the rendered geometry for every slice, including zero-value slices with a zero sweep.</summary>
    public IReadOnlyList<DonutSliceLayout> Slices { get; }

    /// <summary>
    /// Computes a donut chart layout for the given canvas size.
    /// </summary>
    /// <param name="model">Donut model to lay out.</param>
    /// <param name="width">Canvas width in DIP. Must be finite and positive.</param>
    /// <param name="height">Canvas height in DIP. Must be finite and positive.</param>
    /// <param name="options">Optional layout options; defaults to <see cref="DonutChartLayoutOptions.Default"/>.</param>
    /// <returns>The immutable layout.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="model"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not finite/positive.</exception>
    /// <exception cref="ArgumentException">Thrown when the size cannot fit the configured margins and header.</exception>
    public static DonutChartLayout Create(
        DonutChartModel model,
        double width,
        double height,
        DonutChartLayoutOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (!double.IsFinite(width) || width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Donut chart width must be finite and greater than zero.");
        }

        if (!double.IsFinite(height) || height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Donut chart height must be finite and greater than zero.");
        }

        options ??= DonutChartLayoutOptions.Default;
        ChartMargins margins = options.Margins;
        double contentWidth = width - margins.Horizontal;
        if (contentWidth <= 0)
        {
            throw new ArgumentException("Donut chart width is too small for the configured horizontal margins.", nameof(width));
        }

        double headerTop = margins.Top;
        SceneRect? titleBounds = null;
        SceneRect? legendBounds = null;
        if (model.Title is not null)
        {
            titleBounds = new SceneRect(margins.Left, headerTop, contentWidth, TitleHeight);
            headerTop += TitleAdvance;
        }

        List<ChartLegendItem> legendItems = new();
        if (options.ShowLegend && model.Slices.Count > 0)
        {
            legendBounds = new SceneRect(margins.Left, headerTop, contentWidth, LegendHeight);
            headerTop += LegendAdvance;
            double slotWidth = contentWidth / model.Slices.Count;
            for (int sliceIndex = 0; sliceIndex < model.Slices.Count; sliceIndex++)
            {
                legendItems.Add(new ChartLegendItem(
                    sliceIndex,
                    model.Slices[sliceIndex].Label,
                    ChartLayout.SeriesToken(sliceIndex),
                    new SceneRect(margins.Left + (sliceIndex * slotWidth), legendBounds.Value.Top, slotWidth, LegendHeight)));
            }
        }

        double plotHeight = height - headerTop - margins.Bottom;
        if (plotHeight <= 0)
        {
            throw new ArgumentException("Donut chart height is too small for the configured margins and header.", nameof(height));
        }

        SceneRect plotArea = new(margins.Left, headerTop, contentWidth, plotHeight);
        double outerRadius = Math.Min(plotArea.Width, plotArea.Height) / 2.0;
        double innerRadius = outerRadius * options.InnerRadiusRatio;
        ScenePoint center = new(plotArea.CenterX, plotArea.CenterY);

        List<DonutSliceLayout> slices = new(model.Slices.Count);
        double total = model.Total;
        int positiveCount = 0;
        foreach (DonutSlice slice in model.Slices)
        {
            if (slice.Value > 0)
            {
                positiveCount++;
            }
        }

        double angle = options.StartAngleDegrees;
        for (int sliceIndex = 0; sliceIndex < model.Slices.Count; sliceIndex++)
        {
            DonutSlice slice = model.Slices[sliceIndex];
            double fraction = total > 0 ? slice.Value / total : 0;
            double span = fraction * 360.0;
            double start = angle;
            double sweep = span;
            if (slice.Value > 0 && positiveCount >= 2 && options.GapDegrees > 0)
            {
                if (span > options.GapDegrees)
                {
                    start = angle + (options.GapDegrees / 2.0);
                    sweep = span - options.GapDegrees;
                }
                else
                {
                    sweep = 0;
                }
            }

            slices.Add(new DonutSliceLayout(
                sliceIndex,
                slice,
                fraction,
                start,
                sweep,
                ChartLayout.SeriesToken(sliceIndex)));
            angle += span;
        }

        return new DonutChartLayout(
            model,
            options,
            width,
            height,
            plotArea,
            titleBounds,
            legendBounds,
            legendItems.AsReadOnly(),
            center,
            outerRadius,
            innerRadius,
            slices.AsReadOnly());
    }

    internal static string FormatPercent(double fraction) =>
        (fraction * 100.0).ToString("0.##", CultureInfo.InvariantCulture) + "%";
}
