using PackMan.Domain.ViewModels.Repositories.UpdateRepository;

namespace PackMan.WebApi.Endpoints.Repositories.UpdateRepository;

public class UpdateRepositoryEndpoint : Endpoint<UpdateRepositoryRequest, ApiResponse>
{
    public override void Configure()
    {
        Put("/{Name}");
        Group<RepositoriesGroup>();
    }

    public override Task<ApiResponse> ExecuteAsync(UpdateRepositoryRequest req, CancellationToken ct)
    {
        var repositoryManager = Resolve<IRepositoryManager>();
        var result = repositoryManager.UpdateRepositoryAsync(req, ct);
        return result;
    }
}
