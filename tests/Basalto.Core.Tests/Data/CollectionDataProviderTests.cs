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

    [Fact]
    public async Task GetPageAsync_WithEqualsFilter_FiltersMatchingRows()
    {
        var provider = new CollectionDataProvider<OrderRow>(orders);

        GridDataResult<OrderRow> result = await provider.GetPageAsync(
            new GridDataRequest
            {
                PageIndex = 0,
                PageSize = 10,
                FilterDescriptors = [new FilterDescriptor("region", FilterOperator.Equals, "Norte")],
            });

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, row => Assert.Equal("Norte", row.Region));
    }

    [Fact]
    public async Task GetPageAsync_WithContainsFilter_FiltersMatchingRows()
    {
        var provider = new CollectionDataProvider<OrderRow>(orders);

        GridDataResult<OrderRow> result = await provider.GetPageAsync(
            new GridDataRequest
            {
                PageIndex = 0,
                PageSize = 10,
                FilterDescriptors = [new FilterDescriptor("customer", FilterOperator.Contains, "mar")],
            });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Marta Soler", Assert.Single(result.Items).Customer);
    }

    [Fact]
    public async Task GetPageAsync_WithGreaterThanFilter_FiltersMatchingRows()
    {
        var provider = new CollectionDataProvider<OrderRow>(orders);

        GridDataResult<OrderRow> result = await provider.GetPageAsync(
            new GridDataRequest
            {
                PageIndex = 0,
                PageSize = 10,
                FilterDescriptors = [new FilterDescriptor("amount", FilterOperator.GreaterThan, 400)],
            });

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, row => Assert.True(row.Amount > 400));
    }

    [Fact]
    public async Task GetPageAsync_WithStartsWithFilter_FiltersMatchingRows()
    {
        var provider = new CollectionDataProvider<OrderRow>(orders);

        GridDataResult<OrderRow> result = await provider.GetPageAsync(
            new GridDataRequest
            {
                PageIndex = 0,
                PageSize = 10,
                FilterDescriptors = [new FilterDescriptor("customer", FilterOperator.StartsWith, "Sof")],
            });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Sofía Ramírez", Assert.Single(result.Items).Customer);
    }

    [Fact]
    public async Task GetPageAsync_WithGlobalFilter_MatchesAnyStringProperty()
    {
        var provider = new CollectionDataProvider<OrderRow>(orders);

        GridDataResult<OrderRow> result = await provider.GetPageAsync(
            new GridDataRequest
            {
                PageIndex = 0,
                PageSize = 10,
                FilterDescriptors = [new FilterDescriptor("*", FilterOperator.Contains, "Norte")],
            });

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, row => Assert.Equal("Norte", row.Region));
    }

    [Fact]
    public async Task GetPageAsync_WithFilterAndSort_FiltersThenSorts()
    {
        var comparer = new SortComparer<OrderRow>().AddKey("amount", row => row.Amount, Comparer<int>.Default);
        var provider = new CollectionDataProvider<OrderRow>(orders, comparer);

        GridDataResult<OrderRow> result = await provider.GetPageAsync(
            new GridDataRequest
            {
                PageIndex = 0,
                PageSize = 10,
                FilterDescriptors = [new FilterDescriptor("customer", FilterOperator.Equals, "Sofía Ramírez")],
                SortDescriptors = [new SortDescriptor("amount", SortDirection.Descending)],
            });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Sofía Ramírez", Assert.Single(result.Items).Customer);
    }

    private static readonly OrderRow[] orders =
    [
        new("PED-1001", "Ana Torres", "Norte", 100),
        new("PED-1002", "Luis Méndez", "Centro", 200),
        new("PED-1003", "Sofía Ramírez", "Sur", 300),
        new("PED-1004", "Carlos Ibáñez", "Norte", 400),
        new("PED-1005", "Marta Soler", "Centro", 500),
        new("PED-1006", "Ana Torres", "Sur", 600),
    ];

    private sealed record OrderRow(string Id, string Customer, string Region, int Amount);
}
