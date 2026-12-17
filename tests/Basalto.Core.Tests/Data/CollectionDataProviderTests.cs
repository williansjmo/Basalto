using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class CollectionDataProviderTests
{
    [Fact]
    public async Task GetPageAsync_ReturnsRequestedSliceAndTotalCount()
    {
        var provider = new CollectionDataProvider<int>(Enumerable.Range(1, 7));

        GridDataResult<int> page0 = await provider.GetPageAsync(new GridDataRequest { PageIndex = 0, PageSize = 3 });
        GridDataResult<int> page1 = await provider.GetPageAsync(new GridDataRequest { PageIndex = 1, PageSize = 3 });
        GridDataResult<int> page2 = await provider.GetPageAsync(new GridDataRequest { PageIndex = 2, PageSize = 3 });
        GridDataResult<int> page3 = await provider.GetPageAsync(new GridDataRequest { PageIndex = 3, PageSize = 3 });

        Assert.Equal(new[] { 1, 2, 3 }, page0.Items);
        Assert.Equal(new[] { 4, 5, 6 }, page1.Items);
        Assert.Equal(new[] { 7 }, page2.Items);
        Assert.Empty(page3.Items);
        Assert.All(new[] { page0, page1, page2, page3 }, page => Assert.Equal(7, page.TotalCount));
        Assert.Equal(7, provider.Count);
    }

    [Fact]
    public async Task GetPageAsync_WithSortDescriptors_SortsBeforePaging()
    {
        var comparer = new SortComparer<string>().AddKey("value", value => value, StringComparer.Ordinal);
        var provider = new CollectionDataProvider<string>(["b", "a", "d", "c"], comparer);
        var request = new GridDataRequest
        {
            PageIndex = 0,
            PageSize = 2,
            SortDescriptors = [new SortDescriptor("value", SortDirection.Descending)],
        };

        GridDataResult<string> page0 = await provider.GetPageAsync(request);
        GridDataResult<string> page1 = await provider.GetPageAsync(request with { PageIndex = 1 });

        Assert.Equal(new[] { "d", "c" }, page0.Items);
        Assert.Equal(new[] { "b", "a" }, page1.Items);
        Assert.Equal(4, page0.TotalCount);
    }

    [Fact]
    public async Task GetPageAsync_SortDescriptorsWithoutComparer_Throws()
    {
        var provider = new CollectionDataProvider<int>([3, 1, 2]);
        var request = new GridDataRequest
        {
            SortDescriptors = [new SortDescriptor("value")],
        };

        await Assert.ThrowsAsync<InvalidOperationException>(async () => await provider.GetPageAsync(request));
    }

    [Fact]
    public async Task Constructor_CopiesSourceSnapshot()
    {
        var source = new List<int> { 1, 2, 3 };
        var provider = new CollectionDataProvider<int>(source);
        source.Clear();
        source.Add(99);

        GridDataResult<int> result = await provider.GetPageAsync(new GridDataRequest { PageSize = 10 });

        Assert.Equal(new[] { 1, 2, 3 }, result.Items);
        Assert.Equal(3, provider.Count);
    }

    [Fact]
    public async Task GetPageAsync_EmptySource_ReturnsEmptyPageWithZeroTotal()
    {
        var provider = new CollectionDataProvider<int>([]);

        GridDataResult<int> result = await provider.GetPageAsync(new GridDataRequest { PageIndex = 2, PageSize = 10 });

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task GetPageAsync_LargePageIndex_DoesNotOverflowSkipCalculation()
    {
        var provider = new CollectionDataProvider<int>([1, 2, 3]);
        var request = new GridDataRequest { PageIndex = int.MaxValue, PageSize = int.MaxValue };

        GridDataResult<int> result = await provider.GetPageAsync(request);

        Assert.Empty(result.Items);
        Assert.Equal(3, result.TotalCount);
    }

    [Fact]
    public async Task GetPageAsync_PreCancelledToken_Throws()
    {
        var provider = new CollectionDataProvider<int>([1, 2, 3]);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            async () => await provider.GetPageAsync(new GridDataRequest(), cts.Token));
    }

    [Fact]
    public async Task GetPageAsync_NullRequest_Throws()
    {
        var provider = new CollectionDataProvider<int>([1, 2, 3]);

        await Assert.ThrowsAsync<ArgumentNullException>(async () => await provider.GetPageAsync(null!));
    }

    [Fact]
    public async Task GetPageAsync_InvalidPaging_Throws()
    {
        var provider = new CollectionDataProvider<int>([1, 2, 3]);
        var request = new GridDataRequest { PageIndex = -1 };

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () => await provider.GetPageAsync(request));
    }

    [Fact]
    public void Constructor_NullItems_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new CollectionDataProvider<int>(null!));
    }
}
