using Microsoft.Identity.Client;
using Veritas.Application;
using Veritas.Infrastructure;

namespace Veritas.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApiDI (this IServiceCollection services,IConfiguration configuration)
    {
        services.AddApplicationDI()
                .AddInfrustructureDI(configuration);
        return services;
    }
}
