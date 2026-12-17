using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class PaginationStateTests
{
    [Fact]
    public void Defaults_RepresentUnknownEmptyFirstPage()
    {
        var state = new PaginationState();

        Assert.Equal(0, state.PageIndex);
        Assert.Equal(25, state.PageSize);
        Assert.Null(state.TotalCount);
        Assert.Equal(7, state.MaxVisiblePages);
        Assert.Null(state.PageCount);
        Assert.Null(state.LastPageIndex);
        Assert.False(state.HasKnownTotalCount);
        Assert.False(state.CanGoPrevious);
        Assert.False(state.CanGoNext);
        Assert.Empty(state.VisiblePages);
        Assert.Equal(0, state.SkipCount);
        Assert.Equal(0, state.FirstItemNumber);
        Assert.Equal(0, state.LastItemNumber);
    }

    [Theory]
    [InlineData(-1, 25, null, 7, "pageIndex")]
    [InlineData(0, 0, null, 7, "pageSize")]
    [InlineData(0, -5, null, 7, "pageSize")]
    [InlineData(0, 25, -1, 7, "totalCount")]
    [InlineData(0, 25, null, 4, "maxVisiblePages")]
    public void Constructor_InvalidArguments_Throw(
        int pageIndex,
        int pageSize,
        int? totalCount,
        int maxVisiblePages,
        string expectedParameter)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new PaginationState(pageIndex, pageSize, totalCount, maxVisiblePages));

        Assert.Equal(expectedParameter, exception.ParamName);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(25, 1)]
    [InlineData(26, 2)]
    [InlineData(100, 4)]
    public void PageCount_RoundsUpAndKeepsOnePageForEmptyData(int totalCount, int expectedPageCount)
    {
        var state = new PaginationState(pageSize: 25, totalCount: totalCount);

        Assert.Equal(expectedPageCount, state.PageCount);
        Assert.Equal(expectedPageCount - 1, state.LastPageIndex);
        Assert.True(state.HasKnownTotalCount);
    }

    [Fact]
    public void OutOfRangePage_IsClampedToLastPage()
    {
        var state = new PaginationState(pageIndex: 99, pageSize: 10, totalCount: 21);

        Assert.Equal(2, state.PageIndex);
        Assert.True(state.CanGoPrevious);
        Assert.False(state.CanGoNext);
        Assert.Equal(21, state.FirstItemNumber);
        Assert.Equal(21, state.LastItemNumber);
    }

    [Fact]
    public void EmptyDataSet_HasOnePageAndZeroItemRange()
    {
        var state = new PaginationState(pageIndex: 5, pageSize: 10, totalCount: 0);

        Assert.Equal(0, state.PageIndex);
        Assert.Equal(1, state.PageCount);
        Assert.False(state.CanGoPrevious);
        Assert.False(state.CanGoNext);
        Assert.Equal(0, state.FirstItemNumber);
        Assert.Equal(0, state.LastItemNumber);
        Assert.Equal(new int?[] { 0 }, state.VisiblePages);
    }

    [Theory]
    [InlineData(0, 25, 0, 1, 25)]
    [InlineData(1, 25, 25, 26, 50)]
    [InlineData(2, 25, 50, 51, 75)]
    [InlineData(3, 25, 75, 76, 100)]
    public void ItemNumbers_UseOneBasedInclusiveRanges(
        int pageIndex,
        int pageSize,
        long expectedSkip,
        int expectedFirst,
        int expectedLast)
    {
        var state = new PaginationState(pageIndex, pageSize, totalCount: 110);

        Assert.Equal(expectedSkip, state.SkipCount);
        Assert.Equal(expectedFirst, state.FirstItemNumber);
        Assert.Equal(expectedLast, state.LastItemNumber);
    }

    [Fact]
    public void UnknownTotal_DisablesNextPageAndRangesButKeepsIndex()
    {
        var state = new PaginationState(pageIndex: 2, pageSize: 10);

        Assert.Null(state.PageCount);
        Assert.Empty(state.VisiblePages);
        Assert.True(state.CanGoPrevious);
        Assert.False(state.CanGoNext);
        Assert.Equal(20, state.SkipCount);
        Assert.Equal(0, state.FirstItemNumber);
        Assert.Equal(0, state.LastItemNumber);
    }

    [Fact]
    public void Navigation_ClampsToValidPages()
    {
        var state = new PaginationState(pageIndex: 1, pageSize: 10, totalCount: 30);

        Assert.Equal(2, state.NextPage().PageIndex);
        Assert.Equal(2, state.NextPage().NextPage().PageIndex);
        Assert.Equal(0, state.PreviousPage().PageIndex);
        Assert.Equal(0, state.PreviousPage().PreviousPage().PageIndex);
        Assert.Equal(0, state.GoToPage(-50).PageIndex);
        Assert.Equal(2, state.GoToPage(50).PageIndex);
    }

    [Fact]
    public void NextPage_UnknownTotal_IncrementsWithoutOverflow()
    {
        var state = new PaginationState(pageIndex: 4);

        Assert.Equal(5, state.NextPage().PageIndex);
        var max = new PaginationState(pageIndex: int.MaxValue);
        Assert.Equal(int.MaxValue, max.NextPage().PageIndex);
    }

    [Fact]
    public void WithTotalCount_ClampsCurrentPageToNewLastPage()
    {
        var state = new PaginationState(pageIndex: 4, pageSize: 10);

        PaginationState known = state.WithTotalCount(25);
        Assert.Equal(2, known.PageIndex);
        Assert.Equal(25, known.TotalCount);

        PaginationState unknownAgain = known.WithTotalCount(null);
        Assert.Equal(2, unknownAgain.PageIndex);
        Assert.Null(unknownAgain.TotalCount);
    }

    [Fact]
    public void WithPageSize_ResetsOrPreservesAndClampsPage()
    {
        var state = new PaginationState(pageIndex: 3, pageSize: 25, totalCount: 100);

        var reset = state.WithPageSize(50);
        Assert.Equal(0, reset.PageIndex);
        Assert.Equal(50, reset.PageSize);

        var preserved = state.WithPageSize(50, resetToFirstPage: false);
        Assert.Equal(1, preserved.PageIndex);
        Assert.Equal(50, preserved.PageSize);
    }

    [Fact]
    public void VisiblePages_WhenAllPagesFit_ReturnsEveryPage()
    {
        var state = new PaginationState(pageIndex: 2, pageSize: 10, totalCount: 50);

        Assert.Equal(new int?[] { 0, 1, 2, 3, 4 }, state.VisiblePages);
    }

    [Theory]
    [InlineData(0, "0,1,2,3,4,-,9")]
    [InlineData(4, "0,1,2,3,4,-,9")]
    [InlineData(5, "0,-,4,5,6,-,9")]
    [InlineData(6, "0,-,5,6,7,8,9")]
    [InlineData(9, "0,-,5,6,7,8,9")]
    public void VisiblePages_TenPagesWithDefaultLimit_UsesEllipsis(int pageIndex, string expected)
    {
        var state = new PaginationState(pageIndex, pageSize: 10, totalCount: 100);

        Assert.Equal(ParsePages(expected), state.VisiblePages);
    }

    [Theory]
    [InlineData(0, "0,1,2,-,6")]
    [InlineData(2, "0,1,2,-,6")]
    [InlineData(3, "0,-,3,-,6")]
    [InlineData(4, "0,-,4,5,6")]
    [InlineData(5, "0,-,4,5,6")]
    [InlineData(6, "0,-,4,5,6")]
    public void VisiblePages_MinimumLimit_FiveSlotsWithEllipsis(int pageIndex, string expected)
    {
        var state = new PaginationState(pageIndex, pageSize: 10, totalCount: 70, maxVisiblePages: 5);

        Assert.Equal(ParsePages(expected), state.VisiblePages);
    }

    [Fact]
    public void VisiblePages_EvenLimit_DoesNotHideSinglePageBehindEllipsis()
    {
        var state = new PaginationState(pageIndex: 4, pageSize: 10, totalCount: 80, maxVisiblePages: 6);

        Assert.Equal(new int?[] { 0, null, 4, 5, 6, 7 }, state.VisiblePages);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    public void VisiblePages_AcrossManyConfigurations_RespectsInvariants(int maxVisiblePages)
    {
        const int pageSize = 10;

        for (int pageCount = 1; pageCount <= 23; pageCount++)
        {
            int totalCount = pageCount * pageSize;
            for (int pageIndex = 0; pageIndex < pageCount; pageIndex++)
            {
                var state = new PaginationState(pageIndex, pageSize, totalCount, maxVisiblePages);
                IReadOnlyList<int?> pages = state.VisiblePages;

                Assert.InRange(pages.Count, 1, maxVisiblePages);
                Assert.Equal(0, pages[0]!.Value);
                Assert.Equal(pageCount - 1, pages[^1]!.Value);
                Assert.Contains((int?)pageIndex, pages);

                int previous = -1;
                for (int i = 0; i < pages.Count; i++)
                {
                    int? current = pages[i];
                    if (current is int page)
                    {
                        Assert.True(page > previous, $"Pages must be strictly ascending for {pageCount} pages at {pageIndex}.");
                        previous = page;
                    }
                    else
                    {
                        Assert.InRange(i, 1, pages.Count - 2);
                        Assert.NotNull(pages[i - 1]);
                        Assert.NotNull(pages[i + 1]);
                        int before = pages[i - 1]!.Value;
                        int after = pages[i + 1]!.Value;
                        Assert.True(after - before > 2, "An ellipsis must hide at least two pages.");
                    }
                }
            }
        }
    }

    [Fact]
    public void Equality_UsesValueSemanticsIncludingVisiblePages()
    {
        var first = new PaginationState(pageIndex: 5, pageSize: 10, totalCount: 100);
        var second = new PaginationState(pageIndex: 5, pageSize: 10, totalCount: 100);
        var different = new PaginationState(pageIndex: 6, pageSize: 10, totalCount: 100);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, different);
    }

    private static int?[] ParsePages(string specification) =>
        specification
            .Split(',')
            .Select(part => part == "-" ? (int?)null : int.Parse(part, System.Globalization.CultureInfo.InvariantCulture))
            .ToArray();
}
