using PackMan.Domain.ViewModels.Users.DeleteUser;

namespace PackMan.WebApi.Endpoints.Users.DeleteUser;

public class DeleteUserEndpoint : Endpoint<DeleteUserRequest, ApiResponse>
{
    public override void Configure()
    {
        Delete("/{Id}");
        Group<UsersGroup>();
    }

    public override Task<ApiResponse> ExecuteAsync(DeleteUserRequest req, CancellationToken ct)
    {
        var userManager = Resolve<IUserManager>();
        var result = userManager.DeleteUserAsync(req, ct);
        return result;
    }
}
