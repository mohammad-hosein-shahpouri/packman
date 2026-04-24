namespace PackMan.Domain.ViewModels.StorageClasses.GetStorageClass;

public record GetStorageClassResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required EnumStorageClassKind Kind { get; set; }
    public string? LocalPath { get; set; }
}
