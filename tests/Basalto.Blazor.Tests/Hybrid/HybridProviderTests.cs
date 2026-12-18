using Basalto.Blazor.Hybrid;
using Basalto.Core.Motion;
using Basalto.Core.Theming;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Basalto.Blazor.Tests.Hybrid;

public sealed class HybridProviderTests
{
    private const string HybridModulePath = "./_content/Basalto.Blazor.Hybrid/basalto.hybrid.js";
    private const string ThemeModulePath = "./_content/Basalto.Blazor/basalto.js";

    [Fact]
    public void Render_AppliesStateAndCascadesSnapshotToChildContent()
    {
        using var context = new BunitContext();
        var host = new FakeHybridHost
        {
            State = new HybridHostState(
                ThemeVariant.Dark,
                new HybridSafeArea(12, 0, 8, 4),
                canGoBack: true,
                MotionPreference.Reduced),
        };
        BunitJSModuleInterop hybridModule = context.JSInterop.SetupModule(HybridModulePath);
        hybridModule.SetupVoid("applyHostState", "dark", 12.0, 0.0, 8.0, 4.0, true, "reduced").SetVoidResult();
        BunitJSModuleInterop themeModule = context.JSInterop.SetupModule(ThemeModulePath);
        themeModule.SetupVoid("setTheme", "dark").SetVoidResult();

        var cut = context.Render<HybridProvider>(parameters => parameters
            .Add(component => component.Host, host)
            .AddChildContent<Probe>());

        cut.MarkupMatches("<span class=\"probe\">Dark|12|0|8|4|True|Reduced</span>");
        Assert.Equal(1, host.InitializeCalls);
        hybridModule.VerifyInvoke("applyHostState", 1);
        themeModule.VerifyInvoke("setTheme", 1);
        JSRuntimeInvocation invocation = Assert.Single(hybridModule.Invocations["applyHostState"]);
        Assert.Equal(
            ["dark", 12.0, 0.0, 8.0, 4.0, true, "reduced"],
            invocation.Arguments);
    }

    [Fact]
    public void Render_ChildMarkupMatchesSnapshot()
    {
        using var context = new BunitContext();
        var host = new FakeHybridHost();
        BunitJSModuleInterop hybridModule = context.JSInterop.SetupModule(HybridModulePath);
        hybridModule.SetupVoid("applyHostState", "system", 0.0, 0.0, 0.0, 0.0, false, "full").SetVoidResult();
        BunitJSModuleInterop themeModule = context.JSInterop.SetupModule(ThemeModulePath);
        themeModule.SetupVoid("setTheme", "system").SetVoidResult();

        var cut = context.Render<HybridProvider>(parameters => parameters
            .Add(component => component.Host, host)
            .AddChildContent("<p id=\"demo\">Hola <strong>Basalto</strong></p>"));

        cut.MarkupMatches("<p id=\"demo\">Hola <strong>Basalto</strong></p>");
    }

    [Fact]
    public void HostStateChanged_ReRendersChildAndAppliesNewState()
    {
        using var context = new BunitContext();
        var host = new FakeHybridHost { State = new HybridHostState(ThemeVariant.Light) };
        BunitJSModuleInterop hybridModule = context.JSInterop.SetupModule(HybridModulePath);
        hybridModule.SetupVoid("applyHostState", "light", 0.0, 0.0, 0.0, 0.0, false, "full").SetVoidResult();
        hybridModule.SetupVoid("applyHostState", "dark", 0.0, 0.0, 0.0, 0.0, true, "full").SetVoidResult();
        BunitJSModuleInterop themeModule = context.JSInterop.SetupModule(ThemeModulePath);
        themeModule.SetupVoid("setTheme", "light").SetVoidResult();
        themeModule.SetupVoid("setTheme", "dark").SetVoidResult();

        var cut = context.Render<HybridProvider>(parameters => parameters
            .Add(component => component.Host, host)
            .AddChildContent<Probe>());
        cut.MarkupMatches("<span class=\"probe\">Light|0|0|0|0|False|Full</span>");

        host.Publish(new HybridHostState(ThemeVariant.Dark, canGoBack: true));

        cut.WaitForAssertion(() => cut.MarkupMatches("<span class=\"probe\">Dark|0|0|0|0|True|Full</span>"));
        cut.WaitForAssertion(() => hybridModule.VerifyInvoke("applyHostState", 2));
        cut.WaitForAssertion(() => themeModule.VerifyInvoke("setTheme", 2));
    }

