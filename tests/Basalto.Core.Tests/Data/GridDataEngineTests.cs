using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class GridDataEngineTests
{
    [Fact]
    public void Constructor_InitialState_IsIdle()
    {
        var provider = new DeferredProvider();

        var engine = new GridDataEngine<int>(provider, pageSize: 10);

        Assert.Equal(GridLoadStatus.Idle, engine.Status);
        Assert.False(engine.IsLoading);
        Assert.False(engine.IsEmpty);
        Assert.False(engine.HasError);
        Assert.Null(engine.Error);
        Assert.Empty(engine.Items);
        Assert.Empty(engine.SortDescriptors);
        Assert.Equal(0, engine.Pagination.PageIndex);
        Assert.Equal(10, engine.Pagination.PageSize);
        Assert.Null(engine.Pagination.TotalCount);
        Assert.Empty(provider.Calls);
    }

    [Fact]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new GridDataEngine<int>(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridDataEngine<int>(new DeferredProvider(), pageSize: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridDataEngine<int>(new DeferredProvider(), pageSize: -5));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GridDataEngine<int>(new DeferredProvider(), maxVisiblePages: PaginationState.MinimumMaxVisiblePages - 1));
    }

    [Fact]
    public async Task Constructor_CustomMaxVisiblePages_LimitsVisiblePages()
    {
        var provider = CreatePagedProvider(1, 2, 3, 4, 5, 6, 7, 8);
        var engine = new GridDataEngine<int>(provider, pageSize: 1, maxVisiblePages: 5);

        await engine.RefreshAsync();

        Assert.Equal(5, engine.Pagination.MaxVisiblePages);
        Assert.Equal(5, engine.Pagination.VisiblePages.Count);
        Assert.Equal([0, 1, 2, null, 7], engine.Pagination.VisiblePages);
    }

    [Fact]
    public async Task RefreshAsync_Success_RaisesLoadingThenReadyAndAppliesResult()
    {
        var provider = new DeferredProvider();
        var engine = new GridDataEngine<int>(provider, pageSize: 10);
        var events = new List<GridLoadStatus>();
        engine.StateChanged += (_, _) => events.Add(engine.Status);

        Task load = engine.RefreshAsync();

        Assert.True(engine.IsLoading);
        Assert.Equal(GridLoadStatus.Loading, engine.Status);
        Assert.Equal([GridLoadStatus.Loading], events);
        DeferredCall call = Assert.Single(provider.Calls);
        Assert.Equal(0, call.Request.PageIndex);
        Assert.Equal(10, call.Request.PageSize);
        Assert.Empty(call.Request.SortDescriptors);

        call.Complete([1, 2, 3], totalCount: 3);
        await load;

        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.False(engine.IsLoading);
        Assert.False(engine.IsEmpty);
        Assert.False(engine.HasError);
        Assert.Null(engine.Error);
        Assert.Equal(new[] { 1, 2, 3 }, engine.Items);
        Assert.Equal(3, engine.Pagination.TotalCount);
        Assert.Equal(1, engine.Pagination.PageCount);
        Assert.Equal(1, engine.Pagination.FirstItemNumber);
        Assert.Equal(3, engine.Pagination.LastItemNumber);
        Assert.Equal(new[] { GridLoadStatus.Loading, GridLoadStatus.Ready }, events);
    }

    [Fact]
    public async Task RefreshAsync_EmptyResult_EntersEmptyState()
    {
        var provider = new DeferredProvider();
        var engine = new GridDataEngine<int>(provider, pageSize: 10);
        var events = new List<GridLoadStatus>();
        engine.StateChanged += (_, _) => events.Add(engine.Status);

        Task load = engine.RefreshAsync();
        provider.Calls[0].Complete([], totalCount: 0);
        await load;

        Assert.Equal(GridLoadStatus.Empty, engine.Status);
        Assert.True(engine.IsEmpty);
        Assert.False(engine.IsLoading);
        Assert.Empty(engine.Items);
        Assert.Equal(0, engine.Pagination.TotalCount);
        Assert.Equal(1, engine.Pagination.PageCount);
        Assert.Equal(new[] { GridLoadStatus.Loading, GridLoadStatus.Empty }, events);
    }

    [Fact]
    public async Task RefreshAsync_ProviderFailure_EntersErrorAndRetryRecovers()
    {
        var failure = new InvalidOperationException("provider failed");
        int calls = 0;
        var provider = new DelegateProvider((_, _) =>
        {
            calls++;
            if (calls == 1)
            {
                return ValueTask.FromException<GridDataResult<int>>(failure);
            }

            return ValueTask.FromResult(new GridDataResult<int> { Items = [1, 2], TotalCount = 2 });
        });
        var engine = new GridDataEngine<int>(provider);
        var events = new List<GridLoadStatus>();
        engine.StateChanged += (_, _) => events.Add(engine.Status);

        await engine.RefreshAsync();

        Assert.Equal(GridLoadStatus.Error, engine.Status);
        Assert.True(engine.HasError);
        Assert.False(engine.IsLoading);
        Assert.Same(failure, engine.Error);
        Assert.Empty(engine.Items);
        Assert.Equal(new[] { GridLoadStatus.Loading, GridLoadStatus.Error }, events);

        await engine.RetryAsync();

        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.False(engine.HasError);
        Assert.Null(engine.Error);
        Assert.Equal(new[] { 1, 2 }, engine.Items);
        Assert.Equal(
            new[] { GridLoadStatus.Loading, GridLoadStatus.Error, GridLoadStatus.Loading, GridLoadStatus.Ready },
            events);
    }

    [Fact]
    public async Task RefreshAsync_FailureAfterSuccess_KeepsPreviousItems()
    {
        var failure = new InvalidOperationException("refresh failed");
        int calls = 0;
        var provider = new DelegateProvider((_, _) =>
        {
            calls++;
            return calls switch
            {
                1 => ValueTask.FromResult(new GridDataResult<int> { Items = [1, 2], TotalCount = 2 }),
                2 => ValueTask.FromException<GridDataResult<int>>(failure),
                _ => ValueTask.FromResult(new GridDataResult<int> { Items = [3], TotalCount = 3 }),
            };
        });
        var engine = new GridDataEngine<int>(provider, pageSize: 2);

        await engine.RefreshAsync();
        Assert.Equal(new[] { 1, 2 }, engine.Items);

        await engine.RefreshAsync();

        Assert.Equal(GridLoadStatus.Error, engine.Status);
        Assert.Same(failure, engine.Error);
        Assert.Equal(new[] { 1, 2 }, engine.Items);
        Assert.Equal(2, engine.Pagination.TotalCount);

        await engine.RetryAsync();

        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.Null(engine.Error);
        Assert.Equal(new[] { 3 }, engine.Items);
        Assert.True(engine.Pagination.CanGoNext);
    }

    [Fact]
    public async Task RefreshAsync_StaleResponseArrivingWhileNewerIsPending_IsIgnored()
    {
        var provider = new DeferredProvider(ignoreCancellation: true);
        var engine = new GridDataEngine<int>(provider, pageSize: 10);
        var events = new List<GridLoadStatus>();
        engine.StateChanged += (_, _) => events.Add(engine.Status);

        Task first = engine.RefreshAsync();
        Task second = engine.RefreshAsync();

        Assert.Equal(2, provider.Calls.Count);
        Assert.True(provider.Calls[0].Token.IsCancellationRequested);
        Assert.False(provider.Calls[1].Token.IsCancellationRequested);

        provider.Calls[0].Complete([1], totalCount: 1);
        await first;

        Assert.True(engine.IsLoading);
        Assert.Empty(engine.Items);
        Assert.Null(engine.Pagination.TotalCount);

        provider.Calls[1].Complete([2], totalCount: 2);
        await second;

        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.Equal(new[] { 2 }, engine.Items);
        Assert.Equal(2, engine.Pagination.TotalCount);
        Assert.DoesNotContain(GridLoadStatus.Error, events);
        Assert.Equal(GridLoadStatus.Ready, events[^1]);
    }

    [Fact]
    public async Task RefreshAsync_StaleResponseArrivingAfterNewerResult_IsIgnored()
    {
        var provider = new DeferredProvider(ignoreCancellation: true);
        var engine = new GridDataEngine<int>(provider, pageSize: 10);

        Task first = engine.RefreshAsync();
        Task second = engine.RefreshAsync();

        provider.Calls[1].Complete([2], totalCount: 2);
        await second;
        Assert.Equal(new[] { 2 }, engine.Items);

        provider.Calls[0].Complete([1], totalCount: 1);
        await first;

        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.Equal(new[] { 2 }, engine.Items);
        Assert.Equal(2, engine.Pagination.TotalCount);
    }

    [Fact]
    public async Task RefreshAsync_SupersededRequest_CompletesSilently()
    {
        var provider = new DeferredProvider();
        var engine = new GridDataEngine<int>(provider, pageSize: 10);

        Task first = engine.RefreshAsync();
        Task second = engine.RefreshAsync();

        await first;
        Assert.Equal(TaskStatus.RanToCompletion, first.Status);
        Assert.True(engine.IsLoading);
        Assert.Null(engine.Error);

        provider.Calls[1].Complete([5], totalCount: 5);
        await second;

        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.Equal(new[] { 5 }, engine.Items);
    }

    [Fact]
    public async Task RefreshAsync_CallerCancellation_RestoresPreviousReadyStateAndThrows()
    {
        var provider = new DeferredProvider();
        var engine = new GridDataEngine<int>(provider, pageSize: 10);
        var events = new List<GridLoadStatus>();
        engine.StateChanged += (_, _) => events.Add(engine.Status);

        Task initial = engine.RefreshAsync();
        provider.Calls[0].Complete([1, 2], totalCount: 2);
        await initial;
        events.Clear();

        using var cts = new CancellationTokenSource();
        Task pending = engine.RefreshAsync(cts.Token);
        Assert.True(engine.IsLoading);

        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.False(engine.IsLoading);
        Assert.Null(engine.Error);
        Assert.Equal(new[] { 1, 2 }, engine.Items);
        Assert.Equal(new[] { GridLoadStatus.Loading, GridLoadStatus.Ready }, events);
    }

    [Fact]
    public async Task RefreshAsync_CallerCancellationFromIdle_RestoresIdle()
    {
        var provider = new DeferredProvider();
        var engine = new GridDataEngine<int>(provider, pageSize: 10);
        var events = new List<GridLoadStatus>();
        engine.StateChanged += (_, _) => events.Add(engine.Status);
        using var cts = new CancellationTokenSource();

        Task pending = engine.RefreshAsync(cts.Token);
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        Assert.Equal(GridLoadStatus.Idle, engine.Status);
        Assert.Null(engine.Error);
        Assert.Equal(new[] { GridLoadStatus.Loading, GridLoadStatus.Idle }, events);
    }

    [Fact]
    public async Task RefreshAsync_CallerCancellationAfterSupersedingInFlightRequests_RestoresSettledReadyState()
    {
        var provider = new DeferredProvider();
        var engine = new GridDataEngine<int>(provider, pageSize: 10);

        Task initial = engine.RefreshAsync();
        provider.Calls[0].Complete([1, 2], totalCount: 2);
        await initial;

        Task supersededFirst = engine.RefreshAsync();
        Task supersededSecond = engine.RefreshAsync();
        using var cts = new CancellationTokenSource();
        Task cancelled = engine.RefreshAsync(cts.Token);

        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelled);
        await supersededFirst;
        await supersededSecond;
        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.False(engine.IsLoading);
        Assert.Null(engine.Error);
        Assert.Equal(new[] { 1, 2 }, engine.Items);
        Assert.True(provider.Calls[1].Token.IsCancellationRequested);
        Assert.True(provider.Calls[2].Token.IsCancellationRequested);
        Assert.True(provider.Calls[3].Token.IsCancellationRequested);
    }

    [Fact]
    public async Task RefreshAsync_StateChangedSubscriberThrowsDuringLoading_RestoresSettledStateAndReleasesRequest()
    {
        var provider = new DeferredProvider();
        var engine = new GridDataEngine<int>(provider, pageSize: 10);

        Task initial = engine.RefreshAsync();
        provider.Calls[0].Complete([1, 2], totalCount: 2);
        await initial;

        void ThrowingHandler(object? sender, EventArgs e) =>
            throw new InvalidOperationException("subscriber failed");

        engine.StateChanged += ThrowingHandler;

        Assert.Throws<InvalidOperationException>(() => { _ = engine.RefreshAsync(); });
        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.False(engine.IsLoading);
        Assert.Null(engine.Error);
        Assert.Equal(new[] { 1, 2 }, engine.Items);
        Assert.Single(provider.Calls);

        engine.StateChanged -= ThrowingHandler;
        Task retry = engine.RefreshAsync();
        provider.Calls[1].Complete([3], totalCount: 1);
        await retry;

        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.Equal(new[] { 3 }, engine.Items);
    }

    [Fact]
    public async Task RefreshAsync_PreCancelledToken_DoesNotCallProviderOrChangeState()
    {
        var provider = new DeferredProvider();
        var engine = new GridDataEngine<int>(provider, pageSize: 10);
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        int notifications = 0;
        engine.StateChanged += (_, _) => notifications++;

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => engine.RefreshAsync(cts.Token));

        Assert.Empty(provider.Calls);
        Assert.Equal(0, notifications);
        Assert.Equal(GridLoadStatus.Idle, engine.Status);
    }

    [Fact]
    public async Task RefreshAsync_ProviderThrowsCancellationWithoutTokenCancellation_IsAnError()
    {
        var provider = new DelegateProvider(
            (_, _) => ValueTask.FromException<GridDataResult<int>>(new OperationCanceledException()));
        var engine = new GridDataEngine<int>(provider);

        await engine.RefreshAsync();

        Assert.Equal(GridLoadStatus.Error, engine.Status);
        Assert.IsType<OperationCanceledException>(engine.Error);
    }

    [Theory]
    [InlineData("null-result")]
    [InlineData("null-items")]
    [InlineData("negative-total")]
    public async Task RefreshAsync_InvalidProviderResult_EntersErrorState(string kind)
    {
        var provider = new DelegateProvider((_, _) =>
        {
            GridDataResult<int>? result = kind switch
            {
                "null-result" => null,
                "null-items" => new GridDataResult<int> { Items = null!, TotalCount = 0 },
                _ => new GridDataResult<int> { Items = [], TotalCount = -1 },
            };
            return ValueTask.FromResult(result!);
        });
        var engine = new GridDataEngine<int>(provider);
        var events = new List<GridLoadStatus>();
        engine.StateChanged += (_, _) => events.Add(engine.Status);

        await engine.RefreshAsync();

        Assert.Equal(GridLoadStatus.Error, engine.Status);
        Assert.IsType<InvalidOperationException>(engine.Error);
        Assert.Equal(new[] { GridLoadStatus.Loading, GridLoadStatus.Error }, events);
    }

    [Fact]
    public async Task PaginationMethods_UpdatePageAndSendRequests()
    {
        var provider = CreatePagedProvider(1, 2, 3, 4, 5);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);

        await engine.RefreshAsync();
        Assert.Equal(new[] { 1, 2 }, engine.Items);
        Assert.Equal(0, engine.Pagination.PageIndex);
        Assert.Equal(3, engine.Pagination.PageCount);
        Assert.True(engine.Pagination.CanGoNext);

        await engine.SetPageAsync(1);
        Assert.Equal(new[] { 3, 4 }, engine.Items);
        Assert.Equal(1, engine.Pagination.PageIndex);
        Assert.Equal(1, provider.Requests[^1].PageIndex);

        await engine.SetPageAsync(99);
        Assert.Equal(new[] { 5 }, engine.Items);
        Assert.Equal(2, engine.Pagination.PageIndex);
        Assert.Equal(3, engine.Pagination.PageCount);
        Assert.Equal(2, provider.Requests[^1].PageIndex);

        await engine.SetPageAsync(-10);
        Assert.Equal(new[] { 1, 2 }, engine.Items);
        Assert.Equal(0, engine.Pagination.PageIndex);
        Assert.Equal(0, provider.Requests[^1].PageIndex);

        await engine.SetPageAsync(1);
        await engine.SetPageSizeAsync(3);
        Assert.Equal(0, engine.Pagination.PageIndex);
        Assert.Equal(3, engine.Pagination.PageSize);
        Assert.Equal(3, provider.Requests[^1].PageSize);
        Assert.Equal(0, provider.Requests[^1].PageIndex);
        Assert.Equal(new[] { 1, 2, 3 }, engine.Items);
        Assert.Equal(2, engine.Pagination.PageCount);
    }

    [Fact]
    public async Task SetPageAsync_BeyondLastPageWithUnknownTotal_ClampsAndReloadsLastPage()
    {
        var provider = CreatePagedProvider(1, 2, 3, 4, 5);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        var events = new List<GridLoadStatus>();
        engine.StateChanged += (_, _) => events.Add(engine.Status);

        await engine.SetPageAsync(99);

        Assert.Equal(2, provider.Requests.Count);
        Assert.Equal(99, provider.Requests[0].PageIndex);
        Assert.Equal(2, provider.Requests[1].PageIndex);
        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.Equal(new[] { 5 }, engine.Items);
        Assert.Equal(2, engine.Pagination.PageIndex);
        Assert.Equal(5, engine.Pagination.TotalCount);
        Assert.Equal(3, engine.Pagination.PageCount);
        Assert.Equal(new[] { GridLoadStatus.Loading, GridLoadStatus.Ready }, events);
    }

    [Fact]
    public async Task RefreshAsync_UnknownTotalCount_IsKeptAsUnknown()
    {
        var provider = new DelegateProvider(
            (_, _) => ValueTask.FromResult(new GridDataResult<int> { Items = [1, 2] }));
        var engine = new GridDataEngine<int>(provider, pageSize: 2);

        await engine.RefreshAsync();

        Assert.Equal(GridLoadStatus.Ready, engine.Status);
        Assert.Equal(new[] { 1, 2 }, engine.Items);
        Assert.Null(engine.Pagination.TotalCount);
        Assert.Null(engine.Pagination.PageCount);
        Assert.False(engine.Pagination.CanGoNext);
    }

    [Fact]
    public async Task SetSortAsync_SnapshotsDescriptorsAndResetsToFirstPage()
    {
        var provider = CreatePagedProvider(1, 2, 3, 4, 5);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        await engine.RefreshAsync();
        await engine.SetPageAsync(1);

        var descriptors = new List<SortDescriptor> { new("other", SortDirection.Ascending) };
        await engine.SetSortAsync(descriptors);
        descriptors.Clear();

        SortDescriptor descriptor = Assert.Single(engine.SortDescriptors);
        Assert.Equal(new SortDescriptor("other", SortDirection.Ascending), descriptor);
        Assert.Equal(0, engine.Pagination.PageIndex);
        GridDataRequest request = provider.Requests[^1];
        Assert.Equal(0, request.PageIndex);
        Assert.Equal(descriptor, Assert.Single(request.SortDescriptors));
        Assert.Equal(new[] { 5, 4 }, engine.Items);
    }

    [Fact]
    public async Task SetSortAsync_ResetPageFalse_PreservesCurrentPageAndAppliesOrder()
    {
        var provider = CreatePagedProvider(1, 2, 3, 4, 5);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        await engine.RefreshAsync();
        await engine.SetPageAsync(1);

        await engine.SetSortAsync([new SortDescriptor("other", SortDirection.Ascending)], resetPage: false);

        Assert.Equal([new SortDescriptor("other", SortDirection.Ascending)], engine.SortDescriptors);
        Assert.Equal(1, engine.Pagination.PageIndex);
        GridDataRequest request = provider.Requests[^1];
        Assert.Equal(1, request.PageIndex);
        Assert.Equal([new SortDescriptor("other", SortDirection.Ascending)], request.SortDescriptors);
        Assert.Equal([3, 2], engine.Items);
    }

    [Fact]
    public async Task SetSortAsync_ResetPageFalse_ClampsWhenTotalShrinks()
    {
        var provider = new DeferredProvider();
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        Task initial = engine.RefreshAsync();
        provider.Calls[0].Complete([1, 2, 3, 4, 5, 6], totalCount: 6);
        await initial;
        Task navigate = engine.SetPageAsync(2);
        provider.Calls[1].Complete([5, 6], totalCount: 6);
        await navigate;
        Assert.Equal(2, engine.Pagination.PageIndex);

        Task sort = engine.SetSortAsync([new SortDescriptor("other")], resetPage: false);
        Assert.Equal(2, engine.Pagination.PageIndex);
        Assert.Equal(2, provider.Calls[2].Request.PageIndex);
        Assert.Equal([new SortDescriptor("other")], provider.Calls[2].Request.SortDescriptors);

        provider.Calls[2].Complete([1, 2], totalCount: 3);
        Assert.True(SpinWait.SpinUntil(() => provider.Calls.Count >= 4, TimeSpan.FromSeconds(5)));
        DeferredCall clamped = provider.Calls[3];
        Assert.Equal(1, clamped.Request.PageIndex);
        Assert.Equal([new SortDescriptor("other")], clamped.Request.SortDescriptors);
        clamped.Complete([2, 1], totalCount: 3);
        await sort;

        Assert.Equal(1, engine.Pagination.PageIndex);
        Assert.Equal([2, 1], engine.Items);
    }

    [Fact]
    public async Task ToggleSortAsync_ResetPageFalse_PreservesCurrentPageInSingleAndMultiColumn()
    {
        var provider = CreatePagedProvider(1, 2, 3, 4, 5);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        await engine.RefreshAsync();
        await engine.SetPageAsync(1);

        await engine.ToggleSortAsync("other", resetPage: false);
        Assert.Equal([new SortDescriptor("other")], engine.SortDescriptors);
        Assert.Equal(1, engine.Pagination.PageIndex);
        Assert.Equal(1, provider.Requests[^1].PageIndex);
        Assert.Equal([3, 2], engine.Items);

        await engine.ToggleSortAsync("id", multiColumn: true, resetPage: false);
        Assert.Equal([new SortDescriptor("other"), new SortDescriptor("id")], engine.SortDescriptors);
        Assert.Equal(1, engine.Pagination.PageIndex);
        Assert.Equal(1, provider.Requests[^1].PageIndex);
        Assert.Equal([new SortDescriptor("other"), new SortDescriptor("id")], provider.Requests[^1].SortDescriptors);
    }

    [Fact]
    public async Task ClearSortAsync_RemovesSortingAndResetsToFirstPage()
    {
        var provider = CreatePagedProvider(1, 2, 3, 4, 5);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        await engine.SetSortAsync([new SortDescriptor("other", SortDirection.Descending)]);
        await engine.SetPageAsync(1);

        await engine.ClearSortAsync();

        Assert.Empty(engine.SortDescriptors);
        Assert.Empty(provider.Requests[^1].SortDescriptors);
        Assert.Equal(0, provider.Requests[^1].PageIndex);
        Assert.Equal(0, engine.Pagination.PageIndex);
        Assert.Equal(new[] { 1, 2 }, engine.Items);
    }

    [Fact]
    public async Task SetSortAsync_InvalidDescriptors_ThrowWithoutLoading()
    {
        var provider = CreatePagedProvider(1, 2, 3);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        int notifications = 0;
        engine.StateChanged += (_, _) => notifications++;

        await Assert.ThrowsAsync<ArgumentNullException>(() => engine.SetSortAsync(null!));
        await Assert.ThrowsAsync<ArgumentException>(
            () => engine.SetSortAsync([new SortDescriptor("id"), new SortDescriptor("id")]));
        await Assert.ThrowsAsync<ArgumentException>(
            () => engine.SetSortAsync([null!]));

        Assert.Empty(provider.Requests);
        Assert.Equal(0, notifications);
        Assert.Equal(GridLoadStatus.Idle, engine.Status);
    }

    [Fact]
    public void SetPageSizeAsync_InvalidPageSize_ThrowsWithoutChangingState()
    {
        var provider = CreatePagedProvider(1, 2, 3);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = engine.SetPageSizeAsync(0); });

        Assert.Empty(provider.Requests);
        Assert.Equal(GridLoadStatus.Idle, engine.Status);
        Assert.Equal(2, engine.Pagination.PageSize);
    }

    [Fact]
    public async Task ToggleSortAsync_SingleColumn_CyclesAscendingDescendingUnsorted()
    {
        var provider = CreatePagedProvider(1, 2, 3);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        await engine.RefreshAsync();

        await engine.ToggleSortAsync("id");
        Assert.Equal(new SortDescriptor("id", SortDirection.Ascending), Assert.Single(engine.SortDescriptors));
        Assert.Equal(0, engine.Pagination.PageIndex);

        await engine.SetPageAsync(1);
        await engine.ToggleSortAsync("id");
        Assert.Equal(new SortDescriptor("id", SortDirection.Descending), Assert.Single(engine.SortDescriptors));
        Assert.Equal(0, engine.Pagination.PageIndex);
        Assert.Equal(new[] { 3, 2 }, engine.Items);

        await engine.SetPageAsync(1);
        await engine.ToggleSortAsync("id");
        Assert.Empty(engine.SortDescriptors);
        Assert.Equal(0, engine.Pagination.PageIndex);
        Assert.Equal(new[] { 1, 2 }, engine.Items);
        Assert.Empty(provider.Requests[^1].SortDescriptors);
    }

    [Fact]
    public async Task ToggleSortAsync_SingleColumn_PreservesNullOrderWhenCyclingAndReplacesOtherKey()
    {
        var provider = CreatePagedProvider(1, 2, 3);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        await engine.SetSortAsync([new SortDescriptor("id", SortDirection.Ascending, NullOrder.First)]);

        await engine.ToggleSortAsync("id");
        Assert.Equal(
            new SortDescriptor("id", SortDirection.Descending, NullOrder.First),
            Assert.Single(engine.SortDescriptors));

        await engine.ToggleSortAsync("other");
        Assert.Equal(
            new SortDescriptor("other", SortDirection.Ascending, NullOrder.Last),
            Assert.Single(engine.SortDescriptors));

        await engine.ToggleSortAsync("id");
        Assert.Equal(
            new SortDescriptor("id", SortDirection.Ascending, NullOrder.Last),
            Assert.Single(engine.SortDescriptors));
    }

    [Fact]
    public async Task ToggleSortAsync_MultiColumn_AddsCyclesAndRemovesKeys()
    {
        var provider = CreatePagedProvider(1, 2, 3, 4);
        var engine = new GridDataEngine<int>(provider, pageSize: 2);
        await engine.RefreshAsync();

        await engine.ToggleSortAsync("id", multiColumn: true);
        Assert.Equal([new SortDescriptor("id")], engine.SortDescriptors);

        await engine.SetPageAsync(1);
        await engine.ToggleSortAsync("other", multiColumn: true);
        Assert.Equal([new SortDescriptor("id"), new SortDescriptor("other")], engine.SortDescriptors);
        Assert.Equal(0, engine.Pagination.PageIndex);
        Assert.Equal(engine.SortDescriptors, provider.Requests[^1].SortDescriptors);

        await engine.ToggleSortAsync("id", multiColumn: true);
        Assert.Equal(
            [new SortDescriptor("id", SortDirection.Descending), new SortDescriptor("other")],
            engine.SortDescriptors);

        await engine.ToggleSortAsync("other", multiColumn: true);
        Assert.Equal(
            [new SortDescriptor("id", SortDirection.Descending), new SortDescriptor("other", SortDirection.Descending)],
            engine.SortDescriptors);

        await engine.ToggleSortAsync("other", multiColumn: true);
        Assert.Equal([new SortDescriptor("id", SortDirection.Descending)], engine.SortDescriptors);

        await engine.ToggleSortAsync("id", multiColumn: true);
        Assert.Empty(engine.SortDescriptors);
    }

    [Fact]
    public void ToggleSortAsync_InvalidKey_Throws()
    {
        var engine = new GridDataEngine<int>(new DeferredProvider());

        Assert.Throws<ArgumentException>(() => { _ = engine.ToggleSortAsync(""); });
        Assert.Throws<ArgumentException>(() => { _ = engine.ToggleSortAsync("   "); });
        Assert.Throws<ArgumentNullException>(() => { _ = engine.ToggleSortAsync(null!); });
    }

    private static DelegateProvider CreatePagedProvider(params int[] data)
    {
        var comparer = new SortComparer<int>()
            .AddKey("id", value => value)
            .AddKey("other", value => -value);
        var inner = new CollectionDataProvider<int>(data, comparer);
        return new DelegateProvider((request, cancellationToken) => inner.GetPageAsync(request, cancellationToken));
    }

    private sealed class DelegateProvider(
        Func<GridDataRequest, CancellationToken, ValueTask<GridDataResult<int>>> handler)
        : IGridDataProvider<int>
    {
        public List<GridDataRequest> Requests { get; } = [];

        public ValueTask<GridDataResult<int>> GetPageAsync(
            GridDataRequest request,
            CancellationToken cancellationToken = default)
        {
            Requests.Add(request);
            return handler(request, cancellationToken);
        }
    }

    private sealed class DeferredProvider(bool ignoreCancellation = false) : IGridDataProvider<int>
    {
        private readonly object _gate = new();
        private readonly List<DeferredCall> _calls = [];

        public IReadOnlyList<DeferredCall> Calls
        {
            get
            {
                lock (_gate)
                {
                    return _calls.ToArray();
                }
            }
        }

        public ValueTask<GridDataResult<int>> GetPageAsync(
            GridDataRequest request,
            CancellationToken cancellationToken = default)
        {
            var call = new DeferredCall(request, cancellationToken);
            if (!ignoreCancellation)
            {
                cancellationToken.Register(() => call.Completion.TrySetCanceled(cancellationToken));
            }

            lock (_gate)
            {
                _calls.Add(call);
            }

            return new ValueTask<GridDataResult<int>>(call.Completion.Task);
        }
    }

    private sealed class DeferredCall(GridDataRequest request, CancellationToken token)
    {
        public GridDataRequest Request { get; } = request;

        public CancellationToken Token { get; } = token;

        public TaskCompletionSource<GridDataResult<int>> Completion { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public void Complete(IReadOnlyList<int> items, int? totalCount)
        {
            Completion.TrySetResult(new GridDataResult<int> { Items = items, TotalCount = totalCount });
        }
    }
}
