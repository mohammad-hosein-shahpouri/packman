using Microsoft.AspNetCore.Identity;
using PackManCore.ViewModels.Accounts.Login;
using StackExchange.Redis;

namespace PackManApplication.Managers;

public class AccountManager(IApplicationDbContext dbContext,
    IDatabase cacheDbContext,
    IPasswordHasher<User> passwordHasher,
    ITokenServices tokenServices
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
                ValidUntil = DateTime.UtcNow.AddHours(1)
            };

            return ApiResponse.Success(response);
        }
        catch (Exception e)
        {
            throw;
        }
    }
}
