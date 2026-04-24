using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using PackMan.Application.Persistence.Generators;
using Role = PackMan.Domain.Entities.Role;

namespace PackMan.Application.Persistence;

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

        var domainAssembly = AppDomain.CurrentDomain.Load("PackMan.Domain");
        modelBuilder.ApplyConfigurationsFromAssembly(domainAssembly);
        modelBuilder.ApplyConfiguration(new User());
        modelBuilder.ApplyConfiguration(new Role());
        modelBuilder.ApplyConfiguration(new UserRole());
        modelBuilder.ApplyConfiguration(new RoleClaim());
        modelBuilder.ApplyConfiguration(new UserClaim());
        modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");


        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Find all Guid properties (or specifically Primary Keys)
            var properties = entityType.GetProperties()
                .Where(p => p.ClrType == typeof(Guid));

            foreach (var property in properties)
            {
                // Set the generator for Guid v7
                property.SetValueGeneratorFactory((_, _) => new GuidV7Generator());
                property.ValueGenerated = ValueGenerated.OnAdd;
            }
        }
    }
}
