using FastEndpoints;
using PackManCore.Common;
using PackManServer.ViewModels.Users.UpdateUser;

namespace PackManServer.Endpoints.Users.UpdateUser;

public class UpdateUserEndpoint : Endpoint<UpdateUserRequest, ApiResponse<UpdateUserResponse>>
{
    public override void Configure()
    {
        Put("/{Id}");
        Group<UsersGroup>();
        //base.Configure();
    }

    public override Task HandleAsync(UpdateUserRequest req, CancellationToken ct)
    {
        return base.HandleAsync(req, ct);
    }
}
