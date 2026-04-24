using PackMan.Domain.ViewModels.Users.CreateUser;

namespace PackMan.WebApi.Endpoints.Users.CreateUser;

public class CreateUserEndpoint : Endpoint<CreateUserRequest, ApiResponse<Guid>>
{
    public override void Configure()
    {
        Post("/");
        Group<UsersGroup>();
    }

    public override async Task HandleAsync(CreateUserRequest req, CancellationToken ct)
    {
        var userManager = Resolve<IUserManager>();
        var result = await userManager.CreateUserAsync(req, ct);
        await Send.ResponseAsync(result, cancellation: ct);
    }
}
