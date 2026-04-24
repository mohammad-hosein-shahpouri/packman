using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using PackMan.Application.HealthChecks;
using PackMan.Application.Managers;
using PackMan.Application.Persistence;
using PackMan.Application.Services;

namespace PackMan.Application;

public static class ConfigureServices
{
    public static IServiceCollection AddPackManApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentity<User, Domain.Entities.Role>(action =>
        {
            var upper = "ABCDEFGHIJKLMNOPQRSTUVWZYZ";
            var lower = "abcdefghijklmnopqrstuvwxyz";
            var numbers = "0123456789";
            var special = "_-.";
            action.SignIn.RequireConfirmedAccount = false;

            action.User.AllowedUserNameCharacters = upper + lower + numbers + special;
            action.User.RequireUniqueEmail = true;

            action.Password.RequireDigit = false;
            action.Password.RequiredLength = 5;
            action.Password.RequireLowercase = false;
            action.Password.RequireNonAlphanumeric = false;
            action.Password.RequireUppercase = false;
            action.Password.RequiredUniqueChars = 0;
        }).AddDefaultTokenProviders()
       .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            var secretKey = Encoding.UTF8.GetBytes(configuration.GetValue<string>("Authentication:Token:SecretKey")!);
            // var encryptionkey = Encoding.UTF8.GetBytes(configuration.GetValue<string>("Auth:JwtBearer:EncryptionKey"));

            var validationParameters = new TokenValidationParameters
            {
                ClockSkew = TimeSpan.Zero, // default: 5 min
                RequireSignedTokens = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(secretKey),

                RequireExpirationTime = false,
                ValidateLifetime = false,

                ValidAudience = configuration.GetValue<string>("Authentication:Token:Audience"),
                ValidIssuer = configuration.GetValue<string>("Authentication:Token:Issuer"),

                SaveSigninToken = true,
                //  TokenDecryptionKey = new SymmetricSecurityKey(encryptionkey),

                NameClaimType = ClaimTypes.Name,
            };

            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = validationParameters;
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    context.Token = context.Request.Headers.Authorization;
                    return Task.CompletedTask;
                },

                OnChallenge = async context =>
                {
                    context.HandleResponse();

                    context.Response.StatusCode = 401;
                    context.Response.ContentType = "application/json";

                    var payload = ApiResponse.Unauthorized();
                    await context.Response.WriteAsJsonAsync(payload);
                }
            };
        });

        services.AddAuthorization();


        services.AddHealthChecks()
            .AddCheck<PostgresHealthCheck>(nameof(PostgresHealthCheck))
            .AddCheck<RedisHealthCheck>(nameof(RedisHealthCheck));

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
            .AddScoped<IAccountManager, AccountManager>()
            .AddScoped<IRepositoryManager, RepositoryManager>()
            .AddScoped<IStorageClassManager, StorageClassManager>();

        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddTransient<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IProxyService, ProxyService>()
            .AddScoped<ICacheService, CacheService>();

        services.AddSingleton<ITokenService, TokenService>();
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
