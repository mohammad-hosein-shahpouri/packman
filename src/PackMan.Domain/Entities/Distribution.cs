namespace PackMan.Domain.Entities;

public record Distribution : BaseEntity, IEntityTypeConfiguration<Distribution>
{
    public string Name { get; set; } = default!;

    public Guid RepositoryId { get; set; }

    public virtual Repository Repository { get; set; } = default!;
    //public virtual IEnumerable<Component> Components { get; set; } = [];

    public void Configure(EntityTypeBuilder<Distribution> builder)
    {
        builder.HasIndex(i => new { i.Name, i.RepositoryId })
            .IsUnique();

        builder.Property(e => e.Name)
            .IsRequired()
            .IsUnicode(false);

        builder.HasOne(o => o.Repository)
            .WithMany(m => m.Distributions)
            .HasForeignKey(fk => fk.RepositoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
