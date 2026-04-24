namespace PackMan.Domain.ViewModels.StorageClasses.DeleteStorageClass;

public record DeleteStorageClassRequest
{
    public required string Name { get; set; }
}
