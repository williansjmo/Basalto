using Basalto.Core.Layout;

namespace Basalto.Core.Tests.Layout;

public sealed class HeightIndexTests
{
    [Fact]
    public void Constructor_FixedHeight_ComputesOffsetsAndTotal()
    {
        var index = new HeightIndex(count: 3, defaultHeight: 10);

        Assert.Equal(3, index.Count);
        Assert.Equal(30, index.TotalHeight);
        Assert.Equal(10, index.GetHeight(0));
        Assert.Equal(10, index.GetHeight(2));
        Assert.Equal(0, index.GetOffset(0));
        Assert.Equal(10, index.GetOffset(1));
        Assert.Equal(20, index.GetOffset(2));
        Assert.Equal(30, index.GetOffset(3));
        Assert.Equal(10, index.GetEndOffset(0));
        Assert.Equal(30, index.GetEndOffset(2));
    }

    [Fact]
    public void Constructor_DefaultHeight_IsOne()
    {
        var index = new HeightIndex(count: 4);

        Assert.Equal(4, index.Count);
        Assert.Equal(4, index.TotalHeight);
        Assert.All(Enumerable.Range(0, 4), row => Assert.Equal(1, index.GetHeight(row)));
    }

    [Fact]
    public void Constructor_ExplicitHeights_ComputesVariableOffsets()
    {
        var index = new HeightIndex([10, 20, 30, 40]);

        Assert.Equal(4, index.Count);
        Assert.Equal(100, index.TotalHeight);
        Assert.Equal(new double[] { 10, 20, 30, 40 }, Enumerable.Range(0, 4).Select(index.GetHeight));
        Assert.Equal(new double[] { 0, 10, 30, 60, 100 }, Enumerable.Range(0, 5).Select(index.GetOffset));
        Assert.Equal(10, index.GetEndOffset(0));
        Assert.Equal(30, index.GetEndOffset(1));
        Assert.Equal(60, index.GetEndOffset(2));
        Assert.Equal(100, index.GetEndOffset(3));
    }

    [Fact]
    public void EmptyIndex_HasZeroRowsAndNegativeOneLookup()
    {
        var index = new HeightIndex(count: 0, defaultHeight: 5);

        Assert.Equal(0, index.Count);
        Assert.Equal(0, index.TotalHeight);
        Assert.Equal(0, index.GetOffset(0));
        Assert.Equal(-1, index.FindRowAt(0));
        Assert.Equal(-1, index.FindRowAt(100));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.GetHeight(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.GetOffset(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.GetOffset(-1));
    }

    [Theory]
    [InlineData(-1, 1, "count")]
    [InlineData(1, 0, "defaultHeight")]
    [InlineData(1, -3, "defaultHeight")]
    [InlineData(1, double.NaN, "defaultHeight")]
    [InlineData(1, double.PositiveInfinity, "defaultHeight")]
    [InlineData(1, double.NegativeInfinity, "defaultHeight")]
    public void Constructor_InvalidFixedArguments_Throw(int count, double defaultHeight, string expectedParameter)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new HeightIndex(count, defaultHeight));

