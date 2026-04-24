using PackMan.Domain.ViewModels.Users.CreateUser;
using PackMan.Domain.ViewModels.Users.DeleteUser;
using PackMan.Domain.ViewModels.Users.GetUser;
using PackMan.Domain.ViewModels.Users.GetUserList;

namespace PackMan.Domain.Interfaces;

public interface IUserManager
{
    Task<ApiResponse<Guid>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse> DeleteUserAsync(DeleteUserRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<GetUserResponse>> GetUserAsync(GetUserRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<IEnumerable<GetUserListResponse>>> GetUserListAsync(CancellationToken cancellationToken = default);
    Task<ApiResponse> UpdateUserAsync(GetUserResponse request, CancellationToken cancellationToken = default);
}
