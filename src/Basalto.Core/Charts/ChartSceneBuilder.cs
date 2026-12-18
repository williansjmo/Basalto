using Basalto.Core.Rendering;
using Basalto.Core.Theming;

namespace Basalto.Core.Charts;

/// <summary>
/// Builds a theme-neutral <see cref="RenderScene"/> from a <see cref="ChartLayout"/>: grid lines, axes,
/// mapped series geometry (lines, areas, columns or bars), tick labels, title and legend. Colors are emitted
/// as token names (resolved by CSS variables in web hosts or by a palette in native canvases).
/// </summary>
public static class ChartSceneBuilder
{
    /// <summary>Color token used for grid lines.</summary>
    public const string GridColorToken = "color.border.subtle";

    /// <summary>Color token used for axis lines.</summary>
    public const string AxisColorToken = "color.border.strong";

    /// <summary>Color token used for tick labels.</summary>
    public const string TickLabelColorToken = "color.onSurface.secondary";

    /// <summary>Color token used for the title and legend labels.</summary>
    public const string PrimaryTextColorToken = "color.onSurface.primary";

    /// <summary>Fill opacity of area series polygons.</summary>
    public const double AreaFillOpacity = 0.18;

    private const double GridStrokeWidth = 1;
    private const double AxisStrokeWidth = 1;
    private const double SeriesStrokeWidth = 2;
    private const double PointRadius = 2.5;
    private const double LegendSwatchSize = 10;
    private const double LegendSwatchRadius = 2;

