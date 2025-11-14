namespace PackManCore.ViewModels.Accounts.Login;

public record LoginResponse
{
    public string Token { get; set; } = default!;
    public DateTime ValidUntil { get; set; }
}
