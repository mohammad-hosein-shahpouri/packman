namespace PackMan.Domain.ViewModels.Download.GetArtifact;

public record GetArtifactRequest
{
    public required string Repository { get; set; }
    public string? Url { get; set; }
}
