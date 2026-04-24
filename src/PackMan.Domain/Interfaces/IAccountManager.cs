using PackMan.Domain.ViewModels.Accounts.GetCurrentUser;
using PackMan.Domain.ViewModels.Accounts.Login;

namespace PackMan.Domain.Interfaces;

public interface IAccountManager
{
    Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<ApiResponse<GetCurrentUserResponse>> GetCurrentUser(CancellationToken cancellationToken = default);
}
