using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Basalto.Core.Data;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Metadata for editing a single column in <see cref="DataGrid"/>.
/// </summary>
public sealed class GridColumnEditMetadata
{
    /// <summary>Gets whether cells of this column can be edited.</summary>
    public bool Editable { get; init; }

    /// <summary>Gets the editor kind for this column.</summary>
    public GridEditorKind EditorKind { get; init; } = GridEditorKind.Text;

    /// <summary>Gets the selector that returns the current value of a cell when editing starts.</summary>
    public Func<object, object?>? EditValueSelector { get; init; }

    /// <summary>Gets the optional setter invoked when an edit is committed.</summary>
    public Action<object, object?>? EditValueSetter { get; init; }

    /// <summary>Gets an optional explicit target type used by the default text parser.</summary>
    public Type? EditValueType { get; init; }

    /// <summary>Gets an optional formatter used to convert the current value to editor text.</summary>
    public Func<object?, string?>? EditValueFormatter { get; init; }

    /// <summary>Gets an optional parser that converts editor text to the column value type.</summary>
    public Func<string?, object?>? EditValueParser { get; init; }

    /// <summary>Gets an optional validator that receives the proposed value and returns error messages.</summary>
    public Func<object?, IReadOnlyList<string>>? EditValidator { get; init; }
}

/// <summary>
/// A data grid with pagination, sorting, selection and optional in-place cell editing.
/// </summary>
[TemplatePart(Name = "PART_DataGrid", Type = typeof(DataGrid))]
public class DataGrid : System.Windows.Controls.DataGrid
{
    private readonly Dictionary<int, GridColumnEditMetadata> _columnMetadata = [];
    private readonly Dictionary<(int Row, int Column), IReadOnlyList<Basalto.Core.Validation.ValidationError>> _cellErrors = [];
    private int _editingRow = -1;
    private int _editingColumn = -1;
    private object? _editingProposedValue;
    private string _editingText = string.Empty;
    private bool _editingBool;
    private FrameworkElement? _activeEditor;
    private bool _suppressCellEditEnding;

