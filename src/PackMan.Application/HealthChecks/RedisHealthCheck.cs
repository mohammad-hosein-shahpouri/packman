using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace PackMan.Application.HealthChecks;

public class RedisHealthCheck(IConfiguration configuration, ILogger<RedisHealthCheck> logger) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var connectionString = configuration.GetConnectionString("redis")!;
            using var connection = ConnectionMultiplexer.Connect(connectionString);

            var database = connection.GetDatabase();
            var result = await database.ExecuteAsync("PING");

            if (result != null && result.ToString()!.Equals("PONG", StringComparison.OrdinalIgnoreCase))
            {
                logger.LogInformation("Redis is healthy.");
                return HealthCheckResult.Healthy("Redis is healthy.");
            }

            logger.LogWarning("Redis is not responding correctly.");
            return HealthCheckResult.Unhealthy("Redis is not responding correctly.");
        }
        catch (Exception e)
        {
            logger.LogError("Redis is down: {Message}", e.Message);
            return new HealthCheckResult(context.Registration.FailureStatus, "Redis is down.");
        }
    }
}
