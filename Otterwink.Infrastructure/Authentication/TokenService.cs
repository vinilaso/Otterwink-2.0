using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Otterwink.Application.Interfaces.Identity;
using Otterwink.Application.Mappings.Identity;
using Otterwink.Domain.Entities.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Otterwink.Infrastructure.Authentication
{
    public sealed class TokenService(IConfiguration configuration) : ITokenService
    {
        public string GenerateToken(User user)
        {
            JWTSection jwtSection = configuration.GetJWTSection();

            List<Claim> claims = [
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, user.FullName!),
                new(ClaimTypes.Role, user.Role.ToString())
            ];

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(jwtSection.Key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSection.Issuer,
                Audience = jwtSection.Audience
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
