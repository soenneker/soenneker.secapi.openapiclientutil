using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.SecApi.HttpClients.Registrars;
using Soenneker.SecApi.OpenApiClientUtil.Abstract;

namespace Soenneker.SecApi.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class SecApiOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="SecApiOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddSecApiOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddSecApiOpenApiHttpClientAsSingleton()
                .TryAddSingleton<ISecApiOpenApiClientUtil, SecApiOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="SecApiOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddSecApiOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddSecApiOpenApiHttpClientAsSingleton()
                .TryAddScoped<ISecApiOpenApiClientUtil, SecApiOpenApiClientUtil>();

        return services;
    }
}
