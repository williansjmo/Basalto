using Basalto.Core.Charts;
using Basalto.Core.Rendering;
using Basalto.Core.Theming;

namespace Basalto.Core.Tests.Charts;

public sealed class DonutChartSceneBuilderTests
{
    [Fact]
    public void Build_EmitsSlicePolygonsTitleAndLegend()
    {
        var model = new DonutChartModel(
            [
                new DonutSlice("A", 50),
                new DonutSlice("B", 30),
                new DonutSlice("C", 20),
            ],
            "Mix");
        DonutChartLayout layout = DonutChartLayout.Create(model, 300, 300);
        DonutChartAccessibilitySummary accessibility = DonutChartAccessibilitySummary.Create(layout);

        RenderScene scene = DonutChartSceneBuilder.Build(layout);

        Assert.Equal(new SceneSize(300, 300), scene.Size);
        Assert.Equal("Mix", scene.Title);
        Assert.Equal(accessibility.Description, scene.Description);
        Assert.Equal(10, scene.Nodes.Count);

        List<ScenePolyline> polygons = scene.Nodes.OfType<ScenePolyline>().ToList();
        Assert.Equal(3, polygons.Count);
        for (int index = 0; index < 3; index++)
        {
            ScenePolyline polygon = polygons[index];
            DonutSliceLayout slice = layout.Slices[index];
            Assert.True(polygon.IsClosed);
            Assert.Equal(slice.ColorToken, polygon.FillToken);
            Assert.Equal(1.0, polygon.FillOpacity);
            Assert.Null(polygon.Stroke);
            Assert.Equal(
                $"{slice.Label}: {slice.Value:0} ({(slice.Fraction * 100):0.##}%)",
                polygon.Title);
        }

        ScenePolyline first = polygons[0];
        Assert.Equal(66, first.Points.Count);
        AssertPoint(150, 64, first.Points[0]);
        AssertPoint(150, 288, first.Points[32]);
        AssertPoint(150, 243.2, first.Points[33]);
        AssertPoint(150, 108.8, first.Points[65]);
        Assert.Equal(42, polygons[1].Points.Count);
        Assert.Equal(28, polygons[2].Points.Count);

        SceneText title = scene.Nodes.OfType<SceneText>().First();
        Assert.Equal("Mix", title.Text);
        AssertPoint(16, 24, title.Position);
        Assert.Equal(DesignTokens.FontSizeSubtitle, title.FontSize);
        Assert.Equal(DonutChartSceneBuilder.PrimaryTextColorToken, title.ColorToken);
        Assert.Equal(SceneTextAnchor.Start, title.Anchor);
        Assert.Equal(SceneTextBaseline.Middle, title.Baseline);
        Assert.Equal(SceneFontWeight.SemiBold, title.Weight);

        List<SceneRectangle> swatches = scene.Nodes.OfType<SceneRectangle>().ToList();
        Assert.Equal(3, swatches.Count);
        for (int index = 0; index < 3; index++)
        {
            ChartLegendItem item = layout.LegendItems[index];
            SceneRectangle swatch = swatches[index];
            Assert.Equal(item.Bounds.Left, swatch.Bounds.Left, 9);
            Assert.Equal(item.Bounds.CenterY - 5, swatch.Bounds.Top, 9);
            Assert.Equal(10, swatch.Bounds.Width);
            Assert.Equal(10, swatch.Bounds.Height);
            Assert.Equal(2, swatch.CornerRadius);
            Assert.Equal(item.ColorToken, swatch.FillToken);
            Assert.Equal(item.Label, swatch.Title);
            Assert.Null(swatch.Stroke);

            SceneText label = scene.Nodes.OfType<SceneText>().Skip(1 + index).First();
            Assert.Equal(item.Label, label.Text);
            Assert.Equal(item.Bounds.Left + 16, label.Position.X, 9);
            Assert.Equal(item.Bounds.CenterY, label.Position.Y, 9);
            Assert.Equal(DesignTokens.FontSizeLabel, label.FontSize);
            Assert.Equal(DonutChartSceneBuilder.PrimaryTextColorToken, label.ColorToken);
            Assert.Equal(SceneTextAnchor.Start, label.Anchor);
            Assert.Equal(SceneTextBaseline.Middle, label.Baseline);
            Assert.Equal(SceneFontWeight.Regular, label.Weight);
        }
    }

