using PackManCore.ViewModels.Repositories.DeleteRepository;

namespace PackManServer.Endpoints.Repositories.DeleteRepository;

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
