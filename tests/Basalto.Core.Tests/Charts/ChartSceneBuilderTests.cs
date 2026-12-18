using Basalto.Core.Charts;
using Basalto.Core.Rendering;
using Basalto.Core.Theming;

namespace Basalto.Core.Tests.Charts;

public sealed class ChartSceneBuilderTests
{
    [Fact]
    public void Build_LineChart_EmitsGridAxesSeriesLabelsTitleAndLegend()
    {
        var model = new ChartModel(
            [
                new ChartSeries("A", [new ChartPoint(0, 0), new ChartPoint(10, 10)]),
                new ChartSeries("B", [new ChartPoint(0, 5), new ChartPoint(10, 2)]),
            ],
            ChartKind.Line,
            title: "Ventas");
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        RenderScene scene = ChartSceneBuilder.Build(layout);

        Assert.Equal(new SceneSize(400, 300), scene.Size);
        Assert.Equal("Ventas", scene.Title);
        Assert.Equal(ChartAccessibilitySummary.Create(layout).Description, scene.Description);

        List<SceneLine> lines = scene.Nodes.OfType<SceneLine>().ToList();
        int gridCount = layout.YTicks.Count;
        Assert.Equal(gridCount + 2, lines.Count);
        for (int i = 0; i < gridCount; i++)
        {
            SceneLine grid = lines[i];
            Assert.Equal(ChartSceneBuilder.GridColorToken, grid.Stroke.ColorToken);
            Assert.Equal(layout.PlotArea.Left, grid.Start.X);
            Assert.Equal(layout.PlotArea.Right, grid.End.X);
            Assert.Equal(layout.YTicks[i].Position, grid.Start.Y, 9);
            Assert.Equal(layout.YTicks[i].Position, grid.End.Y, 9);
        }

        SceneLine horizontalAxis = lines[gridCount];
        Assert.Equal(ChartSceneBuilder.AxisColorToken, horizontalAxis.Stroke.ColorToken);
        Assert.Equal(new ScenePoint(layout.PlotArea.Left, layout.PlotArea.Bottom), horizontalAxis.Start);
        Assert.Equal(new ScenePoint(layout.PlotArea.Right, layout.PlotArea.Bottom), horizontalAxis.End);
        SceneLine verticalAxis = lines[gridCount + 1];
        Assert.Equal(ChartSceneBuilder.AxisColorToken, verticalAxis.Stroke.ColorToken);
        Assert.Equal(new ScenePoint(layout.PlotArea.Left, layout.PlotArea.Top), verticalAxis.Start);
        Assert.Equal(new ScenePoint(layout.PlotArea.Left, layout.PlotArea.Bottom), verticalAxis.End);

        List<ScenePolyline> polylines = scene.Nodes.OfType<ScenePolyline>().ToList();
        Assert.Equal(2, polylines.Count);
        for (int seriesIndex = 0; seriesIndex < 2; seriesIndex++)
        {
            ScenePolyline polyline = polylines[seriesIndex];
            Assert.NotNull(polyline.Stroke);
            Assert.Equal($"chart.series.{seriesIndex + 1}", polyline.Stroke.ColorToken);
            Assert.Equal(2, polyline.Stroke.Width);
            Assert.Null(polyline.FillToken);
            Assert.False(polyline.IsClosed);
            Assert.Equal(model.Series[seriesIndex].Name, polyline.Title);
            Assert.Equal(
                layout.Series[seriesIndex].Points.Select(point => point.Position),
                polyline.Points);
        }

        SceneText title = Assert.Single(scene.Nodes.OfType<SceneText>(), text => text.Text == "Ventas");
        Assert.Equal(DesignTokens.FontSizeSubtitle, title.FontSize);
        Assert.Equal(ChartSceneBuilder.PrimaryTextColorToken, title.ColorToken);
        Assert.Equal(SceneFontWeight.SemiBold, title.Weight);
        Assert.Equal(layout.TitleBounds!.Value.Left, title.Position.X, 9);
        Assert.Equal(layout.TitleBounds.Value.CenterY, title.Position.Y, 9);

        List<SceneText> tickTexts = scene.Nodes
            .OfType<SceneText>()
            .Where(text => text.ColorToken == ChartSceneBuilder.TickLabelColorToken)
            .ToList();
        Assert.Equal(layout.XTicks.Count + layout.YTicks.Count, tickTexts.Count);
        for (int i = 0; i < layout.XTicks.Count; i++)
        {
            ChartTick tick = layout.XTicks[i];
            Assert.Contains(
                tickTexts,
                text => text.Text == tick.Label
                    && text.Anchor == SceneTextAnchor.Middle
                    && text.Baseline == SceneTextBaseline.Middle
                    && Math.Abs(text.Position.X - tick.Position) < 1e-9
                    && Math.Abs(text.Position.Y - (layout.PlotArea.Bottom + 12)) < 1e-9);
        }

        for (int i = 0; i < layout.YTicks.Count; i++)
        {
            ChartTick tick = layout.YTicks[i];
            Assert.Contains(
                tickTexts,
                text => text.Text == tick.Label
                    && text.Anchor == SceneTextAnchor.End
                    && text.Baseline == SceneTextBaseline.Middle
                    && Math.Abs(text.Position.X - (layout.PlotArea.Left - 8)) < 1e-9
                    && Math.Abs(text.Position.Y - tick.Position) < 1e-9);
        }

        List<SceneRectangle> legendSwatches = scene.Nodes.OfType<SceneRectangle>().ToList();
        Assert.Equal(2, legendSwatches.Count);
        for (int seriesIndex = 0; seriesIndex < 2; seriesIndex++)
        {
            SceneRectangle swatch = legendSwatches[seriesIndex];
            Assert.Equal($"chart.series.{seriesIndex + 1}", swatch.FillToken);
            Assert.Equal(model.Series[seriesIndex].Name, swatch.Title);
            Assert.Null(swatch.Stroke);
            ChartLegendItem item = layout.LegendItems[seriesIndex];
            Assert.Equal(item.Bounds.CenterY, swatch.Bounds.CenterY, 9);
            Assert.Equal(item.Bounds.Left, swatch.Bounds.Left, 9);
            Assert.Equal(10, swatch.Bounds.Width);
            Assert.Equal(10, swatch.Bounds.Height);
            Assert.Contains(
                scene.Nodes.OfType<SceneText>(),
                text => text.Text == item.Label
                    && text.ColorToken == ChartSceneBuilder.PrimaryTextColorToken
                    && Math.Abs(text.Position.X - (item.Bounds.Left + 16)) < 1e-9
                    && Math.Abs(text.Position.Y - item.Bounds.CenterY) < 1e-9);
        }
    }

