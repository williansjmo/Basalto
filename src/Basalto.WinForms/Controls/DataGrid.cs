using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Basalto.Core.Data;
using Basalto.Core.Validation;

namespace Basalto.WinForms.Controls;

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
[ToolboxItem(true)]
[Description("A data grid with pagination, sorting, selection and optional cell editing.")]
public class DataGrid : DataGridView
{
    private const int PagerHeight = 44;
    private const int PagerButtonSize = 28;

    private readonly Dictionary<int, GridColumnEditMetadata> _columnMetadata = [];
    private readonly Dictionary<(int Row, int Column), IReadOnlyList<ValidationError>> _cellErrors = [];
    private int _editingRow = -1;
    private int _editingColumn = -1;
    private object? _editingProposedValue;
    private string _editingText = string.Empty;
    private bool _editingBool;
    private bool _closingNativeEdit;
    private GridEditMode editMode = GridEditMode.None;

    private int pageSize = 25;
    private int currentPage;
    private int? totalCount;

    /// <summary>Initializes a new instance of the <see cref="DataGrid"/> class.</summary>
    public DataGrid()
    {
        ReadOnly = true;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToOrderColumns = false;
        AllowUserToResizeColumns = true;
        AllowUserToResizeRows = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        MultiSelect = false;
        AutoGenerateColumns = true;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        BorderStyle = BorderStyle.None;
        BackgroundColor = BasaltoTheme.SurfaceRaised;
        GridColor = BasaltoTheme.BorderHairline;
        RowTemplate.Height = 36;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersHeight = 44;
        ColumnHeadersDefaultCellStyle.BackColor = BasaltoTheme.SurfaceRaised;
        ColumnHeadersDefaultCellStyle.ForeColor = BasaltoTheme.OnSurfaceSecondary;
        ColumnHeadersDefaultCellStyle.SelectionBackColor = BasaltoTheme.SurfaceRaised;
        ColumnHeadersDefaultCellStyle.SelectionForeColor = BasaltoTheme.OnSurfaceSecondary;
        ColumnHeadersDefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
        ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        DefaultCellStyle.BackColor = BasaltoTheme.SurfaceRaised;
        DefaultCellStyle.ForeColor = BasaltoTheme.OnSurfacePrimary;
        DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        DefaultCellStyle.SelectionBackColor = BasaltoTheme.SelectionContainer;
        DefaultCellStyle.SelectionForeColor = BasaltoTheme.SelectionOnContainer;
        EnableHeadersVisualStyles = false;
        RowHeadersVisible = false;

        CellBeginEdit += OnCellBeginEdit;
        CellEndEdit += OnCellEndEdit;
        CellValidating += OnCellValidating;
        EditingControlShowing += OnEditingControlShowing;
        Leave += OnGridLeave;
        RowPostPaint += OnRowPostPaint;
    }

