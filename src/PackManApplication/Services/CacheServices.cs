namespace PackManApplication.Services;

public class CacheServices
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
}
