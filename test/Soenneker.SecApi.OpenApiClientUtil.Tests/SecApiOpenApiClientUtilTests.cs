using Soenneker.SecApi.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;
using System.Threading.Tasks;

namespace Soenneker.SecApi.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class SecApiOpenApiClientUtilTests : HostedUnitTest
{
    private readonly ISecApiOpenApiClientUtil _client;

    public SecApiOpenApiClientUtilTests(Host host) : base(host)
    {
        _client = Resolve<ISecApiOpenApiClientUtil>(true);
    }

    [Test]
    public async Task ReusesTheClientWithinTheScope()
    {
        var first = await _client.Get();
        var second = await _client.Get();
        await Assert.That(ReferenceEquals(first, second)).IsTrue();
    }
}

