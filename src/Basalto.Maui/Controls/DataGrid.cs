using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using Basalto.Core.Data;
using Basalto.Core.Layout;
using Basalto.Core.Selection;
using Basalto.Core.Validation;
using Microsoft.Maui.Accessibility;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using CoreSelectionMode = Basalto.Core.Selection.SelectionMode;

namespace Basalto.Maui.Controls;

/// <summary>
/// A data grid with in-memory or paged remote data (<see cref="IGridDataProvider{TItem}"/>),
/// pagination, single-column sorting, row or cell selection, TSV copy, optional cell editing and
/// column/global filtering, with Loading/Empty/Error states and retry.
/// </summary>
public class DataGrid : ContentView
{
    /// <summary>Identifies the <see cref="ItemsSource"/> bindable property.</summary>
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource),
        typeof(IEnumerable),
        typeof(DataGrid),
        null,
        propertyChanged: OnItemsSourceChanged);

    /// <summary>Identifies the <see cref="PageSize"/> bindable property.</summary>
    public static readonly BindableProperty PageSizeProperty = BindableProperty.Create(
        nameof(PageSize),
        typeof(int),
        typeof(DataGrid),
        25,
        propertyChanged: OnPaginationChanged);

    /// <summary>Identifies the <see cref="CurrentPage"/> bindable property.</summary>
    public static readonly BindableProperty CurrentPageProperty = BindableProperty.Create(
        nameof(CurrentPage),
        typeof(int),
        typeof(DataGrid),
        0,
        BindingMode.TwoWay,
        propertyChanged: OnPaginationChanged);

    /// <summary>Identifies the <see cref="TotalCount"/> bindable property.</summary>
    public static readonly BindableProperty TotalCountProperty = BindableProperty.Create(
        nameof(TotalCount),
        typeof(int?),
        typeof(DataGrid),
        null,
        propertyChanged: OnPaginationChanged);

    /// <summary>Identifies the <see cref="SelectionMode"/> bindable property.</summary>
    public static readonly BindableProperty SelectionModeProperty = BindableProperty.Create(
        nameof(SelectionMode),
        typeof(CoreSelectionMode),
        typeof(DataGrid),
        CoreSelectionMode.Single,
        propertyChanged: OnSelectionModeChanged);

    /// <summary>Identifies the <see cref="SelectionUnit"/> bindable property.</summary>
    public static readonly BindableProperty SelectionUnitProperty = BindableProperty.Create(
        nameof(SelectionUnit),
        typeof(GridSelectionUnit),
        typeof(DataGrid),
        GridSelectionUnit.Row,
        propertyChanged: OnSelectionUnitChanged);

    /// <summary>Identifies the <see cref="EmptyText"/> bindable property.</summary>
    public static readonly BindableProperty EmptyTextProperty = BindableProperty.Create(
        nameof(EmptyText),
        typeof(string),
        typeof(DataGrid),
        "Sin datos",
        propertyChanged: OnTextPropertyChanged);

    /// <summary>Identifies the <see cref="LoadingText"/> bindable property.</summary>
    public static readonly BindableProperty LoadingTextProperty = BindableProperty.Create(
        nameof(LoadingText),
        typeof(string),
        typeof(DataGrid),
        "Cargando\u2026",
        propertyChanged: OnTextPropertyChanged);

    /// <summary>Identifies the <see cref="ErrorText"/> bindable property.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(DataGrid),
        "No se pudieron cargar los datos.",
        propertyChanged: OnTextPropertyChanged);

    /// <summary>Identifies the <see cref="RetryText"/> bindable property.</summary>
    public static readonly BindableProperty RetryTextProperty = BindableProperty.Create(
        nameof(RetryText),
        typeof(string),
        typeof(DataGrid),
        "Reintentar",
        propertyChanged: OnTextPropertyChanged);

    /// <summary>Identifies the <see cref="CopyText"/> bindable property.</summary>
    public static readonly BindableProperty CopyTextProperty = BindableProperty.Create(
        nameof(CopyText),
        typeof(string),
        typeof(DataGrid),
        "Copiar",
        propertyChanged: OnCopyTextChanged);

    /// <summary>Identifies the <see cref="CopiedText"/> bindable property.</summary>
    public static readonly BindableProperty CopiedTextProperty = BindableProperty.Create(
        nameof(CopiedText),
        typeof(string),
        typeof(DataGrid),
        "Selección copiada como TSV");

    /// <summary>Identifies the <see cref="AriaLabel"/> bindable property.</summary>
    public static readonly BindableProperty AriaLabelProperty = BindableProperty.Create(
        nameof(AriaLabel),
        typeof(string),
        typeof(DataGrid),
        null,
        propertyChanged: OnAriaLabelChanged);

    /// <summary>Identifies the <see cref="MaxVisiblePages"/> bindable property.</summary>
    public static readonly BindableProperty MaxVisiblePagesProperty = BindableProperty.Create(
        nameof(MaxVisiblePages),
        typeof(int),
        typeof(DataGrid),
        PaginationState.DefaultMaxVisiblePages,
        propertyChanged: OnPaginationConfigChanged);

    /// <summary>Identifies the <see cref="PageSizeOptions"/> bindable property.</summary>
    public static readonly BindableProperty PageSizeOptionsProperty = BindableProperty.Create(
        nameof(PageSizeOptions),
        typeof(IReadOnlyList<int>),
        typeof(DataGrid),
        null,
        propertyChanged: OnPaginationConfigChanged);

    /// <summary>Identifies the <see cref="Columns"/> bindable property.</summary>
    public static readonly BindableProperty ColumnsProperty = BindableProperty.Create(
        nameof(Columns),
        typeof(IReadOnlyList<DataGridColumn>),
        typeof(DataGrid),
        null,
        propertyChanged: OnColumnsChanged);

    /// <summary>Identifies the <see cref="Virtualize"/> bindable property.</summary>
    public static readonly BindableProperty VirtualizeProperty = BindableProperty.Create(
        nameof(Virtualize),
        typeof(bool),
        typeof(DataGrid),
        false,
        propertyChanged: OnVirtualizeChanged);

    /// <summary>Identifies the <see cref="RowHeight"/> bindable property.</summary>
    public static readonly BindableProperty RowHeightProperty = BindableProperty.Create(
        nameof(RowHeight),
        typeof(double),
        typeof(DataGrid),
        36d,
        propertyChanged: OnRowHeightChanged);

    /// <summary>Identifies the <see cref="RowHeightSelector"/> bindable property.</summary>
    public static readonly BindableProperty RowHeightSelectorProperty = BindableProperty.Create(
        nameof(RowHeightSelector),
        typeof(Func<object?, double>),
        typeof(DataGrid),
        null,
        propertyChanged: OnRowHeightSelectorChanged);

    /// <summary>Identifies the <see cref="MaxVisibleRows"/> bindable property.</summary>
    public static readonly BindableProperty MaxVisibleRowsProperty = BindableProperty.Create(
        nameof(MaxVisibleRows),
        typeof(int),
        typeof(DataGrid),
        10,
        propertyChanged: OnMaxVisibleRowsChanged);

    /// <summary>Identifies the <see cref="Overscan"/> bindable property.</summary>
    public static readonly BindableProperty OverscanProperty = BindableProperty.Create(
        nameof(Overscan),
        typeof(int),
        typeof(DataGrid),
        2,
        propertyChanged: OnOverscanChanged);

    /// <summary>Identifies the <see cref="AutoRowHeight"/> bindable property.</summary>
    public static readonly BindableProperty AutoRowHeightProperty = BindableProperty.Create(
        nameof(AutoRowHeight),
        typeof(bool),
        typeof(DataGrid),
        false,
        propertyChanged: OnAutoRowHeightChanged);

    /// <summary>Identifies the <see cref="EditMode"/> bindable property.</summary>
    public static readonly BindableProperty EditModeProperty = BindableProperty.Create(
        nameof(EditMode),
        typeof(GridEditMode),
        typeof(DataGrid),
        GridEditMode.None,
        propertyChanged: OnEditModeChanged);

    private static void OnEditModeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is DataGrid grid && grid.EditMode == GridEditMode.None && grid.IsEditing)
        {
            grid.CancelEdit();
        }
    }

    /// <summary>Identifies the <see cref="AutoCommitOnFocusLost"/> bindable property.</summary>
    public static readonly BindableProperty AutoCommitOnFocusLostProperty = BindableProperty.Create(
        nameof(AutoCommitOnFocusLost),
        typeof(bool),
        typeof(DataGrid),
        true);

    /// <summary>Identifies the <see cref="FilterDescriptors"/> bindable property.</summary>
    public static readonly BindableProperty FilterDescriptorsProperty = BindableProperty.Create(
        nameof(FilterDescriptors),
        typeof(IReadOnlyList<FilterDescriptor>),
        typeof(DataGrid),
        Array.Empty<FilterDescriptor>(),
        propertyChanged: OnFilterDescriptorsChanged);

    private static void OnFilterDescriptorsChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is DataGrid grid)
        {
            IReadOnlyList<FilterDescriptor> filters = newValue as IReadOnlyList<FilterDescriptor> ?? [];
            ValidateMauiFilterDescriptors(filters);
            grid.DiscardEditingState();
            grid._selectedIndices.Clear();
            grid._selectedCells.Clear();
            if (grid._backend is { } backend)
            {
                _ = grid.LoadBackendAsync(() => backend.SetFilterAsync(filters));
            }
            else
            {
                if (grid.CurrentPage != 0)
                {
                    grid.CurrentPage = 0;
                }

                grid.Refresh();
            }

            grid.FilterDescriptorsChanged?.Invoke(grid, EventArgs.Empty);
        }
    }

    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 14 },
        StrokeThickness = 1,
    };

    private readonly VerticalStackLayout _layout = new() { Spacing = 0 };
    private readonly VerticalStackLayout _rowsHost = new() { Spacing = 0 };
    private readonly VerticalStackLayout _footer = new() { Padding = new Thickness(12, 8) };
    private readonly BasaltoPagination _pagination = new();
    private readonly Button _copyButton = new()
    {
        Variant = Core.Controls.ButtonVariant.Secondary,
        Size = Core.Controls.ButtonSize.Small,
        Text = "Copiar",
        HorizontalOptions = LayoutOptions.End,
        IsVisible = false,
        Margin = new Thickness(0, 0, 0, 8),
    };
    private readonly List<object?> _items = [];
    private readonly List<object?> _pageItems = [];
    private readonly ScrollView _virtualScrollView = new() { Orientation = ScrollOrientation.Vertical };
    private readonly AbsoluteLayout _virtualCanvas = new();
    private readonly List<ColumnDefinitionModel> _columns = [];
    private readonly HashSet<int> _selectedIndices = [];
    private readonly HashSet<GridCell> _selectedCells = [];
    private IGridBackend? _backend;
    private INotifyCollectionChanged? _observedSource;
    private Type? _providerItemType;
    private string _selectionContext = string.Empty;
    private string _lastAnnouncement = string.Empty;
    private bool _loaded;
    private int _dataVersion;
    private int _sortColumnIndex = -1;
    private bool _sortDescending;
    private bool _refreshing;
    private bool _updatingPagination;
    private double _virtualScrollY;
    private double _virtualViewportHeight;
    private int _virtualStart;
    private int _virtualEnd;
    private bool _restoringVirtualScroll;
    private HeightIndex? _rowHeights;

    // Editing state
    private readonly Dictionary<int, GridColumnEditMetadata> _columnMetadata = [];
    private readonly Dictionary<(int Row, int Column), IReadOnlyList<ValidationError>> _cellErrors = [];
    private int _editingRow = -1;
    private int _editingColumn = -1;
    private object? _editingProposedValue;
    private string _editingText = string.Empty;
    private bool _editingBool;

    // Keyboard navigation state
    private int _focusedRow = -1;
    private int _focusedColumn = -1;

    // Cell recycling pool (reduces view allocations when scrolling/paging large data sets).
    private readonly Stack<View> _recycledCells = [];
    private readonly List<View> _activeCells = [];

    /// <summary>Identifies the <see cref="FocusedRow"/> bindable property.</summary>
    public static readonly BindableProperty FocusedRowProperty = BindableProperty.Create(
        nameof(FocusedRow),
        typeof(int),
        typeof(DataGrid),
        -1,
        propertyChanged: OnFocusedCellChanged);

    /// <summary>Identifies the <see cref="FocusedColumn"/> bindable property.</summary>
    public static readonly BindableProperty FocusedColumnProperty = BindableProperty.Create(
        nameof(FocusedColumn),
        typeof(int),
        typeof(DataGrid),
        -1,
        propertyChanged: OnFocusedCellChanged);

    /// <summary>Gets or sets the zero-based row index of the cell that has keyboard focus.</summary>
    public int FocusedRow
    {
        get => (int)GetValue(FocusedRowProperty);
        set => SetValue(FocusedRowProperty, value);
    }

    /// <summary>Gets or sets the zero-based column index of the cell that has keyboard focus.</summary>
    public int FocusedColumn
    {
        get => (int)GetValue(FocusedColumnProperty);
        set => SetValue(FocusedColumnProperty, value);
    }

    /// <summary>Moves keyboard focus to the given cell.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the row or column index is out of range.</exception>
    public void FocusCell(int rowIndex, int columnIndex)
    {
        if (rowIndex < 0 || rowIndex >= _pageItems.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(rowIndex), rowIndex, "Row index is out of range.");
        }

        if (columnIndex < 0 || columnIndex >= _columns.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(columnIndex), columnIndex, "Column index is out of range.");
        }

        FocusedRow = rowIndex;
        FocusedColumn = columnIndex;
    }

    /// <summary>Moves keyboard focus one row up, wrapping within the current page.</summary>
    public void MoveFocusUp()
    {
        if (_columns.Count == 0 || _pageItems.Count == 0) return;
        int row = FocusedRow < 0 ? _pageItems.Count - 1 : (FocusedRow - 1 + _pageItems.Count) % _pageItems.Count;
        FocusCell(row, FocusedColumn < 0 ? 0 : Math.Clamp(FocusedColumn, 0, _columns.Count - 1));
    }

    /// <summary>Moves keyboard focus one row down, wrapping within the current page.</summary>
    public void MoveFocusDown()
    {
        if (_columns.Count == 0 || _pageItems.Count == 0) return;
        int row = FocusedRow < 0 ? 0 : (FocusedRow + 1) % _pageItems.Count;
        FocusCell(row, FocusedColumn < 0 ? 0 : Math.Clamp(FocusedColumn, 0, _columns.Count - 1));
    }

    /// <summary>Moves keyboard focus one column left, wrapping within the current row.</summary>
    public void MoveFocusLeft()
    {
        if (_columns.Count == 0 || _pageItems.Count == 0) return;
        int col = FocusedColumn < 0 ? _columns.Count - 1 : (FocusedColumn - 1 + _columns.Count) % _columns.Count;
        FocusCell(FocusedRow < 0 ? 0 : FocusedRow, col);
    }

    /// <summary>Moves keyboard focus one column right, wrapping within the current row.</summary>
    public void MoveFocusRight()
    {
        if (_columns.Count == 0 || _pageItems.Count == 0) return;
        int col = FocusedColumn < 0 ? 0 : (FocusedColumn + 1) % _columns.Count;
        FocusCell(FocusedRow < 0 ? 0 : FocusedRow, col);
    }

    /// <summary>Initializes a new instance of the <see cref="DataGrid"/> class.</summary>
    public DataGrid()
    {
        _pagination.PageChanged += OnPaginationPageChanged;
        _pagination.PageSizeChanged += OnPaginationPageSizeChanged;
        _copyButton.Clicked += OnCopyClicked;
        _virtualScrollView.Content = _virtualCanvas;
        _virtualScrollView.Scrolled += OnVirtualScrolled;
        Loaded += (_, _) => _loaded = true;
        Unloaded += (_, _) => _loaded = false;

        _footer.Children.Add(_copyButton);
        _footer.Children.Add(_pagination);
        _layout.Children.Add(_rowsHost);
        _layout.Children.Add(_footer);
        _border.Content = _layout;
        Content = _border;
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <inheritdoc />
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (Handler is null)
        {
            DetachItemsSourceObserver();
        }
        else
        {
            AttachItemsSourceObserver();
            ResyncItemsSource();
        }
    }

    /// <summary>Raised after a header click changes the active sort column or direction.</summary>
    public event EventHandler<DataGridSortedEventArgs>? Sorted;

    /// <summary>Raised when the selected rows change, including when selection is cleared by paging, sorting or reloading.</summary>
    public event EventHandler<DataGridSelectionChangedEventArgs>? SelectionChanged;

    /// <summary>Raised when editing starts for a cell, before the editor is shown.</summary>
    public event EventHandler<DataGridCellEditRequestedEventArgs<object>>? CellEditRequested;

    /// <summary>Raised before a valid edit is committed. Set <see cref="DataGridCellEditEndingEventArgs{TItem, TValue}.Cancel"/>
    /// to stop the commit and keep the editor open.</summary>
    public event EventHandler<DataGridCellEditEndingEventArgs<object, object?>>? CellEditCommitting;

    /// <summary>Raised when editing ends: committed, cancelled or validation error.</summary>
    public event EventHandler<DataGridCellEditEndedEventArgs<object, object?>>? CellEditEnded;

    /// <summary>
    /// Gets or sets the in-memory grid items. Columns are inferred from the first item's public properties unless
    /// <see cref="Columns"/> is set. When the value implements <see cref="INotifyCollectionChanged"/>
    /// (for example an <see cref="System.Collections.ObjectModel.ObservableCollection{T}"/>), the grid follows
    /// additions, removals and resets; other enumerables are snapshotted once.
    /// </summary>
    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>Gets or sets the number of rows shown per page. In data-provider mode it mirrors the provider page size.</summary>
    public int PageSize
    {
        get => (int)GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    /// <summary>Gets or sets the zero-based current page. In data-provider mode it mirrors the provider page index.</summary>
    public int CurrentPage
    {
        get => (int)GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }

    /// <summary>Gets or sets the optional total item count for client-side paging of <see cref="ItemsSource"/>.</summary>
    public int? TotalCount
    {
        get => (int?)GetValue(TotalCountProperty);
        set => SetValue(TotalCountProperty, value);
    }

    /// <summary>Gets or sets the row selection mode (None, Single or Multiple).</summary>
    public CoreSelectionMode SelectionMode
    {
        get => (CoreSelectionMode)GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    /// <summary>Gets or sets whether selection applies to whole rows (<see cref="GridSelectionUnit.Row"/>) or individual cells (<see cref="GridSelectionUnit.Cell"/>). Defaults to <see cref="GridSelectionUnit.Row"/>.</summary>
    public GridSelectionUnit SelectionUnit
    {
        get => (GridSelectionUnit)GetValue(SelectionUnitProperty);
        set => SetValue(SelectionUnitProperty, value);
    }

    /// <summary>Gets or sets the message shown when there are no rows.</summary>
    public string EmptyText
    {
        get => (string)GetValue(EmptyTextProperty);
        set => SetValue(EmptyTextProperty, value);
    }

    /// <summary>Gets or sets the message shown while a provider request is loading without rows.</summary>
    public string LoadingText
    {
        get => (string)GetValue(LoadingTextProperty);
        set => SetValue(LoadingTextProperty, value);
    }

    /// <summary>Gets or sets the message shown when a provider request fails.</summary>
    public string ErrorText
    {
        get => (string)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Gets or sets the label of the retry button shown when a provider request fails.</summary>
    public string RetryText
    {
        get => (string)GetValue(RetryTextProperty);
        set => SetValue(RetryTextProperty, value);
    }

    /// <summary>Gets or sets the label of the button that copies the current selection as TSV. Defaults to <c>Copiar</c>.</summary>
    public string CopyText
    {
        get => (string)GetValue(CopyTextProperty);
        set => SetValue(CopyTextProperty, value);
    }

    /// <summary>Gets or sets the screen-reader announcement made after copying the selection as TSV. Defaults to <c>Selección copiada como TSV</c>.</summary>
    public string CopiedText
    {
        get => (string)GetValue(CopiedTextProperty);
        set => SetValue(CopiedTextProperty, value);
    }

    /// <summary>Gets or sets the accessible label for the grid.</summary>
    public string? AriaLabel
    {
        get => (string?)GetValue(AriaLabelProperty);
        set => SetValue(AriaLabelProperty, value);
    }

    /// <summary>Gets or sets the editing mode. <see cref="GridEditMode.None"/> keeps the grid read-only;
    /// <see cref="GridEditMode.Cell"/> allows editing one cell at a time.</summary>
    public GridEditMode EditMode
    {
        get => (GridEditMode)GetValue(EditModeProperty);
        set => SetValue(EditModeProperty, value);
    }

    /// <summary>Gets or sets whether to auto-commit when focus is lost or another cell is activated.</summary>
    public bool AutoCommitOnFocusLost
    {
        get => (bool)GetValue(AutoCommitOnFocusLostProperty);
        set => SetValue(AutoCommitOnFocusLostProperty, value);
    }

    /// <summary>Gets or sets the active column/global filter descriptors.</summary>
    public IReadOnlyList<FilterDescriptor> FilterDescriptors
    {
        get => (IReadOnlyList<FilterDescriptor>)GetValue(FilterDescriptorsProperty);
        set => SetValue(FilterDescriptorsProperty, value);
    }

    /// <summary>Raised when the active filter descriptors change.</summary>
    public event EventHandler? FilterDescriptorsChanged;

    /// <summary>Gets the cells currently in edit state (empty when no cell is being edited).</summary>
    public IReadOnlyDictionary<(int Row, int Column), DataGridCellEditContext<object, object?>> EditingCells
    {
        get
        {
            if (_editingRow < 0 || _editingColumn < 0)
            {
                return new ReadOnlyDictionary<(int Row, int Column), DataGridCellEditContext<object, object?>>(
                    new Dictionary<(int Row, int Column), DataGridCellEditContext<object, object?>>());
            }

            var context = new DataGridCellEditContext<object, object?>
            {
                RowIndex = _editingRow,
                ColumnIndex = _editingColumn,
                ColumnKey = GetColumnKey(_editingColumn),
                CurrentItem = null!,
                CurrentValue = GetCurrentValue(_editingRow, _editingColumn),
                ProposedValue = _editingProposedValue,
                State = GetEditingState(),
                Errors = GetCellErrors(_editingRow, _editingColumn),
            };

            var dict = new Dictionary<(int Row, int Column), DataGridCellEditContext<object, object?>>
            {
                [(_editingRow, _editingColumn)] = context,
            };
            return new ReadOnlyDictionary<(int Row, int Column), DataGridCellEditContext<object, object?>>(dict);
        }
    }

    /// <summary>Gets or sets the maximum number of visible page entries (pages plus ellipsis markers) in the footer. Defaults to 7; minimum is 5.</summary>
    public int MaxVisiblePages
    {
        get => (int)GetValue(MaxVisiblePagesProperty);
        set => SetValue(MaxVisiblePagesProperty, value);
    }

    /// <summary>Gets or sets the page sizes offered by the footer selector. Defaults to 10, 25, 50 and 100. The current page size is always included.</summary>
    public IReadOnlyList<int>? PageSizeOptions
    {
        get => (IReadOnlyList<int>?)GetValue(PageSizeOptionsProperty);
        set => SetValue(PageSizeOptionsProperty, value);
    }

    /// <summary>
    /// Gets or sets explicit columns in display order. When <see langword="null"/> or empty, columns are inferred by
    /// reflecting the public readable properties of the first item or of the provider item type.
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when the list contains a null column.</exception>
    /// <exception cref="ArgumentException">Thrown when a column has an empty key or header, a null text selector or a duplicate key.</exception>
    public IReadOnlyList<DataGridColumn>? Columns
    {
        get => (IReadOnlyList<DataGridColumn>?)GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the current page rows are rendered through an opt-in fixed-height virtual window using
    /// <see cref="VirtualWindow"/> (visible rows plus <see cref="Overscan"/>) inside a bounded <see cref="ScrollView"/>
    /// of at most <see cref="MaxVisibleRows"/> rows. Defaults to <see langword="false"/>.
    /// </summary>
    public bool Virtualize
    {
        get => (bool)GetValue(VirtualizeProperty);
        set => SetValue(VirtualizeProperty, value);
    }

    /// <summary>Gets or sets the fixed row height in device-independent units used when <see cref="Virtualize"/> is enabled. Defaults to 36.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not a finite positive number.</exception>
    public double RowHeight
    {
        get => (double)GetValue(RowHeightProperty);
        set => SetValue(RowHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets an optional per-row height used when <see cref="Virtualize"/> is enabled. When set, the grid
    /// builds a <see cref="HeightIndex"/> over the current page and windows it with
    /// <see cref="VirtualWindow.ForVariableRowHeight"/>, so rows may have different heights. Values that are not
    /// finite or not positive fall back to <see cref="RowHeight"/>. Defaults to <see langword="null"/>, which
    /// virtualizes with the fixed <see cref="RowHeight"/>.
    /// </summary>
    public Func<object?, double>? RowHeightSelector
    {
        get => (Func<object?, double>?)GetValue(RowHeightSelectorProperty);
        set => SetValue(RowHeightSelectorProperty, value);
    }

    /// <summary>Gets or sets the maximum number of rows visible in the virtualized viewport before inner scrolling. Defaults to 10.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not positive.</exception>
    public int MaxVisibleRows
    {
        get => (int)GetValue(MaxVisibleRowsProperty);
        set => SetValue(MaxVisibleRowsProperty, value);
    }

    /// <summary>Gets or sets the number of extra rows rendered before and after the visible window when <see cref="Virtualize"/> is enabled. Defaults to 2.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is negative.</exception>
    public int Overscan
    {
        get => (int)GetValue(OverscanProperty);
        set => SetValue(OverscanProperty, value);
    }

    /// <summary>
    /// Gets or sets whether rows use automatic height based on their content instead of the fixed
    /// <see cref="RowHeight"/>. When <see langword="true"/>, row height is determined by the cell content
    /// and <see cref="Virtualize"/> is effectively limited to fixed-height mode. Defaults to <see langword="false"/>.
    /// </summary>
    public bool AutoRowHeight
    {
        get => (bool)GetValue(AutoRowHeightProperty);
        set => SetValue(AutoRowHeightProperty, value);
    }

    /// <summary>Gets the zero-based indices of the selected rows on the current page, in ascending order. Empty when <see cref="SelectionUnit"/> is <see cref="GridSelectionUnit.Cell"/>.</summary>
    public IReadOnlyList<int> SelectedIndices => [.. _selectedIndices.Order()];

    /// <summary>Gets the selected row items on the current page in row order. Empty when <see cref="SelectionUnit"/> is <see cref="GridSelectionUnit.Cell"/>.</summary>
    public IReadOnlyList<object?> SelectedItems =>
        [.. _selectedIndices.Order().Where(index => index >= 0 && index < _pageItems.Count).Select(index => _pageItems[index])];

    /// <summary>Gets the selected cells on the current page ordered by row and then column. Empty when <see cref="SelectionUnit"/> is <see cref="GridSelectionUnit.Row"/>.</summary>
    public IReadOnlyList<GridCell> SelectedCells =>
        [.. _selectedCells.OrderBy(static cell => cell.Row).ThenBy(static cell => cell.Column)];

    /// <summary>
    /// Switches the grid to data-provider mode using <see cref="IGridDataProvider{TItem}"/>. Pagination, sorting and
    /// Loading/Empty/Error states are orchestrated by <see cref="GridDataEngine{TItem}"/>, which cancels superseded
    /// requests and discards stale responses.
    /// </summary>
    /// <typeparam name="TItem">Row item type exposed by the provider.</typeparam>
    /// <param name="provider">Paged data provider.</param>
    /// <param name="pageSize">Initial number of rows per page.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="provider"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="pageSize"/> is not positive.</exception>
    public void SetDataProvider<TItem>(IGridDataProvider<TItem> provider, int pageSize = PaginationState.DefaultPageSize)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

        DetachBackend();
        DetachItemsSourceObserver();
        _items.Clear();
        _selectedIndices.Clear();
        _selectedCells.Clear();
        _sortColumnIndex = -1;
        _sortDescending = false;
        _providerItemType = typeof(TItem);
        RebuildColumns();

        var backend = new GridBackend<TItem>(provider, pageSize);
        backend.Changed += OnBackendChanged;
        _backend = backend;

        _updatingPagination = true;
        try
        {
            PageSize = pageSize;
            CurrentPage = 0;
        }
        finally
        {
            _updatingPagination = false;
        }

        Refresh();
        _ = LoadBackendAsync(backend.RefreshAsync);
    }

    /// <summary>
    /// Leaves data-provider mode and clears provider rows and state, returning to <see cref="ItemsSource"/> mode
    /// by restoring the current <see cref="ItemsSource"/> snapshot.
    /// </summary>
    public void ClearDataProvider()
    {
        if (_backend is null)
        {
            return;
        }

        DetachBackend();
        AttachItemsSourceObserver();
        SnapshotItems();
        _pageItems.Clear();
        _providerItemType = null;
        _selectedIndices.Clear();
        _selectedCells.Clear();
        _sortColumnIndex = -1;
        _sortDescending = false;
        _dataVersion++;
        RebuildColumns();
        Refresh();
        OnSelectionChanged();
    }

    /// <summary>Reloads the current page from the active data provider, if any.</summary>
    /// <returns>A task that completes when the reload finishes or is superseded.</returns>
    public Task RefreshAsync() => _backend is { } backend ? LoadBackendAsync(backend.RefreshAsync) : Task.CompletedTask;

    /// <summary>Retries the last failed data-provider request, if any.</summary>
    /// <returns>A task that completes when the retry finishes or is superseded.</returns>
    public Task RetryAsync() => _backend is { } backend ? LoadBackendAsync(backend.RetryAsync) : Task.CompletedTask;

    /// <summary>Clears the current row or cell selection.</summary>
    public void ClearSelection()
    {
        if (_selectedIndices.Count == 0 && _selectedCells.Count == 0)
        {
            return;
        }

        _selectedIndices.Clear();
        _selectedCells.Clear();
        Refresh();
        OnSelectionChanged();
    }

    /// <summary>
    /// Builds tab-separated values (TSV) for the current selection using the visible cell text and
    /// <see cref="ClipboardFormatter"/>. In cell mode rows contain only the selected columns; in row mode every
    /// column of each selected row is included.
    /// </summary>
    /// <returns>The TSV text, or <see langword="null"/> when nothing is selected.</returns>
    public string? BuildTsv()
    {
        if (SelectionUnit == GridSelectionUnit.Cell)
        {
            if (_selectedCells.Count == 0)
            {
                return null;
            }

            IEnumerable<IEnumerable<string?>> rows = _selectedCells
                .Where(cell => cell.Row >= 0 && cell.Row < _pageItems.Count && cell.Column >= 0 && cell.Column < _columns.Count)
                .GroupBy(static cell => cell.Row)
                .OrderBy(static group => group.Key)
                .Select(group => group
                    .OrderBy(static cell => cell.Column)
                    .Select(cell => _columns[cell.Column].Value(_pageItems[cell.Row])));
            return ClipboardFormatter.Format(rows);
        }

        int[] selectedRows = [.. _selectedIndices.Where(index => index >= 0 && index < _pageItems.Count).Order()];
        if (selectedRows.Length == 0)
        {
            return null;
        }

        IEnumerable<IEnumerable<string?>> rowFields = selectedRows.Select(
            row => _columns.Select(column => (string?)column.Value(_pageItems[row])));
        return ClipboardFormatter.Format(rowFields);
    }

    /// <summary>
    /// Copies the current selection as TSV to the system clipboard.
    /// </summary>
    /// <returns>The copied TSV text, or <see langword="null"/> when nothing is selected.</returns>
    public async Task<string?> CopySelectionAsync()
    {
        string? tsv = BuildTsv();
        if (tsv is null)
        {
            return null;
        }

        await Clipboard.Default.SetTextAsync(tsv);
        if (_loaded)
        {
            Announce(CopiedText);
        }

        return tsv;
    }

    private void DetachBackend()
    {
        if (_backend is null)
        {
            return;
        }

        _backend.Changed -= OnBackendChanged;
        _backend.Dispose();
        _backend = null;
    }

    private void AttachItemsSourceObserver()
    {
        DetachItemsSourceObserver();
        if (ItemsSource is INotifyCollectionChanged observable)
        {
            observable.CollectionChanged += OnItemsSourceCollectionChanged;
            _observedSource = observable;
        }
    }

    private void DetachItemsSourceObserver()
    {
        if (_observedSource is null)
        {
            return;
        }

        _observedSource.CollectionChanged -= OnItemsSourceCollectionChanged;
        _observedSource = null;
    }

    private void SnapshotItems()
    {
        _items.Clear();
        if (ItemsSource is IEnumerable source)
        {
            foreach (object? item in source)
            {
                _items.Add(item);
            }
        }
    }

    private void OnItemsSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        IDispatcher? dispatcher = Dispatcher;
        if (dispatcher is not null && dispatcher.IsDispatchRequired)
        {
            dispatcher.Dispatch(ResyncItemsSource);
        }
        else
        {
            ResyncItemsSource();
        }
    }

    /// <summary>
    /// Refreshes the in-memory snapshot from <see cref="ItemsSource"/> when an observable source changed.
    /// Column count changes reset the sort state; content changes also clear the selection because row and cell
    /// selections are page-relative.
    /// </summary>
    private void ResyncItemsSource()
    {
        if (_backend is not null)
        {
            return;
        }

        var snapshot = new List<object?>();
        if (ItemsSource is IEnumerable source)
        {
            foreach (object? item in source)
            {
                snapshot.Add(item);
            }
        }

        if (snapshot.Count == _items.Count)
        {
            bool identical = true;
            for (int i = 0; i < snapshot.Count; i++)
            {
                if (!ReferenceEquals(snapshot[i], _items[i]))
                {
                    identical = false;
                    break;
                }
            }

            if (identical)
            {
                return;
            }
        }

        _items.Clear();
        _items.AddRange(snapshot);
        _dataVersion++;

        int previousColumnCount = _columns.Count;
        RebuildColumns();
        if (_columns.Count != previousColumnCount)
        {
            _sortColumnIndex = -1;
            _sortDescending = false;
        }

        Refresh();
    }

    private async Task LoadBackendAsync(Func<Task> operation)
    {
        try
        {
            await operation();
        }
        catch (OperationCanceledException)
        {
            // Superseded or caller-cancelled requests are expected and leave the grid in its latest state.
        }
        catch (Exception)
        {
            // The engine stores provider failures in its Error state; unexpected failures still refresh the view.
        }
    }

    private void OnBackendChanged(object? sender, EventArgs e)
    {
        IDispatcher? dispatcher = Dispatcher;
        if (dispatcher is not null && dispatcher.IsDispatchRequired)
        {
            dispatcher.Dispatch(ApplyBackendState);
        }
        else
        {
            ApplyBackendState();
        }
    }

    private void ApplyBackendState()
    {
        IGridBackend? backend = _backend;
        if (backend is null || !ReferenceEquals(backend, _backend))
        {
            return;
        }

        _dataVersion++;
        _updatingPagination = true;
        try
        {
            PaginationState pagination = backend.Pagination;
            if (PageSize != pagination.PageSize)
            {
                PageSize = pagination.PageSize;
            }

            if (CurrentPage != pagination.PageIndex)
            {
                CurrentPage = pagination.PageIndex;
            }
        }
        finally
        {
            _updatingPagination = false;
        }

        IReadOnlyList<SortDescriptor> descriptors = backend.SortDescriptors;
        _sortColumnIndex = -1;
        _sortDescending = false;
        if (descriptors.Count > 0)
        {
            SortDescriptor primary = descriptors[0];
            for (int i = 0; i < _columns.Count; i++)
            {
                if (string.Equals(_columns[i].Key, primary.Key, StringComparison.Ordinal))
                {
                    _sortColumnIndex = i;
                    _sortDescending = primary.Direction == SortDirection.Descending;
                    break;
                }
            }
        }

        Refresh();
    }

    private void ApplyTheme()
    {
        _border.BackgroundColor = ThemeColors.SurfaceRaised;
        _border.Stroke = new SolidColorBrush(ThemeColors.BorderHairline);
        _footer.BackgroundColor = ThemeColors.SurfaceSunken;
        SemanticProperties.SetDescription(this, string.IsNullOrEmpty(AriaLabel) ? "Data grid" : AriaLabel);
        Refresh();
    }

    private void Refresh()
    {
        if (_refreshing)
        {
            return;
        }

        _refreshing = true;
        try
        {
            IGridBackend? backend = _backend;
            int page;
            int pageSize;
            int? totalCount;
            bool showFooter;
            bool loading = false;
            bool error = false;
            PaginationState footerState;
            bool? hasNextPage = null;

            if (backend is not null)
            {
                PaginationState pagination = backend.Pagination;
                page = pagination.PageIndex;
                pageSize = Math.Max(1, pagination.PageSize);
                totalCount = pagination.TotalCount;
                _pageItems.Clear();
                _pageItems.AddRange(backend.Items);
                loading = backend.Status == GridLoadStatus.Loading;
                error = backend.Status == GridLoadStatus.Error;
                bool canNext = pagination.PageCount is int knownPages
                    ? page < knownPages - 1
                    : _pageItems.Count == pageSize;
                if (pagination.PageCount is null)
                {
                    hasNextPage = canNext;
                }

                showFooter = totalCount is int knownTotal
                    ? knownTotal > 0
                    : _pageItems.Count > 0 || page > 0 || canNext;
                footerState = new PaginationState(page, pageSize, totalCount, MaxVisiblePages);
            }
            else
            {
                pageSize = Math.Max(1, PageSize);
                int total = Math.Max(0, TotalCount ?? _items.Count);
                bool remotePage = TotalCount is not null;
                int pageCount = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
                page = Math.Clamp(CurrentPage, 0, pageCount - 1);
                if (page != CurrentPage)
                {
                    CurrentPage = page;
                }

                IEnumerable<object?> ordered = _items;
                if (!remotePage && _sortColumnIndex >= 0 && _sortColumnIndex < _columns.Count
                    && _columns[_sortColumnIndex].Sortable)
                {
                    Func<object?, object?>? sortSelector = _columns[_sortColumnIndex].SortValue;
                    if (sortSelector is not null)
                    {
                        var comparer = new SortValueComparer(sortSelector, _sortDescending);
                        ordered = _items.OrderBy(static item => item, comparer);
                    }
                }

                // Apply column/global filters before paging when the source is in-memory.
                _pageItems.Clear();
                if (remotePage)
                {
                    _pageItems.AddRange(ordered);
                    totalCount = Math.Max(0, TotalCount ?? ordered.Count());
                }
                else
                {
                    List<object?> filtered = ApplyMauiFilters(ordered).Where(static item => item is not null).ToList();
                    int filteredTotal = filtered.Count;
                    _pageItems.AddRange(filtered.Skip(page * pageSize).Take(pageSize));
                    totalCount = filteredTotal;
                }

                showFooter = totalCount > 0;
                footerState = new PaginationState(page, pageSize, totalCount, MaxVisiblePages);
            }

            string context = string.Create(
                CultureInfo.InvariantCulture,
                $"{_dataVersion}|{page}|{pageSize}|{_sortColumnIndex}|{_sortDescending}|{ItemsSource?.GetHashCode()}");
            if (!string.Equals(context, _selectionContext, StringComparison.Ordinal))
            {
                _selectionContext = context;
                _virtualScrollY = 0;
                _virtualStart = 0;
                _virtualEnd = 0;
                if (_selectedIndices.Count > 0 || _selectedCells.Count > 0)
                {
                    _selectedIndices.Clear();
                    _selectedCells.Clear();
                    OnSelectionChanged();
                }
                if (FocusedRow >= 0 || FocusedColumn >= 0)
                {
                    FocusedRow = -1;
                    FocusedColumn = -1;
                }
            }

            _copyButton.Text = CopyText;
            _copyButton.IsVisible = SelectionUnit == GridSelectionUnit.Cell
                ? _selectedCells.Count > 0
                : _selectedIndices.Count > 0;

            // Recycle all active cells before rebuilding rows, reducing view allocations on scroll/page.
            foreach (var cell in _activeCells)
            {
                RecycleCell(cell);
            }
            _activeCells.Clear();

            _rowsHost.Children.Clear();
            if (!Virtualize)
            {
                _virtualCanvas.Children.Clear();
                _rowHeights = null;
            }
            else if (_pageItems.Count == 0)
            {
                _virtualCanvas.Children.Clear();
            }

            if (_columns.Count > 0)
            {
                _rowsHost.Children.Add(BuildHeader());
            }

            if (_pageItems.Count == 0)
            {
                if (loading)
                {
                    _rowsHost.Children.Add(BuildMessageRow(LoadingText, showRetry: false));
                }
                else if (error)
                {
                    _rowsHost.Children.Add(BuildMessageRow(ErrorText, showRetry: true));
                }
                else
                {
                    _rowsHost.Children.Add(BuildMessageRow(EmptyText, showRetry: false));
                }
            }
            else
            {
                if (Virtualize)
                {
                    ShowVirtualRows();
                }
                else
                {
                    for (int index = 0; index < _pageItems.Count; index++)
                    {
                        _rowsHost.Children.Add(BuildRow(_pageItems[index], index));
                    }
                }

                if (error)
                {
                    _rowsHost.Children.Add(BuildMessageRow(ErrorText, showRetry: true));
                }
                else if (loading)
                {
                    _rowsHost.Children.Add(BuildMessageRow(LoadingText, showRetry: false));
                }
            }

            _footer.IsVisible = showFooter;
            _pagination.ApplyConfiguration(footerState, hasNextPage, PageSizeOptions);

            string announcement = loading ? LoadingText
                : error ? ErrorText
                : _pageItems.Count == 0 ? EmptyText
                : string.Empty;
            if (_loaded && !string.Equals(announcement, _lastAnnouncement, StringComparison.Ordinal))
            {
                Announce(announcement);
            }

            _lastAnnouncement = announcement;

            SemanticProperties.SetHint(
                this,
                loading ? LoadingText
                    : error ? ErrorText
                    : _pageItems.Count == 0 ? EmptyText
                    : string.Empty);
        }
        finally
        {
            _refreshing = false;
        }
    }

    private View BuildMessageRow(string text, bool showRetry)
    {
        var row = new HorizontalStackLayout
        {
            Spacing = 12,
            Padding = new Thickness(12, 16),
            VerticalOptions = LayoutOptions.Center,
        };
        row.Children.Add(new Label
        {
            Text = text,
            FontSize = 13,
            TextColor = ThemeColors.OnSurfaceSecondary,
            VerticalTextAlignment = TextAlignment.Center,
        });

        if (showRetry)
        {
            var retry = new Button
            {
                Variant = Core.Controls.ButtonVariant.Outline,
                Size = Core.Controls.ButtonSize.Small,
                Text = RetryText,
            };
            retry.Clicked += OnRetryClicked;
            row.Children.Add(retry);
        }

        return row;
    }

    private VerticalStackLayout BuildHeader()
    {
        var grid = new Grid
        {
            ColumnSpacing = 12,
            Padding = new Thickness(12, 8),
            BackgroundColor = ThemeColors.SurfaceSunken,
        };

        for (int i = 0; i < _columns.Count; i++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            ColumnDefinitionModel column = _columns[i];
            string suffix = i != _sortColumnIndex ? string.Empty : _sortDescending ? " \u25BC" : " \u25B2";
            var label = new Label
            {
                Text = column.Header + suffix,
                FontAttributes = FontAttributes.Bold,
                FontSize = 13,
                TextColor = ThemeColors.OnSurfaceSecondary,
                LineBreakMode = LineBreakMode.TailTruncation,
                BackgroundColor = Colors.Transparent,
            };

            int columnIndex = i;
            if (column.Sortable)
            {
                var tap = new TapGestureRecognizer();
                tap.Tapped += (_, _) => _ = HandleHeaderTappedAsync(columnIndex);
                label.GestureRecognizers.Add(tap);
                SemanticProperties.SetHint(label, "Ordenar");
                SemanticProperties.SetDescription(
                    label,
                    i != _sortColumnIndex
                        ? column.Header
                        : _sortDescending
                            ? $"{column.Header}, orden descendente"
                            : $"{column.Header}, orden ascendente");
            }
            else
            {
                SemanticProperties.SetDescription(label, column.Header);
            }

            grid.Add(label, i, 0);
        }

        var host = new VerticalStackLayout { Spacing = 0 };
        host.Children.Add(grid);
        host.Children.Add(new BoxView { HeightRequest = 1, Color = ThemeColors.BorderHairline });
        return host;
    }

    private void ShowVirtualRows()
    {
        EnsureRowHeightIndex();
        double totalHeight = _rowHeights?.TotalHeight ?? _pageItems.Count * RowHeight;
        double viewportHeight = ComputeVirtualViewportHeight(totalHeight);
        _virtualViewportHeight = viewportHeight;
        _virtualScrollView.HeightRequest = viewportHeight;
        _virtualCanvas.HeightRequest = totalHeight;

        double maxScroll = Math.Max(0, totalHeight - viewportHeight);
        _virtualScrollY = Math.Clamp(_virtualScrollY, 0, maxScroll);

        double target = _virtualScrollY;
        IDispatcher? dispatcher = Dispatcher;
        _restoringVirtualScroll = dispatcher is not null;
        _rowsHost.Children.Add(_virtualScrollView);
        UpdateVirtualRows(force: true);

        if (dispatcher is not null)
        {
            dispatcher.Dispatch(() =>
            {
                if (!Virtualize || _pageItems.Count == 0 || Math.Abs(_virtualScrollY - target) > 0.01)
                {
                    _restoringVirtualScroll = false;
                    return;
                }

                _ = RestoreVirtualScrollAsync(target);
            });
        }
    }

    private async Task RestoreVirtualScrollAsync(double target)
    {
        try
        {
            await _virtualScrollView.ScrollToAsync(0, target, false);
        }
        catch (Exception)
        {
            // Restoring the scroll offset is best effort and must never break row rendering.
        }
        finally
        {
            _restoringVirtualScroll = false;
        }
    }

    private void EnsureRowHeightIndex()
    {
        Func<object?, double>? selector = RowHeightSelector;
        if (selector is null)
        {
            _rowHeights = null;
            return;
        }

        double[] heights = new double[_pageItems.Count];
        for (int i = 0; i < _pageItems.Count; i++)
        {
            heights[i] = ResolveRowHeight(selector, _pageItems[i]);
        }

        _rowHeights = new HeightIndex(heights);
    }

    private double ResolveRowHeight(Func<object?, double> selector, object? item)
    {
        double height;
        try
        {
            height = selector(item);
        }
        catch (Exception)
        {
            // A failing selector must not break rendering; fall back to the fixed row height.
            return RowHeight;
        }

        return double.IsFinite(height) && height > 0 ? height : RowHeight;
    }

    private double ComputeVirtualViewportHeight(double totalHeight)
    {
        if (_rowHeights is null)
        {
            return Math.Min(_pageItems.Count, MaxVisibleRows) * RowHeight;
        }

        double height = 0;
        int rows = Math.Min(_pageItems.Count, MaxVisibleRows);
        for (int i = 0; i < rows; i++)
        {
            height += _rowHeights.GetHeight(i);
        }

        return Math.Min(height, totalHeight);
    }

    private void UpdateVirtualRows(bool force)
    {
        if (!Virtualize || _pageItems.Count == 0)
        {
            _virtualCanvas.Children.Clear();
            _virtualStart = 0;
            _virtualEnd = 0;
            return;
        }

        VirtualWindow window = _rowHeights is { } heights
            ? VirtualWindow.ForVariableRowHeight(heights, _virtualScrollY, _virtualViewportHeight, Overscan)
            : VirtualWindow.ForFixedRowHeight(
                _pageItems.Count,
                RowHeight,
                _virtualScrollY,
                _virtualViewportHeight,
                Overscan);
        if (!force && window.StartIndex == _virtualStart && window.EndIndex == _virtualEnd)
        {
            return;
        }

        _virtualStart = window.StartIndex;
        _virtualEnd = window.EndIndex;
        _virtualCanvas.Children.Clear();
        for (int index = window.StartIndex; index < window.EndIndex; index++)
        {
            double rowHeight = _rowHeights?.GetHeight(index) ?? RowHeight;
            double top = _rowHeights?.GetOffset(index)
                ?? window.StartOffset + ((index - window.StartIndex) * RowHeight);
            View row = BuildVirtualRow(_pageItems[index], index, rowHeight);
            AbsoluteLayout.SetLayoutBounds(row, new Rect(0, top, 1, rowHeight));
            AbsoluteLayout.SetLayoutFlags(row, AbsoluteLayoutFlags.WidthProportional);
            _virtualCanvas.Children.Add(row);
        }
    }

    private void OnVirtualScrolled(object? sender, ScrolledEventArgs e)
    {
        if (_restoringVirtualScroll || !Virtualize || _pageItems.Count == 0)
        {
            return;
        }

        double totalHeight = _rowHeights?.TotalHeight ?? _pageItems.Count * RowHeight;
        double maxScroll = Math.Max(0, totalHeight - _virtualViewportHeight);
        double offset = Math.Clamp(e.ScrollY, 0, maxScroll);
        if (Math.Abs(offset - _virtualScrollY) < 0.01)
        {
            return;
        }

        _virtualScrollY = offset;
        UpdateVirtualRows(force: false);
    }

    private View BuildVirtualRow(object? item, int pageIndex, double rowHeight)
    {
        Grid grid = BuildRowGrid(item, pageIndex);
        grid.VerticalOptions = LayoutOptions.Fill;
        var root = new Grid
        {
            HeightRequest = rowHeight,
            RowDefinitions =
            {
                new RowDefinition(GridLength.Star),
                new RowDefinition(new GridLength(1)),
            },
        };
        root.Add(grid, 0, 0);
        root.Add(new BoxView { Color = ThemeColors.BorderHairline }, 0, 1);
        return root;
    }

    private VerticalStackLayout BuildRow(object? item, int pageIndex)
    {
        Grid grid = BuildRowGrid(item, pageIndex);
        var host = new VerticalStackLayout { Spacing = 0 };
        host.Children.Add(grid);
        host.Children.Add(new BoxView { HeightRequest = 1, Color = ThemeColors.BorderHairline });
        return host;
    }

    private Grid BuildRowGrid(object? item, int pageIndex)
    {
        bool rowSelected = SelectionUnit == GridSelectionUnit.Row && _selectedIndices.Contains(pageIndex);
        var grid = new Grid
        {
            ColumnSpacing = 12,
            Padding = new Thickness(12, 8),
            BackgroundColor = rowSelected ? ThemeColors.SelectionContainer : ThemeColors.SurfaceRaised,
        };

        for (int i = 0; i < _columns.Count; i++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            int columnIndex = i;
            bool cellSelected = SelectionUnit == GridSelectionUnit.Cell
                && _selectedCells.Contains(new GridCell(pageIndex, columnIndex));
            bool isEditingCell = EditMode == GridEditMode.Cell
                && _editingRow == pageIndex
                && _editingColumn == columnIndex;
            bool hasCellError = _cellErrors.TryGetValue((pageIndex, columnIndex), out var cellErrors)
                && cellErrors.Count > 0;

            bool cellFocused = FocusedRow == pageIndex && FocusedColumn == columnIndex;

            var column = _columns[i];
            View cellView;
            if (isEditingCell)
            {
                cellView = BuildEditor(column, pageIndex, columnIndex);
            }
            else
            {
                // Obtain a recycled cell from the pool to reduce view allocations when scrolling/paging.
                View? recycled = GetRecycledCell();
                cellView = BuildReadOnlyCell(column, item, pageIndex, columnIndex, cellSelected, rowSelected, cellFocused, recycled);
            }

            if (hasCellError)
            {
                cellView.BackgroundColor = ThemeColors.DangerContainer;
            }

            if (isEditingCell || cellSelected || hasCellError || cellFocused)
            {
                string hintText;
                if (cellView is Button btn)
                {
                    hintText = btn.Text ?? string.Empty;
                }
                else if (cellView is Border bdr && bdr.Content is Label lbl)
                {
                    hintText = lbl.Text ?? string.Empty;
                }
                else if (cellView is Label label)
                {
                    hintText = label.Text ?? string.Empty;
                }
                else
                {
                    hintText = $"Celda {column.Header}, edición {(isEditingCell ? "activa" : "inactiva")}";
                }

                SemanticProperties.SetHint(cellView, hintText);
            }

            grid.Add(cellView, i, 0);
        }

        if (SelectionUnit == GridSelectionUnit.Row && SelectionMode != CoreSelectionMode.None)
        {
            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) => OnRowTapped(pageIndex);
            grid.GestureRecognizers.Add(tap);
            SemanticProperties.SetHint(grid, rowSelected ? "Fila seleccionada" : "Toca para seleccionar");
        }

        return grid;
    }

    private View BuildReadOnlyCell(ColumnDefinitionModel column, object? item, int pageIndex, int columnIndex, bool cellSelected, bool rowSelected, bool cellFocused, View? recycledCell = null)
    {
        string cellText = column.Value(item);

        bool canStartEdit = EditMode == GridEditMode.Cell && CanEditCell(pageIndex, columnIndex);
        bool canSelectCell = SelectionUnit == GridSelectionUnit.Cell && SelectionMode != CoreSelectionMode.None;
        bool interactive = canStartEdit || canSelectCell;

        // AutoRowHeight: text wraps and the row grows to fit its content. Button cannot wrap text in MAUI,
        // so use a Border+Label with a tap gesture. Keyboard focus is still available programmatically
        // (FocusCell / MoveFocus*) and through the focused-row indicator, but not via Tab.
        if (AutoRowHeight)
        {
            View cell;
            if (recycledCell is Border border)
            {
                cell = border;
                if (border.Content is Label lbl)
                {
                    lbl.Text = cellText;
                    lbl.TextColor = cellSelected || rowSelected ? ThemeColors.SelectionOnContainer : ThemeColors.OnSurfacePrimary;
                    lbl.Padding = SelectionUnit == GridSelectionUnit.Cell ? new Thickness(6, 8) : new Thickness(0, 8);
                }
                border.BackgroundColor = cellSelected ? ThemeColors.SelectionContainer : Colors.Transparent;
                border.StrokeThickness = cellFocused ? 2 : 0;
                border.Stroke = cellFocused ? new SolidColorBrush(ThemeColors.FocusHalo) : null!;
                border.HorizontalOptions = LayoutOptions.Fill;
                border.VerticalOptions = LayoutOptions.Start;
            }
            else
            {
                var label = new Label
                {
                    Text = cellText,
                    FontSize = 13,
                    LineBreakMode = LineBreakMode.WordWrap,
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                    Padding = SelectionUnit == GridSelectionUnit.Cell ? new Thickness(6, 8) : new Thickness(0, 8),
                };
                cell = new Border
                {
                    Content = label,
                    BackgroundColor = cellSelected ? ThemeColors.SelectionContainer : Colors.Transparent,
                    StrokeThickness = cellFocused ? 2 : 0,
                    Stroke = cellFocused ? new SolidColorBrush(ThemeColors.FocusHalo) : null!,
                    StrokeShape = new RoundRectangle { CornerRadius = 0 },
                    Padding = new Thickness(0),
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Start,
                };
            }

            cell.AutomationId = $"{pageIndex}|{columnIndex}";

            // Replace tap gesture recognizers to avoid stale captures from recycled cells.
            var existingTaps = cell.GestureRecognizers.OfType<TapGestureRecognizer>().ToList();
            foreach (var existingTap in existingTaps)
            {
                cell.GestureRecognizers.Remove(existingTap);
            }
            var newTap = new TapGestureRecognizer();
            newTap.Tapped += (sender, e) =>
            {
                if (sender is View v && v.AutomationId is { } aid)
                {
                    var parts = aid.Split('|');
                    if (parts.Length == 2
                        && int.TryParse(parts[0], out int r)
                        && int.TryParse(parts[1], out int c))
                    {
                        OnCellTapped(r, c);
                    }
                }
            };
            cell.GestureRecognizers.Add(newTap);

            if (interactive)
            {
                SemanticProperties.SetHint(cell, canSelectCell
                    ? (cellSelected ? "Celda seleccionada" : "Toca para seleccionar")
                    : "Toca para editar");
            }

            if (!_activeCells.Contains(cell))
            {
                _activeCells.Add(cell);
            }

            return cell;
        }

        // Default fixed-height mode: focusable Button for keyboard (Tab) navigation.
        View button;
        if (recycledCell is Button btn)
        {
            button = btn;
            btn.Text = cellText;
            btn.TextColor = cellSelected || rowSelected ? ThemeColors.SelectionOnContainer : ThemeColors.OnSurfacePrimary;
            btn.BackgroundColor = cellSelected ? ThemeColors.SelectionContainer : Colors.Transparent;
            btn.BorderWidth = cellFocused ? 2 : 0;
            btn.BorderColor = cellFocused ? ThemeColors.FocusHalo : Colors.Transparent;
            btn.Padding = SelectionUnit == GridSelectionUnit.Cell ? new Thickness(6, 2) : new Thickness(0);
            btn.HorizontalOptions = LayoutOptions.Fill;
            btn.VerticalOptions = LayoutOptions.Center;
        }
        else
        {
            button = new Button
            {
                FontSize = 13,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Center,
            };
        }

        Button btnCell = (Button)button;
        btnCell.Text = cellText;
        btnCell.TextColor = cellSelected || rowSelected ? ThemeColors.SelectionOnContainer : ThemeColors.OnSurfacePrimary;
        btnCell.AutomationId = $"{pageIndex}|{columnIndex}";

        // Re-subscribe instance handlers (recycled cells had them removed in RecycleCell).
        btnCell.Clicked -= OnCellClicked;
        btnCell.Clicked += OnCellClicked;
        btnCell.Focused -= OnCellFocused;
        btnCell.Focused += OnCellFocused;
        btnCell.Unfocused -= OnCellUnfocused;
        btnCell.Unfocused += OnCellUnfocused;

        if (interactive)
        {
            SemanticProperties.SetHint(btnCell, canSelectCell
                ? (cellSelected ? "Celda seleccionada" : "Toca para seleccionar")
                : "Toca para editar");
        }

        if (!_activeCells.Contains(btnCell))
        {
            _activeCells.Add(btnCell);
        }

        return btnCell;
    }

    private View BuildEditor(ColumnDefinitionModel column, int pageIndex, int columnIndex)
    {
        object? currentValue = GetCurrentValue(pageIndex, columnIndex);

        var metadata = _columnMetadata.TryGetValue(columnIndex, out var m) ? m : null;
        GridEditorKind editorKind = metadata?.EditorKind ?? GridEditorKind.Text;

        View editor = editorKind switch
        {
            GridEditorKind.CheckBox => BuildCheckBoxEditor(currentValue, pageIndex, columnIndex),
            GridEditorKind.Multiline => BuildMultilineEditor(column, currentValue, pageIndex, columnIndex),
            _ => BuildTextEditor(column, metadata, currentValue, pageIndex, columnIndex),
        };

        editor.BackgroundColor = ThemeColors.SurfaceRaised;
        editor.HorizontalOptions = LayoutOptions.Fill;
        editor.VerticalOptions = LayoutOptions.Center;
        editor.Margin = new Thickness(4, 0);

        SemanticProperties.SetHint(editor, $"Editar {column.Header}");
        SemanticProperties.SetDescription(editor, $"Valor actual: {currentValue}");
        editor.Loaded += (_, _) => editor.Focus();

        return editor;
    }

    private Entry BuildTextEditor(
        ColumnDefinitionModel column,
        GridColumnEditMetadata? metadata,
        object? currentValue,
        int pageIndex,
        int columnIndex)
    {
        string text = _editingText;
        var entry = new Entry
        {
            Text = text,
            FontSize = 13,
            TextColor = ThemeColors.OnSurfacePrimary,
            BackgroundColor = ThemeColors.SurfaceRaised,
            Keyboard = metadata?.EditorKind == GridEditorKind.Number ? Keyboard.Numeric : Keyboard.Default,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Center,
            Margin = new Thickness(4, 0),
        };

        entry.TextChanged += (_, args) =>
        {
            _editingText = args.NewTextValue ?? string.Empty;
        };

        entry.Completed += (_, _) =>
        {
            CommitEdit();
        };

        entry.Unfocused += (_, _) =>
        {
            if (AutoCommitOnFocusLost)
            {
                CommitEdit();
            }
            else
            {
                CancelEdit();
            }
        };

        return entry;
    }

    private Switch BuildCheckBoxEditor(object? currentValue, int pageIndex, int columnIndex)
    {
        bool isChecked = _editingBool;
        var checkBox = new Switch
        {
            IsToggled = isChecked,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
        };

        checkBox.Toggled += (_, args) =>
        {
            _editingBool = args.Value;
            CommitEdit();
        };

        return checkBox;
    }

    private Editor BuildMultilineEditor(ColumnDefinitionModel column, object? currentValue, int pageIndex, int columnIndex)
    {
        string text = _editingText;
        var editor = new Editor
        {
            Text = text,
            FontSize = 13,
            TextColor = ThemeColors.OnSurfacePrimary,
            BackgroundColor = ThemeColors.SurfaceRaised,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill,
            HeightRequest = 100,
            Margin = new Thickness(4, 0),
            AutoSize = EditorAutoSizeOption.TextChanges,
        };

        editor.TextChanged += (_, args) =>
        {
            _editingText = args.NewTextValue ?? string.Empty;
        };

        editor.Unfocused += (_, _) =>
        {
            if (AutoCommitOnFocusLost)
            {
                CommitEdit();
            }
            else
            {
                CancelEdit();
            }
        };

        return editor;
    }

    private async Task HandleHeaderTappedAsync(int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= _columns.Count || !_columns[columnIndex].Sortable)
        {
            return;
        }

        if (_backend is { } backend)
        {
            string key = _columns[columnIndex].Key;
            await LoadBackendAsync(() => backend.ToggleSortAsync(key));
            IReadOnlyList<SortDescriptor> descriptors = backend.SortDescriptors;
            SortDescriptor? primary = descriptors.Count > 0 && string.Equals(descriptors[0].Key, key, StringComparison.Ordinal)
                ? descriptors[0]
                : null;
            Sorted?.Invoke(this, new DataGridSortedEventArgs(
                primary is null ? -1 : columnIndex,
                primary is null ? string.Empty : _columns[columnIndex].Header,
                primary?.Direction));
            return;
        }

        if (_sortColumnIndex == columnIndex)
        {
            SortDirection? next = SortCycle.Next(_sortDescending ? SortDirection.Descending : SortDirection.Ascending);
            if (next is null)
            {
                _sortColumnIndex = -1;
                _sortDescending = false;
            }
            else
            {
                _sortDescending = next == SortDirection.Descending;
            }
        }
        else
        {
            _sortColumnIndex = columnIndex;
            _sortDescending = false;
        }

        if (CurrentPage != 0)
        {
            CurrentPage = 0;
        }

        Refresh();
        Sorted?.Invoke(this, new DataGridSortedEventArgs(
            _sortColumnIndex,
            _sortColumnIndex >= 0 && _sortColumnIndex < _columns.Count ? _columns[_sortColumnIndex].Header : string.Empty,
            _sortColumnIndex < 0 ? null : _sortDescending ? SortDirection.Descending : SortDirection.Ascending));
    }

    private void OnRowTapped(int pageIndex)
    {
        if (SelectionMode == CoreSelectionMode.None || SelectionUnit == GridSelectionUnit.Cell)
        {
            return;
        }

        bool changed;
        if (SelectionMode == CoreSelectionMode.Single)
        {
            if (_selectedIndices.Count == 1 && _selectedIndices.Contains(pageIndex))
            {
                return;
            }

            _selectedIndices.Clear();
            _selectedIndices.Add(pageIndex);
            _selectedCells.Clear();
            changed = true;
        }
        else
        {
            changed = _selectedIndices.Contains(pageIndex)
                ? _selectedIndices.Remove(pageIndex)
                : _selectedIndices.Add(pageIndex);
        }

        if (!changed)
        {
            return;
        }

        // Keep the selection context stable so Refresh preserves the tapped selection.
        Refresh();
        OnSelectionChanged();
    }

    private void OnCellTapped(int rowIndex, int columnIndex)
    {
        if (EditMode == GridEditMode.Cell
            && CanEditCell(rowIndex, columnIndex))
        {
            BeginEdit(rowIndex, columnIndex);
            return;
        }

        if (SelectionMode == CoreSelectionMode.None)
        {
            return;
        }

        var cell = new GridCell(rowIndex, columnIndex);
        bool changed;
        if (SelectionMode == CoreSelectionMode.Single)
        {
            if (_selectedCells.Count == 1 && _selectedCells.Contains(cell))
            {
                return;
            }

            _selectedCells.Clear();
            _selectedCells.Add(cell);
            _selectedIndices.Clear();
            changed = true;
        }
        else
        {
            changed = _selectedCells.Contains(cell)
                ? _selectedCells.Remove(cell)
                : _selectedCells.Add(cell);
        }

        if (!changed)
        {
            return;
        }

        Refresh();
        OnSelectionChanged();
    }

    private void OnSelectionChanged()
    {
        SelectionChanged?.Invoke(this, new DataGridSelectionChangedEventArgs(SelectedIndices, SelectedItems, SelectedCells));
    }

    private static void Announce(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

        try
        {
            SemanticScreenReader.Announce(message);
        }
        catch (Exception)
        {
            // Screen-reader announcements are best effort and must never break the grid.
        }
    }

    private void RebuildColumns()
    {
        if (Columns is { Count: > 0 } configured)
        {
            BuildExplicitColumns(configured);
            return;
        }

        if (_providerItemType is not null)
        {
            InferColumnsFromType(_providerItemType);
            return;
        }

        InferColumns();
    }

    private void BuildExplicitColumns(IReadOnlyList<DataGridColumn> configured)
    {
        var built = new List<ColumnDefinitionModel>(configured.Count);
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (DataGridColumn column in configured)
        {
            if (column is null)
            {
                throw new ArgumentNullException(nameof(Columns), "Columns cannot contain null entries.");
            }

            if (string.IsNullOrWhiteSpace(column.Key))
            {
                throw new ArgumentException("Column keys must be non-empty.", nameof(Columns));
            }

            if (!keys.Add(column.Key))
            {
                throw new ArgumentException($"Duplicate column key '{column.Key}'.", nameof(Columns));
            }

            if (string.IsNullOrWhiteSpace(column.Header))
            {
                throw new ArgumentException("Column headers must be non-empty.", nameof(Columns));
            }

            if (column.TextSelector is null)
            {
                throw new ArgumentException("Column text selectors are required.", nameof(Columns));
            }

            DataGridColumn captured = column;
            Func<object?, string?> textSelector = captured.TextSelector;
            Func<object?, object?> sortSelector = captured.SortKeySelector ?? (item => textSelector(item));
            built.Add(new ColumnDefinitionModel(
                captured.Key,
                captured.Header,
                item => textSelector(item) ?? string.Empty,
                sortSelector,
                captured.Sortable));
        }

        _columns.Clear();
        _columns.AddRange(built);
    }

    private void InferColumns()
    {
        _columns.Clear();
        object? sample = _items.FirstOrDefault(static item => item is not null);
        if (sample is null)
        {
            return;
        }

        Type type = sample.GetType();
        if (sample is string or ValueType)
        {
            _columns.Add(new ColumnDefinitionModel("Value", "Valor", static item => FormatValue(item), static item => item));
            return;
        }

        PropertyInfo[] properties = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(static property => property.CanRead && property.GetIndexParameters().Length == 0)
            .ToArray();

        if (properties.Length == 0)
        {
            _columns.Add(new ColumnDefinitionModel(
                "Value",
                "Valor",
                static item => FormatValue(item),
                static item => item is string or ValueType ? item : FormatValue(item)));
            return;
        }

        AddPropertyColumns(properties);
    }

    private void InferColumnsFromType(Type type)
    {
        _columns.Clear();
        if (type == typeof(string) || type.IsValueType)
        {
            _columns.Add(new ColumnDefinitionModel("Value", "Valor", static item => FormatValue(item), static item => item));
            return;
        }

        PropertyInfo[] properties = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(static property => property.CanRead && property.GetIndexParameters().Length == 0)
            .ToArray();

        if (properties.Length == 0)
        {
            _columns.Add(new ColumnDefinitionModel(
                "Value",
                "Valor",
                static item => FormatValue(item),
                static item => item is string or ValueType ? item : FormatValue(item)));
            return;
        }

        AddPropertyColumns(properties);
    }

    private void AddPropertyColumns(PropertyInfo[] properties)
    {
        foreach (PropertyInfo property in properties)
        {
            PropertyInfo captured = property;
            _columns.Add(new ColumnDefinitionModel(
                captured.Name,
                captured.Name,
                item => FormatValue(captured.GetValue(item)),
                item => captured.GetValue(item)));
        }
    }

    private static string FormatValue(object? value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        if (value is IFormattable formattable)
        {
            return formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        return value.ToString() ?? string.Empty;
    }

    private void OnPaginationPageChanged(object? sender, PaginationChangedEventArgs e)
    {
        if (_updatingPagination)
        {
            return;
        }

        if (_backend is { } backend)
        {
            if (e.PageIndex != backend.Pagination.PageIndex)
            {
                _ = LoadBackendAsync(() => backend.SetPageAsync(e.PageIndex));
            }

            return;
        }

        if (CurrentPage != e.PageIndex)
        {
            CurrentPage = e.PageIndex;
        }
    }

    private void OnPaginationPageSizeChanged(object? sender, PaginationChangedEventArgs e)
    {
        if (_updatingPagination)
        {
            return;
        }

        if (_backend is { } backend)
        {
            if (e.PageSize != backend.Pagination.PageSize)
            {
                _ = LoadBackendAsync(() => backend.SetPageSizeAsync(e.PageSize));
            }

            return;
        }

        _updatingPagination = true;
        try
        {
            PageSize = e.PageSize;
            CurrentPage = e.PageIndex;
        }
        finally
        {
            _updatingPagination = false;
        }

        Refresh();
    }

    private void OnRetryClicked(object? sender, EventArgs e)
    {
        _ = RetryAsync();
    }

    private void OnCopyClicked(object? sender, EventArgs e)
    {
        _ = HandleCopyClickedAsync();
    }

    private async Task HandleCopyClickedAsync()
    {
        try
        {
            await CopySelectionAsync();
        }
        catch (Exception)
        {
            // Clipboard access can be denied by the host; leave the selection intact.
        }
    }

    private static void OnItemsSourceChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        if (newValue is not null)
        {
            grid.DetachBackend();
        }

        grid.AttachItemsSourceObserver();
        grid.SnapshotItems();
        grid._dataVersion++;
        grid._sortColumnIndex = -1;
        grid._sortDescending = false;
        grid._providerItemType = null;
        grid.RebuildColumns();
        grid.Refresh();
    }

    private static void OnPaginationChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        if (grid._updatingPagination)
        {
            return;
        }

        if (grid._backend is { } backend)
        {
            int pageSize = Math.Max(1, grid.PageSize);
            if (pageSize != backend.Pagination.PageSize)
            {
                _ = grid.LoadBackendAsync(() => backend.SetPageSizeAsync(pageSize));
                return;
            }

            int page = Math.Max(0, grid.CurrentPage);
            if (page != backend.Pagination.PageIndex)
            {
                _ = grid.LoadBackendAsync(() => backend.SetPageAsync(page));
                return;
            }
        }

        grid.Refresh();
    }

    private static void OnPaginationConfigChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (newValue is int value && value < PaginationState.MinimumMaxVisiblePages)
        {
            throw new ArgumentOutOfRangeException(
                nameof(MaxVisiblePages),
                value,
                $"At least {PaginationState.MinimumMaxVisiblePages} visible page entries are required.");
        }

        ((DataGrid)bindable).Refresh();
    }

    private static void OnSelectionModeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        if (grid._selectedIndices.Count > 0 || grid._selectedCells.Count > 0)
        {
            grid._selectedIndices.Clear();
            grid._selectedCells.Clear();
            grid.Refresh();
            grid.OnSelectionChanged();
        }
        else
        {
            grid.Refresh();
        }
    }

    private static void OnSelectionUnitChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        if (grid._selectedIndices.Count > 0 || grid._selectedCells.Count > 0)
        {
            grid._selectedIndices.Clear();
            grid._selectedCells.Clear();
            grid.Refresh();
            grid.OnSelectionChanged();
        }
        else
        {
            grid.Refresh();
        }
    }

    private static void OnCopyTextChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((DataGrid)bindable).Refresh();
    }

    private static void OnColumnsChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        grid._dataVersion++;
        grid._sortColumnIndex = -1;
        grid._sortDescending = false;
        grid.RebuildColumns();
        bool hadSelection = grid._selectedIndices.Count > 0 || grid._selectedCells.Count > 0;
        grid._selectedIndices.Clear();
        grid._selectedCells.Clear();
        grid.Refresh();
        if (hadSelection)
        {
            grid.OnSelectionChanged();
        }
    }

    private static void OnVirtualizeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        grid._virtualScrollY = 0;
        grid._virtualStart = 0;
        grid._virtualEnd = 0;
        grid._restoringVirtualScroll = false;
        grid.Refresh();
    }

    private static void OnRowHeightChanged(BindableObject bindable, object oldValue, object newValue)
    {
        double value = (double)newValue;
        if (!double.IsFinite(value) || value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(RowHeight), value, "Row height must be a finite positive number.");
        }

        var grid = (DataGrid)bindable;
        grid._virtualScrollY = 0;
        grid._virtualStart = 0;
        grid._virtualEnd = 0;
        grid.Refresh();
    }

    private static void OnRowHeightSelectorChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        grid._virtualScrollY = 0;
        grid._virtualStart = 0;
        grid._virtualEnd = 0;
        grid._rowHeights = null;
        grid.Refresh();
    }

    private static void OnMaxVisibleRowsChanged(BindableObject bindable, object oldValue, object newValue)
    {
        int value = (int)newValue;
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaxVisibleRows), value, "At least one visible row is required.");
        }

        var grid = (DataGrid)bindable;
        grid._virtualScrollY = 0;
        grid.Refresh();
    }

    private static void OnOverscanChanged(BindableObject bindable, object oldValue, object newValue)
    {
        int value = (int)newValue;
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Overscan), value, "Overscan cannot be negative.");
        }

        var grid = (DataGrid)bindable;
        grid.Refresh();
    }

    private static void OnAutoRowHeightChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        if (grid.AutoRowHeight && grid.Virtualize)
        {
            // Automatic row height is incompatible with fixed-height virtualization;
            // keep virtualization off when auto height is enabled.
            grid.Virtualize = false;
        }

        grid.Refresh();
    }

    private static void OnFocusedCellChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        grid._focusedRow = grid.FocusedRow;
        grid._focusedColumn = grid.FocusedColumn;
        grid.Refresh();
    }

    private static void OnTextPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((DataGrid)bindable).Refresh();
    }

    private static void OnAriaLabelChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var grid = (DataGrid)bindable;
        string? label = newValue as string;
        SemanticProperties.SetDescription(grid, string.IsNullOrEmpty(label) ? "Data grid" : label);
    }

    private sealed record ColumnDefinitionModel(
        string Key,
        string Header,
        Func<object?, string> Value,
        Func<object?, object?>? SortValue,
        bool Sortable = true);

    private sealed class SortValueComparer(Func<object?, object?> selector, bool descending) : IComparer<object?>
    {
        public int Compare(object? x, object? y)
        {
            int result = CompareValues(selector(x), selector(y));
            return descending ? -result : result;
        }

        private static int CompareValues(object? left, object? right)
        {
            if (ReferenceEquals(left, right))
            {
                return 0;
            }

            if (left is null)
            {
                return -1;
            }

            if (right is null)
            {
                return 1;
            }

            if (left is IComparable comparable && left.GetType() == right.GetType())
            {
                return comparable.CompareTo(right);
            }

            return StringComparer.OrdinalIgnoreCase.Compare(FormatValue(left), FormatValue(right));
        }
    }

    #region Editing

    /// <summary>Registers edit metadata for a column by its zero-based display index.</summary>
    /// <param name="columnIndex">Zero-based column display index.</param>
    /// <param name="metadata">Edit metadata for the column.</param>
    public void RegisterColumnEditMetadata(int columnIndex, GridColumnEditMetadata metadata)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        _columnMetadata[columnIndex] = metadata;
    }

    /// <summary>Gets whether the cell at the given position can be edited.</summary>
    public bool CanEditCell(int rowIndex, int columnIndex)
    {
        if (EditMode != GridEditMode.Cell)
        {
            return false;
        }

        if (rowIndex < 0 || rowIndex >= _pageItems.Count)
        {
            return false;
        }

        if (columnIndex < 0 || columnIndex >= _columns.Count)
        {
            return false;
        }

        return _columnMetadata.TryGetValue(columnIndex, out var metadata) && metadata.Editable;
    }

    /// <summary>Starts editing the cell at the given position.</summary>
    /// <exception cref="InvalidOperationException">Thrown when editing is disabled or the column is not editable.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the row or column index is out of range.</exception>
    public void BeginEdit(int rowIndex, int columnIndex)
    {
        if (EditMode != GridEditMode.Cell)
        {
            throw new InvalidOperationException("Cell editing requires EditMode to be GridEditMode.Cell.");
        }

        if (rowIndex < 0 || rowIndex >= _pageItems.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(rowIndex), rowIndex, "Row index is out of range.");
        }

        if (columnIndex < 0 || columnIndex >= _columns.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(columnIndex), columnIndex, "Column index is out of range.");
        }

        if (!_columnMetadata.TryGetValue(columnIndex, out var metadata) || !metadata.Editable)
        {
            throw new InvalidOperationException($"Column at index {columnIndex} is not editable.");
        }

        if (_editingRow >= 0 && _editingColumn >= 0)
        {
            if (_editingRow == rowIndex && _editingColumn == columnIndex)
            {
                return;
            }

            if (!EndCurrentEditForCellChange())
            {
                return;
            }
        }

        var item = _pageItems[rowIndex];
        object? currentValue = GetCurrentValue(rowIndex, columnIndex);

        _editingRow = rowIndex;
        _editingColumn = columnIndex;
        FocusedRow = rowIndex;
        FocusedColumn = columnIndex;
        _editingProposedValue = currentValue;
        _editingBool = currentValue switch
        {
            bool flag => flag,
            string text when bool.TryParse(text, out bool parsed) => parsed,
            _ => false,
        };
        _editingText = metadata.EditValueFormatter?.Invoke(currentValue) ?? FormatValue(currentValue);
        ClearCellError(rowIndex, columnIndex);

        CellEditRequested?.Invoke(this, new DataGridCellEditRequestedEventArgs<object>
        {
            RowIndex = rowIndex,
            ColumnIndex = columnIndex,
            ColumnKey = GetColumnKey(columnIndex),
            CurrentValue = currentValue,
        });

        Refresh();
    }

    /// <summary>Validates and commits the active edit.</summary>
    public void CommitEdit()
    {
        if (_editingRow < 0 || _editingColumn < 0)
        {
            return;
        }

        if (!_columnMetadata.TryGetValue(_editingColumn, out var metadata))
        {
            return;
        }

        var context = BuildEditContext();
        object? proposed;
        List<ValidationError> errors = [];

        if (!TryBuildProposedValue(metadata, context, out proposed, out string? parseError))
        {
            errors.Add(new ValidationError(GetColumnKey(_editingColumn), parseError ?? $"Value is not valid for column '{GetColumnKey(_editingColumn)}'."));
        }
        else if (metadata.EditValidator is not null)
        {
            IReadOnlyList<string>? messages = metadata.EditValidator(proposed);
            if (messages is not null)
            {
                foreach (string message in messages)
                {
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        errors.Add(new ValidationError(GetColumnKey(_editingColumn), message));
                    }
                }
            }
        }

        if (errors.Count > 0)
        {
            CompleteEditWithValidationError(context, proposed, errors);
            Refresh();
            return;
        }

        var candidate = new DataGridCellEditContext<object, object?>
        {
            RowIndex = _editingRow,
            ColumnIndex = _editingColumn,
            ColumnKey = GetColumnKey(_editingColumn),
            CurrentItem = context.CurrentItem,
            CurrentValue = context.CurrentValue,
            ProposedValue = proposed,
            State = CellEditState.Editing,
            Errors = [],
        };
        var endingArgs = new DataGridCellEditEndingEventArgs<object, object?>
        {
            Context = candidate,
        };
        CellEditCommitting?.Invoke(this, endingArgs);

        if (endingArgs.Cancel)
        {
            _editingProposedValue = endingArgs.Context.ProposedValue;
            Refresh();
            return;
        }

        object? finalValue = endingArgs.Context.ProposedValue ?? proposed;
        int committedRow = _editingRow;
        int committedColumn = _editingColumn;
        SetCurrentValue(context.CurrentItem, committedRow, committedColumn, finalValue);

        ClearActiveEditState();
        ClearCellError(committedRow, committedColumn);

        var committed = new DataGridCellEditContext<object, object?>
        {
            RowIndex = committedRow,
            ColumnIndex = committedColumn,
            ColumnKey = context.ColumnKey,
            CurrentItem = context.CurrentItem,
            CurrentValue = finalValue,
            ProposedValue = finalValue,
            State = CellEditState.Committed,
            Errors = [],
        };
        CellEditEnded?.Invoke(this, new DataGridCellEditEndedEventArgs<object, object?>
        {
            Context = committed,
            Committed = true,
        });

        Refresh();
    }

    /// <summary>Cancels the active edit, discarding the proposed value.</summary>
    public void CancelEdit()
    {
        if (_editingRow < 0 || _editingColumn < 0)
        {
            return;
        }

        var context = BuildEditContext();
        int cancelledRow = _editingRow;
        int cancelledColumn = _editingColumn;
        ClearActiveEditState();
        ClearCellError(cancelledRow, cancelledColumn);

        var cancelled = new DataGridCellEditContext<object, object?>
        {
            RowIndex = context.RowIndex,
            ColumnIndex = context.ColumnIndex,
            ColumnKey = context.ColumnKey,
            CurrentItem = context.CurrentItem,
            CurrentValue = context.CurrentValue,
            ProposedValue = context.CurrentValue,
            State = CellEditState.Cancelled,
            Errors = [],
        };
        CellEditEnded?.Invoke(this, new DataGridCellEditEndedEventArgs<object, object?>
        {
            Context = cancelled,
            Committed = false,
        });

        Refresh();
    }

    /// <summary>Replaces the active filter descriptors and refreshes the view.</summary>
    /// <param name="filterDescriptors">Ordered descriptors, primary first.</param>
    public void SetFilter(IReadOnlyList<FilterDescriptor> filterDescriptors)
    {
        ArgumentNullException.ThrowIfNull(filterDescriptors);
        FilterDescriptors = filterDescriptors;
    }

    /// <summary>Removes all active filters and refreshes the view.</summary>
    public void ClearFilter()
    {
        FilterDescriptors = [];
    }

    #endregion

    #region Private helpers

    private bool IsEditing => _editingRow >= 0 && _editingColumn >= 0;

    private CellEditState GetEditingState()
    {
        if (_cellErrors.TryGetValue((_editingRow, _editingColumn), out var errors) && errors.Count > 0)
        {
            return CellEditState.Error;
        }
        return CellEditState.Editing;
    }

    private IReadOnlyList<ValidationError> GetCellErrors(int row, int col) =>
        _cellErrors.TryGetValue((row, col), out var errors) ? errors : [];

    private string GetColumnKey(int columnIndex)
    {
        if (columnIndex >= 0 && Columns is not null && columnIndex < Columns.Count)
        {
            return Columns[columnIndex].Key;
        }
        return columnIndex.ToString(CultureInfo.InvariantCulture);
    }

    private object? GetCurrentValue(int rowIndex, int columnIndex)
    {
        var item = _pageItems[rowIndex];
        if (item is null)
        {
            return null;
        }

        if (_columnMetadata.TryGetValue(columnIndex, out var metadata) && metadata.EditValueSelector is not null)
        {
            return metadata.EditValueSelector(item);
        }

        var columnKey = GetColumnKey(columnIndex);
        var property = item.GetType().GetProperty(columnKey, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        return property is null ? null : property.GetValue(item);
    }

    private void SetCurrentValue(object? item, int rowIndex, int columnIndex, object? value)
    {
        if (item is null)
        {
            return;
        }

        if (_columnMetadata.TryGetValue(columnIndex, out var metadata) && metadata.EditValueSetter is not null)
        {
            metadata.EditValueSetter(item, value);
            return;
        }

        var property = item.GetType().GetProperty(GetColumnKey(columnIndex), BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (property?.CanWrite == true)
        {
            property.SetValue(item, value);
        }
    }

    private DataGridCellEditContext<object, object?> BuildEditContext()
    {
        var item = _pageItems[_editingRow];
        return new DataGridCellEditContext<object, object?>
        {
            RowIndex = _editingRow,
            ColumnIndex = _editingColumn,
            ColumnKey = GetColumnKey(_editingColumn),
            CurrentItem = item!,
            CurrentValue = GetCurrentValue(_editingRow, _editingColumn),
            ProposedValue = _editingProposedValue,
            State = GetEditingState(),
            Errors = GetCellErrors(_editingRow, _editingColumn),
        };
    }

    private bool TryBuildProposedValue(GridColumnEditMetadata metadata, DataGridCellEditContext<object, object?> context,
        out object? proposed, out string? error)
    {
        if (metadata.EditorKind == GridEditorKind.CheckBox)
        {
            proposed = _editingBool;
            error = null;
            return true;
        }

        string text = _editingText;
        if (metadata.EditValueParser is not null)
        {
            try
            {
                proposed = metadata.EditValueParser(text);
                error = null;
                return true;
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException or InvalidCastException or OverflowException)
            {
                proposed = text;
                error = ex.Message;
                return false;
            }
        }

        Type targetType = metadata.EditValueType
            ?? context.CurrentValue?.GetType()
            ?? metadata.EditorKind switch
            {
                GridEditorKind.Number => typeof(double),
                GridEditorKind.Date => typeof(DateOnly),
                GridEditorKind.CheckBox => typeof(bool),
                _ => typeof(string),
            };

        if (TryConvertText(text, targetType, out object? converted))
        {
            proposed = converted;
            error = null;
            return true;
        }

        proposed = text;
        error = $"Value '{text}' is not valid for column '{GetColumnKey(_editingColumn)}'.";
        return false;
    }

    private static bool TryConvertText(string text, Type targetType, out object? value)
    {
        Type effectiveType = Nullable.GetUnderlyingType(targetType) ?? targetType;
        bool isNullable = effectiveType != targetType;

        if (effectiveType == typeof(string))
        {
            value = text;
            return true;
        }

        if (isNullable && string.IsNullOrWhiteSpace(text))
        {
            value = null;
            return true;
        }

        if (effectiveType == typeof(DateOnly))
        {
            if (DateOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date)
                || DateOnly.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out date))
            {
                value = date;
                return true;
            }
            value = null;
            return false;
        }

        if (effectiveType == typeof(DateTime))
        {
            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime)
                || DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out dateTime))
            {
                value = dateTime;
                return true;
            }
            value = null;
            return false;
        }

        if (effectiveType == typeof(bool))
        {
            if (bool.TryParse(text, out bool flag))
            {
                value = flag;
                return true;
            }
            value = null;
            return false;
        }

        if (effectiveType == typeof(Guid))
        {
            if (Guid.TryParse(text, out Guid guid))
            {
                value = guid;
                return true;
            }
            value = null;
            return false;
        }

        if (effectiveType.IsEnum)
        {
            if (Enum.TryParse(effectiveType, text, ignoreCase: true, out object? parsed))
            {
                value = parsed;
                return true;
            }
            value = null;
            return false;
        }

        if (TryChangeType(text, effectiveType, CultureInfo.CurrentCulture, out value)
            || TryChangeType(text, effectiveType, CultureInfo.InvariantCulture, out value))
        {
            return true;
        }

        value = null;
        return false;
    }

    private static bool TryChangeType(string text, Type targetType, CultureInfo culture, out object? value)
    {
        try
        {
            value = Convert.ChangeType(text, targetType, culture);
            return true;
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException or ArgumentException or NotSupportedException)
        {
            value = null;
            return false;
        }
    }

    private bool EndCurrentEditForCellChange()
    {
        if (!IsEditing)
        {
            return true;
        }

        if (AutoCommitOnFocusLost)
        {
            CommitEdit();
        }
        else
        {
            CancelEdit();
        }

        return !IsEditing;
    }

    private void ClearActiveEditState()
    {
        _editingRow = -1;
        _editingColumn = -1;
        _editingProposedValue = null;
        _editingText = string.Empty;
        _editingBool = false;
    }

    // Cell recycling helpers
    private View? GetRecycledCell()
    {
        return _recycledCells.Count > 0 ? _recycledCells.Pop() : null;
    }

    private void RecycleCell(View cell)
    {
        if (cell is Button btn)
        {
            btn.Clicked -= OnCellClicked;
            btn.Focused -= OnCellFocused;
            btn.Unfocused -= OnCellUnfocused;
        }
        else if (cell is Border bdr)
        {
            var taps = bdr.GestureRecognizers.OfType<TapGestureRecognizer>().ToList();
            foreach (var tap in taps)
            {
                bdr.GestureRecognizers.Remove(tap);
            }
        }

        cell.AutomationId = null;
        cell.BackgroundColor = Colors.Transparent;
        _recycledCells.Push(cell);
    }

    private void OnCellClicked(object? sender, EventArgs e)
    {
        if (sender is not View view || view.AutomationId is not { } id)
        {
            return;
        }

        var parts = id.Split('|');
        if (parts.Length != 2
            || !int.TryParse(parts[0], out int row)
            || !int.TryParse(parts[1], out int column))
        {
            return;
        }

        if (EditMode == GridEditMode.Cell && CanEditCell(row, column))
        {
            BeginEdit(row, column);
        }
        else if (SelectionUnit == GridSelectionUnit.Cell && SelectionMode != CoreSelectionMode.None)
        {
            OnCellTapped(row, column);
        }
    }

    private void OnCellFocused(object? sender, FocusEventArgs e)
    {
        if (sender is not View view || view.AutomationId is not { } id)
        {
            return;
        }

        var parts = id.Split('|');
        if (parts.Length == 2
            && int.TryParse(parts[0], out int row)
            && int.TryParse(parts[1], out int column))
        {
            FocusedRow = row;
            FocusedColumn = column;
        }
    }

    private void OnCellUnfocused(object? sender, FocusEventArgs e)
    {
        if (sender is not View view || view.AutomationId is not { } id)
        {
            return;
        }

        var parts = id.Split('|');
        if (parts.Length == 2
            && int.TryParse(parts[0], out int row)
            && int.TryParse(parts[1], out int column)
            && FocusedRow == row
            && FocusedColumn == column)
        {
            FocusedRow = -1;
            FocusedColumn = -1;
        }
    }

    private void ClearCellError(int row, int col)
    {
        _cellErrors.Remove((row, col));
    }

    private void CompleteEditWithValidationError(
        DataGridCellEditContext<object, object?> context,
        object? proposed,
        IReadOnlyList<ValidationError> errors)
    {
        int errorRow = _editingRow;
        int errorColumn = _editingColumn;
        ClearActiveEditState();
        _cellErrors[(errorRow, errorColumn)] = errors;

        var errorContext = new DataGridCellEditContext<object, object?>
        {
            RowIndex = context.RowIndex,
            ColumnIndex = context.ColumnIndex,
            ColumnKey = context.ColumnKey,
            CurrentItem = context.CurrentItem,
            CurrentValue = context.CurrentValue,
            ProposedValue = proposed,
            State = CellEditState.Error,
            Errors = errors,
        };
        CellEditEnded?.Invoke(this, new DataGridCellEditEndedEventArgs<object, object?>
        {
            Context = errorContext,
            Committed = false,
        });
    }

    private void DiscardEditingState()
    {
        ClearActiveEditState();
        _cellErrors.Clear();
    }

    #region MAUI filtering

    private static void ValidateMauiFilterDescriptors(IReadOnlyList<FilterDescriptor> descriptors)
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

    private IEnumerable<object?> ApplyMauiFilters(IEnumerable<object?> items)
    {
        if (FilterDescriptors.Count == 0)
        {
            return items;
        }

        var result = new List<object?>();
        foreach (object? item in items)
        {
            if (MatchesMauiAllFilters(item, FilterDescriptors))
            {
                result.Add(item);
            }
        }
        return result;
    }

    private static bool MatchesMauiAllFilters(object? item, IReadOnlyList<FilterDescriptor> filters)
    {
        if (item is null)
        {
            return false;
        }

        foreach (FilterDescriptor filter in filters)
        {
            if (!MatchesMauiFilter(item, filter))
            {
                return false;
            }
        }
        return true;
    }

    private static bool MatchesMauiFilter(object? item, FilterDescriptor filter)
    {
        if (item is null)
        {
            return false;
        }

        if (filter.IsGlobal)
        {
            return MatchesMauiGlobalFilter(item, filter);
        }

        var property = item.GetType().GetProperty(filter.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (property is null)
        {
            return false;
        }

        object? cellValue = property.GetValue(item);
        return MatchesMauiOperator(cellValue, filter.Operator, filter.Value);
    }

    private static bool MatchesMauiGlobalFilter(object? item, FilterDescriptor filter)
    {
        if (item is null || filter.Value is null)
        {
            return false;
        }

        string? valueText = filter.Value?.ToString();
        if (string.IsNullOrWhiteSpace(valueText))
        {
            return true;
        }

        string searchText = valueText!;

        foreach (PropertyInfo property in item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.GetIndexParameters().Length > 0)
            {
                continue;
            }

            try
            {
                object? value = property.GetValue(item);
                if (value is not null && MatchesMauiOperator(value, FilterOperator.Contains, searchText))
                {
                    return true;
                }
            }
            catch
            {
                // Ignore properties that cannot be read.
            }
        }

        return false;
    }

    private static bool MatchesMauiOperator(object? cellValue, FilterOperator op, object? filterValue)
    {
        string? cellText = cellValue is null ? null : cellValue.ToString();
        string filterText = filterValue is null ? string.Empty : filterValue.ToString() ?? string.Empty;

        switch (op)
        {
            case FilterOperator.Equals:
                return Equals(cellValue, filterValue);

            case FilterOperator.NotEquals:
                return !Equals(cellValue, filterValue);

            case FilterOperator.GreaterThan:
                return CompareMauiValues(cellValue, filterValue) > 0;

            case FilterOperator.LessThan:
                return CompareMauiValues(cellValue, filterValue) < 0;

            case FilterOperator.Contains:
                return !string.IsNullOrEmpty(cellText)
                    && cellText.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;

            case FilterOperator.StartsWith:
                return !string.IsNullOrEmpty(cellText)
                    && cellText.StartsWith(filterText, StringComparison.OrdinalIgnoreCase);

            default:
                return false;
        }
    }

    private static int CompareMauiValues(object? left, object? right)
    {
        if (left is null && right is null)
        {
            return 0;
        }

        if (left is null)
        {
            return -1;
        }

        if (right is null)
        {
            return 1;
        }

        if (left is IComparable comparable && left.GetType() == right.GetType())
        {
            return comparable.CompareTo(right);
        }

        return string.Compare(
            left.ToString() ?? string.Empty,
            right.ToString() ?? string.Empty,
            CultureInfo.InvariantCulture,
            CompareOptions.IgnoreCase);
    }

    #endregion
    #endregion
}
/// <summary>
/// Event data raised after the <see cref="DataGrid"/> sort state changes.
/// </summary>
public sealed class DataGridSortedEventArgs : EventArgs
{
    /// <summary>Initializes a new instance of the <see cref="DataGridSortedEventArgs"/> class.</summary>
    /// <param name="columnIndex">Zero-based sorted column index, or <c>-1</c> when sorting was cleared.</param>
    /// <param name="columnHeader">Header of the sorted column, or an empty string when sorting was cleared.</param>
    /// <param name="direction">Active sort direction, or <see langword="null"/> when sorting was cleared.</param>
    public DataGridSortedEventArgs(int columnIndex, string columnHeader, SortDirection? direction)
    {
        ColumnIndex = columnIndex;
        ColumnHeader = columnHeader;
        Direction = direction;
    }

