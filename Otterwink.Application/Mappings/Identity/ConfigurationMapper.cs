using Microsoft.Extensions.Configuration;
using System.Text;

namespace Otterwink.Application.Mappings.Identity
{
    public static class ConfigurationMapper
    {
        public static JWTSection GetJWTSection(this IConfiguration configuration)
        {
            const string JWT_SECTION = "Jwt";

            ArgumentNullException.ThrowIfNull(configuration, nameof(configuration));

            IConfigurationSection jwtSection = configuration.GetSection(JWT_SECTION) ?? throw new InvalidOperationException("Jwt section missing.");
            
            string issuer = jwtSection.GetSectionKey(JWT_SECTION, "Issuer");
            string audience = jwtSection.GetSectionKey(JWT_SECTION, "Audience");

            string jwtKey = jwtSection.GetSectionKey(JWT_SECTION, "Key");
            byte[] encodedKey = Encoding.ASCII.GetBytes(jwtKey);

            return new JWTSection(issuer, audience, encodedKey);
        }

        public static string GetSectionKey(this IConfigurationSection section, string sectionName, string key)
        {
            ArgumentNullException.ThrowIfNull(section, nameof(section));
            return section[key] ?? throw new InvalidOperationException($"{sectionName}:{key} missing.");
        }
    }

    public record JWTSection(string Issuer, string Audience, byte[] Key);
}
