namespace PackManCore.Entities;

public record StorageClass : BaseEntity, IEntityTypeConfiguration<StorageClass>
{
    public required string Name { get; set; }
    public required EnumStorageClassKind Kind { get; set; }
    public string? LocalDataDirectory { get; set; }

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
