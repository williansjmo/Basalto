using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class SortingModelTests
{
    [Fact]
    public void SortDescriptor_Defaults_AreAscendingNullsLast()
    {
        var descriptor = new SortDescriptor("name");

        Assert.Equal("name", descriptor.Key);
        Assert.Equal(SortDirection.Ascending, descriptor.Direction);
        Assert.Equal(NullOrder.Last, descriptor.NullOrder);
        Assert.Equal("ascending", descriptor.AriaSort);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SortDescriptor_InvalidKey_ThrowsArgumentException(string? key)
    {
        Assert.Throws<ArgumentException>(() => new SortDescriptor(key!));
    }

    [Fact]
    public void SortDescriptor_Reverse_FlipsDirectionAndPreservesKeyAndNullOrder()
    {
        var descriptor = new SortDescriptor("created", SortDirection.Ascending, NullOrder.First);

        var reversed = descriptor.Reverse();

        Assert.Equal("created", reversed.Key);
        Assert.Equal(SortDirection.Descending, reversed.Direction);
        Assert.Equal(NullOrder.First, reversed.NullOrder);
        Assert.Equal("descending", reversed.AriaSort);
        Assert.Equal(descriptor, reversed.Reverse());
    }

    [Fact]
    public void SortCycle_FollowsAscendingDescendingUnsorted()
    {
        Assert.Equal(SortDirection.Ascending, SortCycle.Next(null));
        Assert.Equal(SortDirection.Descending, SortCycle.Next(SortDirection.Ascending));
        Assert.Null(SortCycle.Next(SortDirection.Descending));
    }

    [Fact]
    public void SortCycle_UnknownDirection_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SortCycle.Next((SortDirection)99));
    }

    [Fact]
    public void GridDataRequest_Defaults_AreFirstPageAndDefaultPageSize()
    {
        var request = new GridDataRequest();

        Assert.Equal(0, request.PageIndex);
        Assert.Equal(PaginationState.DefaultPageSize, request.PageSize);
        Assert.Empty(request.SortDescriptors);
        request.Validate();
    }

    [Theory]
    [InlineData(-1, 25, "PageIndex")]
    [InlineData(0, 0, "PageSize")]
    [InlineData(0, -1, "PageSize")]
    public void GridDataRequest_Validate_RejectsInvalidPaging(int pageIndex, int pageSize, string expectedParameter)
    {
        var request = new GridDataRequest { PageIndex = pageIndex, PageSize = pageSize };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(request.Validate);

        Assert.Equal(expectedParameter, exception.ParamName);
    }
}
