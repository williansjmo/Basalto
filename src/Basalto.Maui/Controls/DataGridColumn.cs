using System;
using System.Collections.Generic;

namespace Basalto.Maui.Controls;

/// <summary>
/// Describes one column of a <see cref="DataGrid"/>. Use explicit columns to avoid reflection-based
/// inference, control the visible order and formatting, or keep columns stable under aggressive trimming.
/// </summary>
public sealed class DataGridColumn
{
    /// <summary>Gets the non-empty unique key used for sorting descriptors in data-provider mode.</summary>
    public required string Key { get; init; }

    /// <summary>Gets the non-empty header text shown and announced for the column.</summary>
    public required string Header { get; init; }

    /// <summary>
    /// Gets the selector that produces the plain text of a cell. It is used for the visible cell content,
    /// for TSV clipboard output and, when <see cref="SortKeySelector"/> is omitted, for in-memory sorting.
    /// </summary>
    public required Func<object?, string?> TextSelector { get; init; }

    /// <summary>
    /// Gets an optional typed sort key selector used by the in-memory comparer. When omitted, the cell text
    /// is compared as text.
    /// </summary>
    public Func<object?, object?>? SortKeySelector { get; init; }

    /// <summary>Gets a value indicating whether the column can be sorted from its header. Defaults to <see langword="true"/>.</summary>
    public bool Sortable { get; init; } = true;

    /// <summary>Gets the horizontal alignment of the header and cells. Defaults to <see cref="GridColumnAlignment.Start"/>.</summary>
    public GridColumnAlignment Alignment { get; init; } = GridColumnAlignment.Start;

    /// <summary>
    /// Gets a value indicating whether cells of this column can be edited when the grid uses
    /// cell editing mode. Requires <see cref="EditValueSelector"/>. Defaults to <see langword="false"/>.
    /// </summary>
    public bool Editable { get; init; }

    /// <summary>Gets the editor kind rendered for this column. Defaults to <see cref="GridEditorKind.Text"/>.</summary>
    public GridEditorKind EditorKind { get; init; } = GridEditorKind.Text;

    /// <summary>Gets the selector that returns the current value of a cell when editing starts.</summary>
    public Func<object?, object?>? EditValueSelector { get; init; }

    /// <summary>Gets the optional setter invoked when an edit is committed. When omitted, the consumer is expected to
    /// persist the value from the grid's edit completion callback.
    /// </summary>
    public Action<object?, object?>? EditValueSetter { get; init; }

    /// <summary>
    /// Gets an optional explicit target type used by the default text parser when the current cell value is
    /// <see langword="null"/> or when custom conversion is not desired.
    /// </summary>
    public Type? EditValueType { get; init; }

    /// <summary>Gets an optional formatter used to convert the current value to editor text when editing starts.</summary>
    public Func<object?, string?>? EditValueFormatter { get; init; }

    /// <summary>
    /// Gets an optional parser that converts editor text to the column value type. Exceptions of type
    /// <see cref="FormatException"/>, <see cref="ArgumentException"/>, <see cref="InvalidCastException"/> or
    /// <see cref="OverflowException"/> are reported as validation errors.
    /// </summary>
    public Func<string?, object?>? EditValueParser { get; init; }

    /// <summary>
    /// Gets an optional validator that receives the proposed value and returns error messages.
    /// Empty messages are ignored. Defaults to no additional validation.
    /// </summary>
    public Func<object?, IReadOnlyList<string>>? EditValidator { get; init; }
}
