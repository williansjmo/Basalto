using System.Text.Json;
using Basalto.Blazor.Hybrid;
using Basalto.Core.Motion;
using Basalto.Core.Theming;
using Microsoft.JSInterop;

namespace Basalto.Blazor.Tests.Hybrid;

public sealed class JsInteropHybridHostTests
{
    private const string ModulePath = "./_content/Basalto.Blazor.Hybrid/basalto.hybrid.js";

    [Fact]
    public void Constructor_ValidatesRuntime()
    {
        Assert.Equal(
            "jsRuntime",
            Assert.Throws<ArgumentNullException>(() => new JsInteropHybridHost(null!)).ParamName);
    }

    [Fact]
    public async Task BeforeInitialize_StateIsDefaultAndBackIsNotHandled()
    {
        var runtime = new FakeJsRuntime();
        await using var host = new JsInteropHybridHost(runtime);

        Assert.Equal(HybridHostState.Default, host.State);
        Assert.False(await host.RequestBackAsync());
        Assert.Empty(runtime.ImportedPaths);
    }

    [Fact]
    public async Task Initialize_ImportsModuleParsesStateAndRaisesEventOnce()
    {
        var stateJson = JsonSerializer.SerializeToElement(new
        {
            theme = "dark",
            safeArea = new { top = 24, right = 0, bottom = 12.5, left = 4 },
            canGoBack = true,
            motion = "reduced",
        });
        var runtime = new FakeJsRuntime();
        runtime.Modules.Enqueue(FakeJsModule.WithHandler("connect", _ => stateJson));
        await using var host = new JsInteropHybridHost(runtime);
        var events = new List<HybridHostState>();
        host.StateChanged += (_, args) => events.Add(args.State);

        await host.InitializeAsync();

        Assert.Equal([ModulePath], runtime.ImportedPaths);
        HybridHostState state = host.State;
        Assert.Equal(ThemeVariant.Dark, state.Theme);
        Assert.Equal(new HybridSafeArea(24, 0, 12.5, 4), state.SafeArea);
        Assert.True(state.CanGoBack);
        Assert.Equal(MotionPreference.Reduced, state.MotionPreference);
        Assert.Equal([state], events);
        FakeJsModule module = runtime.CreatedModules[0];
        (string identifier, object?[] args) = Assert.Single(module.Calls);
        Assert.Equal("connect", identifier);
        var reference = Assert.IsType<DotNetObjectReference<JsInteropHybridHost>>(args[0]);
        Assert.Same(host, reference.Value);

        await host.InitializeAsync();
        Assert.Single(runtime.ImportedPaths);
        Assert.Single(module.Calls);
        Assert.Single(events);
    }

    [Fact]
    public async Task Initialize_WithDefaultState_DoesNotRaiseEvent()
    {
        var runtime = new FakeJsRuntime();
        runtime.Modules.Enqueue(FakeJsModule.WithHandler("connect", _ => JsonSerializer.SerializeToElement(new { })));
        await using var host = new JsInteropHybridHost(runtime);
        int eventCount = 0;
        host.StateChanged += (_, _) => eventCount++;

        await host.InitializeAsync();

        Assert.Equal(HybridHostState.Default, host.State);
        Assert.Equal(0, eventCount);
    }

    [Theory]
    [InlineData("light", ThemeVariant.Light)]
    [InlineData("dark", ThemeVariant.Dark)]
    [InlineData("high-contrast", ThemeVariant.HighContrast)]
    [InlineData("system", ThemeVariant.System)]
    [InlineData("unknown", ThemeVariant.System)]
    [InlineData(null, ThemeVariant.System)]
    public async Task Initialize_ParsesThemeNames(string? wireValue, ThemeVariant expected)
    {
        var runtime = new FakeJsRuntime();
        runtime.Modules.Enqueue(FakeJsModule.WithHandler(
            "connect",
            _ => JsonSerializer.SerializeToElement(new { theme = wireValue })));
        await using var host = new JsInteropHybridHost(runtime);

        await host.InitializeAsync();

        Assert.Equal(expected, host.State.Theme);
    }

