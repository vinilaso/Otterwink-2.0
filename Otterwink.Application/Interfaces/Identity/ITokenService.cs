using Otterwink.Domain.Entities.Identity;

namespace Otterwink.Application.Interfaces.Identity
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
