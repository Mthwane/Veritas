using Microsoft.Extensions.DependencyInjection;
using Veritas.Application.Dtos.Handlers.LoadBatchSlice;
using Veritas.Application.Dtos.Handlers.SourceSystemSlice;
namespace Veritas.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationDI (this IServiceCollection services)
    {
        //Handlers
       
        services.AddScoped<SourceSystemService>();
        services.AddScoped<LoadBatchService>();


        return services;
    }

}