    /// <summary>Gets the zero-based sorted column index, or <c>-1</c> when sorting was cleared.</summary>
    public int ColumnIndex { get; }

    /// <summary>Gets the header of the sorted column, or an empty string when sorting was cleared.</summary>
    public string ColumnHeader { get; }

    /// <summary>Gets the active sort direction, or <see langword="null"/> when sorting was cleared.</summary>
    public SortDirection? Direction { get; }
}

/// <summary>
/// Event data raised when the <see cref="DataGrid"/> row or cell selection changes.
/// </summary>
public sealed class DataGridSelectionChangedEventArgs : EventArgs
{
    /// <summary>Initializes a new instance of the <see cref="DataGridSelectionChangedEventArgs"/> class.</summary>
    /// <param name="selectedIndices">Zero-based selected row indices on the current page.</param>
    /// <param name="selectedItems">Selected row items on the current page.</param>
    /// <param name="selectedCells">Selected cells on the current page.</param>
    public DataGridSelectionChangedEventArgs(
        IReadOnlyList<int> selectedIndices,
        IReadOnlyList<object?> selectedItems,
        IReadOnlyList<GridCell> selectedCells)
    {
        SelectedIndices = selectedIndices;
        SelectedItems = selectedItems;
        SelectedCells = selectedCells;
    }

