namespace PackMan.Domain.ViewModels.Repositories.GetArtifactTree;

public record GetArtifactTreeRequest
{
    public required string Name { get; set; }
    public string Root { get; set; } = "/";
}
