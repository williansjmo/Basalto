namespace Basalto.Core.Data;

/// <summary>
/// Placement of null values when sorting, independent of the sort direction.
/// </summary>
public enum NullOrder
{
    /// <summary>Null values sort before non-null values.</summary>
    First,

    /// <summary>Null values sort after non-null values.</summary>
    Last,
}
