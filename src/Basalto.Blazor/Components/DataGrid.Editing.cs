using System.Globalization;
using Basalto.Core.Data;
using Basalto.Core.Selection;
using Basalto.Core.Validation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

public partial class DataGrid<TItem>
{
    private readonly Dictionary<GridCell, IReadOnlyList<ValidationError>> _cellErrors = [];
    private readonly string _validationRegionId =
        "bsl-datagrid-validation-" + Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);

    private GridCell? _activeEditCell;
    private GridColumn<TItem>? _activeEditColumn;
    private DataGridCellEditContext<TItem, object?>? _activeEditContext;
    private string _editText = string.Empty;
    private bool _editBool;
    private GridCell? _lastErrorCell;
    private bool _focusEditor;
    private ElementReference _editInputElement;

    private bool IsEditing => _activeEditCell is not null;

    private bool HasValidationAlert =>
        _lastErrorCell is GridCell cell
        && _cellErrors.TryGetValue(cell, out IReadOnlyList<ValidationError>? errors)
        && errors.Count > 0;

    private string ValidationAlertText => HasValidationAlert
        ? string.Join(" ", _cellErrors[_lastErrorCell!.Value].Select(error => error.Message))
        : string.Empty;

    private string ValidationRegionId => _validationRegionId;

    private bool IsEditingCell(GridCell cell) => _activeEditCell == cell;

    private bool HasCellError(GridCell cell) => _cellErrors.ContainsKey(cell);

    private string? CellAriaInvalid(GridCell cell) => HasCellError(cell) ? "true" : null;

    private string? CellAriaDescribedBy(GridCell cell) =>
        HasCellError(cell) && _lastErrorCell == cell ? _validationRegionId : null;

    private string? CellErrorTitle(GridCell cell) =>
        _cellErrors.TryGetValue(cell, out IReadOnlyList<ValidationError>? errors) && errors.Count > 0
            ? string.Join(" ", errors.Select(error => error.Message))
            : null;

    private string InputType(GridColumn<TItem> column) => column.EditorKind switch
    {
        GridEditorKind.Number => "number",
        GridEditorKind.Date => "date",
        _ => "text",
    };

    private string? InputStep(GridColumn<TItem> column) =>
        column.EditorKind == GridEditorKind.Number ? "any" : null;

    /// <summary>
    /// Enters edit mode for a cell when <see cref="EditMode"/> is <see cref="GridEditMode.Cell"/>.
    /// </summary>
    /// <param name="rowIndex">Zero-based row index in the current page.</param>
    /// <param name="columnIndex">Zero-based column index.</param>
    /// <returns>A task that completes when the edit has started and callbacks have run.</returns>
    /// <exception cref="InvalidOperationException">Thrown when editing is disabled or the column is not editable.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the row or column index is out of range.</exception>
    public async Task BeginEditAsync(int rowIndex, int columnIndex)
    {
        if (_disposed)
        {
            return;
        }

        if (EditMode != GridEditMode.Cell)
        {
            throw new InvalidOperationException("Cell editing requires EditMode to be GridEditMode.Cell.");
        }

        if (rowIndex < 0 || rowIndex >= _items.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(rowIndex), rowIndex, "Row index is out of range.");
        }

        if (columnIndex < 0 || columnIndex >= _columns.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(columnIndex), columnIndex, "Column index is out of range.");
        }

        GridColumn<TItem> column = _columns[columnIndex];
        if (!column.Editable)
        {
            throw new InvalidOperationException($"Column '{column.Key}' is not editable.");
        }

        var target = new GridCell(rowIndex, columnIndex);
        if (_activeEditCell is GridCell active)
        {
            if (active == target)
            {
                return;
            }

            if (!await EndCurrentEditForCellChangeAsync())
            {
                return;
            }
        }

        if (_disposed || rowIndex >= _items.Count || columnIndex >= _columns.Count)
        {
            return;
        }

        TItem item = _items[rowIndex];
        object? currentValue = column.EditValueSelector!(item);
        var context = new DataGridCellEditContext<TItem, object?>
        {
            RowIndex = rowIndex,
            ColumnIndex = columnIndex,
            ColumnKey = column.Key,
            CurrentItem = item,
            CurrentValue = currentValue,
            ProposedValue = currentValue,
            State = CellEditState.Editing,
            Errors = [],
        };

        _activeEditCell = target;
        _activeEditColumn = column;
        _activeEditContext = context;
        _editBool = currentValue switch
        {
            bool flag => flag,
            string text when bool.TryParse(text, out bool parsed) => parsed,
            _ => false,
        };
        _editText = column.EditorKind == GridEditorKind.CheckBox
            ? string.Empty
            : FormatEditValue(column, currentValue);
        ClearCellError(target);
        _focusEditor = true;
        _pendingFocusCell = null;

        GridSelectionChange before = BuildSelectionChange();
        ApplySelectionCore(target, SelectionIntent.Replace);
        GridSelectionChange after = BuildSelectionChange();
        if (!SelectionEquals(before, after))
        {
            await SelectionChanged.InvokeAsync(after);
        }

        await CellEditRequested.InvokeAsync(new DataGridCellEditRequestedEventArgs<TItem>
        {
            RowIndex = rowIndex,
            ColumnIndex = columnIndex,
            ColumnKey = column.Key,
            CurrentValue = currentValue,
        });

        StateHasChanged();
    }

    /// <summary>
    /// Validates and commits the active edit. When validation fails the edit ends in
    /// <see cref="CellEditState.Error"/> and the error is exposed on the cell and an alert region.
    /// </summary>
    /// <returns>A task that completes when the edit has been committed, failed validation or stayed editing
    /// because <see cref="CellEditEnding"/> requested cancellation.</returns>
    public async Task CommitEditAsync()
    {
        if (_disposed
            || _activeEditCell is not GridCell cell
            || _activeEditColumn is not GridColumn<TItem> column
            || _activeEditContext is not { } context)
        {
            return;
        }

        _focusEditor = false;

        object? proposed;
        List<ValidationError> errors = [];
        if (!TryBuildProposedValue(column, context, out proposed, out string? parseError))
        {
            errors.Add(new ValidationError(column.Key, parseError ?? $"Value is not valid for column '{column.Key}'."));
        }
        else if (column.EditValidator is not null)
        {
            IReadOnlyList<string>? messages = column.EditValidator(proposed);
            if (messages is not null)
            {
                foreach (string message in messages)
                {
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        errors.Add(new ValidationError(column.Key, message));
                    }
                }
            }
        }

        if (errors.Count > 0)
        {
            await CompleteEditWithValidationErrorAsync(cell, context, proposed, errors);
            return;
        }

        var candidate = new DataGridCellEditContext<TItem, object?>
        {
            RowIndex = context.RowIndex,
            ColumnIndex = context.ColumnIndex,
            ColumnKey = context.ColumnKey,
            CurrentItem = context.CurrentItem,
            CurrentValue = context.CurrentValue,
            ProposedValue = proposed,
            State = CellEditState.Editing,
            Errors = [],
        };
        var endingArgs = new DataGridCellEditEndingEventArgs<TItem, object?>
        {
            Context = candidate,
        };
        await CellEditEnding.InvokeAsync(endingArgs);
        if (_disposed)
        {
            return;
        }

        if (endingArgs.Cancel)
        {
            _activeEditContext = candidate;
            _focusEditor = true;
            StateHasChanged();
            return;
        }

        object? finalValue = endingArgs.Context.ProposedValue;
        column.EditValueSetter?.Invoke(context.CurrentItem, finalValue);

        ClearActiveEditState();
        ClearCellError(cell);
        _pendingFocusCell = cell;

        var committed = new DataGridCellEditContext<TItem, object?>
        {
            RowIndex = context.RowIndex,
            ColumnIndex = context.ColumnIndex,
            ColumnKey = context.ColumnKey,
            CurrentItem = context.CurrentItem,
            CurrentValue = finalValue,
            ProposedValue = finalValue,
            State = CellEditState.Committed,
            Errors = [],
        };
        await CellEditEnded.InvokeAsync(new DataGridCellEditEndedEventArgs<TItem, object?>
        {
            Context = committed,
            Committed = true,
        });
        StateHasChanged();
    }

    /// <summary>
    /// Cancels the active edit, discarding the proposed value.
    /// </summary>
    /// <returns>A task that completes when the edit has been cancelled and callbacks have run.</returns>
    public async Task CancelEditAsync()
    {
        if (_disposed
            || _activeEditCell is not GridCell cell
            || _activeEditColumn is null
            || _activeEditContext is not { } context)
        {
            return;
        }

        ClearActiveEditState();
        ClearCellError(cell);
        _pendingFocusCell = cell;

        var cancelled = new DataGridCellEditContext<TItem, object?>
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
        await CellEditEnded.InvokeAsync(new DataGridCellEditEndedEventArgs<TItem, object?>
        {
            Context = cancelled,
            Committed = false,
        });
        StateHasChanged();
    }

    private async Task CompleteEditWithValidationErrorAsync(
        GridCell cell,
        DataGridCellEditContext<TItem, object?> context,
        object? proposed,
        IReadOnlyList<ValidationError> errors)
    {
        ClearActiveEditState();
        _cellErrors[cell] = errors;
        _lastErrorCell = cell;
        _pendingFocusCell = cell;

        var errorContext = new DataGridCellEditContext<TItem, object?>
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
        await CellEditEnded.InvokeAsync(new DataGridCellEditEndedEventArgs<TItem, object?>
        {
            Context = errorContext,
            Committed = false,
        });
        StateHasChanged();
    }

    private async Task<bool> EndCurrentEditForCellChangeAsync()
    {
        if (!IsEditing)
        {
            return true;
        }

        if (AutoCommitOnFocusLost)
        {
            await CommitEditAsync();
        }
        else
        {
            await CancelEditAsync();
        }

        return !IsEditing;
    }

    private void ClearActiveEditState()
    {
        _activeEditCell = null;
        _activeEditColumn = null;
        _activeEditContext = null;
        _editText = string.Empty;
        _editBool = false;
        _focusEditor = false;
    }

    private void ClearCellError(GridCell cell)
    {
        _cellErrors.Remove(cell);
        if (_lastErrorCell == cell)
        {
            _lastErrorCell = null;
            foreach (GridCell remaining in _cellErrors.Keys)
            {
                _lastErrorCell = remaining;
                break;
            }
        }
    }

    private void DiscardEditingState()
    {
        ClearActiveEditState();
        _cellErrors.Clear();
        _lastErrorCell = null;
    }

    private async Task DiscardEditingAsync()
    {
        if (_activeEditCell is GridCell cell
            && _activeEditColumn is not null
            && _activeEditContext is { } context)
        {
            ClearActiveEditState();
            var cancelled = new DataGridCellEditContext<TItem, object?>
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
            await CellEditEnded.InvokeAsync(new DataGridCellEditEndedEventArgs<TItem, object?>
            {
                Context = cancelled,
                Committed = false,
            });
            _pendingFocusCell = cell;
        }

        _cellErrors.Clear();
        _lastErrorCell = null;
    }

    private bool TryBuildProposedValue(
        GridColumn<TItem> column,
        DataGridCellEditContext<TItem, object?> context,
        out object? proposed,
        out string? error)
    {
        if (column.EditorKind == GridEditorKind.CheckBox)
        {
            proposed = _editBool;
            error = null;
            return true;
        }

        string text = _editText;
        if (column.EditValueParser is not null)
        {
            try
            {
                proposed = column.EditValueParser(text);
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

        Type targetType = column.EditValueType
            ?? context.CurrentValue?.GetType()
            ?? column.EditorKind switch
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
        error = $"Value '{text}' is not valid for column '{column.Key}'.";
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

        if (effectiveType == typeof(DateTimeOffset))
        {
            if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset dateTimeOffset)
                || DateTimeOffset.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out dateTimeOffset))
            {
                value = dateTimeOffset;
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

        if (effectiveType == typeof(char))
        {
            if (text.Length == 1)
            {
                value = text[0];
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

    private static string FormatEditValue(GridColumn<TItem> column, object? value)
    {
        if (column.EditValueFormatter is not null)
        {
            return column.EditValueFormatter(value) ?? string.Empty;
        }

        if (value is null)
        {
            return string.Empty;
        }

        if (column.EditorKind == GridEditorKind.Date)
        {
            return value switch
            {
                DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DateTime dateTime => dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DateTimeOffset dateTimeOffset => dateTimeOffset.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty,
            };
        }

        return value is IFormattable formattable
            ? formattable.ToString(null, CultureInfo.InvariantCulture)
            : value.ToString() ?? string.Empty;
    }

    private Task HandleCellDoubleClickAsync(GridCell cell)
    {
        if (_disposed || IsEditingCell(cell) || !CanEditCell(cell))
        {
            return Task.CompletedTask;
        }

        return BeginEditAsync(cell.Row, cell.Column);
    }

    private bool CanEditCell(GridCell cell) =>
        EditMode == GridEditMode.Cell
        && cell.Row >= 0 && cell.Row < _items.Count
        && cell.Column >= 0 && cell.Column < _columns.Count
        && _columns[cell.Column].Editable;

    private void HandleEditorTextInput(ChangeEventArgs args)
    {
        if (!IsEditing)
        {
            return;
        }

        _editText = args.Value?.ToString() ?? string.Empty;
    }

    private async Task HandleEditorBoolChangedAsync(ChangeEventArgs args)
    {
        if (!IsEditing)
        {
            return;
        }

        _editBool = args.Value is bool flag
            ? flag
            : string.Equals(args.Value?.ToString(), "true", StringComparison.OrdinalIgnoreCase);
        await CommitEditAsync();
    }

    private async Task HandleEditorKeyDownAsync(KeyboardEventArgs args)
    {
        if (!IsEditing)
        {
            return;
        }

        if (string.Equals(args.Key, "Escape", StringComparison.Ordinal))
        {
            await CancelEditAsync();
            return;
        }

        bool multiline = _activeEditColumn?.EditorKind == GridEditorKind.Multiline;
        bool commit = string.Equals(args.Key, "Enter", StringComparison.Ordinal)
            && (!multiline || args.CtrlKey || args.MetaKey);
        if (commit)
        {
            await CommitEditAsync();
        }
    }

    private async Task HandleEditorBlurAsync(FocusEventArgs args)
    {
        if (_disposed || !IsEditing || !AutoCommitOnFocusLost)
        {
            return;
        }

        await CommitEditAsync();
    }
}
