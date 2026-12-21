using System.Text.Json;
using Microsoft.JSInterop;

namespace Basalto.Blazor.Hybrid;

/// <summary>
/// Default <see cref="IHybridHost"/> implementation that talks to a host-provided
/// <c>window.basaltoHost</c> adapter through the <c>basalto.hybrid.js</c> ES module.
/// </summary>
public sealed class JsInteropHybridHost : IHybridHost, IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private readonly SemaphoreSlim _initializationGate = new(1, 1);
    private HybridHostState _state = HybridHostState.Default;
    private IJSObjectReference? _module;
    private DotNetObjectReference<JsInteropHybridHost>? _selfReference;
    private bool _initialized;
    private bool _disposed;

    /// <summary>
    /// Initializes a new JS interop host.
    /// </summary>
    /// <param name="jsRuntime">Runtime used to import the bridge module and reach the host adapter.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="jsRuntime"/> is null.</exception>
    public JsInteropHybridHost(IJSRuntime jsRuntime)
    {
        ArgumentNullException.ThrowIfNull(jsRuntime);
        _jsRuntime = jsRuntime;
    }

    /// <inheritdoc />
    public HybridHostState State => _state;

    /// <inheritdoc />
    public event EventHandler<HybridHostStateChangedEventArgs>? StateChanged;

    /// <inheritdoc />
    public async ValueTask InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_initialized)
        {
            return;
        }

        await _initializationGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_initialized)
            {
                return;
            }

            ObjectDisposedException.ThrowIf(_disposed, this);
            IJSObjectReference module = await _jsRuntime
                .InvokeAsync<IJSObjectReference>("import", cancellationToken, [HybridBridgeFormat.ModulePath])
                .ConfigureAwait(false);
            DotNetObjectReference<JsInteropHybridHost> selfReference = DotNetObjectReference.Create(this);
            try
            {
                JsonElement initial = await module
                    .InvokeAsync<JsonElement>("connect", cancellationToken, [selfReference])
                    .ConfigureAwait(false);
                _module = module;
                _selfReference = selfReference;
                _initialized = true;
                UpdateState(HybridBridgeFormat.ParseState(initial));
            }
            catch
            {
                selfReference.Dispose();
                try
                {
                    await module.DisposeAsync().ConfigureAwait(false);
                }
                catch (JSDisconnectedException)
                {
                    // The circuit or WebView is already gone.
                }

                throw;
            }
        }
        finally
        {
            _initializationGate.Release();
        }
    }

    /// <summary>
    /// Receives a state notification from the JavaScript host adapter. JavaScript normalizes the
    /// values, and this method defends against malformed input as well.
    /// </summary>
    /// <param name="theme">Theme name: <c>light</c>, <c>dark</c>, <c>high-contrast</c> or <c>system</c>.</param>
    /// <param name="top">Top safe area inset in pixels.</param>
    /// <param name="right">Right safe area inset in pixels.</param>
    /// <param name="bottom">Bottom safe area inset in pixels.</param>
    /// <param name="left">Left safe area inset in pixels.</param>
    /// <param name="canGoBack">Whether the host can navigate back.</param>
    /// <param name="motion">Motion preference: <c>full</c> or <c>reduced</c>.</param>
    [JSInvokable]
    public void OnHostStateChanged(
        string? theme,
        double top,
        double right,
        double bottom,
        double left,
        bool canGoBack,
        string? motion) =>
        UpdateState(HybridBridgeFormat.CreateState(theme, top, right, bottom, left, canGoBack, motion));

    /// <inheritdoc />
    public async ValueTask<bool> RequestBackAsync(CancellationToken cancellationToken = default)
    {
        IJSObjectReference? module = _module;
        if (module is null)
        {
            return false;
        }

        try
        {
            return await module
                .InvokeAsync<bool>("requestBack", cancellationToken, [])
                .ConfigureAwait(false);
        }
        catch (JSDisconnectedException)
        {
            return false;
        }
    }

    /// <summary>
    /// Unsubscribes from host notifications and releases the JavaScript module reference.
    /// </summary>
    /// <returns>A task that completes when cleanup has finished.</returns>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        IJSObjectReference? module = _module;
        _module = null;
        _initialized = false;
        _selfReference?.Dispose();
        _selfReference = null;

        try
        {
            if (module is not null)
            {
                try
                {
                    await module.InvokeVoidAsync("disconnect").ConfigureAwait(false);
                }
                catch (JSDisconnectedException)
                {
                    // The circuit or WebView is already gone.
                }

                try
                {
                    await module.DisposeAsync().ConfigureAwait(false);
                }
                catch (JSDisconnectedException)
                {
                    // The circuit or WebView is already gone.
                }
            }
        }
        finally
        {
            _initializationGate.Dispose();
        }
    }

    private void UpdateState(HybridHostState state)
    {
        if (state == _state)
        {
            return;
        }

        _state = state;
        StateChanged?.Invoke(this, new HybridHostStateChangedEventArgs(state));
    }
}
