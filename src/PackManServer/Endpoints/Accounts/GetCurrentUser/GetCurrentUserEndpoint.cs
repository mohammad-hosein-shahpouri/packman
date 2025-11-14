using PackManCore.ViewModels.Accounts.GetCurrentUser;

namespace PackManServer.Endpoints.Accounts.GetCurrentUser;

public class GetCurrentUserEndpoint : EndpointWithoutRequest<ApiResponse<GetCurrentUserResponse>>
{
    public override void Configure()
    {
        Get("/");
        Group<AccountsGroup>();
    }

    public override Task<ApiResponse<GetCurrentUserResponse>> ExecuteAsync(CancellationToken ct)
    {
        var accountManager = Resolve<IAccountManager>();
        var response = accountManager.GetCurrentUser(ct);
        return response;
    }
}
