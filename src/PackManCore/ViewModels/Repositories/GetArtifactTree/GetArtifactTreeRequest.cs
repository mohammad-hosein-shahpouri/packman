namespace PackManCore.ViewModels.Repositories.GetArtifactTree;

public record GetArtifactTreeRequest
{
    public required string RepositoryName { get; set; }
    public string Root { get; set; } = "/";
}
