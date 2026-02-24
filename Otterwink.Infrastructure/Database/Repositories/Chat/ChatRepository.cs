using Microsoft.EntityFrameworkCore;
using Otterwink.Domain.Entities.Chat;
using Otterwink.Domain.Interfaces.Chat;

namespace Otterwink.Infrastructure.Database.Repositories.Chat
{
    public sealed class ChatRepository(ApplicationContext context) : IChatRepository
    {
        private readonly ApplicationContext _context = context;

        public async Task AddConversationAsync(Conversation conversation)
        {
            await _context.Conversations.AddAsync(conversation);
        }

        public Task<Conversation?> GetConversationByIdAsync(Guid conversationId)
        {
            return _context.Conversations
                .Where(c => c.Id == conversationId)
                .FirstOrDefaultAsync();
        }
    }
}