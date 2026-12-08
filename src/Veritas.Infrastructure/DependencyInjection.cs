using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Veritas.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Identity.Client;
using Veritas.Infrastructure.Repository;
using Veritas.Application.Repository;
using Microsoft.AspNetCore.WebSockets;
using Veritas.Application.Common.Interfaces;

namespace Veritas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrustructureDI (this IServiceCollection services,IConfiguration configuration)
    {
        //DbContext
            services.AddDbContext<VeritasDbContext>(optioins => optioins.UseSqlServer(
                configuration.GetConnectionString("Database")));

            //repos
            services.AddScoped<ILoadBatchRepository, LoadBatchRepository>();
            services.AddScoped<IRuleSetRepository, RuleSetRepository> ();
            services.AddScoped<ISourceSystemRepository, SourceSystemRepository>();
            services.AddScoped<IQuarantineItemRepository, QuarantineItemRepository>();
            

            //unit of work

            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<VeritasDbContext>());


            //register repos
            return services;
        }
       
      

    
   
    
    



}
