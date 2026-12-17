namespace Basalto.Core.Data;

/// <summary>
/// Column header click cycle: ascending → descending → unsorted.
/// </summary>
public static class SortCycle
{
    /// <summary>
    /// Returns the next direction in the click cycle.
    /// </summary>
    /// <param name="current">Current direction, or <see langword="null"/> when the column is not sorted.</param>
    /// <returns><see cref="SortDirection.Ascending"/>, <see cref="SortDirection.Descending"/> or <see langword="null"/> (unsorted).</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="current"/> is not a defined value.</exception>
    public static SortDirection? Next(SortDirection? current) => current switch
    {
        null => SortDirection.Ascending,
        SortDirection.Ascending => SortDirection.Descending,
        SortDirection.Descending => null,
        _ => throw new ArgumentOutOfRangeException(nameof(current), current, "Unknown sort direction."),
    };
}
