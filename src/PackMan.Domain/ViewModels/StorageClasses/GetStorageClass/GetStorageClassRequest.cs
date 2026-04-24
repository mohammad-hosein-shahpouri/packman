namespace PackMan.Domain.ViewModels.StorageClasses.GetStorageClass;

public record GetStorageClassRequest
{
    public required string Name { get; set; }
}
