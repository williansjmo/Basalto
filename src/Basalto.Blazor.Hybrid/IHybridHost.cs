namespace Basalto.Blazor.Hybrid;

/// <summary>
/// Bridge between a Blazor Hybrid WebView and its native host. Native hosts (MAUI, WPF, WinForms)
/// implement this contract directly or use the default <see cref="JsInteropHybridHost"/> adapter.
/// </summary>
public interface IHybridHost
{
    /// <summary>Gets the latest host state snapshot.</summary>
    HybridHostState State { get; }

    /// <summary>
    /// Raised when <see cref="State"/> changes. Handlers may be called from any thread.
    /// </summary>
    event EventHandler<HybridHostStateChangedEventArgs>? StateChanged;

    /// <summary>
    /// Starts synchronization with the host. The default implementation does nothing, which is
    /// sufficient for in-process hosts that push state directly.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel initialization.</param>
    /// <returns>A task that completes when the host is ready.</returns>
    ValueTask InitializeAsync(CancellationToken cancellationToken = default) => ValueTask.CompletedTask;

    /// <summary>
    /// Asks the host to navigate back. In-process hosts can override this member.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns><see langword="true"/> when the host handled the back navigation.</returns>
    ValueTask<bool> RequestBackAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(false);
}
