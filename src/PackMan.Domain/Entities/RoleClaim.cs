namespace PackMan.Domain.Entities;

public class RoleClaim : IdentityRoleClaim<Guid>, IEntityTypeConfiguration<RoleClaim>
{
    public new Guid Id { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    public Role? Role { get; set; }

    public void Configure(EntityTypeBuilder<RoleClaim> builder)
    {
        builder.ToTable("RoleClaims")
            .Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.HasOne(roleClaim => roleClaim.Role)
            .WithMany(claim => claim.Claims)
            .HasForeignKey(c => c.RoleId);

        builder.ToTable($"{this.GetType().Name}s");
    }
}
