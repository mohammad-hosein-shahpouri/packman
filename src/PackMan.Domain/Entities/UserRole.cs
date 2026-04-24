namespace PackMan.Domain.Entities;

public class UserRole : IdentityUserRole<Guid>, IEntityTypeConfiguration<UserRole>
{
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public Role Role { get; set; } = default!;
    public User User { get; set; } = default!;

    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.HasKey(pk => new { pk.UserId, pk.RoleId });

        builder.HasOne(userRole => userRole.Role)
            .WithMany(role => role.Users)
            .HasForeignKey(r => r.RoleId);

        builder.HasOne(userRole => userRole.User)
            .WithMany(role => role.Roles)
            .HasForeignKey(r => r.UserId);
        builder.ToTable($"{this.GetType().Name}s");
    }
}