    [Fact]
    public async Task Initialize_ParsesMalformedStateDefensively()
    {
        var runtime = new FakeJsRuntime();
        runtime.Modules.Enqueue(FakeJsModule.WithHandler(
            "connect",
            _ => JsonSerializer.SerializeToElement(new
            {
                theme = 42,
                safeArea = new { top = -5, right = "big", bottom = 0, left = 3.5 },
                canGoBack = "yes",
                motion = "fast",
            })));
        await using var host = new JsInteropHybridHost(runtime);

        await host.InitializeAsync();

        Assert.Equal(ThemeVariant.System, host.State.Theme);
        Assert.Equal(new HybridSafeArea(0, 0, 0, 3.5), host.State.SafeArea);
        Assert.False(host.State.CanGoBack);
        Assert.Equal(MotionPreference.Full, host.State.MotionPreference);
    }

    [Fact]
    public async Task Initialize_RejectsNonObjectPayload()
    {
        var runtime = new FakeJsRuntime();
        runtime.Modules.Enqueue(FakeJsModule.WithHandler("connect", _ => default(JsonElement)));
        await using var host = new JsInteropHybridHost(runtime);

        await host.InitializeAsync();

        Assert.Equal(HybridHostState.Default, host.State);
    }

    [Fact]
    public async Task Initialize_WhenConnectFails_DisposesModuleAndAllowsStateToStayDefault()
    {
        var runtime = new FakeJsRuntime();
        var module = FakeJsModule.WithHandler("connect", _ => throw new JSException("boom"));
        runtime.Modules.Enqueue(module);
        await using var host = new JsInteropHybridHost(runtime);

        JSException exception = await Assert.ThrowsAsync<JSException>(() => host.InitializeAsync().AsTask());

        Assert.Equal("boom", exception.Message);
        Assert.True(module.Disposed);
        Assert.Equal(HybridHostState.Default, host.State);
    }

