using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace PackManApplication.Services;

public class TokenServices(IOptions<PackManCore.Options.TokenOptions> options) : ITokenServices
{
    private readonly PackManCore.Options.TokenOptions options = options.Value;

    public string GenerateJwtToken(User user)
    {
        var secretKey = Encoding.UTF8.GetBytes(options.SecretKey);
        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            CompressionAlgorithm = options.CompressionAlgorithm,
            Issuer = options.Issuer,
            Audience = options.Audience,
            IssuedAt = DateTime.UtcNow,
            NotBefore = DateTime.UtcNow,
            Expires = DateTime.UtcNow.AddDays(31),
            SigningCredentials = signingCredentials,
            Subject = new ClaimsIdentity(GetClaims(user))
        };

        if (options.UseEncryptionKey)
        {
            var encryptionKey = Encoding.UTF8.GetBytes(options.EncryptionKey);
            var encryptingCredentials = new EncryptingCredentials(
                new SymmetricSecurityKey(encryptionKey), SecurityAlgorithms.Aes128KW,
                SecurityAlgorithms.Aes128CbcHmacSha256);

            tokenDescriptor.EncryptingCredentials = encryptingCredentials;
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(securityToken);
    }

    private static IEnumerable<Claim> GetClaims(User user)
    {
        yield return new Claim("developer", "Mohammad Hosein Shahpouri");
        yield return new Claim(ClaimTypes.Name, user.NormalizedUserName!);
        yield return new Claim(ClaimTypes.Email, user.NormalizedEmail!);
        yield return new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()!);
        yield return new Claim(new ClaimsIdentityOptions().SecurityStampClaimType, user.SecurityStamp ?? string.Empty);
        yield return new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString());
    }
}
