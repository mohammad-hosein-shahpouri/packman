namespace PackMan.Domain.Entities;

public record CleanupPolicy : BaseEntity, IEntityTypeConfiguration<CleanupPolicy>
{
    public required string Name { get; set; }
    public string? Notes { get; set; }
    public int? ComponentsOlderThan { get; set; }
    public int? ComponentsUsedMoreThan { get; set; }
    public Guid RepositoryId { get; set; }
    public Repository Repository { get; set; } = default!;

    public void Configure(EntityTypeBuilder<CleanupPolicy> builder)
    {
        builder.HasIndex(i => i.Name)
            .IsUnique();

        builder.Property(i => i.Name)
            .HasMaxLength(32)
            .IsUnicode(false);

        builder.Property(i => i.Notes)
            .HasMaxLength(512)
            .IsUnicode();
    }
}
