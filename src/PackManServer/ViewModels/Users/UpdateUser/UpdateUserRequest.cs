namespace PackManServer.ViewModels.Users.UpdateUser;

public class UpdateUserRequest
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = default!;
}
