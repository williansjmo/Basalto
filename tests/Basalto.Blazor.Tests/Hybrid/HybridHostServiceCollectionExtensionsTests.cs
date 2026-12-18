using Basalto.Blazor.Hybrid;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace Basalto.Blazor.Tests.Hybrid;

public sealed class HybridHostServiceCollectionExtensionsTests
{
    [Fact]
    public void AddBasaltoHybridHost_RegistersDefaultHostAsSingleton()
    {
        using var context = new BunitContext();

        IServiceCollection returned = context.Services.AddBasaltoHybridHost();

        Assert.Same(context.Services, returned);
        Assert.Contains(
            context.Services,
            descriptor => descriptor.ServiceType == typeof(IHybridHost) &&
                descriptor.ImplementationType == typeof(JsInteropHybridHost) &&
                descriptor.Lifetime == ServiceLifetime.Singleton);
    }

    [Fact]
    public void AddBasaltoHybridHost_Generic_RegistersCustomHostAndDoesNotOverride()
    {
        using var context = new BunitContext();

        context.Services.AddBasaltoHybridHost<FakeHost>();
        context.Services.AddBasaltoHybridHost<SecondHost>();

        ServiceDescriptor descriptor = Assert.Single(
            context.Services,
            descriptor => descriptor.ServiceType == typeof(IHybridHost));
        Assert.Equal(typeof(FakeHost), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime);
    }

    [Fact]
    public void AddBasaltoHybridHost_ValidatesServices()
    {
        IServiceCollection services = null!;
        Assert.Equal(
            "services",
            Assert.Throws<ArgumentNullException>(() => services.AddBasaltoHybridHost()).ParamName);
        Assert.Equal(
            "services",
            Assert.Throws<ArgumentNullException>(() => services.AddBasaltoHybridHost<FakeHost>()).ParamName);
    }

    private sealed class FakeHost : IHybridHost
    {
        public HybridHostState State => HybridHostState.Default;

        public event EventHandler<HybridHostStateChangedEventArgs>? StateChanged
        {
            add { }
            remove { }
        }
    }

    private sealed class SecondHost : IHybridHost
    {
        public HybridHostState State => HybridHostState.Default;

        public event EventHandler<HybridHostStateChangedEventArgs>? StateChanged
        {
            add { }
            remove { }
        }
    }
}
