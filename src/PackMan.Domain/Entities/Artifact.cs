namespace PackMan.Domain.Entities;

public record Artifact : BaseEntity, IEntityTypeConfiguration<Artifact>
{
    public required string Path { get; set; }
    public required string Etag { get; set; }
    public required string ContentType { get; set; }

    public Guid RepositoryId { get; set; }

    public DateTime LastDownload { get; set; }
    public Repository Repository { get; set; } = default!;
    public ICollection<ArtifactAttribute> Attributes { get; set; } = [];

    public void Configure(EntityTypeBuilder<Artifact> builder)
    {
        builder.ToTable($"{nameof(Artifact)}s");

        builder.HasIndex(m => new { m.Path, m.RepositoryId }).IsUnique();

        builder.Property(p => p.Path)
            .HasMaxLength(512)
            .IsUnicode(false);

        builder.Property(p => p.Etag)
            .HasMaxLength(256)
            .IsUnicode(false);

        builder.HasOne(o => o.Repository)
            .WithMany(m => m.Artifacts)
            .HasForeignKey(fk => fk.RepositoryId);
    }
}
