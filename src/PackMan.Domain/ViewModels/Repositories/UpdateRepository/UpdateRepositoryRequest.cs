namespace PackMan.Domain.ViewModels.Repositories.UpdateRepository;

public record UpdateRepositoryRequest : IRegister
{
    public required string Name { get; set; }
    public required string RemoteUrl { get; set; }

    public bool IsFlat { get; set; }
    public bool IsPublic { get; set; }

    [AdaptIgnore]
    public IEnumerable<string> Distributions { get; set; } = [];

    public void Register(TypeAdapterConfig config)
    {
    }
}
