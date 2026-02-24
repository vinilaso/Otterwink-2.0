using MediatR;

namespace Otterwink.Application.UseCases.Identity.Login
{
    public record LoginCommand(string Email, string Password) : IRequest<string>;
}
