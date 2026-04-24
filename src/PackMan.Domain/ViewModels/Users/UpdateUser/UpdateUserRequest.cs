namespace PackMan.Domain.ViewModels.Users.UpdateUser;

public class UpdateUserRequest
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public bool Active { get; set; }
}
