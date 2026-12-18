namespace Basalto.Blazor.Hybrid;

/// <summary>
/// Event data raised when the host state snapshot changes.
/// </summary>
public sealed class HybridHostStateChangedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new event args instance.
    /// </summary>
    /// <param name="state">The new host state.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="state"/> is null.</exception>
    public HybridHostStateChangedEventArgs(HybridHostState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        State = state;
    }

    /// <summary>Gets the new host state.</summary>
    public HybridHostState State { get; }
}
