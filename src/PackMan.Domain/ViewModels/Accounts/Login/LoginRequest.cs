namespace PackMan.Domain.ViewModels.Accounts.Login;

public record LoginRequest
{
    public string UserNameOrEmail { get; set; } = default!;
    [JsonIgnore]
    public string UserNameOrEmailNormalized { get => UserNameOrEmail.ToUpper(); }
    public string Password { get; set; } = default!;
}
