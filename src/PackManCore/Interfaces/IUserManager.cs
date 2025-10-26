using PackManCore.Common;
using PackManCore.ViewModels.Users.CreateUser;

namespace PackManCore.Interfaces;

public interface IUserManager
{
    Task<ApiResponse<Guid>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
}
