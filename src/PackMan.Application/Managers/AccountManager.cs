using PackMan.Domain.ViewModels.Accounts.GetCurrentUser;
using PackMan.Domain.ViewModels.Accounts.Login;

namespace PackMan.Application.Managers;

public class AccountManager(IApplicationDbContext dbContext,
    IDatabase cacheDbContext,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenServices,
    ICurrentUserService currentUserService,
    ILogger<AccountManager> logger
    ) : IAccountManager
{
    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await dbContext.Set<User>()
                .AsSplitQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.NormalizedUserName == request.UserNameOrEmailNormalized, cancellationToken);

            if (user is null)
            {
                if (!request.UserNameOrEmailNormalized.Contains('@'))
                    return ApiResponse.NotFound<LoginResponse>();

                user = await dbContext.Set<User>()
                    .AsSplitQuery()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(f => f.NormalizedEmail == request.UserNameOrEmailNormalized, cancellationToken);

                if (user is null)
                    return ApiResponse.NotFound<LoginResponse>();
            }

            var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash!, request.Password);
            if (verifyResult is PasswordVerificationResult.Failed)
                return ApiResponse.InvalidData<LoginResponse>("Invalid credentials.");

            var token = tokenServices.GenerateJwtToken(user);

            var response = new LoginResponse
            {
                Token = token,
                ValidUntil = DateTime.UtcNow.AddDays(31)
            };

            return ApiResponse.Success(response);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<LoginResponse>(e);
        }
    }

    public async Task<ApiResponse<GetCurrentUserResponse>> GetCurrentUser(CancellationToken cancellationToken = default)
    {
        try
        {
            string cacheKey = $"UserInfo:{currentUserService.UserId}";
            var cacheResult = await cacheDbContext.StringGetAsync(cacheKey);
            if (cacheResult.HasValue)
            {
                var cachedUser = JsonSerializer.Deserialize<GetCurrentUserResponse>(cacheResult.ToString());
                return ApiResponse.Success(cachedUser!);
            }

            var user = await dbContext.Set<User>()
                .AsNoTracking()
                .AsSplitQuery()
                .ProjectToType<GetCurrentUserResponse>()
                .FirstAsync(f => f.Id == currentUserService.UserId, cancellationToken);

            //await cacheDbContext.StringSetAsync(cacheKey, JsonSerializer.Serialize(user), TimeSpan.FromDays(1));

            return ApiResponse.Success(user);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<GetCurrentUserResponse>(e);
        }
    }
}
