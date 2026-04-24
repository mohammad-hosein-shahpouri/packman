namespace PackMan.Domain.ViewModels.Repositories.CreateRepository;

public record CreateRepositoryRequest : IRegister
{
    public required string Name { get; set; }
    public required string RemoteUrl { get; set; }

    public bool IsFlat { get; set; }
    public bool IsPublic { get; set; }
    [AdaptIgnore]
    public required string StorageClass { get; set; }
    public IEnumerable<string> Distributions { get; set; } = [];

    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateRepositoryRequest, Repository>()
            .Map(dst => dst.Distributions, src => src.Distributions.Select(s => new Distribution { Name = s }));
    }
}
