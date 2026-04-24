using PackMan.Domain.ViewModels.Accounts.Login;

namespace PackMan.WebApi.Endpoints.Accounts.Login;

public class LoginEndpoint : Endpoint<LoginRequest, ApiResponse<LoginResponse>>
{
    public override void Configure()
    {
        Post("/login");
        Group<AccountsGroup>();
        AllowAnonymous();
    }

    public override Task<ApiResponse<LoginResponse>> ExecuteAsync(LoginRequest req, CancellationToken ct)
    {
        var accountManager = Resolve<IAccountManager>();
        var result = accountManager.LoginAsync(req, ct);
        return result;
    }
}
