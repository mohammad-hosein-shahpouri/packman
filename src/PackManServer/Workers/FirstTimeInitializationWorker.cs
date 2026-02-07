
using Microsoft.EntityFrameworkCore;
using PackManCore.Entities;
using PackManCore.Enums;

namespace PackManServer.Workers;

public class FirstTimeInitializationWorker : BackgroundService
{
    private readonly IApplicationDbContext dbContext;
    private readonly ILogger<FirstTimeInitializationWorker> logger;
    public FirstTimeInitializationWorker(IServiceScopeFactory scopeFactory, ILogger<FirstTimeInitializationWorker> logger)
    {
        this.logger = logger;
        var scope = scopeFactory.CreateScope();
        this.dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await CreateDefaultStorageClassIfNotExists(stoppingToken);
        await CreateDefaultFullAccessRoleIfNotExists(stoppingToken);
    }

    async Task CreateDefaultStorageClassIfNotExists(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Checking for default storage class...");
        var storageClassExists = await dbContext
             .Set<StorageClass>()
             .AnyAsync(a => a.Name == "default");

        if (storageClassExists)
        {
            logger.LogInformation("Default storage class exists.");
            return;
        }

        logger.LogInformation("Default storage class does not exists.");
        logger.LogInformation("Creating default storage class");

        var isUnix = Environment.OSVersion.Platform == PlatformID.Unix;
        var defaultLocalDirectory = "/var/lib/packman/data";

        if (!Directory.Exists(defaultLocalDirectory))
        {
            Directory.CreateDirectory(defaultLocalDirectory);
            logger.LogInformation("Directory {Directory} created.", defaultLocalDirectory);
        }
        else logger.LogInformation("Directory {Directory} exists.", defaultLocalDirectory);

        var defaultStorageClass = new StorageClass()
        {
            Id = Guid.CreateVersion7(),
            Name = "default",
            Kind = EnumStorageClassKind.Local,
            LocalDataDirectory = defaultLocalDirectory
        };

        await dbContext.Set<StorageClass>().AddAsync(defaultStorageClass, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Storage class 'default' created.");
    }

    async Task CreateDefaultFullAccessRoleIfNotExists(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Checking for admin role...");
        var roleExists = await dbContext
             .Set<Role>()
             .AnyAsync(a => a.Name == "admin");

        if (roleExists)
        {
            logger.LogInformation("Admin role exists.");
            return;
        }

        logger.LogInformation("Admin role does not exists.");
        logger.LogInformation("Creating admin role");

        var defaultRole = new Role()
        {
            Id = Guid.CreateVersion7(),
            Name = "admin",
            NormalizedName = "ADMIN"
        };

        await dbContext.Set<Role>().AddAsync(defaultRole, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Role 'admin' created.");
    }
}
