using Microsoft.Extensions.Diagnostics.HealthChecks;
using Veritas.Infrastructure.Persistence;

namespace Veritas.Api.Health;

public class DatabaseHealth(VeritasDbContext veritasDbContext) :IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,
        CancellationToken token = default)
    {
        try
        {
            //Tests if Database can connnect 
            var canConnect = await veritasDbContext.Database.CanConnectAsync(token);
            return canConnect
                ? HealthCheckResult.Healthy("Connected to Database...")
                : HealthCheckResult.Unhealthy("Cannot connect to Database....");

        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Database Health check failed", ex);
        }
    }
}
