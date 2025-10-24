using FastEndpoints;
using PackManCore.Common;
using PackManServer.ViewModels.Users.DeleteUser;

namespace PackManServer.Endpoints.Users.DeleteUser;

public class DeleteUserEndpoint : Endpoint<DeleteUserRequest, ApiResponse<DeleteUserResponse>>
{
    public override void Configure()
    {
        Delete("/{Id}");
        Group<UsersGroup>();
        //base.Configure();
    }

    public override Task HandleAsync(DeleteUserRequest req, CancellationToken ct)
    {
        return base.HandleAsync(req, ct);
    }
}
