using FastEndpoints;
using PackManCore.Common;
using PackManServer.ViewModels.Users.GetUser;

namespace PackManServer.Endpoints.Users.GetUser;

public class GetUserEndpoint : Endpoint<GetUserRequest, ApiResponse<GetUserResponse>>
{
    public override void Configure()
    {
        Get("/{Id}");
        Group<UsersGroup>();
        //base.Configure();
    }

    public override Task HandleAsync(GetUserRequest req, CancellationToken ct)
    {
        return base.HandleAsync(req, ct);
    }
}
