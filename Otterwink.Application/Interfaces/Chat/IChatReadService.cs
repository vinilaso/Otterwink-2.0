using Otterwink.Application.DTOs.Chat;
using Otterwink.Domain.Interfaces.AI.Generation;

namespace Otterwink.Application.Interfaces.Chat
{
    public interface IChatReadService
    {
        Task<IEnumerable<ConversationSummary>> GetConversationSummariesAsync(Guid requestingUserId);
        Task<IEnumerable<MessageSummary>> GetMessageSummariesFromConversationAsync(Guid requestingUserId, Guid conversationId);
        Task<IEnumerable<ChatContextMessage>> GetConversationContextAsync(Guid requestingUserId, Guid conversationId);
    }
}
