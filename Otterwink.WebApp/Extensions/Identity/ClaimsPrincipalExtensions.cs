using System.Security.Claims;

namespace Otterwink.WebApp.Extensions.Identity
{
    internal static class ClaimsPrincipalExtensions
    {
        internal static Guid GetUserId(this ClaimsPrincipal claims)
        {
            ArgumentNullException.ThrowIfNull(claims, nameof(claims));
            string? identityClaim = claims.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(identityClaim, out Guid userId)
                ? userId
                : throw new UnauthorizedAccessException("Token does not contains the user ID.");
        }
    }
}
