using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PackManCore.Entities.BaseEntities;
using Role = PackManCore.Entities.Role;

namespace PackManApplication.Persistence;

public class ApplicationDbContext : IdentityDbContext<User, Role, Guid, UserClaim, UserRole, IdentityUserLogin<Guid>, RoleClaim, IdentityUserToken<Guid>>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUserService currentUserService) : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        if (IsDevelopment) optionsBuilder.EnableSensitiveDataLogging();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var domainAssembly = AppDomain.CurrentDomain.Load("PackManCore");
        modelBuilder.ApplyConfigurationsFromAssembly(domainAssembly);
        modelBuilder.ApplyConfiguration(new User());
        modelBuilder.ApplyConfiguration(new Role());
        modelBuilder.ApplyConfiguration(new UserRole());
        modelBuilder.ApplyConfiguration(new RoleClaim());
        modelBuilder.ApplyConfiguration(new UserClaim());
        modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified && entry.Entity.Id == Guid.Empty)
            {
                // Entity has empty GUID, treat as new
                entry.State = EntityState.Added;
                entry.Entity.Id = Guid.CreateVersion7();
            }
            else if (entry.State == EntityState.Detached && entry.Entity.Id == Guid.Empty)
            {
                // Detached entity with empty GUID
                entry.State = EntityState.Added;
                entry.Entity.Id = Guid.CreateVersion7();
            }
            else if (entry.State == EntityState.Added && entry.Entity.Id == Guid.Empty)
            {
                // Already marked as Added but no GUID
                entry.Entity.Id = Guid.CreateVersion7();
            }

            //// Set CreatedOn for new entities
            //if (entry.State == EntityState.Added && entry.Entity.CreatedOn == default)
            //{
            //    entry.Entity.CreatedOn = DateTime.UtcNow;
            //}
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
