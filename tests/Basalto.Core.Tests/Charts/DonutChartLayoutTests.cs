using Basalto.Core.Charts;
using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Charts;

public sealed class DonutChartLayoutTests
{
    [Fact]
    public void Create_ComputesTitleLegendPlotAreaAndRing()
    {
        var model = new DonutChartModel(
            [
                new DonutSlice("A", 50),
                new DonutSlice("B", 30),
                new DonutSlice("C", 20),
            ],
            "Mix");
        DonutChartLayout layout = DonutChartLayout.Create(model, 300, 300);

        Assert.Same(model, layout.Model);
        Assert.Equal(300, layout.Width);
        Assert.Equal(300, layout.Height);
        Assert.Equal(new SceneRect(16, 12, 268, 24), layout.TitleBounds);
        Assert.Equal(new SceneRect(16, 40, 268, 20), layout.LegendBounds);
        Assert.Equal(new SceneRect(16, 64, 268, 224), layout.PlotArea);
        Assert.Equal(150, layout.Center.X, 9);
        Assert.Equal(176, layout.Center.Y, 9);
        Assert.Equal(112, layout.OuterRadius, 9);
        Assert.Equal(67.2, layout.InnerRadius, 9);

        Assert.Equal(3, layout.LegendItems.Count);
        for (int index = 0; index < 3; index++)
        {
            ChartLegendItem item = layout.LegendItems[index];
            Assert.Equal(index, item.SeriesIndex);
            Assert.Equal(model.Slices[index].Label, item.Label);
            Assert.Equal($"chart.series.{index + 1}", item.ColorToken);
            Assert.Equal(16 + (index * (268.0 / 3.0)), item.Bounds.Left, 9);
            Assert.Equal(40, item.Bounds.Top, 9);
            Assert.Equal(268.0 / 3.0, item.Bounds.Width, 9);
            Assert.Equal(20, item.Bounds.Height, 9);
        }

        Assert.Equal(3, layout.Slices.Count);
        AssertSlice(layout.Slices[0], 0, "A", 50, 0.5, -90, 180, "chart.series.1");
        AssertSlice(layout.Slices[1], 1, "B", 30, 0.3, 90, 108, "chart.series.2");
        AssertSlice(layout.Slices[2], 2, "C", 20, 0.2, 198, 72, "chart.series.3");
    }

    [Fact]
    public void Create_GapShrinksAndCentersSlices()
    {
        var model = new DonutChartModel(
            [
                new DonutSlice("A", 60),
                new DonutSlice("B", 30),
                new DonutSlice("C", 10),
            ]);
        var options = new DonutChartLayoutOptions(gapDegrees: 6);
        DonutChartLayout layout = DonutChartLayout.Create(model, 300, 300, options);

        Assert.Same(options, layout.Options);
        AssertSlice(layout.Slices[0], 0, "A", 60, 0.6, -87, 210, "chart.series.1");
        AssertSlice(layout.Slices[1], 1, "B", 30, 0.3, 129, 102, "chart.series.2");
        AssertSlice(layout.Slices[2], 2, "C", 10, 0.1, 237, 30, "chart.series.3");
    }

    [Fact]
    public void Create_SinglePositiveSliceKeepsFullCircleWithoutGap()
    {
        var model = new DonutChartModel([new DonutSlice("Solo", 10)]);
        var options = new DonutChartLayoutOptions(gapDegrees: 12, startAngleDegrees: 45);
        DonutChartLayout layout = DonutChartLayout.Create(model, 200, 200, options);

        AssertSlice(layout.Slices[0], 0, "Solo", 10, 1, 45, 360, "chart.series.1");

        var sparse = new DonutChartModel([new DonutSlice("Zero", 0), new DonutSlice("Only", 10)]);
        DonutChartLayout sparseLayout = DonutChartLayout.Create(sparse, 200, 200, options);
        Assert.Equal(0, sparseLayout.Slices[0].SweepAngleDegrees);
        Assert.False(sparseLayout.Slices[0].IsVisible);
        AssertSlice(sparseLayout.Slices[1], 1, "Only", 10, 1, 45, 360, "chart.series.2");
    }

    [Fact]
    public void Create_ZeroSlicesAndSlicesNarrowerThanGapDrawNoArc()
    {
        var model = new DonutChartModel(
            [
                new DonutSlice("Zero", 0),
                new DonutSlice("Tiny", 0.5),
                new DonutSlice("Large", 99.5),
            ]);
        var options = new DonutChartLayoutOptions(gapDegrees: 10);
        DonutChartLayout layout = DonutChartLayout.Create(model, 300, 300, options);

        AssertSlice(layout.Slices[0], 0, "Zero", 0, 0, -90, 0, "chart.series.1");
        AssertSlice(layout.Slices[1], 1, "Tiny", 0.5, 0.005, -90, 0, "chart.series.2");
        AssertSlice(layout.Slices[2], 2, "Large", 99.5, 0.995, -83.2, 348.2, "chart.series.3");
    }

    [Fact]
    public void Create_AllZeroSlicesHaveZeroFractionsAndNoSweep()
    {
        var model = new DonutChartModel([new DonutSlice("A", 0), new DonutSlice("B", 0)]);
        DonutChartLayout layout = DonutChartLayout.Create(model, 200, 200);

        Assert.Equal(0, layout.Model.Total);
        Assert.Equal(2, layout.Slices.Count);
        Assert.All(layout.Slices, slice =>
        {
            Assert.Equal(0, slice.Fraction);
            Assert.Equal(0, slice.SweepAngleDegrees);
            Assert.False(slice.IsVisible);
        });
        Assert.Equal(-90, layout.Slices[0].StartAngleDegrees);
        Assert.Equal(-90, layout.Slices[1].StartAngleDegrees);
    }

