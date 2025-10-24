using FastEndpoints;
using PackManCore.Common;
using PackManCore.Common.Pagination;
using PackManServer.ViewModels.Users.GetPaginatedUserList;

namespace PackManServer.Endpoints.Users.GetPaginatedUserList;

public class GetPaginatedUserListEndpoint : Endpoint<PaginationInput, ApiResponse<PaginationOutput<GetPaginatedUserListRequest>>>
{
    public override void Configure()
    {
        Get("/table");
        Group<UsersGroup>();
        //base.Configure();
    }

    public override Task HandleAsync(PaginationInput req, CancellationToken ct)
    {
        return base.HandleAsync(req, ct);
    }
}
