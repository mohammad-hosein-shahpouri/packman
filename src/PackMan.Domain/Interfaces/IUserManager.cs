using PackManCore.Common;
using PackManCore.ViewModels.Users.CreateUser;
using PackManCore.ViewModels.Users.DeleteUser;
using PackManCore.ViewModels.Users.GetUser;
using PackManCore.ViewModels.Users.GetUserList;

namespace PackManCore.Interfaces;

public interface IUserManager
{
    Task<ApiResponse<Guid>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse> DeleteUserAsync(DeleteUserRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<GetUserResponse>> GetUserAsync(GetUserRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<IEnumerable<GetUserListResponse>>> GetUserListAsync(CancellationToken cancellationToken = default);
    Task<ApiResponse> UpdateUserAsync(GetUserResponse request, CancellationToken cancellationToken = default);
}
