using System.Globalization;
using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// Computes the deterministic geometry of a cartesian chart from a <see cref="ChartModel"/> and a target
/// canvas size: header, legend, plot area, axis scales, ticks, category bands, stacked extents and mapped
/// series points. The layout contains no rendering state and is immutable.
/// </summary>
public sealed class ChartLayout
{
    private const double TitleHeight = 24;
    private const double TitleAdvance = 28;
    private const double LegendHeight = 20;
    private const double LegendAdvance = 24;
    private const string SeriesTokenPrefix = "chart.series.";

    private ChartLayout(
        ChartModel model,
        ChartLayoutOptions options,
        double width,
        double height,
        SceneRect plotArea,
        SceneRect? titleBounds,
        SceneRect? legendBounds,
        IReadOnlyList<ChartLegendItem> legendItems,
        Scale xScale,
        Scale yScale,
        bool isHorizontal,
        ChartAxisKind xAxisKind,
        ChartAxisKind yAxisKind,
        IReadOnlyList<string> categories,
        IReadOnlyList<ChartTick> xTicks,
        IReadOnlyList<ChartTick> yTicks,
        IReadOnlyList<ChartSeriesLayout> series)
    {
        Model = model;
        Options = options;
        Width = width;
        Height = height;
        PlotArea = plotArea;
        TitleBounds = titleBounds;
        LegendBounds = legendBounds;
        LegendItems = legendItems;
        XScale = xScale;
        YScale = yScale;
        IsHorizontal = isHorizontal;
        XAxisKind = xAxisKind;
        YAxisKind = yAxisKind;
        Categories = categories;
        XTicks = xTicks;
        YTicks = yTicks;
        Series = series;
    }

    /// <summary>Gets the source chart model.</summary>
    public ChartModel Model { get; }

    /// <summary>Gets the options used to compute the layout.</summary>
    public ChartLayoutOptions Options { get; }

    /// <summary>Gets the layout width in DIP.</summary>
    public double Width { get; }

    /// <summary>Gets the layout height in DIP.</summary>
    public double Height { get; }

    /// <summary>Gets the plot rectangle (the data area inside the margins and header).</summary>
    public SceneRect PlotArea { get; }

    /// <summary>Gets the title rectangle when the model has a title; otherwise <see langword="null"/>.</summary>
    public SceneRect? TitleBounds { get; }

    /// <summary>Gets the legend row rectangle when a legend is reserved; otherwise <see langword="null"/>.</summary>
    public SceneRect? LegendBounds { get; }

    /// <summary>Gets the legend entries in model series order.</summary>
    public IReadOnlyList<ChartLegendItem> LegendItems { get; }

    /// <summary>Gets the horizontal scale. For bar charts this is the value scale; otherwise it is the horizontal axis scale.</summary>
    public Scale XScale { get; }

    /// <summary>Gets the vertical scale. For bar charts this is the category scale; otherwise it is the value scale.</summary>
    public Scale YScale { get; }

    /// <summary>Gets a value indicating whether bars are horizontal (<see cref="ChartKind.Bar"/>).</summary>
    public bool IsHorizontal { get; }

    /// <summary>Gets the resolved horizontal axis family (never <see cref="ChartAxisKind.Auto"/>).</summary>
    public ChartAxisKind XAxisKind { get; }

    /// <summary>Gets the resolved vertical axis family (never <see cref="ChartAxisKind.Auto"/>).</summary>
    public ChartAxisKind YAxisKind { get; }

    /// <summary>Gets the resolved category labels, or an empty list when no axis is categorical.</summary>
    public IReadOnlyList<string> Categories { get; }

    /// <summary>Gets the horizontal axis ticks with labels and rendered X positions.</summary>
    public IReadOnlyList<ChartTick> XTicks { get; }

    /// <summary>Gets the vertical axis ticks with labels and rendered Y positions.</summary>
    public IReadOnlyList<ChartTick> YTicks { get; }

