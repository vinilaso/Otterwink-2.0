using MediatR;
using Otterwink.Application.DTOs.Chat;

namespace Otterwink.Application.UseCases.Chat.SendMessages
{
    public record SendMessageCommand(Guid SenderId, Guid ConversationId, string MessageContent) : IRequest<SendMessageResponse>;
    public record SendMessageResponse(MessageSummary Message);
}
