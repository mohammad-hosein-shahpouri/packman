namespace PackMan.Domain.Entities;

public record ArtifactAttribute : BaseEntity, IEntityTypeConfiguration<ArtifactAttribute>
{
    public required string Key { get; set; }
    public string? Value { get; set; }

    public Guid ArtifactId { get; set; }
    public Artifact Artifact { get; set; } = default!;

    public void Configure(EntityTypeBuilder<ArtifactAttribute> builder)
    {
        builder.ToTable($"{nameof(ArtifactAttribute)}s");

        builder.HasIndex(i => new { i.ArtifactId, i.Key })
            .IsUnique();

        builder.HasOne(i => i.Artifact)
            .WithMany(m => m.Attributes)
            .HasForeignKey(i => i.ArtifactId);
    }
}