    [Fact]
    public void Build_UsesAccessibilitySummaryForSceneTitleAndDescription()
    {
        var model = new ChartModel([new ChartSeries("A", [new ChartPoint(0, 1), new ChartPoint(1, 2)])]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(layout);
        RenderScene scene = ChartSceneBuilder.Build(layout, summary);

        Assert.Equal(summary.Title, scene.Title);
        Assert.Equal(summary.Description, scene.Description);
        Assert.Null(model.Title);
        Assert.DoesNotContain(
            scene.Nodes.OfType<SceneText>(),
            text => text.Weight == SceneFontWeight.SemiBold);
    }

    [Fact]
    public void Build_ValidatesArguments()
    {
        ChartLayout layout = ChartLayout.Create(
            new ChartModel([new ChartSeries("A", [new ChartPoint(0, 1)])]),
            400,
            300);

        Assert.Equal("layout", Assert.Throws<ArgumentNullException>(() => ChartSceneBuilder.Build(null!)).ParamName);
        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => ChartSceneBuilder.Build(null!, ChartAccessibilitySummary.Create(layout))).ParamName);
        Assert.Equal(
            "accessibility",
            Assert.Throws<ArgumentNullException>(() => ChartSceneBuilder.Build(layout, null!)).ParamName);
    }

    [Fact]
    public void Build_LineSinglePoint_EmitsCircleMarker()
    {
        var model = new ChartModel([new ChartSeries("Solo", [new ChartPoint(5, 7)])]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        RenderScene scene = ChartSceneBuilder.Build(layout);

        SceneCircle circle = Assert.Single(scene.Nodes.OfType<SceneCircle>());
        ChartPointLayout point = layout.Series[0].Points[0];
        Assert.Empty(scene.Nodes.OfType<ScenePolyline>());
        Assert.Equal(point.Position, circle.Center);
        Assert.Equal("chart.series.1", circle.FillToken);
        Assert.Equal("Solo: 7", circle.Title);
        Assert.Null(circle.Stroke);
    }

    [Fact]
    public void Build_Area_EmitsFilledClosedPolygonAndStroke()
    {
        var model = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 5), new ChartPoint(1, -2)])],
            ChartKind.Area);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        RenderScene scene = ChartSceneBuilder.Build(layout);

        List<ScenePolyline> polylines = scene.Nodes.OfType<ScenePolyline>().ToList();
        Assert.Equal(2, polylines.Count);
        ScenePolyline area = polylines[0];
        ScenePolyline stroke = polylines[1];
        ChartPointLayout first = layout.Series[0].Points[0];
        ChartPointLayout second = layout.Series[0].Points[1];

        Assert.True(area.IsClosed);
        Assert.Equal("chart.series.1", area.FillToken);
        Assert.Equal(ChartSceneBuilder.AreaFillOpacity, area.FillOpacity);
        Assert.Null(area.Stroke);
        Assert.Equal("S", area.Title);
        Assert.Equal([first.Position, second.Position, second.BasePosition, first.BasePosition], area.Points);

        Assert.False(stroke.IsClosed);
        Assert.Null(stroke.FillToken);
        Assert.Equal("chart.series.1", stroke.Stroke!.ColorToken);
        Assert.Equal([first.Position, second.Position], stroke.Points);
        Assert.Empty(scene.Nodes.OfType<SceneCircle>());

        ChartLayout singleLayout = ChartLayout.Create(
            new ChartModel([new ChartSeries("Solo", [new ChartPoint(2, 3)])], ChartKind.Area),
            400,
            300);
        RenderScene singleScene = ChartSceneBuilder.Build(singleLayout);
        SceneCircle circle = Assert.Single(singleScene.Nodes.OfType<SceneCircle>());
        Assert.Equal(singleLayout.Series[0].Points[0].Position, circle.Center);
        Assert.Equal("chart.series.1", circle.FillToken);
    }

    [Fact]
    public void Build_Column_EmitsBarRectanglesAndSkipsZeroHeightBars()
    {
        var model = new ChartModel(
            [
                new ChartSeries("S1", [new ChartPoint(0, 10), new ChartPoint(1, 0)]),
                new ChartSeries("S2", [new ChartPoint(0, 5), new ChartPoint(1, 15)]),
            ],
            ChartKind.Column,
            title: "Columnas",
            categories: ["A", "B"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300, new ChartLayoutOptions(showLegend: false));
        RenderScene scene = ChartSceneBuilder.Build(layout);

        List<SceneRectangle> bars = scene.Nodes.OfType<SceneRectangle>().ToList();
        Assert.Equal(3, bars.Count);

        ChartPointLayout s1a = layout.Series[0].Points[0];
        ChartPointLayout s1b = layout.Series[0].Points[1];
        ChartPointLayout s2a = layout.Series[1].Points[0];
        ChartPointLayout s2b = layout.Series[1].Points[1];
        Assert.NotNull(s1b.Bar);
        Assert.Equal(0, s1b.Bar.Value.Height);

        SceneRectangle bar1 = bars[0];
        SceneRectangle bar2 = bars[1];
        SceneRectangle bar3 = bars[2];
        Assert.Equal(s1a.Bar!.Value, bar1.Bounds);
        Assert.Equal("chart.series.1", bar1.FillToken);
        Assert.Equal("S1, A: 10", bar1.Title);
        Assert.Null(bar1.Stroke);
        Assert.Equal(s2a.Bar!.Value, bar2.Bounds);
        Assert.Equal("chart.series.2", bar2.FillToken);
        Assert.Equal("S2, A: 5", bar2.Title);
        Assert.Equal(s2b.Bar!.Value, bar3.Bounds);
        Assert.Equal("chart.series.2", bar3.FillToken);
        Assert.Equal("S2, B: 15", bar3.Title);

        Assert.Contains(scene.Nodes.OfType<SceneText>(), text => text.Text == "Columnas");
        Assert.DoesNotContain(scene.Nodes.OfType<ScenePolyline>(), _ => true);
        Assert.DoesNotContain(scene.Nodes.OfType<SceneCircle>(), _ => true);
    }

    [Fact]
    public void Build_Bar_UsesHorizontalValueGridLines()
    {
        var model = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 10), new ChartPoint(1, 20)])],
            ChartKind.Bar,
            categories: ["A", "B"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300, new ChartLayoutOptions(showLegend: false));
        RenderScene scene = ChartSceneBuilder.Build(layout);

        List<SceneLine> lines = scene.Nodes.OfType<SceneLine>().ToList();
        int gridCount = layout.XTicks.Count(tick => !tick.IsCategory);
        Assert.Equal(gridCount + 2, lines.Count);
        for (int i = 0; i < gridCount; i++)
        {
            ChartTick tick = layout.XTicks[i];
            SceneLine grid = lines[i];
            Assert.Equal(ChartSceneBuilder.GridColorToken, grid.Stroke.ColorToken);
            Assert.Equal(tick.Position, grid.Start.X, 9);
            Assert.Equal(tick.Position, grid.End.X, 9);
            Assert.Equal(layout.PlotArea.Top, grid.Start.Y);
            Assert.Equal(layout.PlotArea.Bottom, grid.End.Y);
        }

        List<SceneRectangle> bars = scene.Nodes.OfType<SceneRectangle>().ToList();
        Assert.Equal(2, bars.Count);
        Assert.Contains(bars, bar => bar.Bounds == layout.Series[0].Points[0].Bar!.Value
            && bar.Title == "S, A: 10");
        Assert.Contains(bars, bar => bar.Bounds == layout.Series[0].Points[1].Bar!.Value
            && bar.Title == "S, B: 20");
    }

    [Fact]
    public void Build_WithoutLegend_OmitsLegendNodes()
    {
        var model = new ChartModel([new ChartSeries("S", [new ChartPoint(0, 1), new ChartPoint(1, 2)])]);
        ChartLayout layout = ChartLayout.Create(
            model,
            400,
            300,
            new ChartLayoutOptions(showLegend: false));
        RenderScene scene = ChartSceneBuilder.Build(layout);

        Assert.Empty(scene.Nodes.OfType<SceneRectangle>());
        Assert.DoesNotContain(scene.Nodes.OfType<SceneText>(), text => text.Text == "S");
    }

    [Fact]
    public void Build_EmptyChart_EmitsAxesWithoutSeriesGeometry()
    {
        var model = new ChartModel([]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        RenderScene scene = ChartSceneBuilder.Build(layout);

        Assert.Equal("Line chart", scene.Title);
        Assert.Equal("Line chart has no data.", scene.Description);
        Assert.Equal(layout.YTicks.Count + 2, scene.Nodes.OfType<SceneLine>().Count());
        Assert.Empty(scene.Nodes.OfType<ScenePolyline>());
        Assert.Empty(scene.Nodes.OfType<SceneCircle>());
        Assert.Empty(scene.Nodes.OfType<SceneRectangle>());
        Assert.DoesNotContain(scene.Nodes.OfType<SceneText>(), text => text.Text == "Line chart");
        Assert.Contains(
            scene.Nodes.OfType<SceneText>(),
            text => text.ColorToken == ChartSceneBuilder.TickLabelColorToken && text.Text == layout.XTicks[0].Label);
    }
}
