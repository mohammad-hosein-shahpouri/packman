using PackMan.Domain.ViewModels.Users.GetUserList;

namespace PackMan.WebApi.Endpoints.Users.GetUserList;

public class GetUserListEndpoint : EndpointWithoutRequest<ApiResponse<IEnumerable<GetUserListResponse>>>
{
    public override void Configure()
    {
        Get("/");
        Group<UsersGroup>();
    }

    public override Task<ApiResponse<IEnumerable<GetUserListResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var userManager = Resolve<IUserManager>();
        var result = userManager.GetUserListAsync(ct);
        return result;
    }
}
