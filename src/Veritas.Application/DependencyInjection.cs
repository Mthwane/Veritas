using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Veritas.Application.Common.Interfaces;
using Veritas.Application.Dtos.Handlers;
using Veritas.Application.Dtos.Handlers.SourceSystem;

namespace Veritas.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationDI (this IServiceCollection services)
    {
        //Handlers
        //loadbatch
        services.AddScoped<CreateLoadBatchHandler>();
        services.AddScoped<GetLoadBatchByIdHandler>();

        //source system
        
        services.AddScoped<GetSourceSystemByIdHandler>();
        services.AddScoped<CreateSourceSystemHandler>();

        return services;
    }

}
