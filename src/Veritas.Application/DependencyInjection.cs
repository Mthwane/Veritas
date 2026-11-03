using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Veritas.Application.Dtos.Handlers;

namespace Veritas.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationDI (this IServiceCollection services)
    {
        //Handlers
        services.AddScoped<CreateLoadBatchHandler>();
        services.AddScoped<GetLoadBatchByIdHandler>();  
        return services;
    }

}
