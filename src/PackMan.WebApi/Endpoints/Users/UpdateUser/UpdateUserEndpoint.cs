using PackManCore.ViewModels.Users.UpdateUser;

namespace PackManServer.Endpoints.Users.UpdateUser;

public class UpdateUserEndpoint : Endpoint<UpdateUserRequest, ApiResponse<Guid>>
{
    public override void Configure()
    {
        Put("/{Id}");
        Group<UsersGroup>();
    }

    public override Task<ApiResponse<Guid>> ExecuteAsync(UpdateUserRequest req, CancellationToken ct)
    {
        return base.ExecuteAsync(req, ct);
    }
}
