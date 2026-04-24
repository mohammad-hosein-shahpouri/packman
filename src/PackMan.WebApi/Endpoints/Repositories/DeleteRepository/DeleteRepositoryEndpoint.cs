using PackMan.Domain.Common;
using PackMan.Domain.ViewModels.Repositories.DeleteRepository;

namespace PackMan.WebApi.Endpoints.Repositories.DeleteRepository;

public class DeleteRepositoryEndpoint : Endpoint<DeleteRepositoryRequest, ApiResponse>
{
    public override void Configure()
    {
        Delete("/{Name}");
        Group<RepositoriesGroup>();
    }

    public override Task<ApiResponse> ExecuteAsync(DeleteRepositoryRequest req, CancellationToken ct)
    {
        var repositoryManager = Resolve<IRepositoryManager>();
        var result = repositoryManager.DeleteRepositoryAsync(req, ct);
        return result;
    }
}
