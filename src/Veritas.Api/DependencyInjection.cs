using Microsoft.AspNetCore;
using Microsoft.Identity.Client;
using Veritas.Api.Middleware;
using Veritas.Application;
using Veritas.Application.Common.Interfaces;
using Veritas.Infrastructure;

namespace Veritas.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApiDIServices (this IServiceCollection services,IConfiguration configuration)
    {
        services.AddApplicationDI()
                .AddInfrustructureDI(configuration)
                .AddHttpContextAccessor()
                .AddScoped<ICurrentUser, CurrentUser>();
        return services;
        
    }
    public static IWebHostBuilder AddApiDiwebHost(this ConfigureWebHostBuilder webHost)
    {
        webHost.UseUrls("http://*:5000;https://*:5001");
        return webHost;
    }
    
}