    [Fact]
    public async Task Initialize_HonorsCancellationBeforeImport()
    {
        var runtime = new FakeJsRuntime();
        await using var host = new JsInteropHybridHost(runtime);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => host.InitializeAsync(cts.Token).AsTask());
        Assert.Empty(runtime.ImportedPaths);
    }

    [Fact]
    public async Task OnHostStateChanged_UpdatesStateAndRaisesOnlyOnChanges()
    {
        var runtime = new FakeJsRuntime();
        runtime.Modules.Enqueue(FakeJsModule.WithHandler("connect", _ => JsonSerializer.SerializeToElement(new { })));
        await using var host = new JsInteropHybridHost(runtime);
        await host.InitializeAsync();
        var events = new List<HybridHostState>();
        host.StateChanged += (_, args) => events.Add(args.State);

        host.OnHostStateChanged("high-contrast", 10, 20, 30, 40, true, "reduced");

        var expected = new HybridHostState(
            ThemeVariant.HighContrast,
            new HybridSafeArea(10, 20, 30, 40),
            canGoBack: true,
            MotionPreference.Reduced);
        Assert.Equal(expected, host.State);
        Assert.Equal([expected], events);

        host.OnHostStateChanged("high-contrast", 10, 20, 30, 40, true, "reduced");
        Assert.Single(events);

        host.OnHostStateChanged("dark", double.NaN, -1, double.PositiveInfinity, 2, false, "other");

        Assert.Equal(ThemeVariant.Dark, host.State.Theme);
        Assert.Equal(new HybridSafeArea(0, 0, 0, 2), host.State.SafeArea);
        Assert.False(host.State.CanGoBack);
        Assert.Equal(MotionPreference.Full, host.State.MotionPreference);
        Assert.Equal(2, events.Count);
    }

    [Fact]
    public async Task RequestBack_InvokesModuleAndHonorsDisconnect()
    {
        var runtime = new FakeJsRuntime();
        var module = FakeJsModule.WithHandler("connect", _ => JsonSerializer.SerializeToElement(new { }));
        module.Handlers["requestBack"] = _ => true;
        runtime.Modules.Enqueue(module);
        await using var host = new JsInteropHybridHost(runtime);
        await host.InitializeAsync();

        Assert.True(await host.RequestBackAsync());
        module.Handlers["requestBack"] = _ => false;
        Assert.False(await host.RequestBackAsync());

        module.Handlers["requestBack"] = _ => throw new JSDisconnectedException("gone");
        Assert.False(await host.RequestBackAsync());

        Assert.Equal(["connect", "requestBack", "requestBack", "requestBack"], module.Calls.Select(call => call.Identifier));
        Assert.All(module.Calls.Skip(1), call => Assert.Empty(call.Args));
    }

    [Fact]
    public async Task Dispose_InvokesDisconnectDisposesModuleAndIsIdempotent()
    {
        var runtime = new FakeJsRuntime();
        var module = FakeJsModule.WithHandler("connect", _ => JsonSerializer.SerializeToElement(new { }));
        runtime.Modules.Enqueue(module);
        var host = new JsInteropHybridHost(runtime);
        await host.InitializeAsync();

        await host.DisposeAsync();
        await host.DisposeAsync();

        Assert.Equal(["connect", "disconnect"], module.Calls.Select(call => call.Identifier));
        Assert.True(module.Disposed);
        Assert.False(await host.RequestBackAsync());
        await Assert.ThrowsAsync<ObjectDisposedException>(() => host.InitializeAsync().AsTask());
    }

    [Fact]
    public async Task Dispose_BeforeInitialize_IsSafe()
    {
        var runtime = new FakeJsRuntime();
        var host = new JsInteropHybridHost(runtime);

        await host.DisposeAsync();

        Assert.Empty(runtime.ImportedPaths);
    }

    [Fact]
    public async Task Dispose_SwallowsDisconnectedExceptionsDuringCleanup()
    {
        var runtime = new FakeJsRuntime();
        var module = FakeJsModule.WithHandler("connect", _ => JsonSerializer.SerializeToElement(new { }));
        module.Handlers["disconnect"] = _ => throw new JSDisconnectedException("gone");
        runtime.Modules.Enqueue(module);
        var host = new JsInteropHybridHost(runtime);
        await host.InitializeAsync();

        await host.DisposeAsync();

        Assert.True(module.Disposed);
    }

    private sealed class FakeJsRuntime : IJSRuntime
    {
        public List<string> ImportedPaths { get; } = [];

        public List<FakeJsModule> CreatedModules { get; } = [];

        public Queue<FakeJsModule> Modules { get; } = new();

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
            InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (identifier != "import")
            {
                throw new NotSupportedException($"Unexpected JS call '{identifier}'.");
            }

            string path = Assert.IsType<string>(args![0]);
            ImportedPaths.Add(path);
            FakeJsModule module = Modules.Dequeue();
            CreatedModules.Add(module);
            return ValueTask.FromResult((TValue)(object)module);
        }
    }

    private sealed class FakeJsModule : IJSObjectReference
    {
        public Dictionary<string, Func<object?[], object?>> Handlers { get; } = new(StringComparer.Ordinal);

        public List<(string Identifier, object?[] Args)> Calls { get; } = [];

        public bool Disposed { get; private set; }

        public static FakeJsModule WithHandler(string identifier, Func<object?[], object?> handler)
        {
            var module = new FakeJsModule();
            module.Handlers[identifier] = handler;
            return module;
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
            InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            cancellationToken.ThrowIfCancellationRequested();
            object?[] arguments = args ?? [];
            Calls.Add((identifier, arguments));
            if (identifier == "disconnect" && Handlers.TryGetValue(identifier, out Func<object?[], object?>? disconnect))
            {
                disconnect(arguments);
                return default;
            }

            if (identifier == "disconnect")
            {
                return default;
            }

            object? result = Handlers[identifier](arguments);
            return ValueTask.FromResult((TValue)result!);
        }

        public ValueTask DisposeAsync()
        {
            Disposed = true;
            return ValueTask.CompletedTask;
        }
    }
}
