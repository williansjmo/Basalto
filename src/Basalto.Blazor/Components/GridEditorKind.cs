namespace Basalto.Blazor.Components;

/// <summary>
/// Editor rendered inside a cell while it is being edited in a <see cref="DataGrid{TItem}"/>.
/// </summary>
public enum GridEditorKind
{
    /// <summary>Single-line text input.</summary>
    Text,

    /// <summary>Numeric input parsed to the current column value type.</summary>
    Number,

    /// <summary>Date input using the <c>yyyy-MM-dd</c> format.</summary>
    Date,

    /// <summary>Checkbox that commits immediately when toggled.</summary>
    CheckBox,

    /// <summary>Multi-line text area; <c>Ctrl+Enter</c> commits and <c>Enter</c> inserts a line break.</summary>
    Multiline,
}
