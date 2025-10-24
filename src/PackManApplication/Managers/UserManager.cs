using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PackManCore.Entities;

namespace PackManApplication.Managers;

public class UserManager(IApplicationDbContext dbContext,
    IdentityErrorDescriber errors,
    ILookupNormalizer keyNormalizer,
    ILogger<UserManager> logger,
    IOptions<IdentityOptions> options,
    IPasswordHasher<User> passwordHasher,
    IEnumerable<IPasswordValidator<User>> passwordValidators,
    IServiceProvider services,
    IUserStore<User> userStore,
    IEnumerable<IUserValidator<User>> userValidators,
    ICurrentUserServices currentUserService) : UserManager<User>(userStore, options, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services,
        logger), IUserManager

{
    //public async Task<ApiResponse<int>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    //{
    //    throw new NotImplementedException();
    //    //try
    //    //{
    //    //    var user = request.Adapt<User>();
    //    //    user.Roles = new List<UserRole> { new() { RoleId = request.RoleId } };

    //    //    var result = await base.CreateAsync(user, user.UserName!);
    //    //    return !result.Succeeded ? ApiResponse.Failure<int>(result.Errors) : ApiResponse.Success(user.Id);
    //    //}
    //    //catch (Exception e)
    //    //{
    //    //    Logger.LogError(e, e.Message);
    //    //    return ApiResponse.Error<int>(e);
    //    //}
    //}
}
