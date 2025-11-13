namespace PackManCore.Entities;

public record Metadata : BaseEntity, IEntityTypeConfiguration<Metadata>
{
    public required string Path { get; init; }
    public required Guid RepositoryId { get; set; }

    public required Repository Repository { get; set; }

    public void Configure(EntityTypeBuilder<Metadata> builder)
    {
        builder.HasIndex(m => new { m.Path, m.RepositoryId }).IsUnique();

        builder.Property(p => p.Path)
            .IsUnicode(false);
    }
}
