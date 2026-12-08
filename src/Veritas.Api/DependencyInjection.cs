using Microsoft.Identity.Client;
using Veritas.Api.Middleware;
using Veritas.Application;
using Veritas.Application.Common.Interfaces;
using Veritas.Infrastructure;

namespace Veritas.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApiDI (this IServiceCollection services,IConfiguration configuration)
    {
        services.AddApplicationDI()
                .AddInfrustructureDI(configuration)
                .AddHttpContextAccessor()
                .AddScoped<ICurrentUser, CurrentUser>();


        return services;
        
    }
}