    /// <summary>
    /// Builds the render scene for <paramref name="layout"/>, including accessible title and description.
    /// </summary>
    /// <param name="layout">Chart layout to render.</param>
    /// <returns>The immutable scene in DIP.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    public static RenderScene Build(ChartLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return Build(layout, ChartAccessibilitySummary.Create(layout));
    }

    /// <summary>
    /// Builds the render scene for <paramref name="layout"/> using a previously computed accessibility summary
    /// for the scene title and description.
    /// </summary>
    /// <param name="layout">Chart layout to render.</param>
    /// <param name="accessibility">Accessibility summary of the same layout.</param>
    /// <returns>The immutable scene in DIP.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> or <paramref name="accessibility"/> is null.</exception>
    public static RenderScene Build(ChartLayout layout, ChartAccessibilitySummary accessibility)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(accessibility);

        SceneRect plot = layout.PlotArea;
        List<SceneNode> nodes = new();
        SceneStroke gridStroke = new(GridColorToken, GridStrokeWidth);
        SceneStroke axisStroke = new(AxisColorToken, AxisStrokeWidth);

        // Value-axis grid lines.
        if (layout.IsHorizontal)
        {
            foreach (ChartTick tick in layout.XTicks)
            {
                if (!tick.IsCategory)
                {
                    nodes.Add(new SceneLine(
                        new ScenePoint(tick.Position, plot.Top),
                        new ScenePoint(tick.Position, plot.Bottom),
                        gridStroke));
                }
            }
        }
        else
        {
            foreach (ChartTick tick in layout.YTicks)
            {
                if (!tick.IsCategory)
                {
                    nodes.Add(new SceneLine(
                        new ScenePoint(plot.Left, tick.Position),
                        new ScenePoint(plot.Right, tick.Position),
                        gridStroke));
                }
            }
        }

        // Axis lines: bottom horizontal axis and left vertical axis.
        nodes.Add(new SceneLine(
            new ScenePoint(plot.Left, plot.Bottom),
            new ScenePoint(plot.Right, plot.Bottom),
            axisStroke));
        nodes.Add(new SceneLine(
            new ScenePoint(plot.Left, plot.Top),
            new ScenePoint(plot.Left, plot.Bottom),
            axisStroke));

        // Series geometry.
        foreach (ChartSeriesLayout series in layout.Series)
        {
            IReadOnlyList<ChartPointLayout> points = series.Points;
            if (points.Count == 0)
            {
                continue;
            }

            switch (layout.Model.Kind)
            {
                case ChartKind.Line:
                    AddLineSeries(nodes, series);
                    break;
                case ChartKind.Area:
                    AddAreaSeries(nodes, series);
                    break;
                default:
                    AddBarSeries(nodes, series, layout);
                    break;
            }
        }

        // Axis tick labels.
        foreach (ChartTick tick in layout.XTicks)
        {
            nodes.Add(new SceneText(
                tick.Label,
                new ScenePoint(tick.Position, plot.Bottom + 12),
                DesignTokens.FontSizeLabel,
                TickLabelColorToken,
                SceneTextAnchor.Middle,
                SceneTextBaseline.Middle));
        }

        foreach (ChartTick tick in layout.YTicks)
        {
            nodes.Add(new SceneText(
                tick.Label,
                new ScenePoint(plot.Left - 8, tick.Position),
                DesignTokens.FontSizeLabel,
                TickLabelColorToken,
                SceneTextAnchor.End,
                SceneTextBaseline.Middle));
        }

        // Title.
        if (layout.TitleBounds is { } titleBounds && layout.Model.Title is not null)
        {
            nodes.Add(new SceneText(
                layout.Model.Title,
                new ScenePoint(titleBounds.Left, titleBounds.CenterY),
                DesignTokens.FontSizeSubtitle,
                PrimaryTextColorToken,
                SceneTextAnchor.Start,
                SceneTextBaseline.Middle,
                SceneFontWeight.SemiBold));
        }

        // Legend.
        foreach (ChartLegendItem item in layout.LegendItems)
        {
            SceneRect swatch = new(
                item.Bounds.Left,
                item.Bounds.CenterY - (LegendSwatchSize / 2.0),
                LegendSwatchSize,
                LegendSwatchSize);
            nodes.Add(new SceneRectangle(
                swatch,
                item.ColorToken,
                cornerRadius: LegendSwatchRadius,
                title: item.Label));
            nodes.Add(new SceneText(
                item.Label,
                new ScenePoint(item.Bounds.Left + 16, item.Bounds.CenterY),
                DesignTokens.FontSizeLabel,
                PrimaryTextColorToken,
                SceneTextAnchor.Start,
                SceneTextBaseline.Middle));
        }

        return new RenderScene(
            new SceneSize(layout.Width, layout.Height),
            nodes,
            accessibility.Title,
            accessibility.Description);
    }

    private static void AddLineSeries(List<SceneNode> nodes, ChartSeriesLayout series)
    {
        IReadOnlyList<ChartPointLayout> points = series.Points;
        if (points.Count == 1)
        {
            ChartPointLayout point = points[0];
            nodes.Add(new SceneCircle(
                point.Position,
                PointRadius,
                series.ColorToken,
                title: PointTitle(series, point, null)));
            return;
        }

        List<ScenePoint> positions = new(points.Count);
        foreach (ChartPointLayout point in points)
        {
            positions.Add(point.Position);
        }

        nodes.Add(new ScenePolyline(
            positions,
            stroke: new SceneStroke(series.ColorToken, SeriesStrokeWidth),
            title: series.Name));
    }

    private static void AddAreaSeries(List<SceneNode> nodes, ChartSeriesLayout series)
    {
        IReadOnlyList<ChartPointLayout> points = series.Points;
        if (points.Count == 1)
        {
            ChartPointLayout point = points[0];
            nodes.Add(new SceneCircle(
                point.Position,
                PointRadius,
                series.ColorToken,
                title: PointTitle(series, point, null)));
            return;
        }

        List<ScenePoint> polygon = new(points.Count * 2);
        foreach (ChartPointLayout point in points)
        {
            polygon.Add(point.Position);
        }

        for (int i = points.Count - 1; i >= 0; i--)
        {
            polygon.Add(points[i].BasePosition);
        }

        nodes.Add(new ScenePolyline(
            polygon,
            fillToken: series.ColorToken,
            fillOpacity: AreaFillOpacity,
            isClosed: true,
            title: series.Name));

        List<ScenePoint> positions = new(points.Count);
        foreach (ChartPointLayout point in points)
        {
            positions.Add(point.Position);
        }

        nodes.Add(new ScenePolyline(
            positions,
            stroke: new SceneStroke(series.ColorToken, SeriesStrokeWidth),
            title: series.Name));
    }

    private static void AddBarSeries(List<SceneNode> nodes, ChartSeriesLayout series, ChartLayout layout)
    {
        foreach (ChartPointLayout point in series.Points)
        {
            if (point.Bar is not { } bar || bar.Width <= 0 || bar.Height <= 0)
            {
                continue;
            }

            nodes.Add(new SceneRectangle(
                bar,
                series.ColorToken,
                title: PointTitle(series, point, layout)));
        }
    }

    private static string PointTitle(ChartSeriesLayout series, ChartPointLayout point, ChartLayout? layout)
    {
        string value = ChartLayout.FormatNumber(point.DataPoint.Y);
        if (layout is not null && point.CategoryIndex >= 0 && point.CategoryIndex < layout.Categories.Count)
        {
            return $"{series.Name}, {layout.Categories[point.CategoryIndex]}: {value}";
        }

        return $"{series.Name}: {value}";
    }
}
