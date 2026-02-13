namespace PackManCore.ViewModels.Repositories.GetRepository;

public record GetRepositoryRequest
{
    public required string Name { get; set; }
}