    /// <summary>Gets the rendered series in model order.</summary>
    public IReadOnlyList<ChartSeriesLayout> Series { get; }

    /// <summary>
    /// Computes a chart layout.
    /// </summary>
    /// <param name="model">Chart model to lay out.</param>
    /// <param name="width">Target width in DIP. Must be finite and positive.</param>
    /// <param name="height">Target height in DIP. Must be finite and positive.</param>
    /// <param name="options">Layout options, or <see langword="null"/> for <see cref="ChartLayoutOptions.Default"/>.</param>
    /// <returns>The immutable layout.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="model"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the chart kind does not support the requested axis kinds, the category padding is invalid
    /// for the data, points on a category axis are not valid indices, log axes receive non-positive values,
    /// stacked series repeat an X value, or the requested size cannot fit the margins and header.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when width or height is not finite/positive, or time axis values fall outside the DateTimeOffset range.</exception>
    public static ChartLayout Create(
        ChartModel model,
        double width,
        double height,
        ChartLayoutOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (!double.IsFinite(width) || width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Chart width must be finite and greater than zero.");
        }

        if (!double.IsFinite(height) || height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Chart height must be finite and greater than zero.");
        }

        options ??= ChartLayoutOptions.Default;
        ChartKind kind = model.Kind;
        bool horizontal = kind == ChartKind.Bar;
        bool categoryAxis;
        ChartAxisKind xKind;
        ChartAxisKind yKind;

        if (kind is ChartKind.Column or ChartKind.Bar)
        {
            ChartAxisKind categoryOption = horizontal ? options.YAxisKind : options.XAxisKind;
            ChartAxisKind valueOption = horizontal ? options.XAxisKind : options.YAxisKind;
            if (categoryOption is not (ChartAxisKind.Auto or ChartAxisKind.Category))
            {
                throw new ArgumentException(
                    "The category axis of column and bar charts must be automatic or categorical.",
                    horizontal ? nameof(ChartLayoutOptions.YAxisKind) : nameof(ChartLayoutOptions.XAxisKind));
            }

            if (valueOption is not (ChartAxisKind.Auto or ChartAxisKind.Linear or ChartAxisKind.Log))
            {
                throw new ArgumentException(
                    "The value axis of column and bar charts must be automatic, linear or logarithmic.",
                    horizontal ? nameof(ChartLayoutOptions.XAxisKind) : nameof(ChartLayoutOptions.YAxisKind));
            }

            categoryAxis = true;
            xKind = horizontal ? (valueOption == ChartAxisKind.Auto ? ChartAxisKind.Linear : valueOption) : ChartAxisKind.Category;
            yKind = horizontal ? ChartAxisKind.Category : (valueOption == ChartAxisKind.Auto ? ChartAxisKind.Linear : valueOption);
        }
        else
        {
            if (options.YAxisKind is not (ChartAxisKind.Auto or ChartAxisKind.Linear or ChartAxisKind.Log))
            {
                throw new ArgumentException(
                    "The vertical axis of line and area charts must be automatic, linear or logarithmic.",
                    nameof(ChartLayoutOptions.YAxisKind));
            }

            yKind = options.YAxisKind == ChartAxisKind.Auto ? ChartAxisKind.Linear : options.YAxisKind;
            xKind = options.XAxisKind switch
            {
                ChartAxisKind.Auto => model.Categories.Count > 0 ? ChartAxisKind.Category : ChartAxisKind.Linear,
                ChartAxisKind.Linear => ChartAxisKind.Linear,
                ChartAxisKind.Time => ChartAxisKind.Time,
                ChartAxisKind.Log => ChartAxisKind.Log,
                ChartAxisKind.Category => ChartAxisKind.Category,
                _ => throw new ArgumentOutOfRangeException(nameof(options), options.XAxisKind, "Unknown horizontal axis kind."),
            };
            categoryAxis = xKind == ChartAxisKind.Category;
        }

        ChartMargins margins = options.Margins;
        double contentWidth = width - margins.Horizontal;
        if (contentWidth <= 0)
        {
            throw new ArgumentException("Chart width is too small for the configured horizontal margins.", nameof(width));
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
        if (options.ShowLegend && model.Series.Count > 0)
        {
            legendBounds = new SceneRect(margins.Left, headerTop, contentWidth, LegendHeight);
            headerTop += LegendAdvance;
            double slotWidth = contentWidth / model.Series.Count;
            for (int seriesIndex = 0; seriesIndex < model.Series.Count; seriesIndex++)
            {
                legendItems.Add(new ChartLegendItem(
                    seriesIndex,
                    model.Series[seriesIndex].Name,
                    SeriesToken(seriesIndex),
                    new SceneRect(margins.Left + (seriesIndex * slotWidth), legendBounds.Value.Top, slotWidth, LegendHeight)));
            }
        }

        double plotHeight = height - headerTop - margins.Bottom;
        if (plotHeight <= 0)
        {
            throw new ArgumentException("Chart height is too small for the configured vertical margins and header.", nameof(height));
        }

        SceneRect plotArea = new(margins.Left, headerTop, contentWidth, plotHeight);

        string[] categories = [];
        Dictionary<double, int>? categoryByValue = null;
        if (categoryAxis)
        {
            if (model.Categories.Count > 0)
            {
                categories = new string[model.Categories.Count];
                for (int i = 0; i < categories.Length; i++)
                {
                    categories[i] = model.Categories[i];
                }

                ValidateCategoryIndices(model, categories.Length);
            }
            else
            {
                SortedSet<double> distinct = new();
                foreach (ChartSeries series in model.Series)
                {
                    foreach (ChartPoint point in series.Points)
                    {
                        distinct.Add(point.X);
                    }
                }

                categories = new string[distinct.Count];
                categoryByValue = new Dictionary<double, int>(distinct.Count);
                int index = 0;
                foreach (double x in distinct)
                {
                    categories[index] = FormatNumber(x);
                    categoryByValue[x] = index;
                    index++;
                }
            }
        }

        IReadOnlyList<IReadOnlyList<StackedPoint>>? stacked = null;
        if (model.IsStacked)
        {
            if (xKind == ChartAxisKind.Log || yKind == ChartAxisKind.Log)
            {
                throw new ArgumentException("Logarithmic value axes do not support stacked series.", nameof(options));
            }

            stacked = StackAccumulator.Accumulate(model.Series);
        }

        bool valueIsHorizontal = horizontal;
        bool valueIsLog = (valueIsHorizontal ? xKind : yKind) == ChartAxisKind.Log;
        bool includeZero = kind != ChartKind.Line;
        int valueTargetTicks = valueIsHorizontal ? options.TargetXTickCount : options.TargetYTickCount;
        ValueAxisDomain valueDomain = ComputeValueDomain(model, stacked, valueIsLog, includeZero, valueTargetTicks);

        Scale valueScale;
        Scale xScale;
        Scale yScale;
        if (valueIsHorizontal)
        {
            valueScale = valueIsLog
                ? Scale.Log(valueDomain.DomainMin, valueDomain.DomainMax, plotArea.Left, plotArea.Right)
                : Scale.Linear(valueDomain.DomainMin, valueDomain.DomainMax, plotArea.Left, plotArea.Right);
        }
        else
        {
            valueScale = valueIsLog
                ? Scale.Log(valueDomain.DomainMin, valueDomain.DomainMax, plotArea.Bottom, plotArea.Top)
                : Scale.Linear(valueDomain.DomainMin, valueDomain.DomainMax, plotArea.Bottom, plotArea.Top);
        }

        List<ChartTick> xTicks = new();
        List<ChartTick> yTicks = new();

        if (categoryAxis)
        {
            Scale categoryScale = Scale.Category(
                categories,
                horizontal ? plotArea.Top : plotArea.Left,
                horizontal ? plotArea.Bottom : plotArea.Right,
                options.CategoryPadding);
            if (horizontal)
            {
                xScale = valueScale;
                yScale = categoryScale;
            }
            else
            {
                xScale = categoryScale;
                yScale = valueScale;
            }

            for (int i = 0; i < categories.Length; i++)
            {
                ChartTick tick = new(i, categories[i], categoryScale.MapBandCenter(i), true);
                if (horizontal)
                {
                    yTicks.Add(tick);
                }
                else
                {
                    xTicks.Add(tick);
                }
            }

            for (int i = 0; i < valueDomain.TickValues.Count; i++)
            {
                double value = valueDomain.TickValues[i];
                string label = valueDomain.TickLabels is not null
                    ? valueDomain.TickLabels[i]
                    : FormatNumericTick(value, valueDomain.TickStep);
                ChartTick tick = new(value, label, valueScale.Map(value), false);
                if (valueIsHorizontal)
                {
                    xTicks.Add(tick);
                }
                else
                {
                    yTicks.Add(tick);
                }
            }
        }
        else
        {
            HorizontalAxisDomain horizontalDomain = ComputeHorizontalDomain(model, xKind, options.TargetXTickCount);
            xScale = xKind switch
            {
                ChartAxisKind.Linear => Scale.Linear(horizontalDomain.DomainMin, horizontalDomain.DomainMax, plotArea.Left, plotArea.Right),
                ChartAxisKind.Time => Scale.Time(horizontalDomain.DomainMin, horizontalDomain.DomainMax, plotArea.Left, plotArea.Right),
                ChartAxisKind.Log => Scale.Log(horizontalDomain.DomainMin, horizontalDomain.DomainMax, plotArea.Left, plotArea.Right),
                _ => throw new InvalidOperationException("Unexpected horizontal axis kind."),
            };
            yScale = valueScale;

            for (int i = 0; i < horizontalDomain.TickValues.Count; i++)
            {
                double value = horizontalDomain.TickValues[i];
                xTicks.Add(new ChartTick(value, horizontalDomain.TickLabels[i], xScale.Map(value), false));
            }

            for (int i = 0; i < valueDomain.TickValues.Count; i++)
            {
                double value = valueDomain.TickValues[i];
                string label = valueDomain.TickLabels is not null
                    ? valueDomain.TickLabels[i]
                    : FormatNumericTick(value, valueDomain.TickStep);
                yTicks.Add(new ChartTick(value, label, yScale.Map(value), false));
            }
        }

        // ChartKind.Bar never reaches the non-category branch because its horizontal axis is linear/log value.
        List<ChartSeriesLayout> seriesLayouts = new(model.Series.Count);
        for (int seriesIndex = 0; seriesIndex < model.Series.Count; seriesIndex++)
        {
            ChartSeries series = model.Series[seriesIndex];
            List<ChartPointLayout> pointLayouts = new(series.Points.Count);
            for (int pointIndex = 0; pointIndex < series.Points.Count; pointIndex++)
            {
                ChartPoint point = series.Points[pointIndex];
                int categoryIndex = categoryAxis
                    ? ResolveCategoryIndex(point.X, categoryByValue, categories.Length)
                    : -1;
                double baseValue;
                double topValue;
                if (stacked is not null)
                {
                    StackedPoint stackedPoint = stacked[seriesIndex][pointIndex];
                    baseValue = stackedPoint.Base;
                    topValue = stackedPoint.Top;
                }
                else if (kind == ChartKind.Line)
                {
                    baseValue = point.Y;
                    topValue = point.Y;
                }
                else if (point.Y >= 0)
                {
                    baseValue = 0;
                    topValue = point.Y;
                }
                else
                {
                    baseValue = point.Y;
                    topValue = 0;
                }

                bool negative = point.Y < 0;
                double outerValue = negative ? baseValue : topValue;
                double innerValue = negative ? topValue : baseValue;
                ChartPointLayout layoutPoint;
                if (kind is ChartKind.Line or ChartKind.Area)
                {
                    double x = categoryAxis ? xScale.MapBandCenter(categoryIndex) : xScale.Map(point.X);
                    ScenePoint position = new(x, yScale.Map(outerValue));
                    ScenePoint basePosition = kind == ChartKind.Line
                        ? position
                        : new ScenePoint(x, yScale.Map(innerValue));
                    layoutPoint = new ChartPointLayout(
                        seriesIndex,
                        pointIndex,
                        point,
                        categoryIndex,
                        baseValue,
                        topValue,
                        position,
                        basePosition,
                        null);
                }
                else if (kind == ChartKind.Column)
                {
                    double center = xScale.MapBandCenter(categoryIndex);
                    double bandWidth = xScale.BandWidth;
                    double left;
                    double barWidth;
                    if (stacked is not null)
                    {
                        barWidth = bandWidth;
                        left = center - (barWidth / 2.0);
                    }
                    else
                    {
                        int groupCount = model.Series.Count;
                        barWidth = bandWidth / groupCount;
                        left = center - (bandWidth / 2.0) + (seriesIndex * barWidth);
                    }

                    double outerY = yScale.Map(outerValue);
                    double innerY = yScale.Map(innerValue);
                    SceneRect bar = new(left, Math.Min(outerY, innerY), barWidth, Math.Abs(outerY - innerY));
                    layoutPoint = new ChartPointLayout(
                        seriesIndex,
                        pointIndex,
                        point,
                        categoryIndex,
                        baseValue,
                        topValue,
                        new ScenePoint(left + (barWidth / 2.0), outerY),
                        new ScenePoint(left + (barWidth / 2.0), innerY),
                        bar);
                }
                else
                {
                    double center = yScale.MapBandCenter(categoryIndex);
                    double bandHeight = yScale.BandWidth;
                    double top;
                    double barHeight;
                    if (stacked is not null)
                    {
                        barHeight = bandHeight;
                        top = center - (barHeight / 2.0);
                    }
                    else
                    {
                        int groupCount = model.Series.Count;
                        barHeight = bandHeight / groupCount;
                        top = center - (bandHeight / 2.0) + (seriesIndex * barHeight);
                    }

                    double outerX = xScale.Map(outerValue);
                    double innerX = xScale.Map(innerValue);
                    SceneRect bar = new(Math.Min(outerX, innerX), top, Math.Abs(outerX - innerX), barHeight);
                    layoutPoint = new ChartPointLayout(
                        seriesIndex,
                        pointIndex,
                        point,
                        categoryIndex,
                        baseValue,
                        topValue,
                        new ScenePoint(outerX, top + (barHeight / 2.0)),
                        new ScenePoint(innerX, top + (barHeight / 2.0)),
                        bar);
                }

                pointLayouts.Add(layoutPoint);
            }

            seriesLayouts.Add(new ChartSeriesLayout(
                seriesIndex,
                series.Name,
                SeriesToken(seriesIndex),
                pointLayouts.AsReadOnly()));
        }

        return new ChartLayout(
            model,
            options,
            width,
            height,
            plotArea,
            titleBounds,
            legendBounds,
            legendItems.AsReadOnly(),
            xScale,
            yScale,
            horizontal,
            xKind,
            yKind,
            Array.AsReadOnly(categories),
            xTicks.AsReadOnly(),
            yTicks.AsReadOnly(),
            seriesLayouts.AsReadOnly());
    }

    internal static string SeriesToken(int seriesIndex) =>
        SeriesTokenPrefix + ((seriesIndex % 8) + 1).ToString(CultureInfo.InvariantCulture);

    internal static string FormatNumber(double value)
    {
        if (value == 0)
        {
            return "0";
        }

        return value.ToString("G12", CultureInfo.InvariantCulture);
    }

    internal static string FormatTableHeader(double x, ChartAxisKind xKind)
    {
        if (xKind == ChartAxisKind.Time && x >= DateTimeOffset.MinValue.ToUnixTimeMilliseconds() && x <= DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())
        {
            return DateTimeOffset.FromUnixTimeMilliseconds((long)Math.Round(x)).UtcDateTime
                .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }

        return FormatNumber(x);
    }

    private static void ValidateCategoryIndices(ChartModel model, int categoryCount)
    {
        foreach (ChartSeries series in model.Series)
        {
            foreach (ChartPoint point in series.Points)
            {
                if (point.X < 0 || point.X >= categoryCount || point.X != Math.Truncate(point.X))
                {
                    throw new ArgumentException(
                        $"Series '{series.Name}' contains X = {point.X.ToString("R", CultureInfo.InvariantCulture)}; category axes require integer indices between 0 and {categoryCount - 1}.",
                        nameof(model));
                }
            }
        }
    }

    private static int ResolveCategoryIndex(double x, Dictionary<double, int>? categoryByValue, int categoryCount)
    {
        if (categoryByValue is not null)
        {
            return categoryByValue[x];
        }

        return (int)x;
    }

    private static ValueAxisDomain ComputeValueDomain(
        ChartModel model,
        IReadOnlyList<IReadOnlyList<StackedPoint>>? stacked,
        bool isLog,
        bool includeZero,
        int targetTickCount)
    {
        if (isLog)
        {
            double logMin = double.PositiveInfinity;
            double logMax = double.NegativeInfinity;
            bool anyPositive = false;
            foreach (ChartSeries series in model.Series)
            {
                foreach (ChartPoint point in series.Points)
                {
                    if (point.Y <= 0)
                    {
                        throw new ArgumentException("Logarithmic value axes require strictly positive data values.", nameof(model));
                    }

                    logMin = Math.Min(logMin, point.Y);
                    logMax = Math.Max(logMax, point.Y);
                    anyPositive = true;
                }
            }

            if (!anyPositive)
            {
                return ComputeLogDomain(1, 10);
            }

            if (logMin == logMax)
            {
                logMin /= 10;
                logMax *= 10;
            }

            return ComputeLogDomain(logMin, logMax);
        }

        double min = double.PositiveInfinity;
        double max = double.NegativeInfinity;
        bool any = false;
        if (stacked is not null)
        {
            foreach (IReadOnlyList<StackedPoint> seriesPoints in stacked)
            {
                foreach (StackedPoint point in seriesPoints)
                {
                    min = Math.Min(min, point.Base);
                    max = Math.Max(max, point.Top);
                    any = true;
                }
            }
        }
        else
        {
            foreach (ChartSeries series in model.Series)
            {
                foreach (ChartPoint point in series.Points)
                {
                    min = Math.Min(min, point.Y);
                    max = Math.Max(max, point.Y);
                    any = true;
                }
            }

            if (any && includeZero)
            {
                min = Math.Min(min, 0);
                max = Math.Max(max, 0);
            }
        }

        if (!any)
        {
            min = 0;
            max = 1;
        }
        else if (min == max)
        {
            if (min == 0)
            {
                if (includeZero)
                {
                    min = 0;
                    max = 1;
                }
                else
                {
                    min = -1;
                    max = 1;
                }
            }
            else
            {
                double padding = Math.Abs(min) * 0.1;
                min -= padding;
                max += padding;
            }
        }

        IReadOnlyList<double> niceTicks = TickGenerator.Generate(min, max, targetTickCount);
        double domainMin = niceTicks[0];
        double domainMax = niceTicks[^1];
        double step = niceTicks.Count > 1
            ? niceTicks[1] - niceTicks[0]
            : TickGenerator.NiceStep(domainMax - domainMin, targetTickCount);
        return new ValueAxisDomain(domainMin, domainMax, niceTicks, step);
    }

    private static ValueAxisDomain ComputeLogDomain(double min, double max)
    {
        int exponentMin = (int)Math.Floor(Math.Log10(min) + 1e-12);
        int exponentMax = (int)Math.Ceiling(Math.Log10(max) - 1e-12);
        exponentMin = Math.Max(exponentMin, -323);
        exponentMax = Math.Min(exponentMax, 308);
        double domainMin = Math.Pow(10, exponentMin);
        double domainMax = Math.Pow(10, exponentMax);
        if (!double.IsFinite(domainMin) || domainMin <= 0 || !double.IsFinite(domainMax) || domainMin >= domainMax)
        {
            domainMin = min;
            domainMax = max;
        }

        bool includeMinor = exponentMax - exponentMin <= 2;
        List<double> tickValues = new();
        List<string> tickLabels = new();
        double tolerance = 1e-12;
        for (int exponent = exponentMin; exponent <= exponentMax; exponent++)
        {
            double decade = Math.Pow(10, exponent);
            for (int multiplierIndex = 0; multiplierIndex < (includeMinor ? 3 : 1); multiplierIndex++)
            {
                double multiplier = multiplierIndex switch
                {
                    0 => 1,
                    1 => 2,
                    _ => 5,
                };
                double candidate = multiplier * decade;
                if (candidate >= domainMin * (1 - tolerance) && candidate <= domainMax * (1 + tolerance))
                {
                    if (tickValues.Count == 0 || candidate > tickValues[^1])
                    {
                        tickValues.Add(candidate);
                        tickLabels.Add(candidate.ToString("G12", CultureInfo.InvariantCulture));
                    }
                }
            }
        }

        if (tickValues.Count == 0)
        {
            tickValues.Add(domainMin);
            tickValues.Add(domainMax);
            tickLabels.Add(domainMin.ToString("G12", CultureInfo.InvariantCulture));
            tickLabels.Add(domainMax.ToString("G12", CultureInfo.InvariantCulture));
        }

        return new ValueAxisDomain(domainMin, domainMax, tickValues, 0, tickLabels);
    }

    private static HorizontalAxisDomain ComputeHorizontalDomain(ChartModel model, ChartAxisKind kind, int targetTickCount)
    {
        List<double> values = new();
        foreach (ChartSeries series in model.Series)
        {
            foreach (ChartPoint point in series.Points)
            {
                values.Add(point.X);
            }
        }

        if (kind == ChartAxisKind.Time)
        {
            const double OneHour = 3_600_000;
            double min = values.Count == 0 ? 0 : values.Min();
            double max = values.Count == 0 ? 86_400_000 : values.Max();
            double minAllowed = DateTimeOffset.MinValue.ToUnixTimeMilliseconds();
            double maxAllowed = DateTimeOffset.MaxValue.ToUnixTimeMilliseconds();
            if (min < minAllowed || max > maxAllowed)
            {
                throw new ArgumentOutOfRangeException(nameof(model), "Time axis values must be within the DateTimeOffset range.");
            }

            if (min == max)
            {
                min = Math.Max(minAllowed, min - OneHour);
                max = Math.Min(maxAllowed, max + OneHour);
            }

            IReadOnlyList<double> timeTicks = TickGenerator.GenerateTime(min, max, targetTickCount);
            double first = timeTicks[0];
            double last = timeTicks[^1];
            if (first == last)
            {
                throw new ArgumentOutOfRangeException(nameof(model), "Time axis domain must span more than one tick.");
            }

            double span = last - first;
            double step = timeTicks.Count > 1
                ? Math.Abs(timeTicks[1] - timeTicks[0])
                : span;
            List<double> tickValues = new(timeTicks.Count);
            List<string> tickLabels = new(timeTicks.Count);
            foreach (double tickValue in timeTicks)
            {
                DateTimeOffset tick = DateTimeOffset.FromUnixTimeMilliseconds((long)Math.Round(tickValue));
                tickValues.Add(tickValue);
                tickLabels.Add(FormatTimeTick(tick, step, span));
            }

            return new HorizontalAxisDomain(first, last, tickValues, 0, tickLabels);
        }

        if (kind == ChartAxisKind.Log)
        {
            double logMin = double.PositiveInfinity;
            double logMax = double.NegativeInfinity;
            bool any = false;
            foreach (double value in values)
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Logarithmic horizontal axes require strictly positive data values.", nameof(model));
                }

                logMin = Math.Min(logMin, value);
                logMax = Math.Max(logMax, value);
                any = true;
            }

            ValueAxisDomain logDomain;
            if (!any)
            {
                logDomain = ComputeLogDomain(1, 10);
            }
            else
            {
                if (logMin == logMax)
                {
                    logMin /= 10;
                    logMax *= 10;
                }

                logDomain = ComputeLogDomain(logMin, logMax);
            }

            return new HorizontalAxisDomain(
                logDomain.DomainMin,
                logDomain.DomainMax,
                logDomain.TickValues,
                logDomain.TickStep,
                logDomain.TickLabels ?? []);
        }

