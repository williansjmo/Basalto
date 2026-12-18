using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class StackAccumulatorTests
{
    [Fact]
    public void StackedPoint_ComputesMetricsAndValidates()
    {
        ChartPoint point = new(2, -3);
        var stacked = new StackedPoint(1, 4, point, -5, -2);

        Assert.Equal(1, stacked.SeriesIndex);
        Assert.Equal(4, stacked.PointIndex);
        Assert.Equal(point, stacked.Point);
        Assert.Equal(2.0, stacked.X);
        Assert.Equal(-3.0, stacked.Value);
        Assert.Equal(-5.0, stacked.Base);
        Assert.Equal(-2.0, stacked.Top);
        Assert.Equal(3.0, stacked.Height);
        Assert.True(stacked.IsNegative);
        Assert.Equal(new StackedPoint(1, 4, point, -5, -2), stacked);
        Assert.NotEqual(stacked, new StackedPoint(1, 4, point, -5, -1));

        StackedPoint zero = default;
        Assert.Equal(0.0, zero.Height);
        Assert.False(zero.IsNegative);

        Assert.Equal(
            "seriesIndex",
            Assert.Throws<ArgumentOutOfRangeException>(() => new StackedPoint(-1, 0, point, 0, 1)).ParamName);
        Assert.Equal(
            "pointIndex",
            Assert.Throws<ArgumentOutOfRangeException>(() => new StackedPoint(0, -1, point, 0, 1)).ParamName);
        Assert.Equal(
            "baseValue",
            Assert.Throws<ArgumentOutOfRangeException>(() => new StackedPoint(0, 0, point, double.NaN, 1)).ParamName);
        Assert.Equal(
            "top",
            Assert.Throws<ArgumentOutOfRangeException>(() => new StackedPoint(0, 0, point, 0, double.PositiveInfinity)).ParamName);
        Assert.Equal(
            "baseValue",
            Assert.Throws<ArgumentOutOfRangeException>(() => new StackedPoint(0, 0, point, 2, 1)).ParamName);
    }

    [Fact]
    public void Accumulate_PositiveSeries_StackBottomToTop()
    {
        ChartSeries a = new("A", [new ChartPoint(0, 2), new ChartPoint(1, 3)]);
        ChartSeries b = new("B", [new ChartPoint(0, 5), new ChartPoint(1, 1)]);
        ChartSeries c = new("C", [new ChartPoint(0, 1), new ChartPoint(1, 4)]);

        IReadOnlyList<IReadOnlyList<StackedPoint>> result = StackAccumulator.Accumulate([a, b, c]);

        Assert.Equal(3, result.Count);
        Assert.Equal(2, result[0].Count);
        AssertStacked(result[0][0], 0, 0, 0, 2, 0, 2);
        AssertStacked(result[0][1], 0, 1, 1, 3, 0, 3);
        AssertStacked(result[1][0], 1, 0, 0, 5, 2, 7);
        AssertStacked(result[1][1], 1, 1, 1, 1, 3, 4);
        AssertStacked(result[2][0], 2, 0, 0, 1, 7, 8);
        AssertStacked(result[2][1], 2, 1, 1, 4, 4, 8);
    }

    [Fact]
    public void Accumulate_MixedSigns_StackPositiveAndNegativeSeparately()
    {
        ChartSeries a = new("A", [new ChartPoint(0, 2), new ChartPoint(1, -2)]);
        ChartSeries b = new("B", [new ChartPoint(0, -3), new ChartPoint(1, -3)]);
        ChartSeries c = new("C", [new ChartPoint(0, 4), new ChartPoint(1, 1)]);
        ChartSeries d = new("D", [new ChartPoint(0, -5), new ChartPoint(1, 4)]);

        IReadOnlyList<IReadOnlyList<StackedPoint>> result = StackAccumulator.Accumulate([a, b, c, d]);

        AssertStacked(result[0][0], 0, 0, 0, 2, 0, 2);
        AssertStacked(result[1][0], 1, 0, 0, -3, -3, 0);
        AssertStacked(result[2][0], 2, 0, 0, 4, 2, 6);
        AssertStacked(result[3][0], 3, 0, 0, -5, -8, -3);
        AssertStacked(result[0][1], 0, 1, 1, -2, -2, 0);
        AssertStacked(result[1][1], 1, 1, 1, -3, -5, -2);
        AssertStacked(result[2][1], 2, 1, 1, 1, 0, 1);
        AssertStacked(result[3][1], 3, 1, 1, 4, 1, 5);

        Assert.True(result[0][1].IsNegative);
        Assert.True(result[1][0].IsNegative);
        Assert.True(result[2][0].IsNegative == false);
        Assert.True(result[3][0].IsNegative);
        Assert.Equal(2.0, result[0][1].Height);
        Assert.Equal(5.0, result[3][0].Height);
    }

    [Fact]
    public void Accumulate_StacksOnlyEqualXValuesAcrossSeries()
    {
        ChartSeries a = new("A", [new ChartPoint(0, 1), new ChartPoint(1, 2)]);
        ChartSeries b = new("B", [new ChartPoint(1, 3), new ChartPoint(2, 4)]);
        ChartSeries empty = new("Empty", []);

        IReadOnlyList<IReadOnlyList<StackedPoint>> result = StackAccumulator.Accumulate([a, b, empty]);

        Assert.Equal(3, result.Count);
        AssertStacked(result[0][0], 0, 0, 0, 1, 0, 1);
        AssertStacked(result[0][1], 0, 1, 1, 2, 0, 2);
        AssertStacked(result[1][0], 1, 0, 1, 3, 2, 5);
        AssertStacked(result[1][1], 1, 1, 2, 4, 0, 4);
        Assert.Empty(result[2]);
    }

    [Fact]
    public void Accumulate_ZeroValues_DoNotChangeTotals()
    {
        ChartSeries a = new("A", [new ChartPoint(0, 0)]);
        ChartSeries b = new("B", [new ChartPoint(0, 2)]);
        ChartSeries c = new("C", [new ChartPoint(0, -1)]);
        ChartSeries d = new("D", [new ChartPoint(0, 0)]);

        IReadOnlyList<IReadOnlyList<StackedPoint>> result = StackAccumulator.Accumulate([a, b, c, d]);

        AssertStacked(result[0][0], 0, 0, 0, 0, 0, 0);
        AssertStacked(result[1][0], 1, 0, 0, 2, 0, 2);
        AssertStacked(result[2][0], 2, 0, 0, -1, -1, 0);
        AssertStacked(result[3][0], 3, 0, 0, 0, 2, 2);
        Assert.False(result[3][0].IsNegative);
        Assert.Equal(0.0, result[3][0].Height);
    }

    [Fact]
    public void Accumulate_EmptyInputs_ReturnEmptyLists()
    {
        Assert.Empty(StackAccumulator.Accumulate([]));

        IReadOnlyList<IReadOnlyList<StackedPoint>> result =
            StackAccumulator.Accumulate([new ChartSeries("Empty", [])]);

        Assert.Single(result);
        Assert.Empty(result[0]);
    }

    [Fact]
    public void Accumulate_ReturnsReadOnlyCollections()
    {
        IReadOnlyList<IReadOnlyList<StackedPoint>> result =
            StackAccumulator.Accumulate([new ChartSeries("A", [new ChartPoint(0, 1)])]);

        Assert.Throws<NotSupportedException>(
            () => ((IList<IReadOnlyList<StackedPoint>>)result)[0] = result[0]);
        Assert.Throws<NotSupportedException>(
            () => ((IList<StackedPoint>)result[0])[0] = default);
    }

    [Fact]
    public void Accumulate_FractionalValues_UsePreviousTopAsNextBase()
    {
        ChartSeries a = new("A", [new ChartPoint(0, 0.1)]);
        ChartSeries b = new("B", [new ChartPoint(0, 0.2)]);
        ChartSeries c = new("C", [new ChartPoint(0, 0.3)]);

        IReadOnlyList<IReadOnlyList<StackedPoint>> result = StackAccumulator.Accumulate([a, b, c]);

        Assert.Equal(0.1, result[1][0].Base, 12);
        Assert.Equal(result[0][0].Top, result[1][0].Base);
        Assert.Equal(0.3, result[1][0].Top, 12);
        Assert.Equal(result[1][0].Top, result[2][0].Base);
        Assert.Equal(0.6, result[2][0].Top, 12);
    }

    [Fact]
    public void Accumulate_InvalidSeries_Throw()
    {
        var nullList = Assert.Throws<ArgumentNullException>(() => StackAccumulator.Accumulate(null!));
        Assert.Equal("series", nullList.ParamName);

        var nullEntry = Assert.Throws<ArgumentException>(() => StackAccumulator.Accumulate([null!]));
        Assert.Equal("series", nullEntry.ParamName);

        ChartSeries valid = new("A", [new ChartPoint(0, 1)]);
        var laterNull = Assert.Throws<ArgumentException>(() => StackAccumulator.Accumulate([valid, null!]));
        Assert.Equal("series", laterNull.ParamName);
    }

    [Fact]
    public void Accumulate_DuplicateXWithinSeries_Throws()
    {
        ChartSeries first = new("Ok", [new ChartPoint(0, 1)]);
        ChartSeries duplicate = new("Dup", [new ChartPoint(1, 2), new ChartPoint(1, 3)]);

        var exception = Assert.Throws<ArgumentException>(() => StackAccumulator.Accumulate([first, duplicate]));

        Assert.Equal("series", exception.ParamName);
        Assert.Contains("Dup", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Accumulate_OverflowingTotals_Throw()
    {
        ChartSeries positiveA = new("PosA", [new ChartPoint(0, double.MaxValue)]);
        ChartSeries positiveB = new("PosB", [new ChartPoint(0, double.MaxValue)]);
        var positive = Assert.Throws<OverflowException>(
            () => StackAccumulator.Accumulate([positiveA, positiveB]));
        Assert.Contains("PosB", positive.Message, StringComparison.Ordinal);

        ChartSeries negativeA = new("NegA", [new ChartPoint(0, -double.MaxValue)]);
        ChartSeries negativeB = new("NegB", [new ChartPoint(0, -double.MaxValue)]);
        var negative = Assert.Throws<OverflowException>(
            () => StackAccumulator.Accumulate([negativeA, negativeB]));
        Assert.Contains("NegB", negative.Message, StringComparison.Ordinal);
    }

    private static void AssertStacked(
        StackedPoint point,
        int seriesIndex,
        int pointIndex,
        double x,
        double value,
        double baseValue,
        double top)
    {
        Assert.Equal(seriesIndex, point.SeriesIndex);
        Assert.Equal(pointIndex, point.PointIndex);
        Assert.Equal(new ChartPoint(x, value), point.Point);
        Assert.Equal(x, point.X);
        Assert.Equal(value, point.Value);
        Assert.Equal(baseValue, point.Base, 12);
        Assert.Equal(top, point.Top, 12);
        Assert.Equal(top - baseValue, point.Height, 12);
        Assert.Equal(value < 0, point.IsNegative);
    }
}
