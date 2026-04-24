using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using TokenOptions = PackManCore.Options.TokenOptions;

namespace PackManCore;

public static class ConfigureServices
{
    public static IServiceCollection AddPackManCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TokenOptions>(configuration.GetSection(TokenOptions.PATH));
        return services;
    }
}
