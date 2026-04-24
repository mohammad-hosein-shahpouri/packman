using PackMan.Domain.ViewModels.Repositories.GetRepository;

namespace PackMan.WebApi.Endpoints.Repositories.GetRepository;

public class GetRepositoryEndpoint : Endpoint<GetRepositoryRequest, ApiResponse<GetRepositoryResponse>>
{
    public override void Configure()
    {
        Get("/{Name}");
        Group<RepositoriesGroup>();
    }

    public override async Task<ApiResponse<GetRepositoryResponse>> ExecuteAsync(GetRepositoryRequest req, CancellationToken ct)
    {
        var repositoryManager = Resolve<IRepositoryManager>();
        var result = await repositoryManager.GetRepositoryAsync(req, ct);
        return result;
    }
}