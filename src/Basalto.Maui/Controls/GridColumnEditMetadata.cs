namespace Basalto.Maui.Controls;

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
    public Func<object?, object?>? EditValueSelector { get; init; }

    /// <summary>Gets the optional setter invoked when an edit is committed.</summary>
    public Action<object?, object?>? EditValueSetter { get; init; }

    /// <summary>Gets an optional explicit target type used by the default text parser.</summary>
    public Type? EditValueType { get; init; }

    /// <summary>Gets an optional formatter used to convert the current value to editor text.</summary>
    public Func<object?, string?>? EditValueFormatter { get; init; }

    /// <summary>Gets an optional parser that converts editor text to the column value type.</summary>
    public Func<string?, object?>? EditValueParser { get; init; }

    /// <summary>Gets an optional validator that receives the proposed value and returns error messages.</summary>
    public Func<object?, IReadOnlyList<string>>? EditValidator { get; init; }
}
