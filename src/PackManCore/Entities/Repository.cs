namespace PackManCore.Entities;

public record Repository : BaseEntity, IEntityTypeConfiguration<Repository>
{
    public string Name { get; set; } = default!;
    public string RemoteUrl { get; set; } = default!;

    public bool IsFlat { get; set; }
    public bool IsPublic { get; set; }
    public Guid StorageClassId { get; set; }

    public virtual required StorageClass StorageClass { get; set; }
    public virtual ICollection<Metadata> Metadatas { get; set; } = [];
    public virtual ICollection<CleanupPolicy> CleanupPolicies { get; set; } = [];
    public virtual ICollection<Distribution> Distributions { get; set; } = [];

    public void Configure(EntityTypeBuilder<Repository> builder)
    {
        builder.HasIndex(i => i.Name)
            .IsUnique();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(32)
            .IsUnicode(false);

        builder.Property(e => e.RemoteUrl)
            .IsRequired()
            .HasMaxLength(64)
            .IsUnicode(false);

        builder.HasOne(o => o.StorageClass)
            .WithMany(m => m.Repositories)
            .HasForeignKey(o => o.StorageClassId);
    }
}
