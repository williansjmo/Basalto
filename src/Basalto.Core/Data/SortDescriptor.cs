namespace Basalto.Core.Data;

/// <summary>
/// Describes one level of sorting for a grid column.
/// </summary>
/// <param name="Key">Column key (for example an identifier used by providers and query strings).</param>
/// <param name="Direction">Sort direction. Defaults to <see cref="SortDirection.Ascending"/>.</param>
/// <param name="NullOrder">Placement of null values. Defaults to <see cref="NullOrder.Last"/>.</param>
public sealed record SortDescriptor(
    string Key,
    SortDirection Direction = SortDirection.Ascending,
    NullOrder NullOrder = NullOrder.Last)
{
    /// <summary>Gets the column key.</summary>
    /// <exception cref="ArgumentException">Thrown when the key is null, empty or whitespace.</exception>
    public string Key { get; init; } = string.IsNullOrWhiteSpace(Key)
        ? throw new ArgumentException("A sort descriptor requires a non-empty column key.", nameof(Key))
        : Key;

    /// <summary>Gets the <c>aria-sort</c> attribute value for this descriptor (<c>ascending</c> or <c>descending</c>).</summary>
    public string AriaSort => Direction == SortDirection.Ascending ? "ascending" : "descending";

    /// <summary>
    /// Returns a descriptor for the same column and null order with the opposite direction.
    /// </summary>
    /// <returns>A new descriptor with the reversed direction.</returns>
    public SortDescriptor Reverse() => this with
    {
        Direction = Direction == SortDirection.Ascending ? SortDirection.Descending : SortDirection.Ascending,
    };
}
