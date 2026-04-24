using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TokenOptions = PackMan.Domain.Options.TokenOptions;

namespace PackMan.Domain;

public static class ConfigureServices
{
    public static IServiceCollection AddPackManCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TokenOptions>(configuration.GetSection(TokenOptions.PATH));
        return services;
    }
}
