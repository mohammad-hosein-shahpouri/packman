using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PackManCore.ViewModels.Users.CreateUser;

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
    public async Task<ApiResponse<Guid>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = request.Adapt<User>();

            var result = await base.CreateAsync(user, user.UserName!);
            return result.Succeeded ? ApiResponse.Success(user.Id) : ApiResponse.Failure<Guid>(result.Errors);
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            return ApiResponse.Error<Guid>(e);
        }
    }
}
