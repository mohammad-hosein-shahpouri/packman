using FastEndpoints;
using PackManCore.Common;
using PackManServer.ViewModels.Users.CreateUser;

namespace PackManServer.Endpoints.Users.CreateUser;

public class CreateUserEndpoint : Endpoint<CreateUserRequest, ApiResponse<CreateUserResponse>>
{
    public override void Configure()
    {
        Post("/");
        Group<UsersGroup>();
        //base.Configure();
    }

    public override Task HandleAsync(CreateUserRequest req, CancellationToken ct)
    {
        return base.HandleAsync(req, ct);
    }
}
