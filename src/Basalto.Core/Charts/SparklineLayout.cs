using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// Computes the deterministic geometry of a sparkline from a <see cref="SparklineModel"/> and a
/// target canvas size: plot area, value domain, mapped points and optional column bars. Line and
/// area sparklines inset their vertical geometry by half the stroke width so the stroke stays inside
/// the canvas; column sparklines include the zero baseline in their domain. The layout is immutable.
/// </summary>
public sealed class SparklineLayout
{
    private SparklineLayout(
        SparklineModel model,
        SparklineLayoutOptions options,
        double width,
        double height,
        SceneRect plotArea,
        double domainMin,
        double domainMax,
        IReadOnlyList<SparklinePointLayout> points)
    {
        Model = model;
        Options = options;
        Width = width;
        Height = height;
        PlotArea = plotArea;
        DomainMin = domainMin;
        DomainMax = domainMax;
        Points = points;
    }

    /// <summary>Gets the source sparkline model.</summary>
    public SparklineModel Model { get; }

    /// <summary>Gets the options used to compute the layout.</summary>
    public SparklineLayoutOptions Options { get; }

    /// <summary>Gets the layout width in DIP.</summary>
    public double Width { get; }

    /// <summary>Gets the layout height in DIP.</summary>
    public double Height { get; }

    /// <summary>Gets the rectangle inside the configured margins in which the sparkline is drawn.</summary>
    public SceneRect PlotArea { get; }

    /// <summary>Gets the minimum mapped value of the value domain.</summary>
    public double DomainMin { get; }

    /// <summary>Gets the maximum mapped value of the value domain.</summary>
    public double DomainMax { get; }

    /// <summary>Gets the rendered geometry for each value in model order; empty for an empty model.</summary>
    public IReadOnlyList<SparklinePointLayout> Points { get; }

    /// <summary>
    /// Computes a sparkline layout for the given canvas size.
    /// </summary>
    /// <param name="model">Sparkline model to lay out.</param>
    /// <param name="width">Canvas width in DIP. Must be finite and positive.</param>
    /// <param name="height">Canvas height in DIP. Must be finite and positive.</param>
    /// <param name="options">Optional layout options; defaults to <see cref="SparklineLayoutOptions.Default"/>.</param>
    /// <returns>The immutable layout.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="model"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not finite/positive.</exception>
    /// <exception cref="ArgumentException">Thrown when the canvas is too small for the configured margins or stroke width.</exception>
    public static SparklineLayout Create(
        SparklineModel model,
        double width,
        double height,
        SparklineLayoutOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (!double.IsFinite(width) || width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Sparkline width must be finite and greater than zero.");
        }

        if (!double.IsFinite(height) || height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Sparkline height must be finite and greater than zero.");
        }

        options ??= SparklineLayoutOptions.Default;
        ChartMargins margins = options.Margins;
        double contentWidth = width - margins.Horizontal;
        double contentHeight = height - margins.Vertical;
        if (contentWidth <= 0)
        {
            throw new ArgumentException("Sparkline width is too small for the configured horizontal margins.", nameof(width));
        }

        if (contentHeight <= 0)
        {
            throw new ArgumentException("Sparkline height is too small for the configured vertical margins.", nameof(height));
        }

        SceneRect plotArea = new(margins.Left, margins.Top, contentWidth, contentHeight);
        bool isColumn = options.Kind == SparklineKind.Column;
        ComputeDomain(model.Values, isColumn, out double domainMin, out double domainMax);

        double usableTop = plotArea.Top;
        double usableHeight = plotArea.Height;
        if (!isColumn)
        {
            usableHeight = plotArea.Height - options.StrokeWidth;
            if (usableHeight <= 0)
            {
                throw new ArgumentException(
                    "Sparkline height is too small for the configured margins and stroke width.",
                    nameof(height));
            }

            usableTop = plotArea.Top + (options.StrokeWidth / 2.0);
        }

        List<SparklinePointLayout> points = new(model.Count);
        if (model.Count > 0)
        {
            if (isColumn)
            {
                AddColumnPoints(model, options, plotArea, domainMin, domainMax, points);
            }
            else
            {
                AddVertexPoints(model, plotArea, domainMin, domainMax, usableTop, usableHeight, points);
            }
        }

        return new SparklineLayout(
            model,
            options,
            width,
            height,
            plotArea,
            domainMin,
            domainMax,
            points.AsReadOnly());
    }

