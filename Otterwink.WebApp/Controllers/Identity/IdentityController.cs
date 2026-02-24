using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Otterwink.Application.UseCases.Identity.Login;
using Otterwink.Application.UseCases.Identity.RegisterUser;
using Otterwink.WebApp.Contracts.Identity;

namespace Otterwink.WebApp.Controllers.Identity
{
    [Route("api/[controller]")]
    [ApiController]
    public class IdentityController(IMediator mediator) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<IActionResult> CreateUserAsync([FromBody] RegisterUserCommand request)
        {
            Guid createdUserId = await mediator.Send(request);
            return Created("create", createdUserId);
        }

        [HttpPost("login")]
        public async Task<IActionResult> GetTokenAsync([FromBody] LoginCommand request)
        {
            string token = await mediator.Send(request);
            var response = new LoginResponse(token);
            return Ok(response);
        }
    }
}
