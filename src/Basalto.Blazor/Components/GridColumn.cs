using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Components;

/// <summary>
/// Describes one column of a <see cref="DataGrid{TItem}"/> and, when <see cref="Editable"/> is enabled,
/// how its cells are edited and validated.
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public sealed class GridColumn<TItem>
{
    /// <summary>Gets the non-empty unique key used for sorting descriptors and query strings.</summary>
    public required string Key { get; init; }

    /// <summary>Gets the non-empty header text announced for the column.</summary>
    public required string Header { get; init; }

    /// <summary>
    /// Gets the selector that produces the plain text of a cell. It is used for TSV clipboard output
    /// and, when <see cref="CellTemplate"/> is not set, as the visible cell content.
    /// </summary>
    public required Func<TItem, string?> TextSelector { get; init; }

    /// <summary>
    /// Gets an optional typed sort key selector used by the built-in comparer when no
    /// <see cref="DataGrid{TItem}.SortComparer"/> is supplied. When omitted, <see cref="TextSelector"/> is sorted as text.
    /// </summary>
    public Func<TItem, object?>? SortKeySelector { get; init; }

    /// <summary>Gets an optional template used to render the cell content instead of <see cref="TextSelector"/>.</summary>
    public RenderFragment<TItem>? CellTemplate { get; init; }

    /// <summary>Gets a value indicating whether the column can be sorted from its header. Defaults to <see langword="true"/>.</summary>
    public bool Sortable { get; init; } = true;

    /// <summary>Gets the horizontal alignment of the header and cells. Defaults to <see cref="GridColumnAlignment.Start"/>.</summary>
    public GridColumnAlignment Alignment { get; init; } = GridColumnAlignment.Start;

    /// <summary>
    /// Gets a value indicating whether cells of this column can be edited when the grid uses
    /// <c>GridEditMode.Cell</c>. Requires <see cref="EditValueSelector"/>. Defaults to <see langword="false"/>.
    /// </summary>
    public bool Editable { get; init; }

    /// <summary>Gets the editor kind rendered for this column. Defaults to <see cref="GridEditorKind.Text"/>.</summary>
    public GridEditorKind EditorKind { get; init; } = GridEditorKind.Text;

    /// <summary>Gets the selector that returns the current value of a cell when editing starts.</summary>
    public Func<TItem, object?>? EditValueSelector { get; init; }

    /// <summary>Gets the optional setter invoked when an edit is committed. When omitted, the consumer is expected to
    /// persist the value from the grid's edit completion callback.
    /// </summary>
    public Action<TItem, object?>? EditValueSetter { get; init; }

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
