namespace PackMan.Domain.ViewModels.Users.CreateUser;

public record CreateUserRequest
{
    public string UserName { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string Email { get; set; } = default!;
    public bool Active { get; set; }
}