    private static void ComputeDomain(
        IReadOnlyList<double> values,
        bool isColumn,
        out double domainMin,
        out double domainMax)
    {
        if (values.Count == 0)
        {
            domainMin = 0;
            domainMax = 1;
            return;
        }

        double min = double.PositiveInfinity;
        double max = double.NegativeInfinity;
        foreach (double value in values)
        {
            min = Math.Min(min, value);
            max = Math.Max(max, value);
        }

        if (isColumn)
        {
            min = Math.Min(min, 0);
            max = Math.Max(max, 0);
            if (min == max)
            {
                max = 1;
            }

            domainMin = min;
            domainMax = max;
            return;
        }

        if (min == max)
        {
            if (min == 0)
            {
                min = -1;
                max = 1;
            }
            else
            {
                double padding = Math.Abs(min) * 0.1;
                double expandedMin = min - padding;
                double expandedMax = max + padding;
                if (double.IsFinite(expandedMin) && double.IsFinite(expandedMax) && expandedMin < min && expandedMax > max)
                {
                    min = expandedMin;
                    max = expandedMax;
                }
                else if (min > 0)
                {
                    min /= 2;
                }
                else
                {
                    max /= 2;
                }
            }
        }

        domainMin = min;
        domainMax = max;
    }

    private static void AddVertexPoints(
        SparklineModel model,
        SceneRect plotArea,
        double domainMin,
        double domainMax,
        double usableTop,
        double usableHeight,
        List<SparklinePointLayout> points)
    {
        int count = model.Count;
        double xStep = count > 1 ? plotArea.Width / (count - 1) : 0;
        for (int index = 0; index < count; index++)
        {
            double value = model.Values[index];
            double x = count > 1 ? plotArea.Left + (index * xStep) : plotArea.CenterX;
            double ratio = (value - domainMin) / (domainMax - domainMin);
            double y = usableTop + usableHeight - (ratio * usableHeight);
            points.Add(new SparklinePointLayout(index, value, new ScenePoint(x, y), null));
        }
    }

    private static void AddColumnPoints(
        SparklineModel model,
        SparklineLayoutOptions options,
        SceneRect plotArea,
        double domainMin,
        double domainMax,
        List<SparklinePointLayout> points)
    {
        int count = model.Count;
        double cellWidth = plotArea.Width / count;
        double barWidth = cellWidth * (1.0 - options.BarGapRatio);
        double barInset = (cellWidth - barWidth) / 2.0;
        double baselineY = MapColumnY(0, plotArea, domainMin, domainMax);
        for (int index = 0; index < count; index++)
        {
            double value = model.Values[index];
            double x = plotArea.Left + (index * cellWidth) + barInset;
            double valueY = MapColumnY(value, plotArea, domainMin, domainMax);
            double barTop = Math.Min(valueY, baselineY);
            double barHeight = Math.Abs(valueY - baselineY);
            SceneRect column = new(x, barTop, barWidth, barHeight);
            ScenePoint position = new(x + (barWidth / 2.0), valueY);
            points.Add(new SparklinePointLayout(index, value, position, column));
        }
    }

    private static double MapColumnY(
        double value,
        SceneRect plotArea,
        double domainMin,
        double domainMax)
    {
        double ratio = (value - domainMin) / (domainMax - domainMin);
        return plotArea.Top + plotArea.Height - (ratio * plotArea.Height);
    }
}
