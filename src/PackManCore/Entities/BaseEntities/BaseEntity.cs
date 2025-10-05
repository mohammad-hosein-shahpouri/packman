namespace PackManCore.Entities.BaseEntities;

public record BaseEntity : IEntityTypeConfiguration<BaseEntity>
{
    /// <summary>
    /// A Version 7 Guid as primary key.
    /// Using Version 7 since it's indexable
    /// </summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public void Configure(EntityTypeBuilder<BaseEntity> builder)
    {
        builder.HasKey(e => e.Id);
    }
}