using MediatR;
using Otterwink.Application.DTOs.Chat;

namespace Otterwink.Application.UseCases.Chat.StartConversation
{
    public record StartConversationResponse(Guid ConversationId, MessageSummary Message);
    public record StartConversationCommand(Guid UserId, string MessageContent) : IRequest<StartConversationResponse>;
}