        double minLinear = values.Count == 0 ? 0 : values.Min();
        double maxLinear = values.Count == 0 ? 1 : values.Max();
        if (minLinear == maxLinear)
        {
            if (minLinear == 0)
            {
                minLinear = -1;
                maxLinear = 1;
            }
            else
            {
                double padding = Math.Abs(minLinear) * 0.1;
                minLinear -= padding;
                maxLinear += padding;
            }
        }

        IReadOnlyList<double> niceTicks = TickGenerator.Generate(minLinear, maxLinear, targetTickCount);
        double domainMin = niceTicks[0];
        double domainMax = niceTicks[^1];
        double numericStep = niceTicks.Count > 1
            ? niceTicks[1] - niceTicks[0]
            : TickGenerator.NiceStep(domainMax - domainMin, targetTickCount);
        List<string> labels = new(niceTicks.Count);
        foreach (double tick in niceTicks)
        {
            labels.Add(FormatNumericTick(tick, numericStep));
        }

        return new HorizontalAxisDomain(domainMin, domainMax, niceTicks, numericStep, labels);
    }

    private static string FormatNumericTick(double value, double step)
    {
        int decimals = 0;
        if (step > 0 && step < 1)
        {
            decimals = (int)Math.Ceiling(-Math.Log10(step) - 1e-9);
        }

        decimals = Math.Clamp(decimals, 0, 12);
        double rounded = Math.Round(value, decimals, MidpointRounding.AwayFromZero);
        if (rounded == 0)
        {
            rounded = 0;
        }

        if (Math.Abs(rounded) >= 1e15)
        {
            return rounded.ToString("G12", CultureInfo.InvariantCulture);
        }

        return rounded.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
    }

    private static string FormatTimeTick(DateTimeOffset tick, double stepMilliseconds, double spanMilliseconds)
    {
        const double DayMilliseconds = 86_400_000;
        DateTime utc = tick.UtcDateTime;
        if (stepMilliseconds < 1000)
        {
            return utc.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
        }

        if (stepMilliseconds < 60_000)
        {
            return utc.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        }

        if (spanMilliseconds < DayMilliseconds)
        {
            return utc.ToString("HH:mm", CultureInfo.InvariantCulture);
        }

        if (stepMilliseconds < DayMilliseconds)
        {
            return utc.ToString("MMM d HH:mm", CultureInfo.InvariantCulture);
        }

        if (stepMilliseconds >= 300 * DayMilliseconds)
        {
            return utc.ToString("yyyy", CultureInfo.InvariantCulture);
        }

        if (spanMilliseconds >= 365 * DayMilliseconds)
        {
            return utc.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        }

        return utc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private readonly record struct ValueAxisDomain(
        double DomainMin,
        double DomainMax,
        IReadOnlyList<double> TickValues,
        double TickStep,
        IReadOnlyList<string>? TickLabels = null);

    private readonly record struct HorizontalAxisDomain(
        double DomainMin,
        double DomainMax,
        IReadOnlyList<double> TickValues,
        double TickStep,
        IReadOnlyList<string> TickLabels);
}
