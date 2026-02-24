using MediatR;
using Otterwink.Application.DTOs.Chat;

namespace Otterwink.Application.UseCases.Chat.GetConversations
{
    public record GetConversationsResponse(IEnumerable<ConversationSummary> Conversations);

    public record GetConversationsCommand(Guid UserId) : IRequest<GetConversationsResponse>;
}
