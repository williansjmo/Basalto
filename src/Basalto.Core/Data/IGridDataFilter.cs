namespace Basalto.Core.Data;

/// <summary>
/// Filters rows of a grid by column key and/or globally. Implementations can be local
/// (in memory) or remote (HTTP, database, cache).
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public interface IGridDataFilter<TItem>
{
    /// <summary>
    /// Returns the ordered filter descriptors (primary filter first). Empty means no filtering.
    /// </summary>
    IReadOnlyList<FilterDescriptor> Descriptors { get; }
}
