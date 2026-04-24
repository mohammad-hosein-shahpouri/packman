namespace PackManCore.ViewModels.Repositories.DeleteRepository;

public record DeleteRepositoryRequest
{
    public required string Name { get; set; }
}
