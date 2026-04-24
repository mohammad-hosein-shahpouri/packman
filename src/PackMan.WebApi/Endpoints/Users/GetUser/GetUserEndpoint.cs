using PackManCore.ViewModels.Users.GetUser;

namespace PackManServer.Endpoints.Users.GetUser;

public class GetUserEndpoint : Endpoint<GetUserRequest, ApiResponse<GetUserResponse>>
{
    public override void Configure()
    {
        Get("/{Id}");
        Group<UsersGroup>();
    }

    public override Task<ApiResponse<GetUserResponse>> ExecuteAsync(GetUserRequest req, CancellationToken ct)
    {
        var userManager = Resolve<IUserManager>();
        var response = userManager.GetUserAsync(req, ct);
        return response;
    }
}
