using PackManCore.Entities;

namespace PackManCore.Interfaces;

public interface ITokenService
{
    string GenerateJwtToken(User user);
}
