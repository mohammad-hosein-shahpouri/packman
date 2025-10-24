using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PackManApplication.Persistence;

namespace PackManApplication;

public static class ConfigureServices
{
    public static IServiceCollection AddPackManApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("postgres")));

        return services;
    }
}
