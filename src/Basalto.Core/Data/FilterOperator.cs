namespace Basalto.Core.Data;

/// <summary>
/// Filter operator supported by grid column and global filters.
/// </summary>
public enum FilterOperator
{
    /// <summary>Equality (&lt;c&gt;column = value&lt;/c&gt;).</summary>
    Equals,

    /// <summary>Inequality (&lt;c&gt;column != value&lt;/c&gt;).</summary>
    NotEquals,

    /// <summary>Greater than (&lt;c&gt;column &gt; value&lt;/c&gt;).</summary>
    GreaterThan,

    /// <summary>Less than (&lt;c&gt;column &lt; value&lt;/c&gt;).</summary>
    LessThan,

    /// <summary>Case-insensitive substring match (&lt;c&gt;column contains value&lt;/c&gt;).</summary>
    Contains,

    /// <summary>Case-insensitive prefix match (&lt;c&gt;column startsWith value&lt;/c&gt;).</summary>
    StartsWith,
}
