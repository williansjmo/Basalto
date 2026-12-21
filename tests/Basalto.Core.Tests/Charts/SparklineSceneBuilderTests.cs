using Basalto.Core.Charts;
using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Charts;

public sealed class SparklineSceneBuilderTests
{
    [Fact]
    public void Build_Line_EmitsStrokedPolylineAndExactSvg()
    {
        SparklineLayout layout = SparklineLayout.Create(new SparklineModel([10, 20, 30]), 104, 44);
        RenderScene scene = SparklineSceneBuilder.Build(layout);

        Assert.Equal(new SceneSize(104, 44), scene.Size);
        Assert.Equal("Sparkline", scene.Title);
        Assert.Equal(SparklineAccessibilitySummary.Create(layout).Description, scene.Description);

        ScenePolyline polyline = Assert.Single(scene.Nodes.OfType<ScenePolyline>());
        Assert.Equal(layout.Points.Select(point => point.Position), polyline.Points);
        Assert.Equal(SparklineSceneBuilder.SeriesColorToken, polyline.Stroke!.ColorToken);
        Assert.Equal(2, polyline.Stroke.Width);
        Assert.Equal(1, polyline.Stroke.Opacity);
        Assert.False(polyline.Stroke.IsDashed);
        Assert.Null(polyline.FillToken);
        Assert.Equal(1, polyline.FillOpacity);
        Assert.False(polyline.IsClosed);
        Assert.Null(polyline.Title);
        Assert.Empty(scene.Nodes.OfType<SceneRectangle>());
        Assert.Empty(scene.Nodes.OfType<SceneCircle>());

        string svg = SvgSceneRenderer.Render(scene, "spark");

        Assert.Equal(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"104\" height=\"44\" viewBox=\"0 0 104 44\" role=\"img\" aria-labelledby=\"spark-title spark-desc\">"
                + "<title id=\"spark-title\">Sparkline</title>"
                + "<desc id=\"spark-desc\">Sparkline line chart with 3 points. First 10, last 30, minimum 10, maximum 30.</desc>"
                + "<polyline points=\"2,41 52,22 102,3\" fill=\"none\" stroke=\"var(--bsl-chart-series-1)\" stroke-width=\"2\"/>"
                + "</svg>",
            svg);
    }

    [Fact]
    public void Build_Area_EmitsFilledPolygonAndStrokePolyline()
    {
        SparklineLayout layout = SparklineLayout.Create(
            new SparklineModel([10, 20, 30]),
            104,
            44,
            new SparklineLayoutOptions(SparklineKind.Area));
        RenderScene scene = SparklineSceneBuilder.Build(layout);

        List<ScenePolyline> polylines = scene.Nodes.OfType<ScenePolyline>().ToList();
        Assert.Equal(2, polylines.Count);
        ScenePolyline area = polylines[0];
        ScenePolyline line = polylines[1];

        Assert.True(area.IsClosed);
        Assert.Equal(SparklineSceneBuilder.SeriesColorToken, area.FillToken);
        Assert.Equal(SparklineSceneBuilder.AreaFillOpacity, area.FillOpacity);
        Assert.Null(area.Stroke);
        Assert.Equal(
            [
                new ScenePoint(2, 41),
                new ScenePoint(52, 22),
                new ScenePoint(102, 3),
                new ScenePoint(102, 42),
                new ScenePoint(2, 42),
            ],
            area.Points);

        Assert.False(line.IsClosed);
        Assert.Null(line.FillToken);
        Assert.Equal(SparklineSceneBuilder.SeriesColorToken, line.Stroke!.ColorToken);
        Assert.Equal(2, line.Stroke.Width);
        Assert.Equal(layout.Points.Select(point => point.Position), line.Points);

        string svg = SvgSceneRenderer.Render(scene, "spark");

        Assert.Equal(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"104\" height=\"44\" viewBox=\"0 0 104 44\" role=\"img\" aria-labelledby=\"spark-title spark-desc\">"
                + "<title id=\"spark-title\">Sparkline</title>"
                + "<desc id=\"spark-desc\">Sparkline area chart with 3 points. First 10, last 30, minimum 10, maximum 30.</desc>"
                + "<polygon points=\"2,41 52,22 102,3 102,42 2,42\" fill=\"var(--bsl-chart-series-1)\" fill-opacity=\"0.2\"/>"
                + "<polyline points=\"2,41 52,22 102,3\" fill=\"none\" stroke=\"var(--bsl-chart-series-1)\" stroke-width=\"2\"/>"
                + "</svg>",
            svg);
    }

