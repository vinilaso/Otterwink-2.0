using MediatR;
using Otterwink.Application.Interfaces.Chat;

namespace Otterwink.Application.UseCases.Chat.GetConversations
{
    public class GetConversationDetailsHandler(IChatReadService service) : IRequestHandler<GetConversationDetailsCommand, GetConversationDetailsResponse>
    {
        public async Task<GetConversationDetailsResponse> Handle(GetConversationDetailsCommand command, CancellationToken cancellationToken)
        {
            var summaries = await service.GetMessageSummariesFromConversationAsync(command.UserId, command.ConversationId);
            return new GetConversationDetailsResponse(command.ConversationId, summaries);
        }
    }
}
