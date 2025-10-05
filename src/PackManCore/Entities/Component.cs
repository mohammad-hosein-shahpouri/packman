namespace PackManCore.Entities;
public record Component : BaseEntity, IEntityTypeConfiguration<Component>
{
    public string? Name { get; set; }
    public Guid DistributionId { get; set; }

    public virtual Distribution Distribution { get; set; } = default!;
    public virtual IEnumerable<Artifact> Artifacts { get; set; } = [];
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.HasIndex(i => new { i.Name, i.DistributionId });

        builder.HasOne(o => o.Distribution)
            .WithMany(m => m.Components)
            .HasForeignKey(fk => fk.DistributionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}