    /// <summary>Gets or sets the page size.</summary>
    [Description("Gets or sets the page size.")]
    [DefaultValue(25)]
    public int PageSize
    {
        get => pageSize;
        set
        {
            if (pageSize != value && value > 0)
            {
                pageSize = value;
                CurrentPage = Math.Min(currentPage, Math.Max(0, PageCount - 1));
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the current page index (zero-based).</summary>
    [Description("Gets or sets the current page index (zero-based).")]
    [DefaultValue(0)]
    public int CurrentPage
    {
        get => currentPage;
        set
        {
            if (currentPage != value && value >= 0)
            {
                currentPage = value;
                PageChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }
    }

    /// <summary>Gets the total number of pages for the current total count and page size.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int PageCount
    {
        get
        {
            int total = GetTotalCount();
            return Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        }
    }

    /// <summary>Gets or sets the total count of items (for pagination).</summary>
    [Description("Gets or sets the total count of items (for pagination).")]
    [DefaultValue(null)]
    public int? TotalCount
    {
        get => totalCount;
        set
        {
            if (totalCount != value)
            {
                totalCount = value;
                Invalidate();
            }
        }
    }

    /// <summary>Raised when the current page changes from the built-in pager.</summary>
    public event EventHandler? PageChanged;

    private int GetTotalCount() => totalCount ?? Rows.Count;

    private bool IsPagerVisible() => totalCount.HasValue || PageCount > 1;

    private Rectangle GetPagerBounds() => new(0, Math.Max(0, ClientSize.Height - PagerHeight), ClientSize.Width, PagerHeight);

    private Rectangle GetPagerButtonBounds(bool next)
    {
        Rectangle pager = GetPagerBounds();
        int y = pager.Y + ((PagerHeight - PagerButtonSize) / 2);
        int nextX = pager.Right - 10 - PagerButtonSize;
        return new Rectangle(next ? nextX : nextX - PagerButtonSize - 6, y, PagerButtonSize, PagerButtonSize);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (!IsPagerVisible())
        {
            return;
        }

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Rectangle pager = GetPagerBounds();
        using (var background = new SolidBrush(BasaltoTheme.SurfaceRaised))
        {
            graphics.FillRectangle(background, pager);
        }

        using (var borderPen = new Pen(BasaltoTheme.BorderHairline, 1f))
        {
            graphics.DrawLine(borderPen, pager.Left, pager.Top, pager.Right, pager.Top);
        }

        int total = GetTotalCount();
        int pages = PageCount;
        int page = Math.Clamp(currentPage, 0, pages - 1);
        int from = total == 0 ? 0 : (page * pageSize) + 1;
        int to = Math.Min(total, (page + 1) * pageSize);
        string summary = $"Mostrando {from}-{to} de {total}";
        Rectangle summaryRect = new(pager.X + 12, pager.Y, Math.Max(0, pager.Width - 200), pager.Height);
        TextRenderer.DrawText(
            graphics,
            summary,
            Font,
            summaryRect,
            BasaltoTheme.OnSurfaceSecondary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

        Rectangle prev = GetPagerButtonBounds(false);
        Rectangle next = GetPagerButtonBounds(true);
        bool enabled = Enabled;
        DrawPagerButton(graphics, prev, false, enabled && page > 0);
        DrawPagerButton(graphics, next, true, enabled && page < pages - 1);

        string pageText = $"{page + 1} / {pages}";
        Rectangle pageRect = new(prev.Left - 80, pager.Y, 74, pager.Height);
        TextRenderer.DrawText(
            graphics,
            pageText,
            Font,
            pageRect,
            BasaltoTheme.OnSurfaceSecondary,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private static void DrawPagerButton(Graphics graphics, Rectangle bounds, bool next, bool enabled)
    {
        Color surface = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color border = enabled ? BasaltoTheme.BorderControl : BasaltoTheme.BorderHairline;
        Color glyph = enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled;
        using (var path = CreateRoundedPath(bounds, 6))
        using (var brush = new SolidBrush(surface))
        using (var pen = new Pen(border, 1f))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        using var glyphPen = new Pen(glyph, 2f)
        {
            StartCap = System.Drawing.Drawing2D.LineCap.Round,
            EndCap = System.Drawing.Drawing2D.LineCap.Round,
            LineJoin = System.Drawing.Drawing2D.LineJoin.Round,
        };
        int cx = bounds.Left + (bounds.Width / 2);
        int cy = bounds.Top + (bounds.Height / 2);
        if (next)
        {
            graphics.DrawLines(glyphPen,
            [
                new Point(cx - 2, cy - 4),
                new Point(cx + 2, cy),
                new Point(cx - 2, cy + 4),
            ]);
        }
        else
        {
            graphics.DrawLines(glyphPen,
            [
                new Point(cx + 2, cy - 4),
                new Point(cx - 2, cy),
                new Point(cx + 2, cy + 4),
            ]);
        }
    }

    private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        int diameter = Math.Max(2, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && IsPagerVisible() && GetPagerBounds().Contains(e.Location))
        {
            int pages = PageCount;
            if (GetPagerButtonBounds(false).Contains(e.Location) && currentPage > 0)
            {
                CurrentPage = currentPage - 1;
            }
            else if (GetPagerButtonBounds(true).Contains(e.Location) && currentPage < pages - 1)
            {
                CurrentPage = currentPage + 1;
            }

            return;
        }

        base.OnMouseDown(e);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (IsPagerVisible() && GetPagerBounds().Contains(e.Location))
        {
            int pages = PageCount;
            bool overPrev = GetPagerButtonBounds(false).Contains(e.Location) && currentPage > 0;
            bool overNext = GetPagerButtonBounds(true).Contains(e.Location) && currentPage < pages - 1;
            Cursor = overPrev || overNext ? Cursors.Hand : Cursors.Default;
        }
        else if (Cursor == Cursors.Hand)
        {
            Cursor = Cursors.Default;
        }
    }

    #region Editing properties

    /// <summary>Gets or sets the editing mode. <see cref="GridEditMode.None"/> keeps the grid read-only;
    /// <see cref="GridEditMode.Cell"/> allows editing one cell at a time.</summary>
    [Description("Gets or sets the editing mode.")]
    [DefaultValue(GridEditMode.None)]
    public new GridEditMode EditMode
    {
        get => editMode;
        set
        {
            if (editMode == value)
            {
                return;
            }

            editMode = value;
            ReadOnly = value == GridEditMode.None;
            if (value == GridEditMode.None)
            {
                CloseNativeEditQuietly();
                DiscardEditingState();
            }
        }
    }

    /// <summary>Gets or sets whether to auto-commit when focus is lost or another cell is activated.</summary>
    [Description("Gets or sets whether to auto-commit when focus is lost.")]
    [DefaultValue(true)]
    public bool AutoCommitOnFocusLost { get; set; } = true;

    /// <summary>Gets the active column/global filter descriptors.</summary>
    public IReadOnlyList<FilterDescriptor> FilterDescriptors => _filterDescriptors;
    private IReadOnlyList<FilterDescriptor> _filterDescriptors = [];
    private object? _sourceDataSource;
    private bool _applyingFilterDataSource;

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
                CurrentItem = Rows[_editingRow].DataBoundItem!,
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

        if (rowIndex < 0 || rowIndex >= Rows.Count)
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
    public void BeginEdit(int rowIndex, int columnIndex)
    {
        if (EditMode != GridEditMode.Cell)
        {
            throw new InvalidOperationException("Cell editing requires EditMode to be GridEditMode.Cell.");
        }

        if (rowIndex < 0 || rowIndex >= Rows.Count)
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

        var item = Rows[rowIndex].DataBoundItem;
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

        CurrentCell = Rows[rowIndex].Cells[columnIndex];
        BeginEdit(false);
    }

    /// <summary>Validates and commits the active edit.</summary>
    public void CommitEdit()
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
        bool hadNativeEditor = IsCurrentCellInEditMode;
        EditCompletion completion = CompleteEditCore();
        if (completion != EditCompletion.KeepEditing && hadNativeEditor)
        {
            CloseNativeEditQuietly();
        }
    }

    /// <summary>Cancels the active edit, discarding the proposed value.</summary>
    public new void CancelEdit()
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
        bool hadNativeEditor = closeNative && IsCurrentCellInEditMode;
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
        InvalidateCellSafe(committedRow, committedColumn);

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

    private void CloseNativeEditQuietly()
    {
        if (_closingNativeEdit)
        {
            return;
        }

        _closingNativeEdit = true;
        try
        {
            if (IsCurrentCellInEditMode)
            {
                base.CancelEdit();
            }
        }
        finally
        {
            _closingNativeEdit = false;
        }
    }

    /// <summary>Replaces the active filter descriptors and refreshes the view.</summary>
    /// <param name="filterDescriptors">Ordered descriptors, primary first.</param>
    public void SetFilter(IReadOnlyList<FilterDescriptor> filterDescriptors)
    {
        ArgumentNullException.ThrowIfNull(filterDescriptors);
        _filterDescriptors = filterDescriptors;
        ApplyFilters();
        FilterDescriptorsChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Removes all active filters and refreshes the view.</summary>
    public void ClearFilter()
    {
        _filterDescriptors = [];
        ApplyFilters();
        FilterDescriptorsChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Captures the original data source and reapplies active filters when it changes.</summary>
    /// <param name="e">Event data.</param>
    protected override void OnDataSourceChanged(EventArgs e)
    {
        base.OnDataSourceChanged(e);
        if (_applyingFilterDataSource)
        {
            return;
        }

        _sourceDataSource = base.DataSource;
        if (_filterDescriptors.Count > 0)
        {
            ApplyFilters();
        }
    }

    #region Native DataGridView edit event handlers

    private void OnCellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        if (EditMode != GridEditMode.Cell)
        {
            e.Cancel = true;
            return;
        }

        int rowIndex = e.RowIndex;
        int columnIndex = e.ColumnIndex;

        if (!CanEditCell(rowIndex, columnIndex))
        {
            e.Cancel = true;
            return;
        }

        // If a programmatic edit started via BeginEdit, the state is already set.
        // Otherwise, initialize editing state for a user-initiated edit.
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

    private void OnEditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (EditMode != GridEditMode.Cell || !IsEditing)
        {
            return;
        }

        if (e.Control is TextBoxBase textBox)
        {
            textBox.Text = _editingText;
            textBox.SelectAll();
            textBox.KeyDown -= OnEditingControlKeyDown;
            textBox.KeyDown += OnEditingControlKeyDown;
        }
        else if (e.Control is CheckBox checkBox)
        {
            checkBox.Checked = _editingBool;
            checkBox.KeyDown -= OnEditingControlKeyDown;
            checkBox.KeyDown += OnEditingControlKeyDown;
        }
    }

    private void OnEditingControlKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Escape || EditMode != GridEditMode.Cell || !IsEditing)
        {
            return;
        }

        e.Handled = true;
        e.SuppressKeyPress = true;
        if (IsHandleCreated)
        {
            BeginInvoke(new Action(CancelEdit));
        }
        else
        {
            CancelEdit();
        }
    }

    private void OnCellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (_closingNativeEdit)
        {
            return;
        }

        if (EditMode != GridEditMode.Cell || _editingRow < 0 || _editingColumn < 0)
        {
            return;
        }

        if (e.RowIndex != _editingRow || e.ColumnIndex != _editingColumn)
        {
            return;
        }

        // The native edit ended without going through CellValidating (for example Escape):
        // treat it as a cancellation.
        CancelEditCore(closeNative: false);
    }

    private void OnCellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (_closingNativeEdit)
        {
            return;
        }

        if (EditMode != GridEditMode.Cell || _editingRow < 0 || _editingColumn < 0)
        {
            return;
        }

        if (e.RowIndex != _editingRow || e.ColumnIndex != _editingColumn)
        {
            return;
        }

        CaptureValidatingValue(e.FormattedValue);
        EditCompletion completion = CompleteEditCore();
        e.Cancel = true;
        if (completion == EditCompletion.KeepEditing)
        {
            return;
        }

        if (!IsHandleCreated)
        {
            CloseNativeEditQuietly();
            return;
        }

        BeginInvoke(new Action(CloseNativeEditQuietly));
    }

    private void OnGridLeave(object? sender, EventArgs e)
    {
        if (EditMode == GridEditMode.Cell && IsEditing && !AutoCommitOnFocusLost)
        {
            CancelEdit();
        }
    }

    private void CaptureValidatingValue(object? formattedValue)
    {
        if (_columnMetadata.TryGetValue(_editingColumn, out var metadata)
            && metadata.EditorKind == GridEditorKind.CheckBox)
        {
            _editingBool = formattedValue switch
            {
                bool flag => flag,
                string text when bool.TryParse(text, out bool parsed) => parsed,
                _ => _editingBool,
            };
            return;
        }

        _editingText = formattedValue?.ToString() ?? string.Empty;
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
        if (columnIndex >= 0 && columnIndex < Columns.Count)
        {
            var header = Columns[columnIndex].HeaderText;
            return header ?? columnIndex.ToString(CultureInfo.InvariantCulture);
        }
        return columnIndex.ToString(CultureInfo.InvariantCulture);
    }

    private object? GetCurrentValue(int rowIndex, int columnIndex)
    {
        DataGridViewRow row = Rows[rowIndex];
        object? item = row.DataBoundItem;
        if (item is null)
        {
            return row.Cells[columnIndex].Value;
        }

        if (_columnMetadata.TryGetValue(columnIndex, out var metadata) && metadata.EditValueSelector is not null)
        {
            return metadata.EditValueSelector(item);
        }

        // Fallback: use reflection against the column header as property name
        var columnKey = GetColumnKey(columnIndex);
        var property = item.GetType().GetProperty(columnKey, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        return property is null ? row.Cells[columnIndex].Value : property.GetValue(item);
    }

    private void SetCurrentValue(object? item, int rowIndex, int columnIndex, object? value)
    {
        if (_columnMetadata.TryGetValue(columnIndex, out var metadata) && metadata.EditValueSetter is not null)
        {
            if (item is not null)
            {
                metadata.EditValueSetter(item, value);
            }
            else if (rowIndex >= 0 && rowIndex < Rows.Count && columnIndex >= 0 && columnIndex < Columns.Count)
            {
                Rows[rowIndex].Cells[columnIndex].Value = value;
            }
            return;
        }

        if (item is null)
        {
            if (rowIndex >= 0 && rowIndex < Rows.Count && columnIndex >= 0 && columnIndex < Columns.Count)
            {
                Rows[rowIndex].Cells[columnIndex].Value = value;
            }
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
        if (!IsCurrentCellInEditMode)
        {
            return;
        }

        if (EditingControl is TextBoxBase textBox)
        {
            _editingText = textBox.Text;
            return;
        }

        if (EditingControl is CheckBox checkBox)
        {
            _editingBool = checkBox.Checked;
            return;
        }

        CaptureValidatingValue(CurrentCell?.EditedFormattedValue);
    }

    private void InvalidateCellSafe(int rowIndex, int columnIndex)
    {
        if (rowIndex >= 0 && rowIndex < Rows.Count && columnIndex >= 0 && columnIndex < Columns.Count)
        {
            InvalidateCell(columnIndex, rowIndex);
        }
    }

    private void OnRowPostPaint(object? sender, DataGridViewRowPostPaintEventArgs e)
    {
        // 3px selection indicator on the first cell of selected rows.
        if (e.RowIndex < 0 || e.RowIndex >= Rows.Count)
        {
            return;
        }

        DataGridViewRow row = Rows[e.RowIndex];
        if (!row.Selected)
        {
            return;
        }

        DataGridViewCell? firstCell = row.Cells.Count > 0 ? row.Cells[0] : null;
        if (firstCell is null)
        {
            return;
        }

        Rectangle indicator = new(
            firstCell.ContentBounds.Left,
            firstCell.ContentBounds.Top,
            3,
            firstCell.ContentBounds.Height);
        using var brush = new SolidBrush(BasaltoTheme.SelectionIndicator);
        e.Graphics.FillRectangle(brush, indicator);
    }

    private void ApplyCellErrorVisual(int row, int column, IReadOnlyList<ValidationError> errors)
    {
        if (row < 0 || row >= Rows.Count || column < 0 || column >= Columns.Count)
        {
            return;
        }

        DataGridViewCell cell = Rows[row].Cells[column];
        cell.ErrorText = string.Join(Environment.NewLine, errors.Select(static error => error.Message));
        cell.Style.BackColor = BasaltoTheme.ToColor(BasaltoTheme.Palette.DangerContainer);
        cell.Style.ForeColor = BasaltoTheme.ToColor(BasaltoTheme.Palette.GridCellErrorText);
    }

    private void ClearCellErrorVisual(int row, int column)
    {
        if (row < 0 || row >= Rows.Count || column < 0 || column >= Columns.Count)
        {
            return;
        }

        DataGridViewCell cell = Rows[row].Cells[column];
        cell.ErrorText = string.Empty;
        cell.Style.BackColor = Color.Empty;
        cell.Style.ForeColor = Color.Empty;
    }

    private DataGridCellEditContext<object, object?> BuildEditContext()
    {
        var item = Rows[_editingRow].DataBoundItem!;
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
        IReadOnlyList<ValidationError> errors)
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

    #region Filtering

    private void ApplyFilters()
    {
        if (_sourceDataSource is null)
        {
            return;
        }

        if (IsEditing)
        {
            CancelEdit();
        }

        if (_cellErrors.Count > 0)
        {
            (int Row, int Column)[] errorCells = [.. _cellErrors.Keys];
            _cellErrors.Clear();
            foreach ((int row, int column) in errorCells)
            {
                ClearCellErrorVisual(row, column);
            }
        }

        if (_filterDescriptors.Count == 0)
        {
            SetFilteredDataSource(_sourceDataSource);
            return;
        }

        if (_sourceDataSource is string || _sourceDataSource is not IEnumerable source)
        {
            return;
        }

        var filtered = new List<object>();
        foreach (object? item in source)
        {
            if (item is not null && MatchesAllFilters(item, _filterDescriptors))
            {
                filtered.Add(item);
            }
        }

        SetFilteredDataSource(new BindingList<object>(filtered));
    }

    private void SetFilteredDataSource(object? dataSource)
    {
        if (ReferenceEquals(base.DataSource, dataSource))
        {
            return;
        }

        _applyingFilterDataSource = true;
        try
        {
            base.DataSource = dataSource;
        }
        finally
        {
            _applyingFilterDataSource = false;
        }
    }

    private static bool MatchesAllFilters(object item, IReadOnlyList<FilterDescriptor> filters)
    {
        foreach (FilterDescriptor filter in filters)
        {
            if (!MatchesFilter(item, filter))
            {
                return false;
            }
        }
        return true;
    }

    private static bool MatchesFilter(object item, FilterDescriptor filter)
    {
        if (filter.IsGlobal)
        {
            return MatchesGlobalFilter(item, filter);
        }

        var property = item.GetType().GetProperty(filter.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (property is null)
        {
            return false;
        }

        object? cellValue = property.GetValue(item);
        return MatchesOperator(cellValue, filter.Operator, filter.Value);
    }

    private static bool MatchesGlobalFilter(object item, FilterDescriptor filter)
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
                if (value is not null && MatchesOperator(value, FilterOperator.Contains, searchText))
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

    private static bool MatchesOperator(object? cellValue, FilterOperator op, object? filterValue)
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
                return CompareValues(cellValue, filterValue) > 0;

            case FilterOperator.LessThan:
                return CompareValues(cellValue, filterValue) < 0;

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

    private static int CompareValues(object? left, object? right)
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
