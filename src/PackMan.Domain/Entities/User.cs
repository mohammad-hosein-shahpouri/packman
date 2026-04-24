namespace PackMan.Domain.Entities;

public class User : IdentityUser<Guid>, IEntityTypeConfiguration<User>
{
    public virtual IEnumerable<UserClaim> Claims { get; set; } = [];
    public virtual IEnumerable<UserRole> Roles { get; set; } = [];

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.ToTable($"{this.GetType().Name}s");
    }
}
