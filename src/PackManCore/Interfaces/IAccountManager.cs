using PackManCore.Common;
using PackManCore.ViewModels.Accounts.Login;

namespace PackManCore.Interfaces;

public interface IAccountManager
{
    Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}
