using MediatR;
using Microsoft.AspNetCore.Identity;
using Otterwink.Domain.Entities.Identity;

namespace Otterwink.Application.UseCases.Identity.RegisterUser
{
    public sealed class RegisterUserHandler(UserManager<User> userManager) : IRequestHandler<RegisterUserCommand, Guid>
    {
        public async Task<Guid> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
        {
            User user = new()
            {
                Id = Guid.NewGuid(),
                FullName = command.FullName,
                Email = command.Email,
                UserName = command.Email,
                Role = UserRole.Member,
            };

            IdentityResult result = await userManager.CreateAsync(user, command.Password);

            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

            return user.Id;
        }
    }
}
