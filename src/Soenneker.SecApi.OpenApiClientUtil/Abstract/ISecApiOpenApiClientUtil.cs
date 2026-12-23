using Soenneker.SecApi.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.SecApi.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface ISecApiOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached SEC API client.</summary>
    ValueTask<SecApiOpenApiClient> Get(CancellationToken cancellationToken = default);
}

