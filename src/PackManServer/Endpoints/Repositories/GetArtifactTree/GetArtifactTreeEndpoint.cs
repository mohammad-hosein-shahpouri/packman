using PackManCore.ViewModels.Repositories.GetArtifactTree;

namespace PackManServer.Endpoints.Repositories.GetArtifactTree;

public class GetArtifactTreeEndpoint : Endpoint<GetArtifactTreeRequest, ApiResponse<GetArtifactTreeResponse>>
{
    public override void Configure()
    {
        Get("/{RepositoryName}/artifacts/tree");
        Group<RepositoriesGroup>();
    }

    public override async Task<ApiResponse<GetArtifactTreeResponse>> ExecuteAsync(GetArtifactTreeRequest req, CancellationToken ct)
    {
        var repositoryManager = Resolve<IRepositoryManager>();
        var result = await repositoryManager.GetArtifactTreeAsync(req, ct);
        return result;
    }
}