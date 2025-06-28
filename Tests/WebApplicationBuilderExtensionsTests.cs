using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ViteDevProxy;

namespace Tests;

public class WebApplicationBuilderExtensionsTests
{
    [Fact]
    public void MapViteDevProxy_ConfiguresReverseProxyMapping()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddViteDevProxy();
        builder.WebHost.UseTestServer();

        using var app = builder.Build();
        
        var exception = Record.Exception(() => app.MapViteDevProxy());
        
        Assert.Null(exception);
    }

    [Fact]
    public async Task MapViteDevProxy_CanBeCalledOnConfiguredApp()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddViteDevProxy();
        builder.WebHost.UseTestServer();

        using var app = builder.Build();
        app.MapViteDevProxy();

        await app.StartAsync();
        
        Assert.True(app.Services.GetService<IHostApplicationLifetime>() != null);
        
        await app.StopAsync();
    }

    [Fact]
    public void MapViteDevProxy_WithoutAddViteDevProxy_ThrowsException()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();

        using var app = builder.Build();
        
        var exception = Record.Exception(() => app.MapViteDevProxy());
        
        Assert.NotNull(exception);
    }
}