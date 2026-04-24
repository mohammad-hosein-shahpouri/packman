namespace PackMan.Domain.ViewModels.StorageClasses.UpdateStorageClass;

public record UpdateStorageClassRequest
{
    public Guid Id { get; set; }
    public string? LocalPath { get; set; }
}
