using MediatR;
using Otterwink.Application.Interfaces.Chat;

namespace Otterwink.Application.UseCases.Chat.GetConversations
{
    public class GetConversationsHandler(IChatReadService service) : IRequestHandler<GetConversationsCommand, GetConversationsResponse>
    {
        public async Task<GetConversationsResponse> Handle(GetConversationsCommand command, CancellationToken cancellationToken)
        {
            var summaries = await service.GetConversationSummariesAsync(command.UserId);
            return new GetConversationsResponse(summaries);
        }
    }
}
