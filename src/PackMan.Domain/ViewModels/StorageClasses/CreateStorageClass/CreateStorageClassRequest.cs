namespace PackMan.Domain.ViewModels.StorageClasses.CreateStorageClass;

public record CreateStorageClassRequest
{
    public required string Name { get; set; }
    public EnumStorageClassKind Kind { get; set; }

    public string? LocalDataDirectory { get; set; }

    public string? S3BucketName { get; set; }
    public string? S3EndpointUrl { get; set; }
    public string? S3AccessKey { get; set; }
    public string? S3SecretKey { get; set; }
    public string? S3Region { get; set; }
}
