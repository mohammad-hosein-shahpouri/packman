using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PackManApplication.Managers;
using PackManApplication.Persistence;
using PackManApplication.Services;
using StackExchange.Redis;

namespace PackManApplication;

public static class ConfigureServices
{
    public static IServiceCollection AddPackManApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentity<User, PackManCore.Entities.Role>(action =>
        {
            var upper = "ABCDEFGHIJKLMNOPQRSTUVWZYZ";
            var lower = "abcdefghijklmnopqrstuvwxyz";
            var numbers = "0123456789";
            var special = "_-.";
            action.SignIn.RequireConfirmedAccount = false;

            action.User.AllowedUserNameCharacters = upper + lower + numbers + special;
            action.User.RequireUniqueEmail = false;

            action.Password.RequireDigit = false;
            action.Password.RequiredLength = 5;
            action.Password.RequireLowercase = false;
            action.Password.RequireNonAlphanumeric = false;
            action.Password.RequireUppercase = false;
            action.Password.RequiredUniqueChars = 0;
        }).AddDefaultTokenProviders()
       .AddEntityFrameworkStores<ApplicationDbContext>();

        services
            .AddPostgres(configuration)
            .AddRedis(configuration)
            .AddMapster()
            .AddServices()
            .AddManagers();

        return services;
    }

    private static IServiceCollection AddManagers(this IServiceCollection services)
    {
        services.AddScoped<IUserManager, UserManager>()
            .AddScoped<IAccountManager, AccountManager>();
        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddTransient<ICurrentUserServices, CurrentUserServices>();
        services.AddSingleton<ITokenServices, TokenServices>();
        return services;
    }

    private static IServiceCollection AddMapster(this IServiceCollection services)
    {
        var config = TypeAdapterConfig.GlobalSettings;

        IList<IRegister> registers = config.Scan(AppDomain.CurrentDomain.GetAssemblies());

        config.Apply(registers);
        services.AddScoped(s => config);
        return services;
    }

    private static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(cfg =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("redis")!).GetDatabase());

        return services;
    }

    private static IServiceCollection AddPostgres(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
          options.UseNpgsql(configuration.GetConnectionString("postgres")));

        services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

        return services;
    }
}
