using Basalto.Core.Layout;

namespace Basalto.Core.Tests.Layout;

public sealed class VirtualWindowTests
{
    [Fact]
    public void Empty_HasNoRowsOrHeight()
    {
        VirtualWindow window = VirtualWindow.Empty;

        Assert.Equal(0, window.StartIndex);
        Assert.Equal(0, window.EndIndex);
        Assert.Equal(0, window.StartOffset);
        Assert.Equal(0, window.EndOffset);
        Assert.Equal(0, window.TotalHeight);
        Assert.Equal(0, window.Count);
        Assert.True(window.IsEmpty);
        Assert.False(window.Contains(0));
    }

    [Fact]
    public void Contains_IsInclusiveStartAndExclusiveEnd()
    {
        var window = new VirtualWindow { StartIndex = 2, EndIndex = 5 };

        Assert.False(window.Contains(1));
        Assert.True(window.Contains(2));
        Assert.True(window.Contains(4));
        Assert.False(window.Contains(5));
    }

    [Fact]
    public void Count_WhenEndDoesNotExceedStart_IsZero()
    {
        var window = new VirtualWindow { StartIndex = 5, EndIndex = 3 };

        Assert.Equal(0, window.Count);
        Assert.True(window.IsEmpty);
    }

    [Fact]
    public void ForFixedRowHeight_TopOfList_IncludesLeadingOverscanOnly()
    {
        VirtualWindow window = VirtualWindow.ForFixedRowHeight(
            itemCount: 100,
            rowHeight: 20,
            scrollOffset: 0,
            viewportHeight: 100,
            overscan: 2);

        Assert.Equal(0, window.StartIndex);
        Assert.Equal(7, window.EndIndex);
        Assert.Equal(7, window.Count);
        Assert.Equal(0, window.StartOffset);
        Assert.Equal(140, window.EndOffset);
        Assert.Equal(2000, window.TotalHeight);
        Assert.True(window.Contains(0));
        Assert.True(window.Contains(6));
        Assert.False(window.Contains(7));
    }

    [Fact]
    public void ForFixedRowHeight_MiddleOfList_IncludesOverscanOnBothSides()
    {
        VirtualWindow window = VirtualWindow.ForFixedRowHeight(
            itemCount: 100,
            rowHeight: 20,
            scrollOffset: 200,
            viewportHeight: 100,
            overscan: 2);

        Assert.Equal(8, window.StartIndex);
        Assert.Equal(17, window.EndIndex);
        Assert.Equal(9, window.Count);
        Assert.Equal(160, window.StartOffset);
        Assert.Equal(340, window.EndOffset);
        Assert.Equal(2000, window.TotalHeight);
    }

    [Fact]
    public void ForFixedRowHeight_PartiallyVisibleRows_AreRendered()
    {
        VirtualWindow window = VirtualWindow.ForFixedRowHeight(
            itemCount: 100,
            rowHeight: 20,
            scrollOffset: 50,
            viewportHeight: 100,
            overscan: 0);

        Assert.Equal(2, window.StartIndex);
        Assert.Equal(8, window.EndIndex);
        Assert.Equal(6, window.Count);
        Assert.Equal(40, window.StartOffset);
        Assert.Equal(160, window.EndOffset);
    }

    [Fact]
    public void ForFixedRowHeight_ViewportEndingOnRowBoundary_DoesNotIncludeNextRow()
    {
        VirtualWindow window = VirtualWindow.ForFixedRowHeight(
            itemCount: 10,
            rowHeight: 20,
            scrollOffset: 40,
            viewportHeight: 40,
            overscan: 0);

        Assert.Equal(2, window.StartIndex);
        Assert.Equal(4, window.EndIndex);
        Assert.Equal(2, window.Count);
    }

    [Fact]
    public void ForFixedRowHeight_ViewportTallerThanContent_ReturnsWholeListWithOverscanOnlyUpToCount()
    {
        VirtualWindow window = VirtualWindow.ForFixedRowHeight(
            itemCount: 4,
            rowHeight: 20,
            scrollOffset: 500,
            viewportHeight: 100,
            overscan: 2);

        Assert.Equal(0, window.StartIndex);
        Assert.Equal(4, window.EndIndex);
        Assert.Equal(0, window.StartOffset);
        Assert.Equal(80, window.EndOffset);
        Assert.Equal(80, window.TotalHeight);
    }

    [Theory]
    [InlineData(-500, 0, 3)]
    [InlineData(0, 0, 3)]
    [InlineData(1900, 14, 17)]
    [InlineData(5000, 14, 17)]
    public void ForFixedRowHeight_ScrollOffset_IsClamped(double scrollOffset, int expectedStart, int expectedEnd)
    {
        VirtualWindow window = VirtualWindow.ForFixedRowHeight(
            itemCount: 17,
            rowHeight: 100,
            scrollOffset: scrollOffset,
            viewportHeight: 100,
            overscan: 2);

        Assert.Equal(expectedStart, window.StartIndex);
        Assert.Equal(expectedEnd, window.EndIndex);
        Assert.Equal(1700, window.TotalHeight);
    }

