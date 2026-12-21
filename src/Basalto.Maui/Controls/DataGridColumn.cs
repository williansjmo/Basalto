namespace Basalto.Maui.Controls;

/// <summary>
/// Describes one read-only column of a <see cref="DataGrid"/>. Use explicit columns to avoid reflection-based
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
}
