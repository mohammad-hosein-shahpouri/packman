using FastEndpoints;
using PackManCore.Common;
using PackManServer.ViewModels.Users.GetUserList;

namespace PackManServer.Endpoints.Users.GetUserList;

public class GetUserListEndpoint : Endpoint<GetUserListRequest, ApiResponse<IEnumerable<GetUserListResponse>>>
{
    public override void Configure()
    {
        Get("/");
        Group<UsersGroup>();
        //base.Configure();
    }

    public override Task HandleAsync(GetUserListRequest req, CancellationToken ct)
    {
        return base.HandleAsync(req, ct);
    }
}
