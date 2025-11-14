using Microsoft.EntityFrameworkCore.Infrastructure;

namespace PackManCore.Interfaces;

public interface IApplicationDbContext : IDisposable
{
    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    DbSet<TEntity> Set<TEntity>() where TEntity : class;
}
