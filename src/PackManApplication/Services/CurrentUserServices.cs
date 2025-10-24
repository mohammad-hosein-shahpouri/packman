using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace PackManApplication.Services;

public class CurrentUserServices(IHttpContextAccessor httpContextAccessor) : ICurrentUserServices
{
    public bool IsAuthenticated => httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
    public string? UserName => httpContextAccessor.HttpContext?.User?.Identity?.Name;

    public int UserId => IsAuthenticated ? Convert.ToInt32(httpContextAccessor.HttpContext?.User?.FindFirstValue("user_id")) : throw new InvalidOperationException();

    //public int RoleId => IsAuthenticated ? cacheService.GetRole(UserId) : throw new InvalidOperationException();
}
