using PackManCore.Entities;

namespace PackManCore.Interfaces;

public interface ITokenServices
{
    string GenerateJwtToken(User user);
}
