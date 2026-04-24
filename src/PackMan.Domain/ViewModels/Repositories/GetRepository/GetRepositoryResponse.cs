namespace PackMan.Domain.ViewModels.Repositories.GetRepository;

public record GetRepositoryResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string RemoteUrl { get; set; }
    public bool IsFlat { get; set; }
    public bool IsPublic { get; set; }
}
