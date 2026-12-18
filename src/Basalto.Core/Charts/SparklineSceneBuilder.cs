using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// Builds a theme-neutral <see cref="RenderScene"/> from a <see cref="SparklineLayout"/>: a stroked
/// polyline, a filled area with a stroked top edge, or one filled rectangle per visible column. A
/// single-value line or area sparkline is drawn as a dotted marker. Colors are emitted as the
/// <see cref="SeriesColorToken"/> token.
/// </summary>
public static class SparklineSceneBuilder
{
    /// <summary>Color token used for the sparkline stroke, area fill and columns.</summary>
    public const string SeriesColorToken = "chart.series.1";

    /// <summary>Fill opacity used by area sparklines.</summary>
    public const double AreaFillOpacity = 0.2;

    /// <summary>
    /// Builds the render scene for <paramref name="layout"/>, including accessible title and description.
    /// </summary>
    /// <param name="layout">Sparkline layout to render.</param>
    /// <returns>The immutable scene in DIP.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    public static RenderScene Build(SparklineLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return Build(layout, SparklineAccessibilitySummary.Create(layout));
    }

    /// <summary>
    /// Builds the render scene for <paramref name="layout"/> using a previously computed accessibility
    /// summary for the scene title and description.
    /// </summary>
    /// <param name="layout">Sparkline layout to render.</param>
    /// <param name="accessibility">Accessibility summary of the same layout.</param>
    /// <returns>The immutable scene in DIP.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> or <paramref name="accessibility"/> is null.</exception>
    public static RenderScene Build(SparklineLayout layout, SparklineAccessibilitySummary accessibility)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(accessibility);

        List<SceneNode> nodes = new();
        IReadOnlyList<SparklinePointLayout> points = layout.Points;
        switch (layout.Options.Kind)
        {
            case SparklineKind.Line:
                AddLine(layout, points, nodes);
                break;
            case SparklineKind.Area:
                AddArea(layout, points, nodes);
                break;
            case SparklineKind.Column:
                AddColumns(points, nodes);
                break;
        }

        return new RenderScene(
            new SceneSize(layout.Width, layout.Height),
            nodes,
            accessibility.Title,
            accessibility.Description);
    }

    private static void AddLine(
        SparklineLayout layout,
        IReadOnlyList<SparklinePointLayout> points,
        List<SceneNode> nodes)
    {
        if (points.Count == 0)
        {
            return;
        }

        if (points.Count == 1)
        {
            nodes.Add(new SceneCircle(
                points[0].Position,
                layout.Options.StrokeWidth,
                fillToken: SeriesColorToken));
            return;
        }

        List<ScenePoint> linePoints = new(points.Count);
        foreach (SparklinePointLayout point in points)
        {
            linePoints.Add(point.Position);
        }

        nodes.Add(new ScenePolyline(
            linePoints,
            stroke: new SceneStroke(SeriesColorToken, layout.Options.StrokeWidth)));
    }

    private static void AddArea(
        SparklineLayout layout,
        IReadOnlyList<SparklinePointLayout> points,
        List<SceneNode> nodes)
    {
        if (points.Count == 0)
        {
            return;
        }

        if (points.Count == 1)
        {
            nodes.Add(new SceneCircle(
                points[0].Position,
                layout.Options.StrokeWidth,
                fillToken: SeriesColorToken));
            return;
        }

        List<ScenePoint> linePoints = new(points.Count);
        foreach (SparklinePointLayout point in points)
        {
            linePoints.Add(point.Position);
        }

        List<ScenePoint> areaPoints = new(linePoints.Count + 2);
        areaPoints.AddRange(linePoints);
        double baselineY = layout.PlotArea.Bottom;
        areaPoints.Add(new ScenePoint(linePoints[linePoints.Count - 1].X, baselineY));
        areaPoints.Add(new ScenePoint(linePoints[0].X, baselineY));
        nodes.Add(new ScenePolyline(
            areaPoints,
            fillToken: SeriesColorToken,
            fillOpacity: AreaFillOpacity,
            isClosed: true));
        nodes.Add(new ScenePolyline(
            linePoints,
            stroke: new SceneStroke(SeriesColorToken, layout.Options.StrokeWidth)));
    }

    private static void AddColumns(IReadOnlyList<SparklinePointLayout> points, List<SceneNode> nodes)
    {
        foreach (SparklinePointLayout point in points)
        {
            if (point.Column is { } column && column.Width > 0 && column.Height > 0)
            {
                nodes.Add(new SceneRectangle(column, fillToken: SeriesColorToken));
            }
        }
    }
}
