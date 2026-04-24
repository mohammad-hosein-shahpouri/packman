namespace PackMan.Domain.Entities;

public record StorageClass : BaseEntity, IEntityTypeConfiguration<StorageClass>
{
    public required string Name { get; set; }
    public EnumStorageClassKind Kind { get; set; }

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

    public virtual ICollection<Repository> Repositories { get; set; } = [];

    public void Configure(EntityTypeBuilder<StorageClass> builder)
    {
        builder.HasIndex(i => i.Name)
            .IsUnique();

        builder.Property(p => p.Name)
            .IsRequired()
            .IsUnicode(false)
            .HasMaxLength(32);

        builder.Property(p => p.LocalDataDirectory)
            .IsUnicode(false)
            .HasMaxLength(64);
    }
}
