namespace PackMan.Domain.Interfaces;

public interface ITokenService
{
    string GenerateJwtToken(User user);
}