    [Fact]
    public void ForFixedRowHeight_DefaultOverscan_IsTwo()
    {
        VirtualWindow window = VirtualWindow.ForFixedRowHeight(
            itemCount: 50,
            rowHeight: 10,
            scrollOffset: 100,
            viewportHeight: 30);

        Assert.Equal(8, window.StartIndex);
        Assert.Equal(15, window.EndIndex);
    }

    [Fact]
    public void ForFixedRowHeight_HugeOverscan_ReturnsWholeList()
    {
        VirtualWindow window = VirtualWindow.ForFixedRowHeight(
            itemCount: 5,
            rowHeight: 10,
            scrollOffset: 0,
            viewportHeight: 10,
            overscan: int.MaxValue);

        Assert.Equal(0, window.StartIndex);
        Assert.Equal(5, window.EndIndex);
        Assert.Equal(5, window.Count);
    }

    [Fact]
    public void ForFixedRowHeight_EmptyList_ReturnsEmptyWindow()
    {
        VirtualWindow window = VirtualWindow.ForFixedRowHeight(
            itemCount: 0,
            rowHeight: 20,
            scrollOffset: 100,
            viewportHeight: 100,
            overscan: 3);

        Assert.True(window.IsEmpty);
        Assert.Equal(0, window.StartIndex);
        Assert.Equal(0, window.EndIndex);
        Assert.Equal(0, window.TotalHeight);
    }

    [Fact]
    public void ZeroViewportHeight_ReturnsEmptyWindowThatKeepsTotalHeight()
    {
        VirtualWindow fixedWindow = VirtualWindow.ForFixedRowHeight(
            itemCount: 10,
            rowHeight: 20,
            scrollOffset: 50,
            viewportHeight: 0,
            overscan: 2);

        Assert.True(fixedWindow.IsEmpty);
        Assert.Equal(0, fixedWindow.StartOffset);
        Assert.Equal(0, fixedWindow.EndOffset);
        Assert.Equal(200, fixedWindow.TotalHeight);
    }

    [Fact]
    public void ForVariableRowHeight_TopOfList_UsesPrefixOffsets()
    {
        var heights = new HeightIndex([10, 20, 30, 40, 50]);

        VirtualWindow window = VirtualWindow.ForVariableRowHeight(
            heights,
            scrollOffset: 0,
            viewportHeight: 50,
            overscan: 0);

        Assert.Equal(0, window.StartIndex);
        Assert.Equal(3, window.EndIndex);
        Assert.Equal(0, window.StartOffset);
        Assert.Equal(60, window.EndOffset);
        Assert.Equal(150, window.TotalHeight);
    }

    [Fact]
    public void ForVariableRowHeight_MiddleOfList_AppliesOverscanAndClampsToEnd()
    {
        var heights = new HeightIndex([10, 20, 30, 40, 50]);

        VirtualWindow window = VirtualWindow.ForVariableRowHeight(
            heights,
            scrollOffset: 30,
            viewportHeight: 50,
            overscan: 1);

        Assert.Equal(1, window.StartIndex);
        Assert.Equal(5, window.EndIndex);
        Assert.Equal(4, window.Count);
        Assert.Equal(10, window.StartOffset);
        Assert.Equal(150, window.EndOffset);
    }

    [Theory]
    [InlineData(-100, 0, 5, 0)]
    [InlineData(120, 2, 5, 30)]
    [InlineData(10000, 2, 5, 30)]
    public void ForVariableRowHeight_ScrollOffset_IsClampedToMaximumScroll(
        double scrollOffset,
        int expectedStart,
        int expectedEnd,
        double expectedStartOffset)
    {
        var heights = new HeightIndex([10, 20, 30, 40, 50]);

        VirtualWindow window = VirtualWindow.ForVariableRowHeight(
            heights,
            scrollOffset,
            viewportHeight: 50,
            overscan: 2);

        Assert.Equal(expectedStart, window.StartIndex);
        Assert.Equal(expectedEnd, window.EndIndex);
        Assert.Equal(expectedStartOffset, window.StartOffset);
        Assert.Equal(150, window.EndOffset);
    }

    [Fact]
    public void ForVariableRowHeight_ReflectsUpdatedRowHeight()
    {
        var heights = new HeightIndex([10, 20, 30, 40, 50]);
        heights.SetHeight(0, 80);

        VirtualWindow window = VirtualWindow.ForVariableRowHeight(
            heights,
            scrollOffset: 0,
            viewportHeight: 60,
            overscan: 0);

        // Offsets become 0, 80, 100, 130, 170, 220; only row 0 fits in the first 60 pixels.
        Assert.Equal(0, window.StartIndex);
        Assert.Equal(1, window.EndIndex);
        Assert.Equal(0, window.StartOffset);
        Assert.Equal(80, window.EndOffset);
        Assert.Equal(220, window.TotalHeight);
    }

