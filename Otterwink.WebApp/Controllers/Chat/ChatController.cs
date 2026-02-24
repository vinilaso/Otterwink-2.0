using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Otterwink.Application.UseCases.Chat.GetConversations;
using Otterwink.Application.UseCases.Chat.SendMessages;
using Otterwink.Application.UseCases.Chat.StartConversation;
using Otterwink.WebApp.Contracts.Chat;
using Otterwink.WebApp.Extensions.Identity;

namespace Otterwink.WebApp.Controllers.Chat
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors("AllowReactApp")]
    public class ChatController(IMediator mediator) : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetConversations()
        {
            var command = new GetConversationsCommand(User.GetUserId());
            var response = await mediator.Send(command);

            return Ok(response);
        }

        [Authorize]
        [HttpGet("{conversationId:guid}/messages")]
        public async Task<IActionResult> GetConversationDetails([FromRoute] Guid conversationId)
        {
            var command = new GetConversationDetailsCommand(User.GetUserId(), conversationId);
            var response = await mediator.Send(command);

            return Ok(response);
        }

        [Authorize]
        [HttpPost("{conversationId:guid}/messages")]
        public async Task<IActionResult> SendMessage([FromRoute] Guid conversationId, [FromBody] SendMessageRequest request)
        {
            var command = new SendMessageCommand(User.GetUserId(), conversationId, request.MessageContent);
            var response = await mediator.Send(command);

            return Ok(response);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> StartConversation([FromBody] StartConversationRequest request)
        {
            var command = new StartConversationCommand(User.GetUserId(), request.MessageContent);
            var response = await mediator.Send(command);

            return Ok(response);
        }
    }
}
