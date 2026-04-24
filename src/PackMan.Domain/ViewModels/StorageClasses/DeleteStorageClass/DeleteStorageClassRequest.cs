namespace PackManCore.ViewModels.StorageClasses.DeleteStorageClass;

public record DeleteStorageClassRequest
{
    public required string Name { get; set; }
}