        Assert.Equal(expectedParameter, exception.ParamName);
    }

    [Fact]
    public void Constructor_NullHeights_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new HeightIndex((IReadOnlyList<double>)null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Constructor_InvalidExplicitHeight_Throws(double invalidHeight)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new HeightIndex([10, invalidHeight, 20]));

        Assert.Equal("heights", exception.ParamName);
    }

    [Fact]
    public void GetHeight_OrOffset_OutOfRange_Throws()
    {
        var index = new HeightIndex([10, 20]);

        Assert.Throws<ArgumentOutOfRangeException>(() => index.GetHeight(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.GetHeight(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.GetOffset(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.GetOffset(3));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.GetEndOffset(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.GetEndOffset(2));
    }

    [Fact]
    public void SetHeight_UpdatesOffsetsAndTotal()
    {
        var index = new HeightIndex([10, 20, 30]);

        index.SetHeight(1, 50);

        Assert.Equal(10, index.GetHeight(0));
        Assert.Equal(50, index.GetHeight(1));
        Assert.Equal(30, index.GetHeight(2));
        Assert.Equal(90, index.TotalHeight);
        Assert.Equal(new double[] { 0, 10, 60, 90 }, Enumerable.Range(0, 4).Select(index.GetOffset));
        Assert.Equal(60, index.GetEndOffset(1));

        index.SetHeight(1, 50);
        Assert.Equal(90, index.TotalHeight);

        index.SetHeight(0, 1);
        index.SetHeight(2, 9);
        Assert.Equal(60, index.TotalHeight);
        Assert.Equal(new double[] { 0, 1, 51, 60 }, Enumerable.Range(0, 4).Select(index.GetOffset));
    }

    [Fact]
    public void SetHeight_InvalidArguments_ThrowAndLeaveIndexUnchanged()
    {
        var index = new HeightIndex([10, 20]);

        Assert.Throws<ArgumentOutOfRangeException>(() => index.SetHeight(-1, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.SetHeight(2, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.SetHeight(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.SetHeight(0, -5));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.SetHeight(0, double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.SetHeight(0, double.PositiveInfinity));

        Assert.Equal(30, index.TotalHeight);
        Assert.Equal(10, index.GetHeight(0));
        Assert.Equal(20, index.GetHeight(1));
    }

    [Fact]
    public void Reset_SameAndDifferentCount_RebuildsIndex()
    {
        var index = new HeightIndex([10, 20, 30]);
        index.SetHeight(1, 50);

        index.Reset(3, 5);
        Assert.Equal(3, index.Count);
        Assert.Equal(15, index.TotalHeight);
        Assert.Equal(new double[] { 0, 5, 10, 15 }, Enumerable.Range(0, 4).Select(index.GetOffset));

        index.Reset(5, 2);
        Assert.Equal(5, index.Count);
        Assert.Equal(10, index.TotalHeight);
        Assert.Equal(new double[] { 0, 2, 4, 6, 8, 10 }, Enumerable.Range(0, 6).Select(index.GetOffset));

        index.Reset(0, 2);
        Assert.Equal(0, index.Count);
        Assert.Equal(0, index.TotalHeight);
        Assert.Equal(0, index.GetOffset(0));
    }

    [Fact]
    public void Reset_InvalidArguments_Throw()
    {
        var index = new HeightIndex(2, 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => index.Reset(-1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.Reset(2, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => index.Reset(2, double.NaN));
    }

    [Theory]
    [InlineData(-100, 0)]
    [InlineData(0, 0)]
    [InlineData(9.99, 0)]
    [InlineData(10, 1)]
    [InlineData(29.99, 1)]
    [InlineData(30, 2)]
    [InlineData(59.99, 2)]
    [InlineData(60, 3)]
    [InlineData(99.99, 3)]
    [InlineData(100, 3)]
    [InlineData(1000, 3)]
    [InlineData(double.NegativeInfinity, 0)]
    [InlineData(double.PositiveInfinity, 3)]
    public void FindRowAt_BoundariesAndClamping_ReturnExpectedRow(double offset, int expectedRow)
    {
        var index = new HeightIndex([10, 20, 30, 40]);

        Assert.Equal(expectedRow, index.FindRowAt(offset));
    }

    [Fact]
    public void FindRowAt_NaN_Throws()
    {
        var index = new HeightIndex([10, 20]);

        Assert.Throws<ArgumentOutOfRangeException>(() => index.FindRowAt(double.NaN));
    }

    [Fact]
    public void FindRowAt_MatchesLinearScanAcrossVariableHeightsAndUpdates()
    {
        double[][] cases =
        [
            [5, 15, 1, 25, 10],
            [1, 1, 1, 1, 1, 1, 1, 1],
            [40, 2, 18, 7, 33, 12],
        ];

        foreach (double[] heights in cases)
        {
            var index = new HeightIndex(heights);
            AssertMatchesLinearScan(index, heights);

            index.SetHeight(heights.Length / 2, 9.5);
            heights[heights.Length / 2] = 9.5;
            AssertMatchesLinearScan(index, heights);
        }
    }

    [Fact]
    public void FindRowAt_LargeUniformIndex_MatchesFormula()
    {
        var index = new HeightIndex(count: 1024, defaultHeight: 2);

        Assert.Equal(0, index.FindRowAt(0));
        Assert.Equal(1, index.FindRowAt(2));
        Assert.Equal(512, index.FindRowAt(1024));
        Assert.Equal(1023, index.FindRowAt(2047.9));
        Assert.Equal(1023, index.FindRowAt(2048));
        Assert.Equal(2048, index.TotalHeight);
    }

    private static void AssertMatchesLinearScan(HeightIndex index, double[] heights)
    {
        double total = heights.Sum();
        for (double offset = -2; offset <= total + 2; offset += 0.5)
        {
            double cumulative = 0;
            int expected = heights.Length - 1;
            for (int row = 0; row < heights.Length; row++)
            {
                cumulative += heights[row];
                if (offset < cumulative)
                {
                    expected = row;
                    break;
                }
            }

            if (offset <= 0)
            {
                expected = 0;
            }

            Assert.Equal(expected, index.FindRowAt(offset));
        }
    }
}
