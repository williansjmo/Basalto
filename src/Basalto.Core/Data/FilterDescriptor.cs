namespace Basalto.Core.Data;

/// <summary>
/// Describes one filter condition applied to a grid column.
/// </summary>
/// <param name="Key">Column key to filter on.</param>
/// <param name="Operator">Comparison operator.</param>
/// <param name="Value">Value to compare against (may be null for presence/absence checks).</param>
public sealed record FilterDescriptor(
    string Key,
    FilterOperator Operator,
    object? Value)
{
    /// <summary>Gets the column key.</summary>
    /// <exception cref="ArgumentException">Thrown when the key is null, empty or whitespace.</exception>
    public string Key { get; init; } = string.IsNullOrWhiteSpace(Key)
        ? throw new ArgumentException("A filter descriptor requires a non-empty column key.", nameof(Key))
        : Key;

    /// <summary>Gets a value indicating whether this filter applies to all columns (global search).</summary>
    public bool IsGlobal => string.Equals(Key, "*", StringComparison.Ordinal);
}
