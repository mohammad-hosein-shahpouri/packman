using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace PackMan.Application.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public bool IsAuthenticated => httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    public string UserName => IsAuthenticated ?
        httpContextAccessor.HttpContext!.User.Identity!.Name!
        : throw new InvalidOperationException();

    public Guid UserId => IsAuthenticated ?
        Guid.Parse(httpContextAccessor.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!)
        : throw new InvalidOperationException();

    //public int RoleId => IsAuthenticated ? cacheService.GetRole(UserId) : throw new InvalidOperationException();
}
