using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.SecApi.HttpClients.Abstract;
using Soenneker.SecApi.OpenApiClientUtil.Abstract;
using Soenneker.SecApi.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.SecApi.OpenApiClientUtil;

public sealed class SecApiOpenApiClientUtil : ISecApiOpenApiClientUtil
{
    private readonly AsyncSingleton<SecApiOpenApiClient> _client;

    public SecApiOpenApiClientUtil(ISecApiOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<SecApiOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new SecApiOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<SecApiOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}

