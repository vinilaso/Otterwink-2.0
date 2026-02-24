using MediatR;
using Otterwink.Application.DTOs.Chat;

namespace Otterwink.Application.UseCases.Chat.GetConversations
{
    public record GetConversationDetailsResponse(Guid Id, IEnumerable<MessageSummary> Messages);
    public record GetConversationDetailsCommand(Guid UserId, Guid ConversationId) : IRequest<GetConversationDetailsResponse>;
}