    [Fact]
    public void ForVariableRowHeight_EmptyIndex_ReturnsEmptyWindow()
    {
        var heights = new HeightIndex(count: 0, defaultHeight: 4);

        VirtualWindow window = VirtualWindow.ForVariableRowHeight(
            heights,
            scrollOffset: 0,
            viewportHeight: 100,
            overscan: 2);

        Assert.True(window.IsEmpty);
        Assert.Equal(0, window.TotalHeight);
    }

    [Fact]
    public void ForVariableRowHeight_ZeroViewport_ReturnsEmptyWindowWithTotalHeight()
    {
        var heights = new HeightIndex([10, 20, 30]);

        VirtualWindow window = VirtualWindow.ForVariableRowHeight(
            heights,
            scrollOffset: 0,
            viewportHeight: 0,
            overscan: 2);

        Assert.True(window.IsEmpty);
        Assert.Equal(60, window.TotalHeight);
    }

    [Fact]
    public void ForVariableRowHeight_ViewportTallerThanContent_ReturnsWholeList()
    {
        var heights = new HeightIndex([10, 20, 30]);

        VirtualWindow window = VirtualWindow.ForVariableRowHeight(
            heights,
            scrollOffset: 500,
            viewportHeight: 500,
            overscan: 0);

        Assert.Equal(0, window.StartIndex);
        Assert.Equal(3, window.EndIndex);
        Assert.Equal(0, window.StartOffset);
        Assert.Equal(60, window.EndOffset);
    }

    [Fact]
    public void ForVariableRowHeight_NullIndex_Throws()
    {
        Assert.Throws<ArgumentNullException>(
            () => VirtualWindow.ForVariableRowHeight(null!, 0, 100));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    public void ForFixedRowHeight_InvalidItemCount_Throws(int itemCount)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => VirtualWindow.ForFixedRowHeight(itemCount, 20, 0, 100));

        Assert.Equal("itemCount", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void ForFixedRowHeight_InvalidRowHeight_Throws(double rowHeight)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => VirtualWindow.ForFixedRowHeight(10, rowHeight, 0, 100));

        Assert.Equal("rowHeight", exception.ParamName);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void ForFixedRowHeight_InvalidViewportHeight_Throws(double viewportHeight)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => VirtualWindow.ForFixedRowHeight(10, 20, 0, viewportHeight));

        Assert.Equal("viewportHeight", exception.ParamName);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void ForFixedRowHeight_NonFiniteScrollOffset_Throws(double scrollOffset)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => VirtualWindow.ForFixedRowHeight(10, 20, scrollOffset, 100));

        Assert.Equal("scrollOffset", exception.ParamName);
    }

    [Fact]
    public void ForFixedRowHeight_NegativeOverscan_Throws()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => VirtualWindow.ForFixedRowHeight(10, 20, 0, 100, overscan: -1));

        Assert.Equal("overscan", exception.ParamName);
    }

    [Fact]
    public void ForVariableRowHeight_InvalidArguments_Throw()
    {
        var heights = new HeightIndex([10, 20]);

        Assert.Equal(
            "overscan",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => VirtualWindow.ForVariableRowHeight(heights, 0, 100, overscan: -1)).ParamName);
        Assert.Equal(
            "viewportHeight",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => VirtualWindow.ForVariableRowHeight(heights, 0, -1)).ParamName);
        Assert.Equal(
            "viewportHeight",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => VirtualWindow.ForVariableRowHeight(heights, 0, double.NaN)).ParamName);
        Assert.Equal(
            "scrollOffset",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => VirtualWindow.ForVariableRowHeight(heights, double.NaN, 100)).ParamName);
        Assert.Equal(
            "scrollOffset",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => VirtualWindow.ForVariableRowHeight(heights, double.PositiveInfinity, 100)).ParamName);
    }

    [Fact]
    public void ForFixedRowHeight_AcrossWindows_VisibleRowsCoverViewport()
    {
        const int itemCount = 100;
        const double rowHeight = 25;
        const double viewportHeight = 80;

        for (double scroll = 0; scroll <= (itemCount * rowHeight) - viewportHeight; scroll += 7)
        {
            VirtualWindow window = VirtualWindow.ForFixedRowHeight(
                itemCount,
                rowHeight,
                scroll,
                viewportHeight,
                overscan: 0);

            Assert.Equal(itemCount * rowHeight, window.TotalHeight);

            int firstVisible = (int)Math.Floor(scroll / rowHeight);
            int lastVisible = (int)Math.Floor((scroll + viewportHeight - 0.001) / rowHeight);
            Assert.Equal(firstVisible, window.StartIndex);
            Assert.Equal(lastVisible + 1, window.EndIndex);
            Assert.Equal(firstVisible * rowHeight, window.StartOffset);
            Assert.Equal((lastVisible + 1) * rowHeight, window.EndOffset);
        }
    }
}
