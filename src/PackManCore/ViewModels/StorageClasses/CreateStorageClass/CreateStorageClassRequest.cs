namespace PackManCore.ViewModels.StorageClasses.CreateStorageClass;

public record CreateStorageClassRequest
{
    public required string Name { get; set; }
    public EnumStorageClassKind Kind { get; set; }
    public string? LocalDataDirectory { get; set; }
}