    [Fact]
    public void Create_CyclesSeriesColorTokensAndHonorsShowLegend()
    {
        var model = new DonutChartModel(
            Enumerable.Range(0, 9).Select(index => new DonutSlice($"S{index}", 1)).ToList());
        DonutChartLayout withLegend = DonutChartLayout.Create(model, 400, 300);

        Assert.Equal("chart.series.1", withLegend.LegendItems[0].ColorToken);
        Assert.Equal("chart.series.8", withLegend.LegendItems[7].ColorToken);
        Assert.Equal("chart.series.1", withLegend.LegendItems[8].ColorToken);
        Assert.Equal("chart.series.1", withLegend.Slices[8].ColorToken);

        DonutChartLayout withoutLegend = DonutChartLayout.Create(
            model,
            300,
            300,
            new DonutChartLayoutOptions(showLegend: false));

        Assert.Null(withoutLegend.LegendBounds);
        Assert.Empty(withoutLegend.LegendItems);
        Assert.Equal(new SceneRect(16, 12, 268, 276), withoutLegend.PlotArea);
        Assert.Equal(134, withoutLegend.OuterRadius, 9);
        Assert.Equal(150, withoutLegend.Center.X, 9);
        Assert.Equal(150, withoutLegend.Center.Y, 9);
    }

    [Fact]
    public void Create_EmptyModel_DoesNotReserveLegend()
    {
        DonutChartLayout layout = DonutChartLayout.Create(new DonutChartModel([]), 300, 300);

        Assert.Null(layout.TitleBounds);
        Assert.Null(layout.LegendBounds);
        Assert.Empty(layout.LegendItems);
        Assert.Empty(layout.Slices);
        Assert.Equal(new SceneRect(16, 12, 268, 276), layout.PlotArea);
        Assert.Equal(134, layout.OuterRadius, 9);
        Assert.Equal(150, layout.Center.X, 9);
        Assert.Equal(150, layout.Center.Y, 9);
    }

    [Fact]
    public void Create_RespectsCustomMarginsAndRatio()
    {
        var model = new DonutChartModel([new DonutSlice("A", 1)]);
        var options = new DonutChartLayoutOptions(
            innerRadiusRatio: 0.25,
            margins: new ChartMargins(10, 20, 30, 40));
        DonutChartLayout layout = DonutChartLayout.Create(model, 240, 200, options);

        Assert.Null(layout.TitleBounds);
        Assert.Equal(new SceneRect(10, 20, 200, 20), layout.LegendBounds);
        Assert.Equal(new SceneRect(10, 44, 200, 116), layout.PlotArea);
        Assert.Equal(110, layout.Center.X, 9);
        Assert.Equal(102, layout.Center.Y, 9);
        Assert.Equal(58, layout.OuterRadius, 9);
        Assert.Equal(14.5, layout.InnerRadius, 9);
    }

    [Fact]
    public void Create_ValidatesArgumentsAndSize()
    {
        var model = new DonutChartModel([new DonutSlice("A", 1)], "Title");

        Assert.Equal(
            "model",
            Assert.Throws<ArgumentNullException>(() => DonutChartLayout.Create(null!, 300, 300)).ParamName);

        foreach (double width in new[] { 0, -1, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            Assert.Equal(
                "width",
                Assert.Throws<ArgumentOutOfRangeException>(() => DonutChartLayout.Create(model, width, 300)).ParamName);
        }

        foreach (double height in new[] { 0, -1, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            Assert.Equal(
                "height",
                Assert.Throws<ArgumentOutOfRangeException>(() => DonutChartLayout.Create(model, 300, height)).ParamName);
        }

        // Horizontal margins consume the whole width.
        Assert.Equal(
            "width",
            Assert.Throws<ArgumentException>(() => DonutChartLayout.Create(model, 32, 300)).ParamName);

        // Margins (12 + 12), title advance (28), legend advance (24) leave no plot height.
        Assert.Equal(
            "height",
            Assert.Throws<ArgumentException>(() => DonutChartLayout.Create(model, 300, 76)).ParamName);

        var empty = new DonutChartModel([]);
        Assert.Equal(
            "height",
            Assert.Throws<ArgumentException>(() => DonutChartLayout.Create(empty, 300, 24)).ParamName);
    }

    private static void AssertSlice(
        DonutSliceLayout slice,
        int expectedIndex,
        string expectedLabel,
        double expectedValue,
        double expectedFraction,
        double expectedStart,
        double expectedSweep,
        string expectedToken)
    {
        Assert.Equal(expectedIndex, slice.SliceIndex);
        Assert.Equal(expectedLabel, slice.Label);
        Assert.Equal(expectedLabel, slice.Slice.Label);
        Assert.Equal(expectedValue, slice.Value, 9);
        Assert.Equal(expectedFraction, slice.Fraction, 9);
        Assert.Equal(expectedStart, slice.StartAngleDegrees, 9);
        Assert.Equal(expectedSweep, slice.SweepAngleDegrees, 9);
        Assert.Equal(expectedStart + expectedSweep, slice.EndAngleDegrees, 9);
        Assert.Equal(expectedToken, slice.ColorToken);
        Assert.Equal(expectedSweep > 0, slice.IsVisible);
    }
}