    static DataGrid()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DataGrid), new FrameworkPropertyMetadata(typeof(DataGrid)));
    }

    /// <summary>Initializes a new instance of the <see cref="DataGrid"/> class.</summary>
    public DataGrid()
    {
        BeginningEdit += OnBeginningEdit;
        PreparingCellForEdit += OnPreparingCellForEdit;
        CellEditEnding += OnCellEditEnding;
    }
    /// <summary>Gets or sets the page size.</summary>
    public int PageSize
    {
        get => (int)GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    /// <summary>Identifies the <see cref="PageSize"/> dependency property.</summary>
    public static readonly DependencyProperty PageSizeProperty =
        DependencyProperty.Register(nameof(PageSize), typeof(int), typeof(DataGrid),
            new FrameworkPropertyMetadata(25, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the current page index (zero-based).</summary>
    public int CurrentPage
    {
        get => (int)GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }

    /// <summary>Identifies the <see cref="CurrentPage"/> dependency property.</summary>
    public static readonly DependencyProperty CurrentPageProperty =
        DependencyProperty.Register(nameof(CurrentPage), typeof(int), typeof(DataGrid),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsRender, OnCurrentPageChanged));

    private static void OnCurrentPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DataGrid grid)
        {
            grid.RefreshPagination();
        }
    }

    /// <summary>Gets or sets the total count of items (for pagination).</summary>
    public int? TotalCount
    {
        get => (int?)GetValue(TotalCountProperty);
        set => SetValue(TotalCountProperty, value);
    }

    /// <summary>Identifies the <see cref="TotalCount"/> dependency property.</summary>
    public static readonly DependencyProperty TotalCountProperty =
        DependencyProperty.Register(nameof(TotalCount), typeof(int?), typeof(DataGrid),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the accessible label for the grid.</summary>
    public string? AriaLabel
    {
        get => (string?)GetValue(AriaLabelProperty);
        set => SetValue(AriaLabelProperty, value);
    }

    /// <summary>Identifies the <see cref="AriaLabel"/> dependency property.</summary>
    public static readonly DependencyProperty AriaLabelProperty =
        DependencyProperty.Register(nameof(AriaLabel), typeof(string), typeof(DataGrid),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    #region Editing properties

    /// <summary>Gets or sets the editing mode. <see cref="GridEditMode.None"/> keeps the grid read-only;
    /// <see cref="GridEditMode.Cell"/> allows editing one cell at a time.</summary>
    public GridEditMode EditMode
    {
        get => (GridEditMode)GetValue(EditModeProperty);
        set => SetValue(EditModeProperty, value);
    }

    /// <summary>Identifies the <see cref="EditMode"/> dependency property.</summary>
    public static readonly DependencyProperty EditModeProperty =
        DependencyProperty.Register(nameof(EditMode), typeof(GridEditMode), typeof(DataGrid),
            new FrameworkPropertyMetadata(GridEditMode.None, OnEditModeChanged));

    private static void OnEditModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DataGrid grid)
        {
            grid.IsReadOnly = grid.EditMode == GridEditMode.None;
            if (grid.EditMode == GridEditMode.None)
            {
                grid.CloseNativeEditQuietly();
                grid.DiscardEditingState();
            }
        }
    }

    /// <summary>Gets or sets whether to auto-commit when focus is lost or another cell is activated.</summary>
    public bool AutoCommitOnFocusLost
    {
        get => (bool)GetValue(AutoCommitOnFocusLostProperty);
        set => SetValue(AutoCommitOnFocusLostProperty, value);
    }

    /// <summary>Identifies the <see cref="AutoCommitOnFocusLost"/> dependency property.</summary>
    public static readonly DependencyProperty AutoCommitOnFocusLostProperty =
        DependencyProperty.Register(nameof(AutoCommitOnFocusLost), typeof(bool), typeof(DataGrid),
            new FrameworkPropertyMetadata(true));

    /// <summary>Gets or sets the active column/global filter descriptors.</summary>
    public IReadOnlyList<FilterDescriptor> FilterDescriptors
    {
        get => _filterDescriptors;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _filterDescriptors = value;
            ApplyFilters();
            FilterDescriptorsChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private IReadOnlyList<FilterDescriptor> _filterDescriptors = [];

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
                CurrentItem = Items[_editingRow],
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

    /// <summary>Raised when editing starts for a cell, before the editor is shown.</summary>
    public event EventHandler<DataGridCellEditRequestedEventArgs<object>>? CellEditRequested;

    /// <summary>Raised before a valid edit is committed. Set <see cref="DataGridCellEditEndingEventArgs{TItem, TValue}.Cancel"/>
    /// to stop the commit and keep the editor open.</summary>
    public event EventHandler<DataGridCellEditEndingEventArgs<object, object?>>? CellEditCommitting;

    /// <summary>Raised when editing ends: committed, cancelled or validation error.</summary>
    public event EventHandler<DataGridCellEditEndedEventArgs<object, object?>>? CellEditEnded;

    #endregion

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

        if (rowIndex < 0 || rowIndex >= Items.Count)
        {
            return false;
        }

        if (columnIndex < 0 || columnIndex >= Columns.Count)
        {
            return false;
        }

        return _columnMetadata.TryGetValue(columnIndex, out var metadata) && metadata.Editable;
    }

    /// <summary>Starts editing the cell at the given position.</summary>
    /// <exception cref="InvalidOperationException">Thrown when editing is disabled or the column is not editable.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the row or column index is out of range.</exception>
    public async System.Threading.Tasks.Task BeginEditAsync(int rowIndex, int columnIndex)
    {
        if (EditMode != GridEditMode.Cell)
        {
            throw new InvalidOperationException("Cell editing requires EditMode to be GridEditMode.Cell.");
        }

        if (rowIndex < 0 || rowIndex >= Items.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(rowIndex), rowIndex, "Row index is out of range.");
        }

        if (columnIndex < 0 || columnIndex >= Columns.Count)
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

        var item = Items[rowIndex];
        object? currentValue = GetCurrentValue(rowIndex, columnIndex);

        _editingRow = rowIndex;
        _editingColumn = columnIndex;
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

        // Ask the native WPF grid to enter edit mode for the current cell.
        CurrentCell = new DataGridCellInfo(item, Columns[columnIndex]);
        base.BeginEdit();
    }

    /// <summary>Validates and commits the active edit.</summary>
    public async System.Threading.Tasks.Task CommitEditAsync()
    {
        if (_editingRow < 0 || _editingColumn < 0)
        {
            return;
        }

        if (!_columnMetadata.ContainsKey(_editingColumn))
        {
            return;
        }

        CapturePendingValue();
        bool hadNativeEditor = _activeEditor is not null;
        EditCompletion completion = CompleteEditCore();
        if (completion != EditCompletion.KeepEditing && hadNativeEditor)
        {
            CloseNativeEditQuietly();
        }
    }

    /// <summary>Cancels the active edit, discarding the proposed value.</summary>
    public async System.Threading.Tasks.Task CancelEditAsync()
    {
        CancelEditCore(closeNative: true);
    }

    private void CancelEditCore(bool closeNative)
    {
        if (_editingRow < 0 || _editingColumn < 0)
        {
            return;
        }

        var context = BuildEditContext();
        bool hadNativeEditor = closeNative && _activeEditor is not null;
        ClearActiveEditState();
        ClearCellError(context.RowIndex, context.ColumnIndex);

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

        if (hadNativeEditor)
        {
            CloseNativeEditQuietly();
        }
    }

    private EditCompletion CompleteEditCore()
    {
        if (_editingRow < 0 || _editingColumn < 0)
        {
            return EditCompletion.KeepEditing;
        }

        if (!_columnMetadata.TryGetValue(_editingColumn, out var metadata))
        {
            return EditCompletion.KeepEditing;
        }

        var context = BuildEditContext();
        object? proposed;
        List<Basalto.Core.Validation.ValidationError> errors = [];

        if (!TryBuildProposedValue(metadata, context, out proposed, out string? parseError))
        {
            errors.Add(new Basalto.Core.Validation.ValidationError(GetColumnKey(_editingColumn), parseError ?? $"Value is not valid for column '{GetColumnKey(_editingColumn)}'."));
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
                        errors.Add(new Basalto.Core.Validation.ValidationError(GetColumnKey(_editingColumn), message));
                    }
                }
            }
        }

        if (errors.Count > 0)
        {
            CompleteEditWithValidationError(context, proposed, errors);
            return EditCompletion.Error;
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
            return EditCompletion.KeepEditing;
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

        return EditCompletion.Committed;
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

    #region Native WPF edit event handlers

    private void OnBeginningEdit(object? sender, DataGridBeginningEditEventArgs e)
    {
        if (EditMode != GridEditMode.Cell)
        {
            e.Cancel = true;
            return;
        }

        int rowIndex = Items.IndexOf(e.Row.Item);
        int columnIndex = Columns.IndexOf(e.Column);

        if (!CanEditCell(rowIndex, columnIndex))
        {
            e.Cancel = true;
            return;
        }

        // If a programmatic edit started via BeginEditAsync, the state is already set.
        // Otherwise, initialize editing state for a user-initiated edit (double-click, F2, etc.).
        if (_editingRow != rowIndex || _editingColumn != columnIndex)
        {
            var metadata = _columnMetadata[columnIndex];
            object? currentValue = GetCurrentValue(rowIndex, columnIndex);

            _editingRow = rowIndex;
            _editingColumn = columnIndex;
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
        }
    }

    private void OnPreparingCellForEdit(object? sender, DataGridPreparingCellForEditEventArgs e)
    {
        if (EditMode != GridEditMode.Cell || !IsEditing)
        {
            return;
        }

        int rowIndex = Items.IndexOf(e.Row.Item);
        int columnIndex = Columns.IndexOf(e.Column);
        if (rowIndex != _editingRow || columnIndex != _editingColumn)
        {
            return;
        }

        _activeEditor = e.EditingElement;
        if (e.EditingElement is TextBox textBox)
        {
            textBox.Text = _editingText;
        }
        else if (e.EditingElement is CheckBox checkBox)
        {
            checkBox.IsChecked = _editingBool;
        }
    }

    private void OnCellEditEnding(object? sender, DataGridCellEditEndingEventArgs e)
    {
        if (_suppressCellEditEnding || EditMode != GridEditMode.Cell || !IsEditing)
        {
            return;
        }

        CaptureEditorValue(e.EditingElement);

        if (e.EditAction == DataGridEditAction.Cancel)
        {
            CancelEditCore(closeNative: false);
            return;
        }

        EditCompletion completion = CompleteEditCore();
        if (completion == EditCompletion.KeepEditing)
        {
            e.Cancel = true;
            return;
        }

        e.Cancel = true;
        Dispatcher.BeginInvoke(new Action(CloseNativeEditQuietly));
    }

    private void CloseNativeEditQuietly()
    {
        _activeEditor = null;
        if (_suppressCellEditEnding)
        {
            return;
        }

        _suppressCellEditEnding = true;
        try
        {
            base.CancelEdit();
        }
        finally
        {
            _suppressCellEditEnding = false;
        }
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

    private IReadOnlyList<Basalto.Core.Validation.ValidationError> GetCellErrors(int row, int col) =>
        _cellErrors.TryGetValue((row, col), out var errors) ? errors : [];

    private string GetColumnKey(int columnIndex)
    {
        if (columnIndex >= 0 && columnIndex < Columns.Count)
        {
            var header = Columns[columnIndex].Header;
            return header?.ToString() ?? columnIndex.ToString(CultureInfo.InvariantCulture);
        }
        return columnIndex.ToString(CultureInfo.InvariantCulture);
    }

    private object? GetCurrentValue(int rowIndex, int columnIndex)
    {
        var item = Items[rowIndex];
        if (item is null)
        {
            return null;
        }

        if (_columnMetadata.TryGetValue(columnIndex, out var metadata) && metadata.EditValueSelector is not null)
        {
            return metadata.EditValueSelector(item);
        }

        // Fallback: use reflection against the column header as property name
        var columnKey = GetColumnKey(columnIndex);
        var property = item.GetType().GetProperty(columnKey, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        return property is null ? null : property.GetValue(item);
    }

    private void SetCurrentValue(object? item, int rowIndex, int columnIndex, object? value)
    {
        if (_columnMetadata.TryGetValue(columnIndex, out var metadata) && metadata.EditValueSetter is not null)
        {
            if (item is not null)
            {
                metadata.EditValueSetter(item, value);
            }
            return;
        }

        if (item is null)
        {
            return;
        }

        var property = item.GetType().GetProperty(GetColumnKey(columnIndex), BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (property?.CanWrite == true)
        {
            property.SetValue(item, value);
        }
    }

    private void CapturePendingValue()
    {
        if (_activeEditor is not null)
        {
            CaptureEditorValue(_activeEditor);
        }
    }

    private void CaptureEditorValue(FrameworkElement? editor)
    {
        switch (editor)
        {
            case TextBox textBox:
                _editingText = textBox.Text ?? string.Empty;
                break;
            case CheckBox checkBox:
                _editingBool = checkBox.IsChecked == true;
                break;
        }
    }

    private DataGridCell? FindCell(int rowIndex, int columnIndex)
    {
        if (rowIndex < 0 || rowIndex >= Items.Count || columnIndex < 0 || columnIndex >= Columns.Count)
        {
            return null;
        }

        if (ItemContainerGenerator.ContainerFromIndex(rowIndex) is not DataGridRow row)
        {
            return null;
        }

        return FindCellVisual(row, Columns[columnIndex]);
    }

    private static DataGridCell? FindCellVisual(DependencyObject parent, DataGridColumn column)
    {
        int count = VisualTreeHelper.GetChildrenCount(parent);
        for (int i = 0; i < count; i++)
        {
            if (VisualTreeHelper.GetChild(parent, i) is not DependencyObject child)
            {
                continue;
            }

            if (child is DataGridCell cell && ReferenceEquals(cell.Column, column))
            {
                return cell;
            }

            DataGridCell? nested = FindCellVisual(child, column);
            if (nested is not null)
            {
                return nested;
            }
        }

        return null;
    }

    private void ApplyCellErrorVisual(int row, int column, IReadOnlyList<Basalto.Core.Validation.ValidationError> errors)
    {
        DataGridCell? cell = FindCell(row, column);
        if (cell is null)
        {
            return;
        }

        if (TryFindResource("BasaltoBrushGridCellErrorBorder") is Brush brush)
        {
            cell.BorderBrush = brush;
            cell.BorderThickness = new Thickness(1);
        }

        cell.ToolTip = string.Join(Environment.NewLine, errors.Select(static error => error.Message));
    }

    private void ClearCellErrorVisual(int row, int column)
    {
        DataGridCell? cell = FindCell(row, column);
        if (cell is null)
        {
            return;
        }

        cell.ClearValue(BorderBrushProperty);
        cell.ClearValue(BorderThicknessProperty);
        cell.ClearValue(ToolTipProperty);
    }

    private DataGridCellEditContext<object, object?> BuildEditContext()
    {
        var item = Items[_editingRow];
        return new DataGridCellEditContext<object, object?>
        {
            RowIndex = _editingRow,
            ColumnIndex = _editingColumn,
            ColumnKey = GetColumnKey(_editingColumn),
            CurrentItem = item,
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

    private static string FormatValue(object? value)
    {
        if (value is null)
        {
            return string.Empty;
        }
        return value is IFormattable formattable
            ? formattable.ToString(null, CultureInfo.InvariantCulture)
            : value.ToString() ?? string.Empty;
    }

    private bool EndCurrentEditForCellChange()
    {
        if (!IsEditing)
        {
            return true;
        }

        if (AutoCommitOnFocusLost)
        {
            CommitEditAsync().Wait();
        }
        else
        {
            CancelEditAsync().Wait();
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
        _activeEditor = null;
    }

    private void ClearCellError(int row, int col)
    {
        if (_cellErrors.Remove((row, col)))
        {
            ClearCellErrorVisual(row, col);
        }
    }

    private void CompleteEditWithValidationError(
        DataGridCellEditContext<object, object?> context,
        object? proposed,
        IReadOnlyList<Basalto.Core.Validation.ValidationError> errors)
    {
        int row = _editingRow;
        int column = _editingColumn;
        ClearActiveEditState();
        _cellErrors[(row, column)] = errors;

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
        ApplyCellErrorVisual(row, column, errors);
        CellEditEnded?.Invoke(this, new DataGridCellEditEndedEventArgs<object, object?>
        {
            Context = errorContext,
            Committed = false,
        });
    }

    private void DiscardEditingState()
    {
        ClearActiveEditState();
        if (_cellErrors.Count == 0)
        {
            return;
        }

        (int Row, int Column)[] cells = [.. _cellErrors.Keys];
        _cellErrors.Clear();
        foreach ((int row, int column) in cells)
        {
            ClearCellErrorVisual(row, column);
        }
    }

    private enum EditCompletion
    {
        KeepEditing,
        Committed,
        Error,
    }

    #endregion

    private void RefreshPagination()
    {
        // TODO: Implement pagination logic
    }

    #region Filtering

    private void ApplyFilters()
    {
        if (ItemsSource is null)
        {
            return;
        }

        dynamic? view = System.Windows.Data.CollectionViewSource.GetDefaultView(ItemsSource);
        if (view is null)
        {
            return;
        }

        if (_filterDescriptors.Count == 0)
        {
            view.Filter = null;
            return;
        }

        view.Filter = new Predicate<object>(item => WpfMatchesAllFilters(item, _filterDescriptors));
    }

    private static bool WpfMatchesAllFilters(object item, IReadOnlyList<FilterDescriptor> filters)
    {
        if (item is null)
        {
            return false;
        }

        foreach (FilterDescriptor filter in filters)
        {
            if (!WpfMatchesFilter(item, filter))
            {
                return false;
            }
        }
        return true;
    }

    private static bool WpfMatchesFilter(object item, FilterDescriptor filter)
    {
        if (filter.IsGlobal)
        {
            return WpfMatchesGlobalFilter(item, filter);
        }

        var property = item.GetType().GetProperty(filter.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (property is null)
        {
            return false;
        }

        object? cellValue = property.GetValue(item);
        return WpfMatchesOperator(cellValue, filter.Operator, filter.Value);
    }

    private static bool WpfMatchesGlobalFilter(object item, FilterDescriptor filter)
    {
        if (filter.Value is null)
        {
            return true;
        }

        string? valueText = filter.Value.ToString();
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
                if (value is not null && WpfMatchesOperator(value, FilterOperator.Contains, searchText))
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

    private static bool WpfMatchesOperator(object? cellValue, FilterOperator op, object? filterValue)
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
                return WpfCompareValues(cellValue, filterValue) > 0;

            case FilterOperator.LessThan:
                return WpfCompareValues(cellValue, filterValue) < 0;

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

    private static int WpfCompareValues(object? left, object? right)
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
}
