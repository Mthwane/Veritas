using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class VeritasDbContextFactory : IDesignTimeDbContextFactory<VeritasDbContext>
{
    public VeritasDbContext CreateDbContext(string[] args)
    {
        // EF Core automatically sets the directory to the Startup Project (Veritas.Api)
        var basePath = Directory.GetCurrentDirectory();

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddUserSecrets(Assembly.Load("Veritas.Api"), optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("Database");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'Database' not found. Ensure User Secrets are configured correctly for the Veritas.Api project.");
        }

        var optionBuilder = new DbContextOptionsBuilder<VeritasDbContext>();
        optionBuilder.UseSqlServer(connectionString);
        return new VeritasDbContext(optionBuilder.Options);
    }
}
