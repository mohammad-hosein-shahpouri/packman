namespace PackMan.Domain.ViewModels.Repositories.GetRepository;

public record GetRepositoryRequest
{
    public required string Name { get; set; }
}
