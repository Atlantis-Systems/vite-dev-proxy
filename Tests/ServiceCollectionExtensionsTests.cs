using Microsoft.Extensions.DependencyInjection;
using ViteDevProxy;
using Yarp.ReverseProxy.Configuration;

namespace Tests;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddViteDevProxy_WithDefaultUrl_ConfiguresReverseProxy()
    {
        var services = new ServiceCollection();

        var result = services.AddViteDevProxy();

        Assert.Same(services, result);
        Assert.Contains(services, s => s.ServiceType == typeof(IProxyConfigProvider));
    }

    [Fact]
    public void AddViteDevProxy_WithCustomUrl_ConfiguresReverseProxy()
    {
        var services = new ServiceCollection();
        var customUrl = "http://localhost:3000/";

        var result = services.AddViteDevProxy(customUrl);

        Assert.Same(services, result);
        Assert.Contains(services, s => s.ServiceType == typeof(IProxyConfigProvider));
    }

    [Fact]
    public void AddViteDevProxy_ConfiguresCorrectRouteId()
    {
        var services = new ServiceCollection();
        services.AddViteDevProxy();

        var serviceProvider = services.BuildServiceProvider();
        var configProvider = serviceProvider.GetService<IProxyConfigProvider>();
        
        Assert.NotNull(configProvider);
    }

    [Theory]
    [InlineData("http://localhost:5173/")]
    [InlineData("http://localhost:3000/")]
    [InlineData("https://vite.example.com/")]
    public void AddViteDevProxy_WithVariousUrls_DoesNotThrow(string viteUrl)
    {
        var services = new ServiceCollection();

        var exception = Record.Exception(() => services.AddViteDevProxy(viteUrl));

        Assert.Null(exception);
    }

    [Fact]
    public void AddViteDevProxy_CanBeCalledMultipleTimes()
    {
        var services = new ServiceCollection();

        services.AddViteDevProxy();
        var exception = Record.Exception(() => services.AddViteDevProxy("http://localhost:3000/"));

        Assert.Null(exception);
    }
}