using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class LttbDownsamplerTests
{
    [Fact]
    public void Downsample_NullInput_Throws()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => LttbDownsampler.Downsample(null!, 5));

        Assert.Equal("points", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Downsample_InvalidTargetCount_Throws(int targetCount)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => LttbDownsampler.Downsample([new ChartPoint(0, 0)], targetCount));

        Assert.Equal("targetCount", exception.ParamName);
    }

    [Fact]
    public void Downsample_TargetAtLeastCount_ReturnsReadOnlySnapshot()
    {
        ChartPoint[] input = [new(0, 0), new(1, 1), new(2, 4)];
        IReadOnlyList<ChartPoint> exact = LttbDownsampler.Downsample(input, 3);
        IReadOnlyList<ChartPoint> larger = LttbDownsampler.Downsample(input, 10);

        input[0] = new ChartPoint(99, 99);

        Assert.Equal([new ChartPoint(0, 0), new ChartPoint(1, 1), new ChartPoint(2, 4)], exact);
        Assert.Equal([new ChartPoint(0, 0), new ChartPoint(1, 1), new ChartPoint(2, 4)], larger);
        Assert.Throws<NotSupportedException>(
            () => ((IList<ChartPoint>)exact)[0] = new ChartPoint(8, 8));
    }

    [Fact]
    public void Downsample_SmallTargetsAndEmptyInput_AreHandled()
    {
        ChartPoint first = new(0, 0);
        ChartPoint second = new(1, 5);
        ChartPoint third = new(2, 1);
        ChartPoint last = new(3, 9);
        ChartPoint[] input = [first, second, third, last];
        ChartPoint only = new(7, 8);

        Assert.Empty(LttbDownsampler.Downsample([], 1));
        Assert.Empty(LttbDownsampler.Downsample([], 5));
        Assert.Equal([first], LttbDownsampler.Downsample(input, 1));
        Assert.Equal([first, last], LttbDownsampler.Downsample(input, 2));
        Assert.Equal([only], LttbDownsampler.Downsample([only], 1));
        Assert.Equal([only], LttbDownsampler.Downsample([only], 2));
        Assert.Equal([only], LttbDownsampler.Downsample([only], 10));
        Assert.Equal([first, last], LttbDownsampler.Downsample([first, last], 2));
    }

    [Fact]
    public void Downsample_SelectsLargestTriangleAreaInEachBucket()
    {
        ChartPoint p0 = new(0, 0);
        ChartPoint p1 = new(1, 0);
        ChartPoint p2 = new(2, 10);
        ChartPoint p3 = new(3, 0);
        ChartPoint p4 = new(4, 0);
        ChartPoint p5 = new(5, 0);
        ChartPoint[] input = [p0, p1, p2, p3, p4, p5];

        IReadOnlyList<ChartPoint> result = LttbDownsampler.Downsample(input, 4);

        Assert.Equal([p0, p2, p3, p5], result);
    }

    [Fact]
    public void Downsample_TiesSelectFirstCandidateOfEachBucket()
    {
        ChartPoint[] input = [new(0, 0), new(1, 0), new(2, 0), new(3, 0), new(4, 0), new(5, 0)];

        IReadOnlyList<ChartPoint> result = LttbDownsampler.Downsample(input, 4);

        Assert.Equal([input[0], input[1], input[3], input[5]], result);
    }

    [Fact]
    public void Downsample_PreservesIsolatedSpikeAndEndpoints()
    {
        ChartPoint[] input = new ChartPoint[100];
        for (int i = 0; i < input.Length; i++)
        {
            input[i] = new ChartPoint(i, i == 40 ? 1000 : Math.Sin(i));
        }

        IReadOnlyList<ChartPoint> result = LttbDownsampler.Downsample(input, 12);

        Assert.Equal(12, result.Count);
        Assert.Equal(input[0], result[0]);
        Assert.Equal(input[^1], result[^1]);
        Assert.Contains(new ChartPoint(40, 1000), result);
        for (int i = 1; i < result.Count; i++)
        {
            Assert.True(result[i].X > result[i - 1].X);
        }
    }

    [Theory]
    [InlineData(10, 3)]
    [InlineData(10, 4)]
    [InlineData(10, 7)]
    [InlineData(10, 9)]
    [InlineData(100, 50)]
    [InlineData(17, 5)]
    [InlineData(5, 4)]
    [InlineData(5, 3)]
    [InlineData(6, 3)]
    public void Downsample_LargeInput_ReturnsTargetCountInOrder(int count, int targetCount)
    {
        ChartPoint[] input = Enumerable.Range(0, count)
            .Select(i => new ChartPoint(i, (Math.Sin(i) * 10) + (i % 3)))
            .ToArray();

        IReadOnlyList<ChartPoint> result = LttbDownsampler.Downsample(input, targetCount);

        Assert.Equal(targetCount, result.Count);
        Assert.Equal(input[0], result[0]);
        Assert.Equal(input[^1], result[^1]);
        int previousIndex = -1;
        foreach (ChartPoint point in result)
        {
            int index = (int)point.X;
            Assert.True(index > previousIndex);
            Assert.Equal(input[index], point);
            previousIndex = index;
        }
    }

    [Fact]
    public void Downsample_DescendingXKeepsDrawingOrder()
    {
        ChartPoint[] input = Enumerable.Range(0, 20)
            .Select(i => new ChartPoint(100 - i, Math.Cos(i)))
            .ToArray();

        IReadOnlyList<ChartPoint> result = LttbDownsampler.Downsample(input, 6);

        Assert.Equal(6, result.Count);
        Assert.Equal(input[0], result[0]);
        Assert.Equal(input[^1], result[^1]);
        for (int i = 1; i < result.Count; i++)
        {
            Assert.True(result[i].X < result[i - 1].X);
        }
    }

    [Fact]
    public void Downsample_ExtremeFiniteCoordinates_DoNotBreakSelection()
    {
        ChartPoint[] input =
        [
            new(-1e308, 1e308),
            new(-5e307, -1e308),
            new(0, 0),
            new(5e307, 1e308),
            new(1e308, -1e308),
        ];

        IReadOnlyList<ChartPoint> result = LttbDownsampler.Downsample(input, 4);

        Assert.Equal(4, result.Count);
        Assert.Equal(input[0], result[0]);
        Assert.Equal(input[^1], result[^1]);
        int previousIndex = 0;
        for (int i = 1; i < result.Count - 1; i++)
        {
            int index = Array.IndexOf(input, result[i]);
            Assert.True(index > previousIndex);
            previousIndex = index;
        }
    }
}
