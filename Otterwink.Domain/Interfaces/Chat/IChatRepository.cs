using Otterwink.Domain.Entities.Chat;

namespace Otterwink.Domain.Interfaces.Chat
{
    public interface IChatRepository
    {
        Task<Conversation?> GetConversationByIdAsync(Guid conversationId);
        Task AddConversationAsync(Conversation conversation);
    }
}
