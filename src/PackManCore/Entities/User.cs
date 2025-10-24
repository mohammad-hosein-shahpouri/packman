namespace PackManCore.Entities;

public class User : IdentityUser<Guid>, IEntityTypeConfiguration<Repository>
{
    public virtual IEnumerable<UserClaim> Claims { get; set; } = [];
    public virtual IEnumerable<UserRole> Roles { get; set; } = [];

    public void Configure(EntityTypeBuilder<Repository> builder)
    {
        builder.Property(p => p.Id)
            .HasDefaultValue(Guid.CreateVersion7())
            .ValueGeneratedOnAdd();
    }
}
