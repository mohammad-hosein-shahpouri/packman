using PackManCore.Common.Models;

namespace PackManCore.ViewModels.Repositories.GetArtifactTree;

public record GetArtifactTreeResponse
{
    public FileTree Files { get; set; } = default!;
}
