namespace PackManCore.ViewModels.Accounts.GetCurrentUser;

public record GetCurrentUserResponse
{
    public Guid Id { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }
}