    [Fact]
    public void Build_SingleValueLineOrArea_EmitsFilledCircleMarker()
    {
        foreach (SparklineKind kind in new[] { SparklineKind.Line, SparklineKind.Area })
        {
            var options = new SparklineLayoutOptions(kind, strokeWidth: 3);
            SparklineLayout layout = SparklineLayout.Create(new SparklineModel([7]), 50, 30, options);
            RenderScene scene = SparklineSceneBuilder.Build(layout);

            SceneCircle circle = Assert.Single(scene.Nodes.OfType<SceneCircle>());
            Assert.Empty(scene.Nodes.OfType<ScenePolyline>());
            Assert.Equal(new ScenePoint(25, 15), circle.Center);
            Assert.Equal(3, circle.Radius);
            Assert.Equal(SparklineSceneBuilder.SeriesColorToken, circle.FillToken);
            Assert.Equal(1, circle.FillOpacity);
            Assert.Null(circle.Stroke);
            Assert.Null(circle.Title);
        }
    }

    [Fact]
    public void Build_Column_EmitsVisibleBarsAndSkipsZeroHeightColumns()
    {
        SparklineLayout layout = SparklineLayout.Create(
            new SparklineModel([10, -5, 0, 15]),
            104,
            44,
            new SparklineLayoutOptions(SparklineKind.Column));
        RenderScene scene = SparklineSceneBuilder.Build(layout);

        List<SceneRectangle> bars = scene.Nodes.OfType<SceneRectangle>().ToList();
        Assert.Equal(3, bars.Count);
        Assert.Equal(layout.Points[0].Column!.Value, bars[0].Bounds);
        Assert.Equal(layout.Points[1].Column!.Value, bars[1].Bounds);
        Assert.Equal(layout.Points[3].Column!.Value, bars[2].Bounds);
        Assert.All(bars, bar =>
        {
            Assert.Equal(SparklineSceneBuilder.SeriesColorToken, bar.FillToken);
            Assert.Equal(1, bar.FillOpacity);
            Assert.Null(bar.Stroke);
            Assert.Null(bar.Title);
        });

        string svg = SvgSceneRenderer.Render(scene, "spark");

        Assert.Equal(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"104\" height=\"44\" viewBox=\"0 0 104 44\" role=\"img\" aria-labelledby=\"spark-title spark-desc\">"
                + "<title id=\"spark-title\">Sparkline</title>"
                + "<desc id=\"spark-desc\">Sparkline column chart with 4 points. First 10, last 15, minimum -5, maximum 15.</desc>"
                + "<rect x=\"4.5\" y=\"12\" width=\"20\" height=\"20\" fill=\"var(--bsl-chart-series-1)\"/>"
                + "<rect x=\"29.5\" y=\"32\" width=\"20\" height=\"10\" fill=\"var(--bsl-chart-series-1)\"/>"
                + "<rect x=\"79.5\" y=\"2\" width=\"20\" height=\"30\" fill=\"var(--bsl-chart-series-1)\"/>"
                + "</svg>",
            svg);
    }

    [Fact]
    public void Build_EmptyModel_HasNoNodesForEveryKind()
    {
        foreach (SparklineKind kind in Enum.GetValues<SparklineKind>())
        {
            SparklineLayout layout = SparklineLayout.Create(
                new SparklineModel([]),
                100,
                30,
                new SparklineLayoutOptions(kind));
            RenderScene scene = SparklineSceneBuilder.Build(layout);

            Assert.Empty(scene.Nodes);
            Assert.Equal("Sparkline", scene.Title);
            Assert.Equal("Sparkline has no data.", scene.Description);
        }
    }

    [Fact]
    public void Build_UsesProvidedSummaryEscapesSvgMetadataAndValidatesArguments()
    {
        var model = new SparklineModel([1, 2], "CPU <1> & \"q\"");
        SparklineLayout layout = SparklineLayout.Create(model, 100, 30);
        SparklineAccessibilitySummary summary = SparklineAccessibilitySummary.Create(layout);
        RenderScene scene = SparklineSceneBuilder.Build(layout, summary);

        Assert.Equal(summary.Title, scene.Title);
        Assert.Equal(summary.Description, scene.Description);

        string svg = SvgSceneRenderer.Render(scene, "cpu");

        Assert.Contains("<title id=\"cpu-title\">CPU &lt;1&gt; &amp; &quot;q&quot;</title>", svg);
        Assert.Contains(
            "<desc id=\"cpu-desc\">CPU &lt;1&gt; &amp; &quot;q&quot; line chart with 2 points. First 1, last 2, minimum 1, maximum 2.</desc>",
            svg);

        Assert.Equal("layout", Assert.Throws<ArgumentNullException>(() => SparklineSceneBuilder.Build(null!)).ParamName);
        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => SparklineSceneBuilder.Build(null!, summary)).ParamName);
        Assert.Equal(
            "accessibility",
            Assert.Throws<ArgumentNullException>(() => SparklineSceneBuilder.Build(layout, null!)).ParamName);
    }
}
