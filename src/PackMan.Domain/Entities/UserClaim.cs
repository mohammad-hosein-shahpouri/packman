namespace PackMan.Domain.Entities;

public class UserClaim : IdentityUserClaim<Guid>, IEntityTypeConfiguration<UserClaim>
{
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public virtual User? User { get; set; }

    public void Configure(EntityTypeBuilder<UserClaim> builder)
    {
        builder.HasOne(userClaim => userClaim.User)
            .WithMany(claim => claim.Claims)
            .HasForeignKey(c => c.UserId);
        builder.ToTable($"{this.GetType().Name}s");
    }
}