    [Fact]
    public void Build_SkipsZeroSweepSlicesAndKeepsLegends()
    {
        var model = new DonutChartModel([new DonutSlice("Zero", 0), new DonutSlice("Only", 10)]);
        DonutChartLayout layout = DonutChartLayout.Create(model, 300, 300);

        RenderScene scene = DonutChartSceneBuilder.Build(layout);

        ScenePolyline polygon = Assert.Single(scene.Nodes.OfType<ScenePolyline>());
        Assert.Equal("chart.series.2", polygon.FillToken);
        Assert.Equal("Only: 10 (100%)", polygon.Title);
        Assert.Equal(2, scene.Nodes.OfType<SceneRectangle>().Count());
        Assert.Equal(2, scene.Nodes.OfType<SceneText>().Count());
        Assert.Equal("Donut chart", scene.Title);
    }

    [Fact]
    public void Build_EmptyModel_HasNoNodesAndReportsNoData()
    {
        DonutChartLayout layout = DonutChartLayout.Create(new DonutChartModel([]), 300, 300);

        RenderScene scene = DonutChartSceneBuilder.Build(layout);

        Assert.Empty(scene.Nodes);
        Assert.Equal("Donut chart", scene.Title);
        Assert.Equal("Donut chart has no data.", scene.Description);
    }

    [Fact]
    public void Build_UsesProvidedSummaryAndValidatesArguments()
    {
        var model = new DonutChartModel([new DonutSlice("A", 1)], "Mix");
        DonutChartLayout layout = DonutChartLayout.Create(model, 300, 300);
        DonutChartAccessibilitySummary summary = DonutChartAccessibilitySummary.Create(layout);

        RenderScene scene = DonutChartSceneBuilder.Build(layout, summary);

        Assert.Equal(summary.Title, scene.Title);
        Assert.Equal(summary.Description, scene.Description);
        Assert.Equal("layout", Assert.Throws<ArgumentNullException>(() => DonutChartSceneBuilder.Build(null!)).ParamName);
        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => DonutChartSceneBuilder.Build(null!, summary)).ParamName);
        Assert.Equal(
            "accessibility",
            Assert.Throws<ArgumentNullException>(() => DonutChartSceneBuilder.Build(layout, null!)).ParamName);
    }

    [Fact]
    public void Build_WithSvgRenderer_EmitsAccessibleSvg()
    {
        var model = new DonutChartModel(
            [new DonutSlice("A & <B>", 50), new DonutSlice("C", 50)],
            "Mix <1> & \"q\"");
        DonutChartLayout layout = DonutChartLayout.Create(model, 300, 300);
        RenderScene scene = DonutChartSceneBuilder.Build(layout);

        string svg = SvgSceneRenderer.Render(scene, "donut1");

        Assert.Contains("role=\"img\"", svg);
        Assert.Contains("aria-labelledby=\"donut1-title donut1-desc\"", svg);
        Assert.Contains("<title id=\"donut1-title\">Mix &lt;1&gt; &amp; &quot;q&quot;</title>", svg);
        Assert.Contains("<desc id=\"donut1-desc\">Donut chart with 2 slices and total 100. Slices: A &amp; &lt;B&gt; (50, 50%), C (50, 50%).</desc>", svg);
        Assert.Contains("<polygon points=\"", svg);
        Assert.Contains("fill=\"var(--bsl-chart-series-1)\"", svg);
        Assert.Contains("fill=\"var(--bsl-chart-series-2)\"", svg);
        Assert.Contains("<title>A &amp; &lt;B&gt;: 50 (50%)</title>", svg);
        Assert.Contains("rx=\"2\"", svg);
        Assert.Contains("fill=\"var(--bsl-color-on-surface-primary)\"", svg);
        Assert.DoesNotContain("NaN", svg, StringComparison.Ordinal);
    }

    private static void AssertPoint(double expectedX, double expectedY, ScenePoint actual)
    {
        Assert.Equal(expectedX, actual.X, 9);
        Assert.Equal(expectedY, actual.Y, 9);
    }
}
