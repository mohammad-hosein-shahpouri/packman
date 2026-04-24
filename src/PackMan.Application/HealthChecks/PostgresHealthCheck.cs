using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace PackMan.Application.HealthChecks;

public class PostgresHealthCheck(IConfiguration configuration, ILogger<PostgresHealthCheck> logger) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var connectionString = configuration.GetConnectionString("postgres");
            using (var connection = new NpgsqlConnection(connectionString))
            {
                if (connection.State != ConnectionState.Open) await connection.OpenAsync(cancellationToken);

                if (connection.State == ConnectionState.Open)
                {
                    await connection.CloseAsync();
                    logger.LogInformation("Postgres is healthy.");
                    return HealthCheckResult.Healthy("Postgres is healthy.");
                }
            }

            logger.LogWarning("Postgres is not responding correctly");
            return new HealthCheckResult(context.Registration.FailureStatus, "Postgres is not responding correctly.");
        }
        catch (Exception e)
        {
            logger.LogError("Postgres is down: {Message}", e.Message);
            return new HealthCheckResult(context.Registration.FailureStatus, "Postgres is down.");
        }
    }
}
