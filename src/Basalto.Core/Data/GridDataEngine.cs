namespace Basalto.Core.Data;

/// <summary>
/// Headless data engine for a paged and sorted grid. Owns pagination, sort descriptors, load status,
/// cancellation and request versioning so that stale provider responses are ignored.
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public sealed class GridDataEngine<TItem>
{
    private readonly IGridDataProvider<TItem> _provider;
    private readonly object _gate = new();
    private CancellationTokenSource? _currentCts;
    private int _version;
    private PaginationState _pagination;
    private IReadOnlyList<SortDescriptor> _sortDescriptors = [];
    private IReadOnlyList<FilterDescriptor> _filterDescriptors = [];
    private IReadOnlyList<TItem> _items = [];
    private GridLoadStatus _status = GridLoadStatus.Idle;
    private Exception? _error;

    // Last settled (non-loading) outcome. It is restored when the caller cancels an in-flight request,
    // including when that request superseded another in-flight request that never settled.
    private GridLoadStatus _settledStatus = GridLoadStatus.Idle;
    private Exception? _settledError;

    /// <summary>
    /// Initializes an engine that has not loaded any page yet (<see cref="Status"/> is <see cref="GridLoadStatus.Idle"/>).
    /// </summary>
    /// <param name="provider">Source of pages.</param>
    /// <param name="pageSize">Initial number of rows per page. Must be greater than zero.</param>
    /// <param name="maxVisiblePages">Maximum number of entries in <see cref="PaginationState.VisiblePages"/>. Must be at least <see cref="PaginationState.MinimumMaxVisiblePages"/>.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="provider"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="pageSize"/> is not positive or <paramref name="maxVisiblePages"/> is below the minimum.</exception>
    public GridDataEngine(
        IGridDataProvider<TItem> provider,
        int pageSize = PaginationState.DefaultPageSize,
        int maxVisiblePages = PaginationState.DefaultMaxVisiblePages)
    {
        ArgumentNullException.ThrowIfNull(provider);
        _provider = provider;
        _pagination = new PaginationState(pageSize: pageSize, maxVisiblePages: maxVisiblePages);
    }

    /// <summary>
    /// Raised after the observable state (pagination, sorting, items, status or error) changes.
    /// It is raised on the thread that starts or completes the load, outside the engine lock.
    /// </summary>
    public event EventHandler? StateChanged;

    /// <summary>Gets the current pagination state.</summary>
    public PaginationState Pagination
    {
        get
        {
            lock (_gate)
            {
                return _pagination;
            }
        }
    }

    /// <summary>Gets the current ordered sort descriptors (primary first).</summary>
    public IReadOnlyList<SortDescriptor> SortDescriptors
    {
        get
        {
            lock (_gate)
            {
                return _sortDescriptors;
            }
        }
    }

    /// <summary>Gets the current ordered filter descriptors (primary first).</summary>
    public IReadOnlyList<FilterDescriptor> FilterDescriptors
    {
        get
        {
            lock (_gate)
            {
                return _filterDescriptors;
            }
        }
    }

    /// <summary>
    /// Gets the rows of the last successfully applied page. While <see cref="GridLoadStatus.Loading"/> the
    /// previous rows remain available; on error the rows of the last success are kept.
    /// </summary>
    public IReadOnlyList<TItem> Items
    {
        get
        {
            lock (_gate)
            {
                return _items;
            }
        }
    }

    /// <summary>Gets the lifecycle status of the latest load.</summary>
    public GridLoadStatus Status
    {
        get
        {
            lock (_gate)
            {
                return _status;
            }
        }
    }

    /// <summary>Gets the exception of the latest failed load, or <see langword="null"/> when the latest load did not fail.</summary>
    public Exception? Error
    {
        get
        {
            lock (_gate)
            {
                return _error;
            }
        }
    }

    /// <summary>Gets a value indicating whether a page request is in flight.</summary>
    public bool IsLoading => Status == GridLoadStatus.Loading;

    /// <summary>Gets a value indicating whether the latest load succeeded with zero rows.</summary>
    public bool IsEmpty => Status == GridLoadStatus.Empty;

    /// <summary>Gets a value indicating whether the latest load failed.</summary>
    public bool HasError => Status == GridLoadStatus.Error;

    /// <summary>
    /// Reloads the current page and sort descriptors. Any in-flight request is cancelled and its response, if it arrives, is ignored.
    /// </summary>
    /// <param name="cancellationToken">Token that cancels this caller's wait; superseded requests are cancelled internally.</param>
    /// <returns>A task that completes when this request has been applied, failed (check <see cref="Error"/>) or was superseded.</returns>
    public Task RefreshAsync(CancellationToken cancellationToken = default) =>
        StartLoadAsync(cancellationToken, updateState: null);

    /// <summary>Reloads the current page; alias of <see cref="RefreshAsync"/> intended for error-state retries.</summary>
    /// <param name="cancellationToken">Token that cancels this caller's wait.</param>
    /// <returns>A task that completes when the retry finishes or is superseded.</returns>
    public Task RetryAsync(CancellationToken cancellationToken = default) => RefreshAsync(cancellationToken);

    /// <summary>
    /// Moves to a zero-based page (clamped to valid bounds) and loads it.
    /// </summary>
    /// <param name="pageIndex">Requested zero-based page index.</param>
    /// <param name="cancellationToken">Token that cancels this caller's wait.</param>
    /// <returns>A task that completes when the request finishes or is superseded.</returns>
    public Task SetPageAsync(int pageIndex, CancellationToken cancellationToken = default) =>
        StartLoadAsync(cancellationToken, () => _pagination = _pagination.GoToPage(pageIndex));

    /// <summary>
    /// Changes the page size (resetting to page 0) and loads the first page.
    /// </summary>
    /// <param name="pageSize">New number of rows per page. Must be greater than zero.</param>
    /// <param name="cancellationToken">Token that cancels this caller's wait.</param>
    /// <returns>A task that completes when the request finishes or is superseded.</returns>
    public Task SetPageSizeAsync(int pageSize, CancellationToken cancellationToken = default) =>
        StartLoadAsync(cancellationToken, () => _pagination = _pagination.WithPageSize(pageSize));

    /// <summary>
    /// Replaces the sort descriptors and loads the first page (or keeps the current page when
    /// <paramref name="resetPage"/> is <see langword="false"/>).
    /// </summary>
    /// <param name="sortDescriptors">Ordered descriptors, primary first. Duplicate keys are rejected.</param>
    /// <param name="cancellationToken">Token that cancels this caller's wait.</param>
    /// <param name="resetPage"><see langword="true"/> to reset to page 0; <see langword="false"/> to preserve the current page (clamped if needed).</param>
    /// <returns>A task that completes when the request finishes or is superseded.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="sortDescriptors"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when a descriptor is null or two descriptors share the same key.</exception>
    public Task SetSortAsync(
        IReadOnlyList<SortDescriptor> sortDescriptors,
        CancellationToken cancellationToken = default,
        bool resetPage = true)
    {
        ArgumentNullException.ThrowIfNull(sortDescriptors);
        SortDescriptor[] snapshot = sortDescriptors.ToArray();
        ValidateSortDescriptors(snapshot);
        IReadOnlyList<SortDescriptor> readOnlySnapshot = Array.AsReadOnly(snapshot);

        return StartLoadAsync(cancellationToken, () =>
        {
            _sortDescriptors = readOnlySnapshot;
            if (resetPage)
            {
                _pagination = _pagination.GoToPage(0);
            }
        });
    }

    /// <summary>Removes all sort descriptors (resetting to page 0) and loads the first page.</summary>
    /// <param name="cancellationToken">Token that cancels this caller's wait.</param>
    /// <returns>A task that completes when the request finishes or is superseded.</returns>
    public Task ClearSortAsync(CancellationToken cancellationToken = default) =>
        SetSortAsync([], cancellationToken);

    /// <summary>
    /// Replaces the filter descriptors and loads the first page.
    /// </summary>
    /// <param name="filterDescriptors">Ordered descriptors, primary first. Duplicate keys are rejected.</param>
    /// <param name="cancellationToken">Token that cancels this caller's wait.</param>
    /// <param name="resetPage"><see langword="true"/> to reset to page 0; <see langword="false"/> to preserve the current page (clamped if needed).</param>
    /// <returns>A task that completes when the request finishes or is superseded.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="filterDescriptors"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when a descriptor is null or two descriptors share the same key.</exception>
    public Task SetFilterAsync(
        IReadOnlyList<FilterDescriptor> filterDescriptors,
        CancellationToken cancellationToken = default,
        bool resetPage = true)
    {
        ArgumentNullException.ThrowIfNull(filterDescriptors);
        FilterDescriptor[] snapshot = filterDescriptors.ToArray();
        ValidateFilterDescriptors(snapshot);
        IReadOnlyList<FilterDescriptor> readOnlySnapshot = Array.AsReadOnly(snapshot);

        return StartLoadAsync(cancellationToken, () =>
        {
            _filterDescriptors = readOnlySnapshot;
            if (resetPage)
            {
                _pagination = _pagination.GoToPage(0);
            }
        });
    }

    /// <summary>Removes all filter descriptors (resetting to page 0) and loads the first page.</summary>
    /// <param name="cancellationToken">Token that cancels this caller's wait.</param>
    /// <returns>A task that completes when the request finishes or is superseded.</returns>
    public Task ClearFilterAsync(CancellationToken cancellationToken = default) =>
        SetFilterAsync([], cancellationToken);

    /// <summary>
    /// Adds, updates or removes a single-column filter and loads the affected page.
    /// </summary>
    /// <param name="key">Column key.</param>
    /// <param name="operator">Filter operator.</param>
    /// <param name="value">Filter value.</param>
    /// <param name="cancellationToken">Token that cancels this caller's wait.</param>
    /// <param name="resetPage"><see langword="true"/> to reset to page 0; <see langword="false"/> to preserve the current page (clamped if needed).</param>
    /// <returns>A task that completes when the request finishes or is superseded.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="key"/> is null, empty or whitespace.</exception>
    public Task ToggleFilterAsync(
        string key,
        FilterOperator @operator,
        object? value,
        CancellationToken cancellationToken = default,
        bool resetPage = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return StartLoadAsync(cancellationToken, () => ApplyToggleFilter(key, @operator, value, resetPage));
    }

    private static void ValidateFilterDescriptors(IReadOnlyList<FilterDescriptor> descriptors)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (FilterDescriptor? descriptor in descriptors)
        {
            if (descriptor is null)
            {
                throw new ArgumentException("Filter descriptors cannot contain null entries.", nameof(descriptors));
            }

            if (!seen.Add(descriptor.Key))
            {
                throw new ArgumentException($"Duplicate filter key '{descriptor.Key}'.", nameof(descriptors));
            }
        }
    }

    private void ApplyToggleFilter(string key, FilterOperator @operator, object? value, bool resetPage)
    {
        var updated = _filterDescriptors.ToList();
        int index = updated.FindIndex(descriptor => string.Equals(descriptor.Key, key, StringComparison.Ordinal));

        if (index < 0)
        {
            updated.Add(new FilterDescriptor(key, @operator, value));
        }
        else
        {
            var existing = updated[index];
            if (string.Equals(existing.Operator.ToString(), @operator.ToString(), StringComparison.Ordinal)
                && Equals(existing.Value, value))
            {
                updated.RemoveAt(index);
            }
            else
            {
                updated[index] = existing with { Operator = @operator, Value = value };
            }
        }

        _filterDescriptors = Array.AsReadOnly(updated.ToArray());

        if (resetPage)
        {
            _pagination = _pagination.GoToPage(0);
        }
    }

    /// <summary>
    /// Cycles the sort state of a column and loads the affected page.
    /// </summary>
    /// <param name="key">Column key.</param>
    /// <param name="multiColumn">
    /// <see langword="false"/> to sort only by <paramref name="key"/> (ascending, descending, unsorted);
    /// <see langword="true"/> to add, cycle or remove <paramref name="key"/> in a multi-column sort list.
    /// </param>
    /// <param name="cancellationToken">Token that cancels this caller's wait.</param>
    /// <param name="resetPage"><see langword="true"/> to reset to page 0; <see langword="false"/> to preserve the current page (clamped if needed).</param>
    /// <returns>A task that completes when the request finishes or is superseded.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="key"/> is null, empty or whitespace.</exception>
    public Task ToggleSortAsync(
        string key,
        bool multiColumn = false,
        CancellationToken cancellationToken = default,
        bool resetPage = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return StartLoadAsync(cancellationToken, () => ApplyToggleSort(key, multiColumn, resetPage));
    }

    private static void ValidateSortDescriptors(IReadOnlyList<SortDescriptor> descriptors)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (SortDescriptor? descriptor in descriptors)
        {
            if (descriptor is null)
            {
                throw new ArgumentException("Sort descriptors cannot contain null entries.", nameof(descriptors));
            }

            if (!seen.Add(descriptor.Key))
            {
                throw new ArgumentException($"Duplicate sort key '{descriptor.Key}'.", nameof(descriptors));
            }
        }
    }

    private void ApplyToggleSort(string key, bool multiColumn, bool resetPage)
    {
        if (!multiColumn)
        {
            SortDescriptor? current = _sortDescriptors.Count == 1 && _sortDescriptors[0].Key == key
                ? _sortDescriptors[0]
                : null;

            if (current is null)
            {
                _sortDescriptors = Array.AsReadOnly(new[] { new SortDescriptor(key) });
            }
            else
            {
                SortDirection? next = SortCycle.Next(current.Direction);
                _sortDescriptors = next is null
                    ? []
                    : Array.AsReadOnly(new[] { current with { Direction = next.Value } });
            }
        }
        else
        {
            var updated = _sortDescriptors.ToList();
            int index = updated.FindIndex(descriptor => string.Equals(descriptor.Key, key, StringComparison.Ordinal));

            if (index < 0)
            {
                updated.Add(new SortDescriptor(key));
            }
            else
            {
                SortDirection? next = SortCycle.Next(updated[index].Direction);
                if (next is null)
                {
                    updated.RemoveAt(index);
                }
                else
                {
                    updated[index] = updated[index] with { Direction = next.Value };
                }
            }

            _sortDescriptors = Array.AsReadOnly(updated.ToArray());
        }

        if (resetPage)
        {
            _pagination = _pagination.GoToPage(0);
        }
    }

    private GridDataRequest BuildRequestLocked() => new()
    {
        PageIndex = _pagination.PageIndex,
        PageSize = _pagination.PageSize,
        SortDescriptors = _sortDescriptors,
        FilterDescriptors = _filterDescriptors,
    };

    private Task StartLoadAsync(CancellationToken cancellationToken, Action? updateState)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled(cancellationToken);
        }

        CancellationTokenSource cts;
        int version;
        GridDataRequest request;

        lock (_gate)
        {
            updateState?.Invoke();

            cts = cancellationToken.CanBeCanceled
                ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
                : new CancellationTokenSource();

            CancellationTokenSource? previousCts = _currentCts;
            _currentCts = cts;
            version = ++_version;

            _status = GridLoadStatus.Loading;
            _error = null;
            request = BuildRequestLocked();

            if (previousCts is not null)
            {
                try
                {
                    previousCts.Cancel();
                }
                catch (AggregateException)
                {
                    // A callback registered by a superseded provider must not prevent the new request from starting.
                }
            }
        }

        try
        {
            OnStateChanged();
        }
        catch
        {
            // The load never starts, so release its token source and undo the transient Loading state
            // unless a reentrant subscriber already started a newer request.
            lock (_gate)
            {
                if (version == _version)
                {
                    _status = _settledStatus;
                    _error = _settledError;
                }

                if (ReferenceEquals(_currentCts, cts))
                {
                    _currentCts = null;
                }
            }

            try
            {
                cts.Cancel();
            }
            catch (AggregateException)
            {
                // Cancellation callbacks must not mask the original subscriber exception.
            }

            cts.Dispose();
            throw;
        }

        return LoadCoreAsync(version, cts, cancellationToken, request);
    }

    private async Task LoadCoreAsync(
        int version,
        CancellationTokenSource cts,
        CancellationToken callerToken,
        GridDataRequest request)
    {
        try
        {
            int clampRetriesRemaining = 1;

            while (true)
            {
                GridDataResult<TItem>? result = await _provider
                    .GetPageAsync(request, cts.Token)
                    .ConfigureAwait(false);

                if (result is null)
                {
                    throw new InvalidOperationException("The grid data provider returned a null result.");
                }

                if (result.Items is null)
                {
                    throw new InvalidOperationException("The grid data provider returned null Items.");
                }

                if (result.TotalCount < 0)
                {
                    throw new InvalidOperationException("The grid data provider returned a negative TotalCount.");
                }

                bool retryClampedPage = false;

                lock (_gate)
                {
                    if (version != _version)
                    {
                        return;
                    }

                    PaginationState newPagination = _pagination.WithTotalCount(result.TotalCount);
                    bool pageNeedsClamp = newPagination.PageIndex != request.PageIndex;
                    _pagination = newPagination;

                    if (pageNeedsClamp && clampRetriesRemaining > 0)
                    {
                        clampRetriesRemaining--;
                        request = BuildRequestLocked();
                        retryClampedPage = true;
                    }
                    else
                    {
                        TItem[] pageItems = result.Items.ToArray();
                        _items = pageItems.Length == 0
                            ? []
                            : Array.AsReadOnly(pageItems);
                        _status = pageItems.Length == 0 ? GridLoadStatus.Empty : GridLoadStatus.Ready;
                        _error = null;
                        _settledStatus = _status;
                        _settledError = null;
                    }
                }

                if (!retryClampedPage)
                {
                    break;
                }
            }
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            bool restoreState = false;

            lock (_gate)
            {
                if (version == _version && callerToken.IsCancellationRequested)
                {
                    _status = _settledStatus;
                    _error = _settledError;
                    restoreState = true;
                }
            }

            if (restoreState)
            {
                OnStateChanged();
            }

            if (callerToken.IsCancellationRequested)
            {
                throw;
            }

            return;
        }
        catch (Exception ex)
        {
            bool applyError = false;

            lock (_gate)
            {
                if (version == _version)
                {
                    _status = GridLoadStatus.Error;
                    _error = ex;
                    _settledStatus = GridLoadStatus.Error;
                    _settledError = ex;
                    applyError = true;
                }
            }

            if (applyError)
            {
                OnStateChanged();
            }

            return;
        }
        finally
        {
            lock (_gate)
            {
                if (ReferenceEquals(_currentCts, cts))
                {
                    _currentCts = null;
                }

                cts.Dispose();
            }
        }

        OnStateChanged();
    }

    private void OnStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);
}
