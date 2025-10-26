using PackManCore.ViewModels.Users.DeleteUser;

namespace PackManServer.Endpoints.Users.DeleteUser;

public class DeleteUserEndpoint : Endpoint<DeleteUserRequest, ApiResponse<Guid>>
{
    public override void Configure()
    {
        Delete("/{Id}");
        Group<UsersGroup>();
    }

    public override Task<ApiResponse<Guid>> ExecuteAsync(DeleteUserRequest req, CancellationToken ct)
    {
        var userManager = Resolve<IUserManager>();
        var result = userManager.DeleteUserAsync(req, ct);
        return result;
    }
}
