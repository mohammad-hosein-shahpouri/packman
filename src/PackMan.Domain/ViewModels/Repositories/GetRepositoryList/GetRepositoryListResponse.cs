namespace PackMan.Domain.ViewModels.Repositories.GetRepositoryList;

public record GetRepositoryListResponse : IRegister
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string RemoteUrl { get; set; }
    public bool IsFlat { get; set; }
    public bool IsPublic { get; set; }
    public List<string> Distributions { get; set; } = [];

    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Repository, GetRepositoryListResponse>()
            .Map(dst => dst.Distributions, src => src.Distributions.Select(s => s.Name));
    }
}
