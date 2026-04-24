using PackMan.Domain.Common.Models;

namespace PackMan.Domain.ViewModels.Repositories.GetArtifactTree;

public record GetArtifactTreeResponse
{
    public FileTree Files { get; set; } = default!;
}
