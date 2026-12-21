using Basalto.Core.Charts;
using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Charts;

public sealed class ChartLayoutTests
{
    [Fact]
    public void Create_ValidatesModelSizeAndOptions()
    {
        ChartModel model = new([new ChartSeries("A", [new ChartPoint(0, 1)])]);

        Assert.Equal(
            "model",
            Assert.Throws<ArgumentNullException>(() => ChartLayout.Create(null!, 300, 200)).ParamName);
        Assert.Equal(
            "width",
            Assert.Throws<ArgumentOutOfRangeException>(() => ChartLayout.Create(model, 0, 200)).ParamName);
        Assert.Equal(
            "width",
            Assert.Throws<ArgumentOutOfRangeException>(() => ChartLayout.Create(model, double.NaN, 200)).ParamName);
        Assert.Equal(
            "height",
            Assert.Throws<ArgumentOutOfRangeException>(() => ChartLayout.Create(model, 300, -1)).ParamName);
        Assert.Equal(
            "width",
            Assert.Throws<ArgumentException>(() => ChartLayout.Create(model, 72, 200)).ParamName);
        Assert.Equal(
            "height",
            Assert.Throws<ArgumentException>(() => ChartLayout.Create(model, 300, 48)).ParamName);
        Assert.NotNull(ChartLayout.Create(model, 300, 200, null));
    }

