using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PackManCore.ViewModels.Users.CreateUser;
using PackManCore.ViewModels.Users.DeleteUser;
using PackManCore.ViewModels.Users.GetUser;
using PackManCore.ViewModels.Users.GetUserList;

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

    public async Task<ApiResponse> DeleteUserAsync(DeleteUserRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await Users.FirstOrDefaultAsync(f => f.Id == request.Id, cancellationToken);
            if (user is null)
                return ApiResponse.NotFound<Guid>();

            var result = await base.DeleteAsync(user);
            return result.Succeeded ? ApiResponse.Success(user.Id) : ApiResponse.Failure<Guid>(result.Errors);
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            return ApiResponse.Error<Guid>(e);
        }
    }

    public async Task<ApiResponse<IEnumerable<GetUserListResponse>>> GetUserListAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var users = await Users
                .ProjectToType<GetUserListResponse>()
                .ToListAsync(cancellationToken);

            return ApiResponse.Success<IEnumerable<GetUserListResponse>>(users);
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            return ApiResponse.Error<IEnumerable<GetUserListResponse>>(e);
        }
    }

    public async Task<ApiResponse<GetUserResponse>> GetUserAsync(GetUserRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await Users
                .Where(w => w.Id == request.Id)
                .ProjectToType<GetUserResponse>()
                .FirstOrDefaultAsync(cancellationToken);
            return user is null
                ? ApiResponse.NotFound<GetUserResponse>()
                : ApiResponse.Success(user);
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            return ApiResponse.Error<GetUserResponse>(e);
        }
    }

    public async Task<ApiResponse> UpdateUserAsync(GetUserResponse request, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await Users
                .FirstOrDefaultAsync(f => f.Id == request.Id, cancellationToken);
            if (user is null)
                return ApiResponse.NotFound();

            request.Adapt(user);
            var result = await base.UpdateAsync(user);
            return result.Succeeded ? ApiResponse.Success() : ApiResponse.Failure(result.Errors);
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            return ApiResponse.Error(e);
        }
    }
}
