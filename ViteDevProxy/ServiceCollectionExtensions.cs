using Microsoft.Extensions.DependencyInjection;

namespace ViteDevProxy;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddViteDevProxy(this IServiceCollection services, string viteDevServerUrl = "http://localhost:5173/")
    {
        services.AddReverseProxy()
            .LoadFromMemory(
                [
                    new Yarp.ReverseProxy.Configuration.RouteConfig
                    {
                        RouteId = "vite-dev",
                        Match = new Yarp.ReverseProxy.Configuration.RouteMatch
                        {
                            Path = "{**catch-all}"
                        },
                        ClusterId = "vite-dev-cluster"
                    }
                ],
                [
                    new Yarp.ReverseProxy.Configuration.ClusterConfig
                    {
                        ClusterId = "vite-dev-cluster",
                        Destinations = new Dictionary<string, Yarp.ReverseProxy.Configuration.DestinationConfig>(
                            StringComparer.OrdinalIgnoreCase)
                        {
                            {
                                "vite-dev-destination",
                                new Yarp.ReverseProxy.Configuration.DestinationConfig
                                    { Address = viteDevServerUrl }
                            }
                        }
                    }
                ]);

        return services;
    }
}