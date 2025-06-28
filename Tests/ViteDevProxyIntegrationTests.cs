using Microsoft.Extensions.DependencyInjection;
using ViteDevProxy;
using Yarp.ReverseProxy.Configuration;

namespace Tests;

public class ViteDevProxyConfigurationValidationTests
{
    [Fact]
    public void ViteDevProxy_Configuration_CreatesValidRouteConfig()
    {
        var services = new ServiceCollection();
        services.AddViteDevProxy("http://localhost:3000/");

        var serviceProvider = services.BuildServiceProvider();
        var configProvider = serviceProvider.GetRequiredService<IProxyConfigProvider>();
        var config = configProvider.GetConfig();

        Assert.NotNull(config);
        Assert.Single(config.Routes);
        Assert.Single(config.Clusters);
    }

    [Fact]
    public void ViteDevProxy_RouteConfig_HasCorrectProperties()
    {
        var services = new ServiceCollection();
        services.AddViteDevProxy();

        var serviceProvider = services.BuildServiceProvider();
        var configProvider = serviceProvider.GetRequiredService<IProxyConfigProvider>();
        var config = configProvider.GetConfig();

        var route = config.Routes.First();
        Assert.Equal("vite-dev", route.RouteId);
        Assert.Equal("vite-dev-cluster", route.ClusterId);
        Assert.Equal("{**catch-all}", route.Match.Path);
    }

    [Fact]
    public void ViteDevProxy_ClusterConfig_HasCorrectDestination()
    {
        var customUrl = "http://localhost:8080/";
        var services = new ServiceCollection();
        services.AddViteDevProxy(customUrl);

        var serviceProvider = services.BuildServiceProvider();
        var configProvider = serviceProvider.GetRequiredService<IProxyConfigProvider>();
        var config = configProvider.GetConfig();

        var cluster = config.Clusters.First();
        Assert.Equal("vite-dev-cluster", cluster.ClusterId);
        Assert.Single(cluster.Destinations);
        Assert.Equal(customUrl, cluster.Destinations["vite-dev-destination"].Address);
    }

    [Theory]
    [InlineData("http://localhost:5173/")]
    [InlineData("https://vite-dev.example.com/")]
    [InlineData("http://192.168.1.100:3000/")]
    public void ViteDevProxy_WithDifferentUrls_ConfiguresCorrectly(string viteUrl)
    {
        var services = new ServiceCollection();
        services.AddViteDevProxy(viteUrl);

        var serviceProvider = services.BuildServiceProvider();
        var configProvider = serviceProvider.GetRequiredService<IProxyConfigProvider>();
        var config = configProvider.GetConfig();

        var destination = config.Clusters.First().Destinations.First().Value;
        Assert.Equal(viteUrl, destination.Address);
    }
}