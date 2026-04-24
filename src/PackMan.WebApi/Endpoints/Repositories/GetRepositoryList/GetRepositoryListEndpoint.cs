using PackMan.Domain.ViewModels.Repositories.GetRepositoryList;

namespace PackMan.WebApi.Endpoints.Repositories.GetRepositoryList;

public class GetRepositoryListEndpoint : EndpointWithoutRequest<ApiResponse<List<GetRepositoryListResponse>>>
{
    public override void Configure()
    {
        Get("/");
        Group<RepositoriesGroup>();
    }

    public override async Task<ApiResponse<List<GetRepositoryListResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var repositoryManager = Resolve<IRepositoryManager>();
        var result = await repositoryManager.GetRepositoryListAsync(ct);
        return result;
    }
}
