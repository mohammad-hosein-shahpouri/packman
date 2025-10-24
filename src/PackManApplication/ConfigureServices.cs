using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PackManApplication.Persistence;
using StackExchange.Redis;

namespace PackManApplication;

public static class ConfigureServices
{
    public static IServiceCollection AddPackManApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("postgres")));

        services.AddRedis(configuration);

        return services;
    }

    private static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(cfg =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("redis")!).GetDatabase());

        return services;
    }
}
