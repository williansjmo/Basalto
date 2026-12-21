using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class DonutChartModelTests
{
    [Fact]
    public void DonutSlice_StoresLabelAndValue()
    {
        var slice = new DonutSlice("Ventas", 12.5);

        Assert.Equal("Ventas", slice.Label);
        Assert.Equal(12.5, slice.Value);

        var zero = new DonutSlice("Sin datos", 0);
        Assert.Equal(0, zero.Value);
    }

    [Fact]
    public void DonutSlice_ValidatesLabelAndValue()
    {
        Assert.Equal(
            "label",
            Assert.Throws<ArgumentNullException>(() => new DonutSlice(null!, 1)).ParamName);
        Assert.Equal(
            "label",
            Assert.Throws<ArgumentException>(() => new DonutSlice(string.Empty, 1)).ParamName);
        Assert.Equal(
            "label",
            Assert.Throws<ArgumentException>(() => new DonutSlice("   ", 1)).ParamName);

        double[] invalidValues = [double.NaN, double.PositiveInfinity, double.NegativeInfinity, -0.001, -1];
        foreach (double value in invalidValues)
        {
            Assert.Equal(
                "value",
                Assert.Throws<ArgumentOutOfRangeException>(() => new DonutSlice("A", value)).ParamName);
        }
    }

    [Fact]
    public void DonutChartModel_CopiesSlicesAndComputesTotal()
    {
        DonutSlice first = new("A", 1.5);
        DonutSlice second = new("B", 2.25);
        List<DonutSlice> input = [first, second];

        var model = new DonutChartModel(input, "Mix");

        input.Clear();

        Assert.Equal("Mix", model.Title);
        Assert.Equal(3.75, model.Total);
        Assert.Equal(2, model.SliceCount);
        Assert.False(model.IsEmpty);
        Assert.Equal(2, model.Slices.Count);
        Assert.Same(first, model.Slices[0]);
        Assert.Same(second, model.Slices[1]);
        Assert.Throws<NotSupportedException>(
            () => ((IList<DonutSlice>)model.Slices)[0] = new DonutSlice("C", 1));
    }

    [Fact]
    public void DonutChartModel_AllowsEmptySlicesAndNullTitle()
    {
        var model = new DonutChartModel([]);

        Assert.Empty(model.Slices);
        Assert.Equal(0, model.Total);
        Assert.Equal(0, model.SliceCount);
        Assert.True(model.IsEmpty);
        Assert.Null(model.Title);
    }

    [Fact]
    public void DonutChartModel_ValidatesArguments()
    {
        Assert.Equal(
            "slices",
            Assert.Throws<ArgumentNullException>(() => new DonutChartModel(null!)).ParamName);
        Assert.Equal(
            "slices",
            Assert.Throws<ArgumentException>(() => new DonutChartModel([new DonutSlice("A", 1), null!])).ParamName);
        Assert.Equal(
            "title",
            Assert.Throws<ArgumentException>(() => new DonutChartModel([], "  ")).ParamName);
        Assert.Equal(
            "slices",
            Assert.Throws<ArgumentException>(
                () => new DonutChartModel([new DonutSlice("A", double.MaxValue), new DonutSlice("B", double.MaxValue)])).ParamName);
    }

    [Fact]
    public void DonutChartLayoutOptions_DefaultsAndCustomValues()
    {
        DonutChartLayoutOptions defaults = DonutChartLayoutOptions.Default;

        Assert.Equal(0.6, defaults.InnerRadiusRatio);
        Assert.Equal(0, defaults.GapDegrees);
        Assert.Equal(-90, defaults.StartAngleDegrees);
        Assert.True(defaults.ShowLegend);
        Assert.Equal(new ChartMargins(16, 12, 16, 12), defaults.Margins);
        Assert.Equal(new ChartMargins(16, 12, 16, 12), DonutChartLayoutOptions.DefaultMargins);

        var custom = new DonutChartLayoutOptions(
            innerRadiusRatio: 0.5,
            gapDegrees: 4,
            startAngleDegrees: 45,
            showLegend: false,
            margins: new ChartMargins(1, 2, 3, 4));

        Assert.Equal(0.5, custom.InnerRadiusRatio);
        Assert.Equal(4, custom.GapDegrees);
        Assert.Equal(45, custom.StartAngleDegrees);
        Assert.False(custom.ShowLegend);
        Assert.Equal(new ChartMargins(1, 2, 3, 4), custom.Margins);
    }

    [Fact]
    public void DonutChartLayoutOptions_ValidatesArguments()
    {
        double[] invalidRatios = [0, 1, -0.25, 1.25, double.NaN, double.PositiveInfinity, double.NegativeInfinity];
        foreach (double ratio in invalidRatios)
        {
            Assert.Equal(
                "innerRadiusRatio",
                Assert.Throws<ArgumentOutOfRangeException>(() => new DonutChartLayoutOptions(innerRadiusRatio: ratio)).ParamName);
        }

        double[] invalidGaps = [-0.1, 360, 400, double.NaN, double.PositiveInfinity, double.NegativeInfinity];
        foreach (double gap in invalidGaps)
        {
            Assert.Equal(
                "gapDegrees",
                Assert.Throws<ArgumentOutOfRangeException>(() => new DonutChartLayoutOptions(gapDegrees: gap)).ParamName);
        }

        double[] invalidAngles = [double.NaN, double.PositiveInfinity, double.NegativeInfinity];
        foreach (double angle in invalidAngles)
        {
            Assert.Equal(
                "startAngleDegrees",
                Assert.Throws<ArgumentOutOfRangeException>(() => new DonutChartLayoutOptions(startAngleDegrees: angle)).ParamName);
        }

        var extremeGap = new DonutChartLayoutOptions(gapDegrees: 359.999);
        Assert.Equal(359.999, extremeGap.GapDegrees);
    }
}
