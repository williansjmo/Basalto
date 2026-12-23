using System.Collections.Specialized;
using System.Globalization;
using Basalto.Core.Data;
using Basalto.Core.Layout;
using Basalto.Core.Rendering;
using Basalto.Core.Selection;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Basalto.Blazor.Components;

/// <summary>
/// Data grid with in-memory (<see cref="ItemsSource"/>) or remote (<see cref="DataProvider"/>)
/// binding, pagination through <see cref="BasaltoPagination"/>, single and multi-column sorting, row or cell
/// selection, full keyboard navigation, TSV clipboard output, optional fixed or variable row virtualization,
/// column/global filtering (<see cref="FilterDescriptors"/>) and optional in-cell editing (<see cref="EditMode"/>).
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public partial class DataGrid<TItem> : IAsyncDisposable
{
    private const string ModulePath = "./_content/Basalto.Blazor/basalto.js";

    private static readonly RuntimeComparer FallbackComparer = new();

    private readonly SelectionModel _selection = new(SelectionMode.Single);

    private GridDataEngine<TItem>? _engine;
    private IGridDataProvider<TItem>? _activeDataProvider;
    private IReadOnlyList<TItem>? _lastItemsSource;
    private SortComparer<TItem>? _lastUserComparer;
    private IReadOnlyList<FilterDescriptor> _lastFilterDescriptors = [];
    private INotifyCollectionChanged? _notifier;
    private GridColumn<TItem>[] _validatedColumns = [];
    private IReadOnlyList<GridColumn<TItem>> _columns = [];
    private IReadOnlyList<TItem> _items = [];
    private ElementReference _viewportElement;
    private int _lastPageSizeParameter = PaginationState.DefaultPageSize;
    private int _lastMaxVisiblePages = PaginationState.DefaultMaxVisiblePages;
    private GridSelectionUnit _lastSelectionUnit = GridSelectionUnit.Row;
    private int _activeColumn;
    private GridCell? _pendingFocusCell;

    private VirtualWindow _renderWindow;
    private HeightIndex? _heightIndex;
    private bool _useVirtualization;
    private int _firstRenderedRow;
    private int _endRenderedRow;
    private double _topSpacerHeight;
    private double _bottomSpacerHeight;
    private double _scrollTop;
    private double _viewportHeight;

    private IJSObjectReference? _module;
    private DotNetObjectReference<DataGrid<TItem>>? _dotNetRef;
    private bool _viewportAttached;
    private bool _disposed;

    /// <summary>Gets or sets the in-memory row source. Mutually exclusive with <see cref="DataProvider"/>.</summary>
    [Parameter]
    public IReadOnlyList<TItem>? ItemsSource { get; set; }

    /// <summary>Gets or sets the paged data provider. Mutually exclusive with <see cref="ItemsSource"/>.</summary>
    [Parameter]
    public IGridDataProvider<TItem>? DataProvider { get; set; }

    /// <summary>Gets or sets the column definitions rendered in order.</summary>
    [Parameter]
    public IReadOnlyList<GridColumn<TItem>> Columns { get; set; } = [];

    /// <summary>
    /// Gets or sets an optional sort comparer for in-memory sorting. When omitted, one is built from the
    /// columns using each column's <see cref="GridColumn{TItem}.SortKeySelector"/> or
    /// <see cref="GridColumn{TItem}.TextSelector"/> with runtime comparison.
    /// </summary>
    [Parameter]
    public SortComparer<TItem>? SortComparer { get; set; }

    /// <summary>
    /// Gets or sets the active column and global filter descriptors applied before sorting and paging.
    /// Use key <c>*</c> for a global contains filter across readable properties.
    /// </summary>
    [Parameter]
    public IReadOnlyList<FilterDescriptor> FilterDescriptors { get; set; } = [];

    /// <summary>Gets or sets the initial number of rows per page. Defaults to 25.</summary>
    [Parameter]
    public int PageSize { get; set; } = PaginationState.DefaultPageSize;

    /// <summary>Gets or sets the page sizes offered by the pagination selector. Defaults to 10, 25, 50 and 100.</summary>
    [Parameter]
    public IReadOnlyList<int>? PageSizeOptions { get; set; }

    /// <summary>Gets or sets the maximum number of visible page entries (pages plus ellipsis). Defaults to 7; minimum is 5.</summary>
    [Parameter]
    public int MaxVisiblePages { get; set; } = PaginationState.DefaultMaxVisiblePages;

    /// <summary>Gets or sets a value indicating whether sorting resets the grid to the first page. Defaults to <see langword="true"/>.</summary>
    [Parameter]
    public bool ResetPageOnSort { get; set; } = true;

    /// <summary>Gets or sets the selection mode for rows or cells. Defaults to <see cref="SelectionMode.Single"/>.</summary>
    [Parameter]
    public SelectionMode SelectionMode { get; set; } = SelectionMode.Single;

    /// <summary>Gets or sets whether selection applies to whole rows or individual cells. Defaults to <see cref="GridSelectionUnit.Row"/>.</summary>
    [Parameter]
    public GridSelectionUnit SelectionUnit { get; set; } = GridSelectionUnit.Row;

    /// <summary>Gets or sets the callback invoked with a selection snapshot after the selection or active cell changes.</summary>
    [Parameter]
    public EventCallback<GridSelectionChange> SelectionChanged { get; set; }

    /// <summary>Gets or sets the callback invoked with the descriptors that a column click is about to apply, before they take effect.</summary>
    [Parameter]
    public EventCallback<IReadOnlyList<SortDescriptor>> Sorting { get; set; }

    /// <summary>Gets or sets the callback invoked with the active sort descriptors after a column click applies them.</summary>
    [Parameter]
    public EventCallback<IReadOnlyList<SortDescriptor>> Sorted { get; set; }

    /// <summary>Gets or sets the callback invoked after the user changes the page or page size.</summary>
    [Parameter]
    public EventCallback<GridPageChange> PageChanged { get; set; }

    /// <summary>Gets or sets the callback that receives tab-separated values (TSV) when Ctrl+C is pressed on a cell with a selection.</summary>
    [Parameter]
    public EventCallback<string> OnCopy { get; set; }

    /// <summary>Gets or sets a value indicating whether rows are windowed with fixed or variable heights when a viewport is measured. Defaults to <see langword="true"/>.</summary>
    [Parameter]
    public bool Virtualize { get; set; } = true;

    /// <summary>
    /// Gets or sets the editing mode. <see cref="GridEditMode.None"/> keeps the grid read-only
    /// (v1 behavior); <see cref="GridEditMode.Cell"/> edits one cell at a time. Defaults to <see cref="GridEditMode.None"/>.
    /// </summary>
    [Parameter]
    public GridEditMode EditMode { get; set; } = GridEditMode.None;

    /// <summary>
    /// Gets or sets a value indicating whether the active edit commits when the editor loses focus or another
    /// cell is activated. When <see langword="false"/>, changing cells cancels the active edit instead.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    [Parameter]
    public bool AutoCommitOnFocusLost { get; set; } = true;

    /// <summary>Gets or sets the callback invoked after an edit is requested for a cell and before editing starts.</summary>
    [Parameter]
    public EventCallback<DataGridCellEditRequestedEventArgs<TItem>> CellEditRequested { get; set; }

    /// <summary>
    /// Gets or sets the callback invoked before a valid edit is committed. Set
    /// <see cref="DataGridCellEditEndingEventArgs{TItem, TValue}.Cancel"/> to keep editing.
    /// </summary>
    [Parameter]
    public EventCallback<DataGridCellEditEndingEventArgs<TItem, object?>> CellEditEnding { get; set; }

    /// <summary>
    /// Gets or sets the callback invoked after an edit finishes as committed, cancelled or failed validation.
    /// </summary>
    [Parameter]
    public EventCallback<DataGridCellEditEndedEventArgs<TItem, object?>> CellEditEnded { get; set; }

    /// <summary>Gets or sets the fixed row height in pixels used by virtual scrolling. Defaults to 36.</summary>
    [Parameter]
    public double RowHeight { get; set; } = 36;

    /// <summary>Gets or sets an optional selector of per-row heights in pixels for variable-height virtualization. When omitted, <see cref="RowHeight"/> is used.</summary>
    [Parameter]
    public Func<TItem, double>? RowHeightSelector { get; set; }

    /// <summary>Gets or sets the number of extra rows rendered before and after the visible viewport. Defaults to 2.</summary>
    [Parameter]
    public int Overscan { get; set; } = 2;

    /// <summary>Gets or sets the accessible name of the grid.</summary>
    [Parameter]
    public string? AriaLabel { get; set; }

    /// <summary>Gets or sets the message shown while data is loading. Defaults to <c>Cargando…</c>.</summary>
    [Parameter]
    public string LoadingText { get; set; } = "Cargando…";

    /// <summary>Gets or sets the message shown when there are no rows. Defaults to <c>No hay datos para mostrar.</c></summary>
    [Parameter]
    public string EmptyText { get; set; } = "No hay datos para mostrar.";

    /// <summary>Gets or sets the message shown when loading fails. Defaults to <c>No se pudieron cargar los datos.</c></summary>
    [Parameter]
    public string ErrorText { get; set; } = "No se pudieron cargar los datos.";

    /// <summary>Gets or sets the label of the retry button shown on error. Defaults to <c>Reintentar</c>.</summary>
    [Parameter]
    public string RetryText { get; set; } = "Reintentar";

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    /// <summary>Gets the current pagination state.</summary>
    public PaginationState Pagination => _engine?.Pagination ?? new PaginationState();

    /// <summary>Gets the current ordered sort descriptors (primary first).</summary>
    public IReadOnlyList<SortDescriptor> SortDescriptors => _engine?.SortDescriptors ?? [];

    /// <summary>Gets a snapshot of the current selection and active cell.</summary>
    public GridSelectionChange Selection => BuildSelectionChange();

    /// <summary>Gets a snapshot of the cell currently being edited, keyed by page row and column indexes.</summary>
    public IReadOnlyDictionary<(int Row, int Column), DataGridCellEditContext<TItem, object?>> EditingCells
    {
        get
        {
            if (_activeEditCell is not GridCell cell || _activeEditContext is null)
            {
                return new Dictionary<(int Row, int Column), DataGridCellEditContext<TItem, object?>>();
            }

            return new Dictionary<(int Row, int Column), DataGridCellEditContext<TItem, object?>>
            {
                [(cell.Row, cell.Column)] = _activeEditContext,
            };
        }
    }

    private string CssClass => ClassMerge.Merge("bsl-datagrid", AdditionalAttributes);

    private string ViewportClass => "bsl-datagrid__viewport" + (Virtualize ? " bsl-datagrid__viewport--virtual" : string.Empty);

    private string TableClass => "bsl-datagrid__table" + (RowHeightSelector is not null ? " bsl-datagrid__table--variable" : string.Empty);

    private string TableStyle => FormattableString.Invariant($"--_bsl-datagrid-row-height: {RowHeight}px");

    private bool HasRows => _items.Count > 0;

    private bool HasVisibleRows => HasRows && _columns.Count > 0;

    private bool IsLoading => _engine?.IsLoading ?? false;

    private bool HasError => _engine?.HasError ?? false;

    private bool ShowMessageRow => !HasError && !HasVisibleRows;

    private string MessageText => _columns.Count == 0 || !IsLoading ? EmptyText : LoadingText;

    private int ColumnSpan => Math.Max(1, _columns.Count);

    private string? AriaBusy => IsLoading ? "true" : null;

    private string? AriaMultiSelectable => SelectionMode == SelectionMode.Multiple ? "true" : null;

    private int? RowCountAttribute => _engine?.Pagination.TotalCount is int total ? total + 1 : null;

    private bool HasTopSpacer => _useVirtualization && _topSpacerHeight > 0;

    private bool HasBottomSpacer => _useVirtualization && _bottomSpacerHeight > 0;

    private GridCell? ActiveCell
    {
        get
        {
            if (_items.Count == 0 || _columns.Count == 0 || _selection.ActiveIndex is not int activeIndex)
            {
                return null;
            }

            if (SelectionUnit == GridSelectionUnit.Cell)
            {
                int row = Math.Min(activeIndex / _columns.Count, _items.Count - 1);
                int column = Math.Min(activeIndex % _columns.Count, _columns.Count - 1);
                return new GridCell(row, column);
            }

            return new GridCell(Math.Min(activeIndex, _items.Count - 1), Math.Clamp(_activeColumn, 0, _columns.Count - 1));
        }
    }

    private GridCell? RovingCell =>
        ActiveCell ?? (_items.Count > 0 && _columns.Count > 0 ? new GridCell(0, 0) : null);

    /// <summary>
    /// Reloads the current page and sort order from the configured source, cancelling any in-flight request
    /// and clearing the selection. Completes when the request finishes or is superseded.
    /// </summary>
    /// <returns>A task that completes when the reload finishes or is superseded.</returns>
    public async Task RefreshAsync()
    {
        if (_engine is null || _disposed)
        {
            return;
        }

        await DiscardEditingAsync();
        await ResetSelectionAsync(notify: true);
        Task load = _engine.RefreshAsync();
        UpdateRenderPlan();
        await load;
        if (!_disposed)
        {
            StateHasChanged();
        }
    }

    /// <summary>
    /// Receives scroll position and viewport height from the browser runtime to compute the virtual window.
    /// </summary>
    /// <param name="scrollTop">Vertical scroll offset in pixels.</param>
    /// <param name="viewportHeight">Visible viewport height in pixels.</param>
    /// <returns>A completed task.</returns>
    [JSInvokable]
    public Task OnViewportMetrics(double scrollTop, double viewportHeight)
    {
        if (_disposed)
        {
            return Task.CompletedTask;
        }

        if (double.IsFinite(scrollTop) && scrollTop >= 0)
        {
            _scrollTop = scrollTop;
        }

        if (double.IsFinite(viewportHeight) && viewportHeight >= 0)
        {
            _viewportHeight = viewportHeight;
        }

        UpdateRenderPlan();
        StateHasChanged();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        ValidateScalarParameters();

        IReadOnlyList<TItem>? itemsSource = ItemsSource;
        IGridDataProvider<TItem>? dataProvider = DataProvider;
        if (itemsSource is not null && dataProvider is not null)
        {
            throw new ArgumentException("Provide either ItemsSource or DataProvider, not both.");
        }

        GridColumn<TItem>[] columns = ValidateColumns(Columns);
        IReadOnlyList<FilterDescriptor> filterDescriptors = FilterDescriptors ?? [];
        ValidateFilterDescriptors(filterDescriptors);
        bool columnsChanged = !ColumnsEqual(_validatedColumns, columns);
        bool selectionUnitChanged = _lastSelectionUnit != SelectionUnit;
        bool filtersChanged = !FiltersEqual(_lastFilterDescriptors, filterDescriptors);
        if (columnsChanged)
        {
            _validatedColumns = columns;
            _columns = columns;
        }

        _lastSelectionUnit = SelectionUnit;
        if (_selection.Mode != SelectionMode)
        {
            _selection.Mode = SelectionMode;
        }

        bool rebuildEngine = _engine is null
            || !ReferenceEquals(_activeDataProvider, dataProvider)
            || !ReferenceEquals(_lastItemsSource, itemsSource)
            || !ReferenceEquals(_lastUserComparer, SortComparer)
            || columnsChanged
            || _lastMaxVisiblePages != MaxVisiblePages
            || selectionUnitChanged;
        // Ensure the engine is created with the validated column snapshot when columns first render.

        SubscribeItemsSource(itemsSource is INotifyCollectionChanged notifier && dataProvider is null ? notifier : null);

        if (rebuildEngine)
        {
            DiscardEditingState();
            RebuildEngine(itemsSource, dataProvider, columns, filterDescriptors);
        }
        else
        {
            if (PageSize != _lastPageSizeParameter)
            {
                _lastPageSizeParameter = PageSize;
                DiscardEditingState();
                _selection.Reset();
                _activeColumn = 0;
                _pendingFocusCell = null;
                _ = _engine!.SetPageSizeAsync(PageSize);
            }

            if (filtersChanged)
            {
                _lastFilterDescriptors = Array.AsReadOnly(filterDescriptors.ToArray());
                DiscardEditingState();
                _selection.Reset();
                _activeColumn = 0;
                _pendingFocusCell = null;
                _ = _engine!.SetFilterAsync(filterDescriptors);
            }

            if (selectionUnitChanged)
            {
                DiscardEditingState();
                _selection.Reset();
                _activeColumn = 0;
                _pendingFocusCell = null;
            }
        }

        if (EditMode == GridEditMode.None && (IsEditing || _cellErrors.Count > 0))
        {
            DiscardEditingState();
        }

        UpdateRenderPlan();
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            try
            {
                _module = await JS.InvokeAsync<IJSObjectReference?>("import", ModulePath);
            }
            catch (JSException)
            {
                _module = null;
            }
            catch (JSDisconnectedException)
            {
                _module = null;
            }
        }

        if (_module is not null)
        {
            if (Virtualize && !_viewportAttached)
            {
                _dotNetRef ??= DotNetObjectReference.Create(this);
                try
                {
                    await _module.InvokeVoidAsync("attachViewport", _viewportElement, _dotNetRef);
                    _viewportAttached = true;
                }
                catch (JSDisconnectedException)
                {
                    _viewportAttached = false;
                }
                catch (JSException)
                {
                    _viewportAttached = false;
                }
            }
            else if (!Virtualize && _viewportAttached)
            {
                try
                {
                    await _module.InvokeVoidAsync("detachViewport", _viewportElement);
                }
                catch (JSDisconnectedException)
                {
                }
                catch (JSException)
                {
                }

                _viewportAttached = false;
            }
        }

        if (_focusEditor && IsEditing)
        {
            _focusEditor = false;
            try
            {
                await _editInputElement.FocusAsync();
            }
            catch (JSException)
            {
            }
            catch (JSDisconnectedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        if (_pendingFocusCell is GridCell cell)
        {
            if (_module is null)
            {
                _pendingFocusCell = null;
                return;
            }

            try
            {
                bool focused = await _module.InvokeAsync<bool>("focusCell", _viewportElement, cell.Row, cell.Column);
                if (focused)
                {
                    _pendingFocusCell = null;
                }
            }
            catch (JSDisconnectedException)
            {
                _pendingFocusCell = null;
            }
            catch (JSException)
            {
                _pendingFocusCell = null;
            }
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        _disposed = true;
        SubscribeItemsSource(null);
        if (_engine is not null)
        {
            _engine.StateChanged -= HandleEngineStateChanged;
        }

        if (_module is not null)
        {
            try
            {
                if (_viewportAttached)
                {
                    await _module.InvokeVoidAsync("detachViewport", _viewportElement);
                }

                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
            }
            catch (JSException)
            {
            }
            catch (ObjectDisposedException)
            {
            }

            _viewportAttached = false;
        }

        _dotNetRef?.Dispose();
        _dotNetRef = null;
    }

    private void ValidateScalarParameters()
    {
        if (PageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PageSize), PageSize, "Page size must be greater than zero.");
        }

        if (MaxVisiblePages < PaginationState.MinimumMaxVisiblePages)
        {
            throw new ArgumentOutOfRangeException(
                nameof(MaxVisiblePages),
                MaxVisiblePages,
                $"At least {PaginationState.MinimumMaxVisiblePages} visible page entries are required.");
        }

        if (!double.IsFinite(RowHeight) || RowHeight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(RowHeight), RowHeight, "Row height must be a finite positive number.");
        }

        if (Overscan < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Overscan), Overscan, "Overscan cannot be negative.");
        }

        if (SelectionMode is not (SelectionMode.None or SelectionMode.Single or SelectionMode.Multiple))
        {
            throw new ArgumentOutOfRangeException(nameof(SelectionMode), SelectionMode, "Unknown selection mode.");
        }

        if (SelectionUnit is not (GridSelectionUnit.Row or GridSelectionUnit.Cell))
        {
            throw new ArgumentOutOfRangeException(nameof(SelectionUnit), SelectionUnit, "Unknown selection unit.");
        }

        if (EditMode is not (GridEditMode.None or GridEditMode.Cell))
        {
            throw new ArgumentOutOfRangeException(nameof(EditMode), EditMode, "Unknown edit mode.");
        }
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

    private static bool FiltersEqual(IReadOnlyList<FilterDescriptor> left, IReadOnlyList<FilterDescriptor> right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }

        for (int i = 0; i < left.Count; i++)
        {
            if (!left[i].Equals(right[i]))
            {
                return false;
            }
        }

        return true;
    }

    private static GridColumn<TItem>[] ValidateColumns(IReadOnlyList<GridColumn<TItem>>? columns)
    {
        columns ??= [];
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var result = new GridColumn<TItem>[columns.Count];

        for (int i = 0; i < columns.Count; i++)
        {
            GridColumn<TItem>? column = columns[i];
            if (column is null)
            {
                throw new ArgumentException("Columns cannot contain null entries.", nameof(columns));
            }

            if (string.IsNullOrWhiteSpace(column.Key))
            {
                throw new ArgumentException("Column keys cannot be null, empty or whitespace.", nameof(columns));
            }

            if (string.IsNullOrWhiteSpace(column.Header))
            {
                throw new ArgumentException($"Column '{column.Key}' must have a non-empty header.", nameof(columns));
            }

            if (column.TextSelector is null)
            {
                throw new ArgumentException($"Column '{column.Key}' must provide a TextSelector.", nameof(columns));
            }

            if (!seen.Add(column.Key))
            {
                throw new ArgumentException($"Duplicate column key '{column.Key}'.", nameof(columns));
            }

            if (column.Alignment is not (GridColumnAlignment.Start or GridColumnAlignment.Center or GridColumnAlignment.End))
            {
                throw new ArgumentOutOfRangeException(nameof(columns), column.Alignment, "Unknown column alignment.");
            }

            if (column.EditorKind is not (GridEditorKind.Text
                or GridEditorKind.Number
                or GridEditorKind.Date
                or GridEditorKind.CheckBox
                or GridEditorKind.Multiline))
            {
                throw new ArgumentOutOfRangeException(nameof(columns), column.EditorKind, "Unknown editor kind.");
            }

            if (column.Editable && column.EditValueSelector is null)
            {
                throw new ArgumentException(
                    $"Editable column '{column.Key}' must provide an EditValueSelector.",
                    nameof(columns));
            }

            result[i] = column;
        }

        return result;
    }

    private static bool ColumnsEqual(IReadOnlyList<GridColumn<TItem>> left, IReadOnlyList<GridColumn<TItem>> right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }

        for (int i = 0; i < left.Count; i++)
        {
            GridColumn<TItem> a = left[i];
            GridColumn<TItem> b = right[i];
            if (!ReferenceEquals(a, b)
                && (a.Key != b.Key
                    || a.Header != b.Header
                    || !Equals(a.TextSelector, b.TextSelector)
                    || !Equals(a.SortKeySelector, b.SortKeySelector)
                    || !Equals(a.CellTemplate, b.CellTemplate)
                    || a.Sortable != b.Sortable
                    || a.Alignment != b.Alignment
                    || a.Editable != b.Editable
                    || a.EditorKind != b.EditorKind
                    || !Equals(a.EditValueSelector, b.EditValueSelector)
                    || !Equals(a.EditValueSetter, b.EditValueSetter)
                    || !Equals(a.EditValueType, b.EditValueType)
                    || !Equals(a.EditValueFormatter, b.EditValueFormatter)
                    || !Equals(a.EditValueParser, b.EditValueParser)
                    || !Equals(a.EditValidator, b.EditValidator)))
            {
                return false;
            }
        }

        return true;
    }

    private static SortComparer<TItem> BuildComparer(IReadOnlyList<GridColumn<TItem>> columns)
    {
        var comparer = new SortComparer<TItem>();
        foreach (GridColumn<TItem> column in columns)
        {
            GridColumn<TItem> captured = column;
            Func<TItem, object?> selector = captured.SortKeySelector is not null
                ? item => captured.SortKeySelector(item)
                : item => captured.TextSelector(item);
            comparer.AddKey<object?>(captured.Key, selector, FallbackComparer);
        }

        return comparer;
    }

    private void SubscribeItemsSource(INotifyCollectionChanged? notifier)
    {
        if (ReferenceEquals(_notifier, notifier))
        {
            return;
        }

        if (_notifier is not null)
        {
            _notifier.CollectionChanged -= HandleItemsSourceCollectionChanged;
        }

        _notifier = notifier;
        if (_notifier is not null)
        {
            _notifier.CollectionChanged += HandleItemsSourceCollectionChanged;
        }
    }

    private void RebuildEngine(
        IReadOnlyList<TItem>? itemsSource,
        IGridDataProvider<TItem>? dataProvider,
        IReadOnlyList<GridColumn<TItem>> columns,
        IReadOnlyList<FilterDescriptor> filterDescriptors)
    {
        IGridDataProvider<TItem> provider;
        if (dataProvider is not null)
        {
            provider = dataProvider;
        }
        else
        {
            provider = new ItemsSourceProvider(this, SortComparer ?? BuildComparer(columns));
        }

        if (_engine is not null)
        {
            _engine.StateChanged -= HandleEngineStateChanged;
        }

        _activeDataProvider = dataProvider;
        _lastItemsSource = itemsSource;
        _lastUserComparer = SortComparer;
        _lastFilterDescriptors = Array.AsReadOnly(filterDescriptors.ToArray());
        _lastMaxVisiblePages = MaxVisiblePages;
        _lastPageSizeParameter = PageSize;
        _activeColumn = 0;
        _pendingFocusCell = null;
        _scrollTop = 0;
        _selection.Reset();

        _engine = new GridDataEngine<TItem>(provider, PageSize, MaxVisiblePages);
        _engine.StateChanged += HandleEngineStateChanged;
        UpdateRenderPlan();
        _ = filterDescriptors.Count == 0 ? _engine.RefreshAsync() : _engine.SetFilterAsync(filterDescriptors);
    }

    private void HandleEngineStateChanged(object? sender, EventArgs e)
    {
        if (_disposed)
        {
            return;
        }

        _ = InvokeAsync(() =>
        {
            if (_disposed)
            {
                return;
            }

            UpdateRenderPlan();
            StateHasChanged();
        });
    }

    private void HandleItemsSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _ = InvokeAsync(RefreshFromCollectionChangeAsync);
    }

    private async Task RefreshFromCollectionChangeAsync()
    {
        if (_disposed || _engine is null)
        {
            return;
        }

        await DiscardEditingAsync();
        await ResetSelectionAsync(notify: true);
        _ = _engine.RefreshAsync();
        UpdateRenderPlan();
        if (!_disposed)
        {
            StateHasChanged();
        }
    }

    private void UpdateRenderPlan()
    {
        _items = _engine?.Items ?? [];
        int rowCount = _items.Count;
        int columnCount = _columns.Count;
        int selectableCount = rowCount == 0 || columnCount == 0
            ? 0
            : SelectionUnit == GridSelectionUnit.Cell ? rowCount * columnCount : rowCount;
        _selection.SetItemCount(selectableCount);

        bool canVirtualize = Virtualize && _viewportHeight > 0 && rowCount > 0;
        if (!canVirtualize)
        {
            _useVirtualization = false;
            _heightIndex = null;
            _firstRenderedRow = 0;
            _endRenderedRow = rowCount;
            _topSpacerHeight = 0;
            _bottomSpacerHeight = 0;
            return;
        }

        if (RowHeightSelector is not null)
        {
            var heights = new HeightIndex(rowCount);
            for (int i = 0; i < rowCount; i++)
            {
                double height = SafeRowHeight(_items[i]);
                heights.SetHeight(i, height);
            }

            _heightIndex = heights;
            _renderWindow = VirtualWindow.ForVariableRowHeight(heights, _scrollTop, _viewportHeight, Overscan);
        }
        else
        {
            _heightIndex = null;
            _renderWindow = VirtualWindow.ForFixedRowHeight(rowCount, RowHeight, _scrollTop, _viewportHeight, Overscan);
        }

        _useVirtualization = true;
        _firstRenderedRow = _renderWindow.StartIndex;
        _endRenderedRow = _renderWindow.EndIndex;
        _topSpacerHeight = _renderWindow.StartOffset;
        _bottomSpacerHeight = Math.Max(0, _renderWindow.TotalHeight - _renderWindow.EndOffset);
    }

    private double SafeRowHeight(TItem item)
    {
        double height = RowHeightSelector is not null ? RowHeightSelector(item) : RowHeight;
        return double.IsFinite(height) && height > 0 ? height : RowHeight;
    }

    private GridSelectionChange BuildSelectionChange()
    {
        int rowCount = _items.Count;
        int columnCount = _columns.Count;
        if (rowCount == 0 || columnCount == 0)
        {
            return new GridSelectionChange { ActiveCell = null };
        }

        if (SelectionUnit == GridSelectionUnit.Cell)
        {
            var cells = new List<GridCell>();
            var selectedRows = new SortedSet<int>();
            foreach (int flatIndex in _selection.SelectedIndices)
            {
                int row = flatIndex / columnCount;
                int column = flatIndex % columnCount;
                if (row < rowCount)
                {
                    cells.Add(new GridCell(row, column));
                    selectedRows.Add(row);
                }
            }

            return new GridSelectionChange
            {
                RowIndices = Array.AsReadOnly(selectedRows.ToArray()),
                Cells = Array.AsReadOnly(cells.ToArray()),
                ActiveCell = ActiveCell,
            };
        }

        int[] rows = _selection.SelectedIndices.Where(index => index < rowCount).ToArray();
        return new GridSelectionChange
        {
            RowIndices = Array.AsReadOnly(rows),
            Cells = [],
            ActiveCell = ActiveCell,
        };
    }

    private static bool SelectionEquals(GridSelectionChange left, GridSelectionChange right) =>
        left.ActiveCell == right.ActiveCell
        && left.RowIndices.SequenceEqual(right.RowIndices)
        && left.Cells.SequenceEqual(right.Cells);

    private async Task ResetSelectionAsync(bool notify)
    {
        GridSelectionChange before = BuildSelectionChange();
        _selection.Reset();
        _activeColumn = 0;
        GridSelectionChange after = BuildSelectionChange();
        if (notify && !SelectionEquals(before, after))
        {
            await SelectionChanged.InvokeAsync(after);
        }
    }

    private void ApplySelectionCore(GridCell cell, SelectionIntent intent)
    {
        if (_items.Count == 0 || _columns.Count == 0
            || cell.Row < 0 || cell.Row >= _items.Count
            || cell.Column < 0 || cell.Column >= _columns.Count)
        {
            return;
        }

        if (SelectionUnit == GridSelectionUnit.Cell)
        {
            _selection.Apply((cell.Row * _columns.Count) + cell.Column, intent);
        }
        else
        {
            _selection.Apply(cell.Row, intent);
        }

        _activeColumn = cell.Column;
    }

    private static SelectionIntent ClickIntent(bool extend, bool toggle, SelectionMode mode)
    {
        if (extend)
        {
            return SelectionIntent.Extend;
        }

        return toggle && mode == SelectionMode.Multiple ? SelectionIntent.Toggle : SelectionIntent.Replace;
    }

    private async Task HandleCellClickAsync(GridCell cell, MouseEventArgs args)
    {
        if (IsLoading && _items.Count == 0)
        {
            return;
        }

        if (IsEditingCell(cell))
        {
            return;
        }

        if (IsEditing && !await EndCurrentEditForCellChangeAsync())
        {
            return;
        }

        if (cell.Row >= _items.Count || cell.Column >= _columns.Count)
        {
            return;
        }

        GridSelectionChange before = BuildSelectionChange();
        ApplySelectionCore(cell, ClickIntent(args.ShiftKey, args.CtrlKey || args.MetaKey, SelectionMode));
        GridSelectionChange after = BuildSelectionChange();
        if (!SelectionEquals(before, after))
        {
            await SelectionChanged.InvokeAsync(after);
        }

        StateHasChanged();
    }

    private async Task HandleCellKeyDownAsync(GridCell cell, KeyboardEventArgs args)
    {
        if (_items.Count == 0 || _columns.Count == 0)
        {
            return;
        }

        if (IsEditingCell(cell))
        {
            return;
        }

        if (IsEditing && !await EndCurrentEditForCellChangeAsync())
        {
            return;
        }

        if (args.Key is "Enter" or "F2")
        {
            if (CanEditCell(cell))
            {
                await BeginEditAsync(cell.Row, cell.Column);
            }

            return;
        }

        if ((args.CtrlKey || args.MetaKey) && string.Equals(args.Key, "c", StringComparison.OrdinalIgnoreCase))
        {
            string? tsv = BuildTsv();
            if (tsv is not null)
            {
                await OnCopy.InvokeAsync(tsv);
            }

            return;
        }

        GridKey? key = MapKey(args.Key);
        if (key is null)
        {
            return;
        }

        GridNavigationModifiers modifiers = GridNavigationModifiers.None;
        if (args.ShiftKey)
        {
            modifiers |= GridNavigationModifiers.Shift;
        }

        if (args.CtrlKey || args.MetaKey)
        {
            modifiers |= GridNavigationModifiers.Control;
        }

        int pageRowCount = ComputePageRowCount(_items.Count);
        GridNavigationResult result;
        try
        {
            result = GridKeyboardNavigator.Move(
                cell,
                key.Value,
                _items.Count,
                _columns.Count,
                pageRowCount,
                modifiers);
        }
        catch (ArgumentOutOfRangeException)
        {
            return;
        }

        if (!result.Handled || result.Target is not GridCell target)
        {
            return;
        }

        GridSelectionChange before = BuildSelectionChange();
        ApplySelectionCore(target, result.SelectionIntent);
        GridSelectionChange after = BuildSelectionChange();
        if (!SelectionEquals(before, after))
        {
            await SelectionChanged.InvokeAsync(after);
        }

        _pendingFocusCell = target;
        if (_useVirtualization)
        {
            double top = _heightIndex?.GetOffset(target.Row) ?? target.Row * RowHeight;
            double height = _heightIndex?.GetHeight(target.Row) ?? RowHeight;
            double newScroll = _scrollTop;
            if (top < _scrollTop)
            {
                newScroll = top;
            }
            else if (top + height > _scrollTop + _viewportHeight)
            {
                newScroll = top + height - _viewportHeight;
            }

            if (Math.Abs(newScroll - _scrollTop) > 0.5)
            {
                _scrollTop = Math.Max(0, newScroll);
                UpdateRenderPlan();
                if (_module is not null)
                {
                    try
                    {
                        await _module.InvokeVoidAsync("scrollViewportTo", _viewportElement, _scrollTop);
                    }
                    catch (JSDisconnectedException)
                    {
                    }
                    catch (JSException)
                    {
                    }
                }
            }
        }

        StateHasChanged();
    }

    private static GridKey? MapKey(string key) => key switch
    {
        "ArrowUp" => GridKey.Up,
        "ArrowDown" => GridKey.Down,
        "ArrowLeft" => GridKey.Left,
        "ArrowRight" => GridKey.Right,
        "Home" => GridKey.Home,
        "End" => GridKey.End,
        "PageUp" => GridKey.PageUp,
        "PageDown" => GridKey.PageDown,
        "Tab" => GridKey.Tab,
        _ => null,
    };

    private int ComputePageRowCount(int rowCount)
    {
        if (rowCount <= 0)
        {
            return 1;
        }

        if (_viewportHeight <= 0)
        {
            return rowCount;
        }

        double unit = RowHeightSelector is not null && _heightIndex is not null && _heightIndex.Count > 0
            ? _heightIndex.TotalHeight / _heightIndex.Count
            : RowHeight;
        int visible = (int)Math.Floor(_viewportHeight / Math.Max(1, unit));
        return Math.Clamp(visible, 1, rowCount);
    }

    private string? BuildTsv()
    {
        if (_items.Count == 0 || _columns.Count == 0 || !_selection.HasSelection)
        {
            return null;
        }

        if (SelectionUnit == GridSelectionUnit.Cell)
        {
            var cells = new List<GridCell>();
            foreach (int flatIndex in _selection.SelectedIndices)
            {
                int row = flatIndex / _columns.Count;
                int column = flatIndex % _columns.Count;
                if (row < _items.Count)
                {
                    cells.Add(new GridCell(row, column));
                }
            }

            if (cells.Count == 0)
            {
                return null;
            }

            IEnumerable<IEnumerable<string?>> rows = cells
                .GroupBy(cell => cell.Row)
                .OrderBy(group => group.Key)
                .Select(group => group.OrderBy(cell => cell.Column).Select(cell => _columns[cell.Column].TextSelector(_items[group.Key])));
            return ClipboardFormatter.Format(rows);
        }

        int[] selectedRows = _selection.SelectedIndices.Where(index => index < _items.Count).ToArray();
        if (selectedRows.Length == 0)
        {
            return null;
        }

        IEnumerable<IEnumerable<string?>> rowFields = selectedRows.Select(
            row => _columns.Select(column => column.TextSelector(_items[row])));
        return ClipboardFormatter.Format(rowFields);
    }

    private async Task HandleSortAsync(string key, MouseEventArgs args)
    {
        if (_engine is null)
        {
            return;
        }

        bool multiColumn = args.ShiftKey;
        IReadOnlyList<SortDescriptor> proposed = ComputeNextSort(_engine.SortDescriptors, key, multiColumn);
        await Sorting.InvokeAsync(proposed);
        await DiscardEditingAsync();
        await ResetSelectionAsync(notify: true);
        _ = _engine.ToggleSortAsync(key, multiColumn: multiColumn, cancellationToken: default, resetPage: ResetPageOnSort);
        UpdateRenderPlan();
        await Sorted.InvokeAsync(_engine.SortDescriptors);
        StateHasChanged();
    }

    private static IReadOnlyList<SortDescriptor> ComputeNextSort(
        IReadOnlyList<SortDescriptor> current,
        string key,
        bool multiColumn)
    {
        if (!multiColumn)
        {
            SortDescriptor? existing = current.Count == 1 && string.Equals(current[0].Key, key, StringComparison.Ordinal)
                ? current[0]
                : null;
            if (existing is null)
            {
                return Array.AsReadOnly(new[] { new SortDescriptor(key) });
            }

            SortDirection? next = SortCycle.Next(existing.Direction);
            return next is null
                ? Array.Empty<SortDescriptor>()
                : Array.AsReadOnly(new[] { existing with { Direction = next.Value } });
        }

        var updated = current.ToList();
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

        return Array.AsReadOnly(updated.ToArray());
    }

    private async Task HandlePageChangedAsync(int pageIndex)
    {
        if (_engine is null || pageIndex == _engine.Pagination.PageIndex)
        {
            return;
        }

        await DiscardEditingAsync();
        await ResetSelectionAsync(notify: true);
        _ = _engine.SetPageAsync(pageIndex);
        UpdateRenderPlan();
        await NotifyPageChangedAsync();
        StateHasChanged();
    }

    private async Task HandlePageSizeChangedAsync(int pageSize)
    {
        if (_engine is null || pageSize <= 0 || pageSize == _engine.Pagination.PageSize)
        {
            return;
        }

        await DiscardEditingAsync();
        await ResetSelectionAsync(notify: true);
        _ = _engine.SetPageSizeAsync(pageSize);
        UpdateRenderPlan();
        await NotifyPageChangedAsync();
        StateHasChanged();
    }

    private Task NotifyPageChangedAsync()
    {
        if (_engine is null)
        {
            return Task.CompletedTask;
        }

        PaginationState pagination = _engine.Pagination;
        return PageChanged.InvokeAsync(new GridPageChange
        {
            PageIndex = pagination.PageIndex,
            PageSize = pagination.PageSize,
            TotalCount = pagination.TotalCount,
        });
    }

    private Task HandleRetryAsync()
    {
        if (_engine is null)
        {
            return Task.CompletedTask;
        }

        _ = _engine.RetryAsync();
        UpdateRenderPlan();
        StateHasChanged();
        return Task.CompletedTask;
    }

    private SortDescriptor? FindSortDescriptor(string key)
    {
        foreach (SortDescriptor descriptor in _engine?.SortDescriptors ?? [])
        {
            if (string.Equals(descriptor.Key, key, StringComparison.Ordinal))
            {
                return descriptor;
            }
        }

        return null;
    }

    private string? AriaSort(string key) => FindSortDescriptor(key)?.AriaSort;

    private MarkupString SortIcon(string key)
    {
        SortDescriptor? descriptor = FindSortDescriptor(key);
        if (descriptor is null)
        {
            return new MarkupString(string.Empty);
        }

        IconData icon = descriptor.Direction == SortDirection.Ascending
            ? IconCatalog.ChevronUp
            : IconCatalog.ChevronDown;
        return new MarkupString(icon.ToSvg(14));
    }

    private static string HeaderClass(GridColumn<TItem> column) =>
        "bsl-datagrid__header" + (column.Alignment switch
        {
            GridColumnAlignment.Center => " bsl-datagrid__header--center",
            GridColumnAlignment.End => " bsl-datagrid__header--end",
            _ => string.Empty,
        });

    private string CellClass(GridColumn<TItem> column, GridCell cell, bool selected)
    {
        string headerAlignment = column.Alignment switch
        {
            GridColumnAlignment.Center => " bsl-datagrid__cell--center",
            GridColumnAlignment.End => " bsl-datagrid__cell--end",
            _ => string.Empty,
        };
        string selectedClass = SelectionUnit == GridSelectionUnit.Cell && selected
            ? " bsl-datagrid__cell--selected"
            : string.Empty;
        string stateClass = IsEditingCell(cell)
            ? " bsl-datagrid__cell--editing"
            : HasCellError(cell)
                ? " bsl-datagrid__cell--error"
                : string.Empty;
        return "bsl-datagrid__cell" + headerAlignment + selectedClass + stateClass;
    }

    private bool IsRowSelected(int row) => SelectionUnit == GridSelectionUnit.Row && _selection.IsSelected(row);

    private bool IsCellSelected(GridCell cell) =>
        SelectionUnit == GridSelectionUnit.Cell
        && _selection.IsSelected((cell.Row * _columns.Count) + cell.Column);

    private string RowClass(int row, bool selected)
    {
        bool highlight = SelectionUnit == GridSelectionUnit.Row && selected;
        return "bsl-datagrid__row" + (highlight ? " bsl-datagrid__row--selected" : string.Empty);
    }

    private string? RowAriaSelected(bool selected) =>
        SelectionUnit == GridSelectionUnit.Row ? (selected ? "true" : "false") : null;

    private string? CellAriaSelected(bool selected) =>
        SelectionUnit == GridSelectionUnit.Cell ? (selected ? "true" : "false") : null;

    private string? RowStyle(int row)
    {
        if (RowHeightSelector is null)
        {
            return null;
        }

        double height = SafeRowHeight(_items[row]);
        return FormattableString.Invariant($"height: {height}px");
    }

    private static string SpacerStyle(double height) =>
        FormattableString.Invariant($"height: {Math.Round(height, 3)}px");

    private sealed class RuntimeComparer : IComparer<object?>
    {
        public int Compare(object? x, object? y)
        {
            if (ReferenceEquals(x, y))
            {
                return 0;
            }

            if (x is null)
            {
                return -1;
            }

            if (y is null)
            {
                return 1;
            }

            if (x is IComparable comparable)
            {
                return comparable.CompareTo(y);
            }

            throw new ArgumentException($"Values of type '{x.GetType().Name}' do not implement IComparable.");
        }
    }

    private sealed class ItemsSourceProvider(DataGrid<TItem> owner, SortComparer<TItem> comparer) : IGridDataProvider<TItem>
    {
        public ValueTask<GridDataResult<TItem>> GetPageAsync(
            GridDataRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            request.Validate();
            cancellationToken.ThrowIfCancellationRequested();

            IReadOnlyList<TItem>? source = owner.ItemsSource;
            TItem[] snapshot = source is null ? [] : source.ToArray();
            var provider = new CollectionDataProvider<TItem>(snapshot, comparer);
            return provider.GetPageAsync(request, cancellationToken);
        }
    }
}
