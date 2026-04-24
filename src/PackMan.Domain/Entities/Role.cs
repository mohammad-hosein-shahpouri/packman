namespace PackMan.Domain.Entities;

public class Role : IdentityRole<Guid>, IEntityTypeConfiguration<Role>
{
    public string? Description { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;

    public virtual IEnumerable<UserRole> Users { get; set; } = [];
    public virtual IEnumerable<RoleClaim> Claims { get; set; } = [];

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.ToTable($"{this.GetType().Name}s");
    }
}
