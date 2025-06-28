using Microsoft.AspNetCore.Builder;

namespace ViteDevProxy;

public static class WebApplicationBuilderExtensions
{
    public static void MapViteDevProxy(this WebApplication app)
    {
        app.MapReverseProxy();
    }
}