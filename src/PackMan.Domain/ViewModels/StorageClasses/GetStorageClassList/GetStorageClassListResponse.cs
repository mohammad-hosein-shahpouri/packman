namespace PackMan.Domain.ViewModels.StorageClasses.GetStorageClassList;

public record GetStorageClassListResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required EnumStorageClassKind Kind { get; set; }

    #region Local Fields
    public string? LocalDataDirectory { get; set; }

    #endregion

    #region Object storage fields

    public string? S3BucketName { get; set; }
    public string? S3EndpointUrl { get; set; }
    public string? S3AccessKey { get; set; }
    public string? S3SecretKey { get; set; }
    public string? S3Region { get; set; }

    #endregion

}
