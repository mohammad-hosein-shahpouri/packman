namespace PackManCore.Entities;

public record Metadata : BaseEntity, IEntityTypeConfiguration<Metadata>
{
    public required string Path { get; set; }

    public required string Etag { get; set; }
    public required Guid RepositoryId { get; set; }
    public DateTime LastDownload { get; set; }
    public required Repository Repository { get; set; }

    public void Configure(EntityTypeBuilder<Metadata> builder)
    {
        builder.HasIndex(m => new { m.Path, m.RepositoryId }).IsUnique();

        builder.Property(p => p.Path)
            .HasMaxLength(64)
            .IsUnicode(false);

        builder.Property(p => p.Etag)
            .HasMaxLength(32)
            .IsUnicode(false);

        builder.HasOne(o => o.Repository)
            .WithMany(m => m.Metadatas)
            .HasForeignKey(fk => fk.RepositoryId);
    }
}
