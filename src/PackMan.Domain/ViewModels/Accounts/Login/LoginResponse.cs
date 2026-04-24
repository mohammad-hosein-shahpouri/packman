namespace PackMan.Domain.ViewModels.Accounts.Login;

public record LoginResponse
{
    public string Token { get; set; } = default!;
    public DateTime ValidUntil { get; set; }
}