    [Fact]
    public void Render_WhenInitializeChangesState_AppliesFinalStateAndTheme()
    {
        using var context = new BunitContext();
        var host = new FakeHybridHost
        {
            StateOnInitialize = new HybridHostState(ThemeVariant.HighContrast, new HybridSafeArea(4, 0, 0, 0)),
        };
        BunitJSModuleInterop hybridModule = context.JSInterop.SetupModule(HybridModulePath);
        hybridModule.SetupVoid("applyHostState", "system", 0.0, 0.0, 0.0, 0.0, false, "full").SetVoidResult();
        hybridModule.SetupVoid("applyHostState", "high-contrast", 4.0, 0.0, 0.0, 0.0, false, "full").SetVoidResult();
        BunitJSModuleInterop themeModule = context.JSInterop.SetupModule(ThemeModulePath);
        themeModule.SetupVoid("setTheme", "system").SetVoidResult();
        themeModule.SetupVoid("setTheme", "high-contrast").SetVoidResult();

        var cut = context.Render<HybridProvider>(parameters => parameters
            .Add(component => component.Host, host)
            .AddChildContent<Probe>());

        cut.WaitForAssertion(() =>
            cut.MarkupMatches("<span class=\"probe\">HighContrast|4|0|0|0|False|Full</span>"));
        hybridModule.VerifyInvoke("applyHostState", 1);
        JSRuntimeInvocation apply = Assert.Single(hybridModule.Invocations["applyHostState"]);
        Assert.Equal("high-contrast", apply.Arguments[0]);
        var last = themeModule.Invocations["setTheme"][^1];
        Assert.Equal("high-contrast", last.Arguments[0]);
    }

    [Fact]
    public async Task Dispose_UnsubscribesFromHost()
    {
        var host = new FakeHybridHost();
        var context = new BunitContext();
        BunitJSModuleInterop hybridModule = context.JSInterop.SetupModule(HybridModulePath);
        hybridModule.SetupVoid("applyHostState", "system", 0.0, 0.0, 0.0, 0.0, false, "full").SetVoidResult();
        BunitJSModuleInterop themeModule = context.JSInterop.SetupModule(ThemeModulePath);
        themeModule.SetupVoid("setTheme", "system").SetVoidResult();
        context.Render<HybridProvider>(parameters => parameters
            .Add(component => component.Host, host));
        Assert.Equal(1, host.SubscriberCount);

        await context.DisposeComponentsAsync();
        await context.DisposeAsync();

        Assert.Equal(0, host.SubscriberCount);
    }

    private sealed class Probe : ComponentBase
    {
        [CascadingParameter]
        public HybridHostState State { get; set; } = default!;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "span");
            builder.AddAttribute(1, "class", "probe");
            builder.AddContent(
                2,
                string.Create(
                    System.Globalization.CultureInfo.InvariantCulture,
                    $"{State.Theme}|{State.SafeArea.Top}|{State.SafeArea.Right}|{State.SafeArea.Bottom}|{State.SafeArea.Left}|{State.CanGoBack}|{State.MotionPreference}"));
            builder.CloseElement();
        }
    }

    private sealed class FakeHybridHost : IHybridHost
    {
        private HybridHostState _state = HybridHostState.Default;

        public HybridHostState State
        {
            get => _state;
            set => _state = value;
        }

        public HybridHostState? StateOnInitialize { get; init; }

        public int InitializeCalls { get; private set; }

        public int SubscriberCount => StateChanged?.GetInvocationList().Length ?? 0;

        public event EventHandler<HybridHostStateChangedEventArgs>? StateChanged;

        public ValueTask InitializeAsync(CancellationToken cancellationToken = default)
        {
            InitializeCalls++;
            if (StateOnInitialize is not null)
            {
                Publish(StateOnInitialize);
            }

            return ValueTask.CompletedTask;
        }

        public ValueTask<bool> RequestBackAsync(CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(false);

        public void Publish(HybridHostState state)
        {
            _state = state;
            StateChanged?.Invoke(this, new HybridHostStateChangedEventArgs(state));
        }
    }
}