    [Fact]
    public void OptionsAndMargins_ValidateValues()
    {
        Assert.Equal(ChartMargins.Default, new ChartLayoutOptions().Margins);
        Assert.Equal(ChartAxisKind.Auto, new ChartLayoutOptions().XAxisKind);
        Assert.True(new ChartLayoutOptions().ShowLegend);
        Assert.Equal(new ChartMargins(56, 12, 16, 36), ChartMargins.Default);
        Assert.Equal(72, ChartMargins.Default.Horizontal);
        Assert.Equal(48, ChartMargins.Default.Vertical);

        Assert.Equal(
            "xAxisKind",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartLayoutOptions(xAxisKind: (ChartAxisKind)99)).ParamName);
        Assert.Equal(
            "yAxisKind",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartLayoutOptions(yAxisKind: (ChartAxisKind)99)).ParamName);
        Assert.Equal(
            "targetXTickCount",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartLayoutOptions(targetXTickCount: 0)).ParamName);
        Assert.Equal(
            "targetXTickCount",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartLayoutOptions(targetXTickCount: TickGenerator.MaxTargetTickCount + 1)).ParamName);
        Assert.Equal(
            "targetYTickCount",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartLayoutOptions(targetYTickCount: 0)).ParamName);
        Assert.Equal(
            "categoryPadding",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartLayoutOptions(categoryPadding: 1)).ParamName);
        Assert.Equal(
            "categoryPadding",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartLayoutOptions(categoryPadding: double.NaN)).ParamName);

        Assert.Equal(
            "left",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartMargins(-1, 0, 0, 0)).ParamName);
        Assert.Equal(
            "top",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartMargins(0, double.PositiveInfinity, 0, 0)).ParamName);
        Assert.Equal(
            "right",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartMargins(0, 0, -0.1, 0)).ParamName);
        Assert.Equal(
            "bottom",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartMargins(0, 0, 0, double.NaN)).ParamName);
    }

    [Fact]
    public void LineLayout_ComputesPlotAreaLegendAndMappedPoints()
    {
        ChartSeries series = new("A", [new ChartPoint(0, 0), new ChartPoint(10, 10)]);
        var model = new ChartModel([series]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);

        Assert.Same(model, layout.Model);
        Assert.Equal(400, layout.Width);
        Assert.Equal(300, layout.Height);
        Assert.False(layout.IsHorizontal);
        Assert.Equal(ChartAxisKind.Linear, layout.XAxisKind);
        Assert.Equal(ChartAxisKind.Linear, layout.YAxisKind);
        Assert.Empty(layout.Categories);
        Assert.Null(layout.TitleBounds);
        Assert.Equal(new SceneRect(56, 12, 328, 20), layout.LegendBounds);
        Assert.Equal(new SceneRect(56, 36, 328, 228), layout.PlotArea);

        ChartLegendItem legend = Assert.Single(layout.LegendItems);
        Assert.Equal(0, legend.SeriesIndex);
        Assert.Equal("A", legend.Label);
        Assert.Equal("chart.series.1", legend.ColorToken);
        Assert.Equal(new SceneRect(56, 12, 328, 20), legend.Bounds);

        Assert.Equal("0", layout.XTicks[0].Label);
        Assert.Equal("10", layout.XTicks[^1].Label);
        Assert.Equal(6, layout.XTicks.Count);
        Assert.Equal(56, layout.XTicks[0].Position, 9);
        Assert.Equal(384, layout.XTicks[^1].Position, 9);
        Assert.Equal("0", layout.YTicks[0].Label);
        Assert.Equal(264, layout.YTicks[0].Position, 9);
        Assert.Equal("10", layout.YTicks[^1].Label);
        Assert.Equal(36, layout.YTicks[^1].Position, 9);
        Assert.All(layout.XTicks, tick => Assert.False(tick.IsCategory));

        ChartSeriesLayout seriesLayout = Assert.Single(layout.Series);
        Assert.Equal("A", seriesLayout.Name);
        Assert.Equal("chart.series.1", seriesLayout.ColorToken);
        ChartPointLayout first = seriesLayout.Points[0];
        ChartPointLayout second = seriesLayout.Points[1];
        Assert.Equal(0, first.SeriesIndex);
        Assert.Equal(0, first.PointIndex);
        Assert.Equal(-1, first.CategoryIndex);
        Assert.Equal(new ChartPoint(0, 0), first.DataPoint);
        Assert.Equal(new ScenePoint(56, 264), first.Position);
        Assert.Equal(first.Position, first.BasePosition);
        Assert.Null(first.Bar);
        Assert.Equal(new ScenePoint(384, 36), second.Position);
        Assert.Equal(second.Position, second.BasePosition);
        Assert.Equal(0, first.BaseValue);
        Assert.Equal(0, first.TopValue);
        Assert.Equal(10, second.BaseValue);
        Assert.Equal(10, second.TopValue);
        Assert.False(first.IsNegative);
    }

    [Fact]
    public void Layout_HeaderReservesTitleAndLegendRowsAndCyclesSeriesTokens()
    {
        ChartSeries[] series = Enumerable.Range(0, 10)
            .Select(i => new ChartSeries($"S{i}", [new ChartPoint(0, i)]))
            .ToArray();
        var model = new ChartModel(series, ChartKind.Line, false, "Ventas");
        ChartLayout layout = ChartLayout.Create(model, 500, 300);

        Assert.Equal(new SceneRect(56, 12, 428, 24), layout.TitleBounds);
        Assert.Equal(new SceneRect(56, 40, 428, 20), layout.LegendBounds);
        Assert.Equal(new SceneRect(56, 64, 428, 200), layout.PlotArea);
        Assert.Equal(10, layout.LegendItems.Count);
        Assert.Equal("chart.series.1", layout.LegendItems[0].ColorToken);
        Assert.Equal("chart.series.8", layout.LegendItems[7].ColorToken);
        Assert.Equal("chart.series.1", layout.LegendItems[8].ColorToken);
        Assert.Equal("chart.series.2", layout.LegendItems[9].ColorToken);
        Assert.Equal(42.8, layout.LegendItems[0].Bounds.Width, 9);
        Assert.Equal(56, layout.LegendItems[0].Bounds.Left, 9);
        Assert.Equal(98.8, layout.LegendItems[1].Bounds.Left, 9);
        Assert.Equal("chart.series.2", layout.LegendItems[9].ColorToken);
        Assert.Equal("chart.series.1", layout.Series[8].ColorToken);

        ChartLayout hidden = ChartLayout.Create(
            new ChartModel([new ChartSeries("A", [new ChartPoint(0, 1)])]),
            400,
            300,
            new ChartLayoutOptions(showLegend: false));
        Assert.Null(hidden.LegendBounds);
        Assert.Empty(hidden.LegendItems);
        Assert.Equal(new SceneRect(56, 12, 328, 252), hidden.PlotArea);
        Assert.Equal(12, hidden.PlotArea.Top);
    }

    [Fact]
    public void LineLayout_SinglePointExpandsBothDomains()
    {
        var model = new ChartModel([new ChartSeries("Solo", [new ChartPoint(5, 7)])]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);

        Assert.Equal(6, layout.YScale.DomainMin);
        Assert.Equal(8, layout.YScale.DomainMax);
        ChartPointLayout point = layout.Series[0].Points[0];
        Assert.Equal(150, point.Position.Y, 9);
        Assert.Equal(56 + (328 * 0.5), point.Position.X, 9);

        var zeroModel = new ChartModel([new ChartSeries("Cero", [new ChartPoint(0, 0)])]);
        ChartLayout zeroLayout = ChartLayout.Create(zeroModel, 400, 300);
        Assert.Equal(-1, zeroLayout.XScale.DomainMin);
        Assert.Equal(1, zeroLayout.XScale.DomainMax);
        Assert.Equal(-1, zeroLayout.YScale.DomainMin);
        Assert.Equal(1, zeroLayout.YScale.DomainMax);
    }

    [Fact]
    public void LineLayout_EmptyModelHasDefaultAxesAndNoSeries()
    {
        var model = new ChartModel([]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);

        Assert.Empty(layout.Series);
        Assert.Empty(layout.LegendItems);
        Assert.Null(layout.LegendBounds);
        Assert.Empty(layout.Categories);
        Assert.Equal(0, layout.XScale.DomainMin);
        Assert.Equal(1, layout.XScale.DomainMax);
        Assert.Equal(0, layout.YScale.DomainMin);
        Assert.Equal(1, layout.YScale.DomainMax);
        Assert.NotEmpty(layout.XTicks);
        Assert.NotEmpty(layout.YTicks);
        Assert.Equal(new SceneRect(56, 12, 328, 252), layout.PlotArea);
    }

    [Fact]
    public void ColumnLayout_GroupsBarsWithinCategoryBand()
    {
        var model = new ChartModel(
            [
                new ChartSeries("S1", [new ChartPoint(0, 10), new ChartPoint(1, 20)]),
                new ChartSeries("S2", [new ChartPoint(0, 5), new ChartPoint(1, 15)]),
            ],
            ChartKind.Column,
            title: null,
            categories: ["A", "B"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);

        Assert.False(layout.IsHorizontal);
        Assert.Equal(ChartAxisKind.Category, layout.XAxisKind);
        Assert.Equal(ChartAxisKind.Linear, layout.YAxisKind);
        Assert.Equal(["A", "B"], layout.Categories);
        Assert.Equal(2, layout.XTicks.Count);
        Assert.True(layout.XTicks[0].IsCategory);
        Assert.Equal("A", layout.XTicks[0].Label);
        Assert.Equal(138, layout.XTicks[0].Position, 9);
        Assert.Equal(302, layout.XTicks[1].Position, 9);
        Assert.Equal(5, layout.YTicks.Count);
        Assert.Equal(["0", "5", "10", "15", "20"], layout.YTicks.Select(t => t.Label));

        ChartPointLayout s1a = layout.Series[0].Points[0];
        ChartPointLayout s2a = layout.Series[1].Points[0];
        Assert.Equal(0, s1a.CategoryIndex);
        Assert.Equal(0, s2a.CategoryIndex);
        SceneRect bar1 = Assert.NotNull(s1a.Bar);
        SceneRect bar2 = Assert.NotNull(s2a.Bar);
        Assert.Equal(72.4, bar1.Left, 9);
        Assert.Equal(65.6, bar1.Width, 9);
        Assert.Equal(150, bar1.Top, 9);
        Assert.Equal(114, bar1.Height, 9);
        Assert.Equal(138, bar2.Left, 9);
        Assert.Equal(65.6, bar2.Width, 9);
        Assert.Equal(207, bar2.Top, 9);
        Assert.Equal(57, bar2.Height, 9);
        Assert.Equal(0, s1a.BaseValue);
        Assert.Equal(10, s1a.TopValue);
        Assert.Equal(150, s1a.Position.Y, 9);
        Assert.Equal(264, s1a.BasePosition.Y, 9);
        Assert.Equal(bar1.CenterX, s1a.Position.X, 9);

        ChartPointLayout s2b = layout.Series[1].Points[1];
        SceneRect bar2b = Assert.NotNull(s2b.Bar);
        Assert.Equal(302 - (131.2 / 2.0) + 65.6, bar2b.Left, 9);
        Assert.Equal(bar1.Width, bar2b.Width, 9);
    }

    [Fact]
    public void ColumnLayout_StackedSeparatesPositiveAndNegativeTotals()
    {
        var model = new ChartModel(
            [
                new ChartSeries("P1", [new ChartPoint(0, 10)]),
                new ChartSeries("P2", [new ChartPoint(0, 15)]),
                new ChartSeries("N1", [new ChartPoint(0, -5)]),
                new ChartSeries("N2", [new ChartPoint(0, -7)]),
            ],
            ChartKind.Column,
            stacked: true,
            categories: ["A"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);

        ChartPointLayout p1 = layout.Series[0].Points[0];
        ChartPointLayout p2 = layout.Series[1].Points[0];
        ChartPointLayout n1 = layout.Series[2].Points[0];
        ChartPointLayout n2 = layout.Series[3].Points[0];
        Assert.Equal(0, p1.BaseValue);
        Assert.Equal(10, p1.TopValue);
        Assert.Equal(10, p2.BaseValue);
        Assert.Equal(25, p2.TopValue);
        Assert.Equal(-5, n1.BaseValue);
        Assert.Equal(0, n1.TopValue);
        Assert.Equal(-12, n2.BaseValue);
        Assert.Equal(-5, n2.TopValue);
        Assert.Equal(-20, layout.YScale.DomainMin);
        Assert.Equal(30, layout.YScale.DomainMax);

        SceneRect bar1 = Assert.NotNull(p1.Bar);
        SceneRect bar2 = Assert.NotNull(p2.Bar);
        SceneRect neg1 = Assert.NotNull(n1.Bar);
        SceneRect neg2 = Assert.NotNull(n2.Bar);
        Assert.Equal(bar1.Left, bar2.Left, 9);
        Assert.Equal(bar1.Width, bar2.Width, 9);
        Assert.Equal(bar1.Left, neg1.Left, 9);
        Assert.Equal(bar1.Width, neg1.Width, 9);
        Assert.Equal(bar1.Left, neg2.Left, 9);
        Assert.True(bar1.Top >= layout.PlotArea.Top && bar1.Bottom <= layout.PlotArea.Bottom);
        Assert.True(neg2.Top >= layout.PlotArea.Top && neg2.Bottom <= layout.PlotArea.Bottom);
        Assert.Equal(bar1.Top, bar2.Bottom, 9);
        Assert.True(bar2.Bottom > bar2.Top);
        Assert.Equal(neg1.Bottom, n1.Position.Y, 9);
        Assert.Equal(neg1.Top, n1.BasePosition.Y, 9);
        Assert.Equal(neg2.Bottom, n2.Position.Y, 9);
        Assert.Equal(neg1.Bottom, neg2.Top, 9);
        Assert.True(neg2.Bottom > neg1.Bottom);
        Assert.True(neg1.Bottom > neg1.Top);
    }

    [Fact]
    public void BarLayout_UsesHorizontalBarsAndCategoryVerticalScale()
    {
        var model = new ChartModel(
            [
                new ChartSeries("S1", [new ChartPoint(0, 10), new ChartPoint(1, 20)]),
                new ChartSeries("S2", [new ChartPoint(0, 5), new ChartPoint(1, 15)]),
            ],
            ChartKind.Bar,
            categories: ["A", "B"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);

        Assert.True(layout.IsHorizontal);
        Assert.Equal(ChartAxisKind.Linear, layout.XAxisKind);
        Assert.Equal(ChartAxisKind.Category, layout.YAxisKind);
        Assert.Equal(ScaleKind.Category, layout.YScale.Kind);
        Assert.Equal(ScaleKind.Linear, layout.XScale.Kind);
        Assert.Equal(2, layout.YTicks.Count);
        Assert.True(layout.YTicks[0].IsCategory);
        Assert.Equal("A", layout.YTicks[0].Label);
        Assert.Equal(93, layout.YTicks[0].Position, 9);
        Assert.Equal(207, layout.YTicks[1].Position, 9);
        Assert.Equal(["0", "5", "10", "15", "20"], layout.XTicks.Select(t => t.Label));
        Assert.True(layout.XTicks.All(t => !t.IsCategory));

        ChartPointLayout s1a = layout.Series[0].Points[0];
        ChartPointLayout s2a = layout.Series[1].Points[0];
        SceneRect bar1 = Assert.NotNull(s1a.Bar);
        SceneRect bar2 = Assert.NotNull(s2a.Bar);
        Assert.Equal(56, bar1.Left, 9);
        Assert.Equal(164, bar1.Width, 9);
        Assert.Equal(47.4, bar1.Top, 9);
        Assert.Equal(45.6, bar1.Height, 9);
        Assert.Equal(56, bar2.Left, 9);
        Assert.Equal(82, bar2.Width, 9);
        Assert.Equal(93, bar2.Top, 9);
        Assert.Equal(45.6, bar2.Height, 9);
        Assert.Equal(220, s1a.Position.X, 9);
        Assert.Equal(70.2, s1a.Position.Y, 9);
        Assert.Equal(bar1.CenterY, s1a.Position.Y, 9);
        Assert.Equal(bar1.CenterY, s1a.BasePosition.Y, 9);
    }

    [Fact]
    public void AreaLayout_UsesZeroBaselineAndHandlesNegativeValues()
    {
        var model = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 5), new ChartPoint(1, -2)])],
            ChartKind.Area);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);

        Assert.Equal(-2, layout.YScale.DomainMin);
        Assert.Equal(6, layout.YScale.DomainMax);
        ChartPointLayout positive = layout.Series[0].Points[0];
        ChartPointLayout negative = layout.Series[0].Points[1];
        Assert.Equal(0, positive.BaseValue);
        Assert.Equal(5, positive.TopValue);
        Assert.Equal(-2, negative.BaseValue);
        Assert.Equal(0, negative.TopValue);
        Assert.True(negative.IsNegative);
        Assert.Equal(layout.YScale.Map(0), positive.BasePosition.Y, 9);
        Assert.Equal(layout.YScale.Map(5), positive.Position.Y, 9);
        Assert.Equal(layout.YScale.Map(-2), negative.Position.Y, 9);
        Assert.Equal(layout.YScale.Map(0), negative.BasePosition.Y, 9);
        Assert.True(negative.Position.Y > negative.BasePosition.Y);
        Assert.True(positive.Position.Y < positive.BasePosition.Y);
    }

    [Fact]
    public void StackedAreaLayout_UsesAccumulatedExtents()
    {
        var model = new ChartModel(
            [
                new ChartSeries("A", [new ChartPoint(0, 2), new ChartPoint(1, 1)]),
                new ChartSeries("B", [new ChartPoint(0, 3), new ChartPoint(1, 4)]),
            ],
            ChartKind.Area,
            stacked: true);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);

        ChartPointLayout a1 = layout.Series[1].Points[0];
        ChartPointLayout b1 = layout.Series[1].Points[1];
        Assert.Equal(2, a1.BaseValue);
        Assert.Equal(5, a1.TopValue);
        Assert.Equal(1, b1.BaseValue);
        Assert.Equal(5, b1.TopValue);
        Assert.Equal(layout.YScale.Map(2), a1.BasePosition.Y, 9);
        Assert.Equal(layout.YScale.Map(5), a1.Position.Y, 9);
    }

    [Fact]
    public void CategoryAxis_DerivesLabelsFromDistinctXAndRejectsInvalidIndices()
    {
        var derived = new ChartModel(
            [
                new ChartSeries("S", [new ChartPoint(5, 1), new ChartPoint(1, 2)]),
            ],
            ChartKind.Column);
        ChartLayout layout = ChartLayout.Create(derived, 400, 300);

        Assert.Equal(["1", "5"], layout.Categories);
        Assert.Equal(1, layout.Series[0].Points[0].CategoryIndex);
        Assert.Equal(0, layout.Series[0].Points[1].CategoryIndex);
        Assert.Equal("1", layout.XTicks[0].Label);
        Assert.Equal("5", layout.XTicks[1].Label);

        var withLabels = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0.5, 1)])],
            ChartKind.Column,
            categories: ["A"]);
        Assert.Equal(
            "model",
            Assert.Throws<ArgumentException>(() => ChartLayout.Create(withLabels, 400, 300)).ParamName);

        var outOfRange = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(2, 1)])],
            ChartKind.Column,
            categories: ["A", "B"]);
        Assert.Equal(
            "model",
            Assert.Throws<ArgumentException>(() => ChartLayout.Create(outOfRange, 400, 300)).ParamName);

        var categoryLine = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 1), new ChartPoint(1, 2)])],
            ChartKind.Line,
            categories: ["A", "B"]);
        ChartLayout lineLayout = ChartLayout.Create(categoryLine, 400, 300);
        Assert.Equal(ChartAxisKind.Category, lineLayout.XAxisKind);
        Assert.Equal(2, lineLayout.XTicks.Count);
        Assert.True(lineLayout.XTicks[0].IsCategory);

        var explicitCategory = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(10, 1), new ChartPoint(20, 2)])],
            ChartKind.Line);
        ChartLayout explicitLayout = ChartLayout.Create(
            explicitCategory,
            400,
            300,
            new ChartLayoutOptions(xAxisKind: ChartAxisKind.Category));
        Assert.Equal(["10", "20"], explicitLayout.Categories);
        Assert.Equal(2, explicitLayout.XTicks.Count);
    }

    [Fact]
    public void TimeAxis_GeneratesUtcTicksAndLabels()
    {
        double start = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();
        double end = start + (3 * 3_600_000);
        var model = new ChartModel(
            [
                new ChartSeries("S", [new ChartPoint(start, 1), new ChartPoint(start + 3_600_000, 2), new ChartPoint(end, 3)]),
            ],
            ChartKind.Line);
        ChartLayout layout = ChartLayout.Create(
            model,
            480,
            300,
            new ChartLayoutOptions(xAxisKind: ChartAxisKind.Time, targetXTickCount: 4));

        Assert.Equal(ChartAxisKind.Time, layout.XAxisKind);
        Assert.Equal(ScaleKind.Time, layout.XScale.Kind);
        Assert.Equal(["00:00", "01:00", "02:00", "03:00"], layout.XTicks.Select(t => t.Label));
        Assert.Equal(start, layout.XTicks[0].Value);
        Assert.Equal(end, layout.XTicks[^1].Value);
        Assert.Equal(56, layout.XTicks[0].Position, 9);
        Assert.Equal(464, layout.XTicks[^1].Position, 9);
        Assert.Equal(56, layout.Series[0].Points[0].Position.X, 9);
        Assert.Equal(464, layout.Series[0].Points[2].Position.X, 9);

        double equal = start;
        var equalModel = new ChartModel([new ChartSeries("S", [new ChartPoint(equal, 5)])]);
        ChartLayout equalLayout = ChartLayout.Create(
            equalModel,
            400,
            300,
            new ChartLayoutOptions(xAxisKind: ChartAxisKind.Time));
        Assert.True(equalLayout.XScale.DomainMin < equal);
        Assert.True(equalLayout.XScale.DomainMax > equal);
        Assert.Equal(equal, equalLayout.Series[0].Points[0].DataPoint.X);

        var emptyTime = ChartLayout.Create(new ChartModel([], ChartKind.Line), 400, 300, new ChartLayoutOptions(xAxisKind: ChartAxisKind.Time));
        Assert.NotEmpty(emptyTime.XTicks);

        var outOfRange = new ChartModel([new ChartSeries("S", [new ChartPoint(-1e15, 1)])]);
        Assert.Equal(
            "model",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => ChartLayout.Create(outOfRange, 400, 300, new ChartLayoutOptions(xAxisKind: ChartAxisKind.Time))).ParamName);
    }

    [Fact]
    public void LogAxes_GenerateDecadeTicksAndValidateDomain()
    {
        var model = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(1, 10), new ChartPoint(2, 1000)])],
            ChartKind.Line);
        ChartLayout layout = ChartLayout.Create(
            model,
            400,
            300,
            new ChartLayoutOptions(yAxisKind: ChartAxisKind.Log));

        Assert.Equal(ChartAxisKind.Log, layout.YAxisKind);
        Assert.Equal(ScaleKind.Log, layout.YScale.Kind);
        Assert.Equal(10, layout.YScale.DomainMin);
        Assert.Equal(1000, layout.YScale.DomainMax);
        Assert.Equal(["10", "20", "50", "100", "200", "500", "1000"], layout.YTicks.Select(t => t.Label));
        Assert.Equal(264, layout.YTicks[0].Position, 9);
        Assert.Equal(36, layout.YTicks[^1].Position, 9);

        var wideLog = ChartLayout.Create(
            new ChartModel([new ChartSeries("S", [new ChartPoint(0, 10), new ChartPoint(1, 10000)])], ChartKind.Line),
            400,
            300,
            new ChartLayoutOptions(yAxisKind: ChartAxisKind.Log));
        Assert.Equal(10, wideLog.YScale.DomainMin);
        Assert.Equal(10000, wideLog.YScale.DomainMax);
        Assert.Equal(["10", "100", "1000", "10000"], wideLog.YTicks.Select(t => t.Label));

        var logX = ChartLayout.Create(
            new ChartModel([new ChartSeries("S", [new ChartPoint(1, 1), new ChartPoint(1000, 2)])], ChartKind.Line),
            400,
            300,
            new ChartLayoutOptions(xAxisKind: ChartAxisKind.Log));
        Assert.Equal(ScaleKind.Log, logX.XScale.Kind);
        Assert.Equal(["1", "10", "100", "1000"], logX.XTicks.Select(t => t.Label));

        var invalid = new ChartModel([new ChartSeries("S", [new ChartPoint(0, 0)])], ChartKind.Line);
        Assert.Equal(
            "model",
            Assert.Throws<ArgumentException>(
                () => ChartLayout.Create(invalid, 400, 300, new ChartLayoutOptions(yAxisKind: ChartAxisKind.Log))).ParamName);
        Assert.Equal(
            "model",
            Assert.Throws<ArgumentException>(
                () => ChartLayout.Create(
                    new ChartModel([new ChartSeries("S", [new ChartPoint(-1, 2)])], ChartKind.Line),
                    400,
                    300,
                    new ChartLayoutOptions(xAxisKind: ChartAxisKind.Log))).ParamName);

        var stackedLog = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 2)])],
            ChartKind.Column,
            stacked: true);
        Assert.Equal(
            "options",
            Assert.Throws<ArgumentException>(
                () => ChartLayout.Create(stackedLog, 400, 300, new ChartLayoutOptions(yAxisKind: ChartAxisKind.Log))).ParamName);
    }

    [Fact]
    public void Layout_RejectsIncompatibleAxisKindsAndDuplicateStackedX()
    {
        ChartModel column = new([new ChartSeries("S", [new ChartPoint(0, 1)])], ChartKind.Column, categories: ["A"]);
        Assert.Equal(
            "XAxisKind",
            Assert.Throws<ArgumentException>(
                () => ChartLayout.Create(column, 400, 300, new ChartLayoutOptions(xAxisKind: ChartAxisKind.Linear))).ParamName);
        Assert.Equal(
            "YAxisKind",
            Assert.Throws<ArgumentException>(
                () => ChartLayout.Create(column, 400, 300, new ChartLayoutOptions(yAxisKind: ChartAxisKind.Time))).ParamName);

        ChartModel bar = new([new ChartSeries("S", [new ChartPoint(0, 1)])], ChartKind.Bar, categories: ["A"]);
        Assert.Equal(
            "XAxisKind",
            Assert.Throws<ArgumentException>(
                () => ChartLayout.Create(bar, 400, 300, new ChartLayoutOptions(xAxisKind: ChartAxisKind.Category))).ParamName);
        Assert.Equal(
            "YAxisKind",
            Assert.Throws<ArgumentException>(
                () => ChartLayout.Create(bar, 400, 300, new ChartLayoutOptions(yAxisKind: ChartAxisKind.Linear))).ParamName);

        ChartModel line = new([new ChartSeries("S", [new ChartPoint(0, 1)])], ChartKind.Line);
        Assert.Equal(
            "YAxisKind",
            Assert.Throws<ArgumentException>(
                () => ChartLayout.Create(line, 400, 300, new ChartLayoutOptions(yAxisKind: ChartAxisKind.Category))).ParamName);
        Assert.Equal(
            "YAxisKind",
            Assert.Throws<ArgumentException>(
                () => ChartLayout.Create(line, 400, 300, new ChartLayoutOptions(yAxisKind: ChartAxisKind.Time))).ParamName);
        Assert.Equal(
            "xAxisKind",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => ChartLayout.Create(line, 400, 300, new ChartLayoutOptions(xAxisKind: (ChartAxisKind)42))).ParamName);

        ChartModel duplicate = new(
            [new ChartSeries("S", [new ChartPoint(0, 1), new ChartPoint(0, 2)])],
            ChartKind.Column,
            stacked: true);
        Assert.Equal(
            "series",
            Assert.Throws<ArgumentException>(() => ChartLayout.Create(duplicate, 400, 300)).ParamName);
    }

    [Fact]
    public void EmptyColumnChart_KeepsScalesAndNoCategoryTicks()
    {
        var model = new ChartModel([], ChartKind.Column);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);

        Assert.Equal(ChartAxisKind.Category, layout.XAxisKind);
        Assert.Equal(ScaleKind.Category, layout.XScale.Kind);
        Assert.Empty(layout.Categories);
        Assert.Empty(layout.XTicks);
        Assert.NotEmpty(layout.YTicks);
        Assert.Equal(0.2, layout.XScale.Padding);
        Assert.Equal(0, layout.XScale.BandWidth);
        Assert.Equal(0, layout.YScale.DomainMin);
        Assert.Equal(1, layout.YScale.DomainMax);
    }
}
