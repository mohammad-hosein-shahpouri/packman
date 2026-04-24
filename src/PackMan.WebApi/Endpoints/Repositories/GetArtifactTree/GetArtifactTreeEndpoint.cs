using PackMan.Domain.ViewModels.Repositories.GetArtifactTree;

namespace PackMan.WebApi.Endpoints.Repositories.GetArtifactTree;

public class GetArtifactTreeEndpoint : Endpoint<GetArtifactTreeRequest, ApiResponse<GetArtifactTreeResponse>>
{
    public override void Configure()
    {
        Get("/{Name}/artifacts/tree");
        Group<RepositoriesGroup>();
    }

    public override async Task<ApiResponse<GetArtifactTreeResponse>> ExecuteAsync(GetArtifactTreeRequest req, CancellationToken ct)
    {
        var repositoryManager = Resolve<IRepositoryManager>();
        var result = await repositoryManager.GetArtifactTreeAsync(req, ct);
        return result;
    }
}