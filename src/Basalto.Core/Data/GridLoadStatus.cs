namespace Basalto.Core.Data;

/// <summary>
/// Lifecycle state of a <see cref="GridDataEngine{TItem}"/> load operation.
/// </summary>
public enum GridLoadStatus
{
    /// <summary>No load has been requested yet.</summary>
    Idle,

    /// <summary>A page request is in flight. Previous items remain available until the result arrives.</summary>
    Loading,

    /// <summary>The latest request succeeded and returned at least one row.</summary>
    Ready,

    /// <summary>The latest request succeeded and returned zero rows.</summary>
    Empty,

    /// <summary>The latest request failed. <see cref="GridDataEngine{TItem}.Error"/> holds the failure.</summary>
    Error,
}
