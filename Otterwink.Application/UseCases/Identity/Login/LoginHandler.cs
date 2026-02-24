using MediatR;
using Microsoft.AspNetCore.Identity;
using Otterwink.Application.Interfaces.Identity;
using Otterwink.Domain.Entities.Identity;

namespace Otterwink.Application.UseCases.Identity.Login
{
    public sealed class LoginHandler(UserManager<User> userManager, ITokenService tokenService) : IRequestHandler<LoginCommand, string>
    {
        public async Task<string> Handle(LoginCommand command, CancellationToken cancellationToken)
        {
            User user = await userManager.FindByEmailAsync(command.Email)
                ?? throw new InvalidOperationException("Invalid credentials.");

            if (!await userManager.CheckPasswordAsync(user, command.Password))
                throw new InvalidOperationException("Invalid credentials.");

            return tokenService.GenerateToken(user);
        }
    }
}
