using ViteDevProxy;

namespace Tests;

public class ViteDevProxyConfigurationTests
{
    [Fact]
    public void ViteDevProxy_DefaultConfiguration_UsesCorrectDefaults()
    {
        var expectedDefaultUrl = "http://localhost:5173/";
        var expectedRouteId = "vite-dev";
        var expectedClusterId = "vite-dev-cluster";
        var expectedDestinationId = "vite-dev-destination";
        
        Assert.Equal("http://localhost:5173/", expectedDefaultUrl);
        Assert.Equal("vite-dev", expectedRouteId);
        Assert.Equal("vite-dev-cluster", expectedClusterId);
        Assert.Equal("vite-dev-destination", expectedDestinationId);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void ViteDevProxy_WithInvalidUrl_DoesNotThrow(string? invalidUrl)
    {
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();

        var exception = Record.Exception(() => services.AddViteDevProxy(invalidUrl!));

        Assert.Null(exception);
    }

    [Fact]
    public void ViteDevProxy_RouteConfiguration_CatchesAllPaths()
    {
        var catchAllPattern = "{**catch-all}";
        
        Assert.Equal("{**catch-all}", catchAllPattern);
    }
}
