using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class SparklineModelTests
{
    [Fact]
    public void SparklineModel_CopiesValuesAndStoresTitle()
    {
        List<double> input = [1, 2.5];
        var model = new SparklineModel(input, "CPU");

        input[0] = 99;

        Assert.Equal([1, 2.5], model.Values);
        Assert.Equal("CPU", model.Title);
        Assert.Equal(2, model.Count);
        Assert.False(model.IsEmpty);
        Assert.Throws<NotSupportedException>(() => ((IList<double>)model.Values)[0] = 9);
    }

    [Fact]
    public void SparklineModel_AllowsEmptyValuesAndNullTitle()
    {
        var model = new SparklineModel([]);

        Assert.Empty(model.Values);
        Assert.Null(model.Title);
        Assert.Equal(0, model.Count);
        Assert.True(model.IsEmpty);
    }

    [Fact]
    public void SparklineModel_ValidatesArguments()
    {
        Assert.Equal(
            "values",
            Assert.Throws<ArgumentNullException>(() => new SparklineModel(null!)).ParamName);

        double[] invalidValues = [double.NaN, double.PositiveInfinity, double.NegativeInfinity];
        foreach (double value in invalidValues)
        {
            Assert.Equal(
                "values",
                Assert.Throws<ArgumentException>(() => new SparklineModel([1, value])).ParamName);
        }

        Assert.Equal(
            "title",
            Assert.Throws<ArgumentException>(() => new SparklineModel([1], string.Empty)).ParamName);
        Assert.Equal(
            "title",
            Assert.Throws<ArgumentException>(() => new SparklineModel([1], "   ")).ParamName);
    }

    [Fact]
    public void SparklineLayoutOptions_DefaultsAndCustomValues()
    {
        SparklineLayoutOptions defaults = SparklineLayoutOptions.Default;

        Assert.Equal(SparklineKind.Line, defaults.Kind);
        Assert.Equal(2, defaults.StrokeWidth);
        Assert.Equal(0.2, defaults.BarGapRatio);
        Assert.Equal(new ChartMargins(2, 2, 2, 2), defaults.Margins);
        Assert.Equal(new ChartMargins(2, 2, 2, 2), SparklineLayoutOptions.DefaultMargins);

        var custom = new SparklineLayoutOptions(
            SparklineKind.Column,
            strokeWidth: 3.5,
            barGapRatio: 0,
            margins: new ChartMargins(1, 2, 3, 4));

        Assert.Equal(SparklineKind.Column, custom.Kind);
        Assert.Equal(3.5, custom.StrokeWidth);
        Assert.Equal(0, custom.BarGapRatio);
        Assert.Equal(new ChartMargins(1, 2, 3, 4), custom.Margins);

        Assert.Equal(SparklineKind.Area, new SparklineLayoutOptions(kind: SparklineKind.Area).Kind);
        Assert.Equal(0.99, new SparklineLayoutOptions(barGapRatio: 0.99).BarGapRatio);
    }

    [Fact]
    public void SparklineLayoutOptions_ValidatesArguments()
    {
        Assert.Equal(
            "kind",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SparklineLayoutOptions(kind: (SparklineKind)99)).ParamName);

        double[] invalidStrokeWidths = [0, -1, double.NaN, double.PositiveInfinity, double.NegativeInfinity];
        foreach (double strokeWidth in invalidStrokeWidths)
        {
            Assert.Equal(
                "strokeWidth",
                Assert.Throws<ArgumentOutOfRangeException>(() => new SparklineLayoutOptions(strokeWidth: strokeWidth)).ParamName);
        }

        double[] invalidGapRatios = [-0.01, 1, 2, double.NaN, double.PositiveInfinity, double.NegativeInfinity];
        foreach (double gap in invalidGapRatios)
        {
            Assert.Equal(
                "barGapRatio",
                Assert.Throws<ArgumentOutOfRangeException>(() => new SparklineLayoutOptions(barGapRatio: gap)).ParamName);
        }
    }
}
