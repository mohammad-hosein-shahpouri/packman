namespace PackManCore.Entities;

public record Repository : BaseEntity, IEntityTypeConfiguration<Repository>
{
    public string Name { get; set; } = default!;
    public string RemoteUrl { get; set; } = default!;

    public bool IsFlat { get; set; }

    public virtual ICollection<Distribution> Distributions { get; set; } = [];

    public void Configure(EntityTypeBuilder<Repository> builder)
    {
        builder.HasIndex(i => i.Name)
            .IsUnique();

        builder.Property(e => e.Name)
            .IsRequired()
            .IsUnicode(false);

        builder.Property(e => e.RemoteUrl)
            .IsRequired();
    }
}