    /// <summary>Gets the zero-based selected row indices on the current page.</summary>
    public IReadOnlyList<int> SelectedIndices { get; }

    /// <summary>Gets the selected row items on the current page.</summary>
    public IReadOnlyList<object?> SelectedItems { get; }

    /// <summary>Gets the selected cells on the current page ordered by row and column.</summary>
    public IReadOnlyList<GridCell> SelectedCells { get; }
}

internal interface IGridBackend : IDisposable
{
    event EventHandler? Changed;

    GridLoadStatus Status { get; }

    IReadOnlyList<object?> Items { get; }

    PaginationState Pagination { get; }

    IReadOnlyList<SortDescriptor> SortDescriptors { get; }

    Task RefreshAsync();

    Task RetryAsync();

    Task SetPageAsync(int pageIndex);

    Task SetPageSizeAsync(int pageSize);

    Task ToggleSortAsync(string key);

    Task SetFilterAsync(IReadOnlyList<FilterDescriptor> filterDescriptors);
}

internal sealed class GridBackend<TItem> : IGridBackend
{
    private readonly GridDataEngine<TItem> _engine;
    private IReadOnlyList<object?> _items = [];

    public GridBackend(IGridDataProvider<TItem> provider, int pageSize)
    {
        _engine = new GridDataEngine<TItem>(provider, pageSize);
        _engine.StateChanged += OnStateChanged;
    }

    public event EventHandler? Changed;

    public GridLoadStatus Status => _engine.Status;

    public IReadOnlyList<object?> Items => _items;

    public PaginationState Pagination => _engine.Pagination;

    public IReadOnlyList<SortDescriptor> SortDescriptors => _engine.SortDescriptors;

    public Task RefreshAsync() => _engine.RefreshAsync();

    public Task RetryAsync() => _engine.RetryAsync();

    public Task SetPageAsync(int pageIndex) => _engine.SetPageAsync(pageIndex);

    public Task SetPageSizeAsync(int pageSize) => _engine.SetPageSizeAsync(pageSize);

    public Task ToggleSortAsync(string key) => _engine.ToggleSortAsync(key, multiColumn: false, resetPage: true);

    public Task SetFilterAsync(IReadOnlyList<FilterDescriptor> filterDescriptors) =>
        _engine.SetFilterAsync(filterDescriptors);

    public void Dispose()
    {
        _engine.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(object? sender, EventArgs e)
    {
        TItem[] rows = [.. _engine.Items];
        _items = Array.ConvertAll(rows, static item => (object?)item);
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
