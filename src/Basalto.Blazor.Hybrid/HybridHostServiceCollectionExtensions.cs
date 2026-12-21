using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Basalto.Blazor.Hybrid;

/// <summary>
/// Dependency injection helpers for registering a Blazor Hybrid host bridge.
/// </summary>
public static class HybridHostServiceCollectionExtensions
{
    /// <summary>
    /// Registers the default JavaScript interop hybrid host as a singleton, unless an
    /// <see cref="IHybridHost"/> is already registered.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is null.</exception>
    public static IServiceCollection AddBasaltoHybridHost(this IServiceCollection services) =>
        services.AddBasaltoHybridHost<JsInteropHybridHost>();

    /// <summary>
    /// Registers a custom <typeparamref name="THost"/> implementation as a singleton
    /// <see cref="IHybridHost"/>, unless one is already registered.
    /// </summary>
    /// <typeparam name="THost">Host implementation type.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is null.</exception>
    public static IServiceCollection AddBasaltoHybridHost<THost>(this IServiceCollection services)
        where THost : class, IHybridHost
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton<IHybridHost, THost>();
        return services;
    }
}
