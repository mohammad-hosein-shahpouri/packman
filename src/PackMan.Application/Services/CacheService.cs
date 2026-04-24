namespace PackMan.Application.Services;

public class CacheService(IDatabase cacheDb) : ICacheService
{
    #region Role

    //public int GetRole(int userId)
    //{
    //    var cacheKey = $"NatilusCafeRestaurant:User:{userId}:Role";

    //    var cacheResult = memoryCache.Get<int>(cacheKey);
    //    if (cacheResult is 0)
    //    {
    //        using var scope = scopeFactory.CreateScope();
    //        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

    //        var roleId = dbContext.Set<UserRole>()
    //            .Where(w => w.UserId == userId)
    //            .Select(s => s.RoleId)
    //            .First();

    //        SetRole(userId, roleId);

    //        return roleId;
    //    }
    //    return cacheResult;
    //}

    //public async Task<int> GetRoleAsync(int userId, CancellationToken cancellationToken)
    //{
    //    var cacheKey = $"NatilusCafeRestaurant:User:{userId}:Role";

    //    var cacheResult = memoryCache.Get<int>(cacheKey);
    //    if (cacheResult is 0)
    //    {
    //        using var scope = scopeFactory.CreateScope();
    //        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

    //        var roleId = await dbContext.Set<UserRole>()
    //            .Where(w => w.UserId == userId)
    //            .Select(s => s.RoleId)
    //            .FirstAsync(cancellationToken);

    //        SetRole(userId, roleId);

    //        return roleId;
    //    }
    //    return cacheResult;
    //}

    //public void SetRole(int userId, int roleId)
    //{
    //    var cacheKey = $"NatilusCafeRestaurant:User:{userId}:Role";
    //    memoryCache.Set<int>(cacheKey, roleId, CacheExpiry);
    //}

    #endregion Role

    #region Repository

    public async Task SetRepository(Repository repository, TimeSpan? expiry = null)
    {
        var cacheKey = GetRepositoryCacheKey(repository.Name);
        var cacheEntries = new HashEntry[]
        {
            new HashEntry(nameof(repository.Id), repository.Id.ToString()),
            new HashEntry("Name", repository.Name),
            new HashEntry("RemoteUrl", repository.RemoteUrl),
            new HashEntry("IsFlat", repository.IsFlat),
            new HashEntry("IsPublic", repository.IsPublic),
            new("StorageClassId", repository.StorageClassId.ToString()),
        };
        await cacheDb.HashSetAsync(cacheKey, cacheEntries);
        if (expiry.HasValue)
            await cacheDb.KeyExpireAsync(cacheKey, expiry);
    }

    public async Task SetMetadata(Repository repository, IEnumerable<Artifact> artifacts, TimeSpan? expiry = null)
    {
        var cacheKey = GetRepositoryMetadataCacheKey(repository.Name);
        var cacheEntries = artifacts
            .Select(m => new HashEntry(m.Path, m.Etag))
            .ToArray();
        await cacheDb.HashSetAsync(cacheKey, cacheEntries);
        if (expiry.HasValue)
            await cacheDb.KeyExpireAsync(cacheKey, expiry);
    }

    public Task SetMetadata(Repository repository, TimeSpan? expiry = null)
        => SetMetadata(repository, repository.Artifacts, expiry);

    #endregion Repository

    private static string GetRepositoryCacheKey(string repositoryName)
        => $"PackMan:Repository:{repositoryName}";

    private static string GetRepositoryMetadataCacheKey(string repositoryName)
        => $"PackMan:Repository:{repositoryName}:Metadata";
}
