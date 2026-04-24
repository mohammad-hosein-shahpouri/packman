using PackMan.Domain.ViewModels.Repositories.CreateRepository;

namespace PackMan.WebApi.Endpoints.Repositories.CreateRepository;

public class CreateRepositoryEndpoint : Endpoint<CreateRepositoryRequest, ApiResponse<Guid>>
{
    public override void Configure()
    {
        Post("/");
        Group<RepositoriesGroup>();
    }

    public override Task<ApiResponse<Guid>> ExecuteAsync(CreateRepositoryRequest req, CancellationToken ct)
    {
        var repositoryManager = Resolve<IRepositoryManager>();
        var result = repositoryManager.CreateRepositoryAsync(req, ct);
        return result;
    }
}
